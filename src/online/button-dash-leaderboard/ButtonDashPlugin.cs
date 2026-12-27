using ADMG101.ModApi;
using ADMG101.ModApi.Guest;
using ADMG101.ModApi.Input;
using ADMG101.ModApi.Netplay;
using ADMG101.ModApi.Plugins;
using ADMG101.ModApi.UI;

namespace ButtonDash;

/// <summary>An online race for up to 8 players, drawn over the game.</summary>
public sealed class ButtonDashPlugin : IGamePlugin
{
    private const ushort ButtonA = 1, ButtonB = 2;
    private const string Mode = "dash";
    private const int SeatBytes = 2, SecondsOfResults = 8;

    // Metroid: Zero Mission's main loop runs one part of the game for each value of gMainGameMode, and nothing for a
    // value it doesn't know. So this value holds the game still, and its music goes on.
    private const ushort Held = 0x7F;

    private static readonly InputAction Open =
        new(ModKey.Parse("button-dash:open"), "Open Button Dash", [new InputControl("key:O")], Global: true);

    private readonly Strip _strip = new();
    private IPluginContext _context = null!;
    private INetplayRoom _room = null!;
    private Leaderboard _leaderboard = null!;
    private uint _mainGameMode, _changedInput;
    private bool _open, _spoiled, _sent;
    private ushort _modeBefore;
    private long _opens, _lastFrame = -1, _countsTo;
    private int _round;
    private Race? _race;
    private IReadOnlyList<NetplaySeat> _racers = [];

    public string GameId => "metroid-zero-mission";
    public SemanticVersion ApiVersion { get; } = new(0, 1, 43);
    public string Describe() => "Button Dash";
    public bool Register(IPluginContext context) => true;
    public void ModsLoaded(IPluginContext context) { }
    public void Freezing(IPluginContext context) { }
    public void Prepared(IPluginContext context) { }

    public void Install(IPluginContext context)
    {
        if (context.Netplay is not { } room) return;
        (_context, _room) = (context, room);
        _leaderboard = new Leaderboard(room, Mode);
        var symbols = context.CreateSymbols();
        _mainGameMode = symbols.Address("gMainGameMode");
        _changedInput = symbols.Address("gChangedInput");
        context.Mod.Input.Declare(context.Mod, Open);
        context.Mod.Provide<IUiLayer>(_strip);
        room.Changed += OnRoomChanged;
        room.Desynced += _ => _spoiled = true;
        // The game reads its buttons once a frame, whatever it's doing
        context.CreateFunctions(context.Mod, null).HookReturn("UpdateInput", OnFrame);
        context.Info("Button Dash is ready. Press O in the game.");
    }

    private void OnFrame(GuestContext game)
    {
        long opens = _context.Mod.Input.PressCount(Open.Id);
        bool pressedOpen = opens != _opens;
        _opens = opens;
        if (!_open)
        {
            if (pressedOpen) OpenStrip(game);
            return;
        }

        ushort pressed = game.Read16(_changedInput);
        _leaderboard.Update();
        PlayRace();
        bool racing = _race is { IsOver: false };
        if (!racing && (pressed & ButtonB) != 0)
        {
            CloseStrip(game);
            return;
        }
        if (_room.State.Phase != NetplayPhase.Picking) _leaderboard.IsOpen = false;
        else if (_leaderboard.Exists && (pressed & ButtonA) != 0) _leaderboard.IsOpen = !_leaderboard.IsOpen;
        if (_room is { IsAvailable: true, State.Phase: NetplayPhase.None } && (pressed & ButtonA) != 0) FindRace();
        Hold(game);
        _strip.Show(MakeView());
    }

    private void OpenStrip(GuestContext game)
    {
        _open = true;
        Hold(game);
        if (_room.IsAvailable) FindRace();
        _strip.Show(MakeView());
    }

    private void CloseStrip(GuestContext game)
    {
        _open = false;
        _race = null;
        _room.Leave();
        _strip.Show(null);
        if (game.Read16(_mainGameMode) == Held) game.Write16(_mainGameMode, _modeBefore);
    }

    /// <summary>Holds the game, and remembers the part it was in. A soft reset changes that while the game is held.</summary>
    private void Hold(GuestContext game)
    {
        ushort mode = game.Read16(_mainGameMode);
        if (mode != Held) _modeBefore = mode;
        game.Write16(_mainGameMode, Held);
    }

    private void FindRace() => _room.Find(Mode, "{}", capacity: 8, inputBytes: SeatBytes);

    private void OnRoomChanged(NetplayState state)
    {
        // The room says how many seconds are left only when something changes, so the strip counts down by itself
        _countsTo = Environment.TickCount64 + state.SecondsLeft * 1000L;
        _context.Info($"Button Dash: {state.Phase}, round {state.Round}, {state.Members} in the room, seat {state.MySeat}");
        if (state.Phase is NetplayPhase.None or NetplayPhase.Picking) _race = null;
        if (state.Phase == NetplayPhase.Picking && !_leaderboard.IsOpen) _leaderboard.Load();
        if (state.Phase != NetplayPhase.Round) _round = 0;   // the next room counts its rounds from 1 again
        if (state.Phase != NetplayPhase.Round || state.Round == _round || state.MySeat < 0) return;
        _round = state.Round;
        _racers = state.Roster;
        _race = new Race(state.Roster.Count, state.Seed);
        _spoiled = _sent = false;
        _lastFrame = -1;
        _room.BeginRound();
    }

    /// <summary>Plays the race's next frame, once everyone's buttons for it are here.</summary>
    private void PlayRace()
    {
        long frame = _room.RoundFrame;
        if (_race is not { IsOver: false } race || frame < 0 || frame == _lastFrame) return;
        Span<byte> inputs = stackalloc byte[_racers.Count * SeatBytes];
        if (!_room.TryGetInputs(inputs)) return;
        _lastFrame = frame;
        // Asked for this frame, so every PC gets the same answer. SeatLeft comes at a different moment on each
        for (int seat = 0; seat < _racers.Count; seat++) race.Quit[seat] = !_room.IsPlaying(seat);
        race.Play(inputs);
        if (frame % 60 == 0) _room.ReportHash(race.Hash());
        if (!_sent && race.Taps[_room.State.MySeat] == race.Length)
        {
            _sent = true;
            _ = _room.AskServerAsync("fastest_tapper", $$"""{"taps":{{race.Length}},"frames":{{frame + 1}}}""");
        }
        if (!race.IsOver) return;
        if (_spoiled) _room.EndRound(SecondsOfResults);   // no places, so nobody gets points
        else _room.EndRound(SecondsOfResults, race.Places);
    }

    private View MakeView()
    {
        if (!_room.IsAvailable) return Message("B Close", "To race, open this game's page in the", "launcher and join a server.");
        NetplayState state = _room.State;
        if (_race is { } race) return race.IsOver ? MakeResult(race, state) : new View("GO!", "", [], Lanes(race), "Tap A to run");

        Lane[] waiting = [.. state.Players.Select(player => new Lane(player.Username, player.IsMe, 0, "", false))];
        return state switch
        {
            { Phase: NetplayPhase.Picking } when _leaderboard.IsOpen =>
                new View("LEADERBOARD", $"Starts in {SecondsLeft}s", _leaderboard.Lines(), [], "A Back   B Leave"),
            { Phase: NetplayPhase.Picking } =>
                new View("BUTTON DASH", $"Starts in {SecondsLeft}s", [], waiting, _leaderboard.Exists ? "A Leaderboard   B Leave" : "B Leave"),
            { Phase: NetplayPhase.Countdown or NetplayPhase.Round, Waiting: true } =>
                Message("B Leave", "A race is on. You're in the next one."),
            { Phase: NetplayPhase.Countdown } =>
                new View("GET READY", $"{SecondsLeft}", [], waiting, "Tap A when it says GO!"),
            { End: NetplayEnd.JoinFailed } => Message("A Try again   B Close", "Couldn't join a race."),
            { End: NetplayEnd.ConnectionLost } =>
                Message("A Try again   B Close", "You lost the connection to the server."),
            { End: NetplayEnd.RemovedIdle } =>
                Message("A Join again   B Close", "The race went on without you: no", "button was pressed for 30 seconds."),
            { End: NetplayEnd.RemovedStalled } =>
                Message("A Join again   B Close", "The race went on without you: the", "others had to wait for your PC."),
            _ => Message("B Leave", "Looking for a race..."),
        };
    }

    private View MakeResult(Race race, NetplayState state)
    {
        if (_spoiled)
            return Message("B Leave", "Something went wrong in this race,", "so it doesn't count. The next one", "starts soon.");
        string[] winners = [.. _racers.Where((_, seat) => race.Places[seat] == 1).Select(racer => racer.Username)];
        string title = winners.Length == 1 ? $"{winners[0]} wins!" : "It's a tie!";
        string points = state.Season?.Result is { } won ? $"+{won.Points + won.Bonus} points" : "";
        return new View(title, points, [], Lanes(race), "B Leave");
    }

    private Lane[] Lanes(Race race) => [.. _racers.Select((racer, seat) =>
    {
        string note = race.Quit[seat] ? "Quit" : race.Places[seat] > 0 ? Place(race.Places[seat]) : "";
        bool isMe = seat == _room.State.MySeat;
        return new Lane(racer.Username, isMe, (float)race.Taps[seat] / race.Length, note, race.Quit[seat]);
    })];

    private long SecondsLeft => Math.Max(0, (_countsTo - Environment.TickCount64 + 999) / 1000);

    private static string Place(int place) => place switch { 1 => "1st", 2 => "2nd", 3 => "3rd", _ => $"{place}th" };
    private static View Message(string buttons, params string[] lines) => new("BUTTON DASH", "", lines, [], buttons);
}
