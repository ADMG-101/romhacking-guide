using ADMG101.ModApi;
using ADMG101.ModApi.UI;

namespace ButtonDash;

/// <summary>
/// What the strip shows. The game's thread makes a new one each frame and never changes it, because the window draws on
/// its own.
/// </summary>
internal sealed record View(
    string Title, string Right, IReadOnlyList<string> Lines, IReadOnlyList<Lane> Lanes, string Buttons);

/// <summary>One player's lane. <paramref name="Done"/> is how much of the race is behind them, from 0 to 1.</summary>
internal sealed record Lane(string Name, bool IsMe, float Done, string Note, bool Quit);

/// <summary>Draws the strip over the bottom of the game's screen.</summary>
internal sealed class Strip : IUiLayer
{
    private const int TrackLeft = 70, TrackLength = 148;
    private static readonly UiColor Panel = new(18, 22, 34), Edge = new(90, 104, 140), Track = new(48, 56, 78);
    private static readonly UiColor White = new(255, 255, 255), Title = new(140, 190, 255);
    private static readonly UiColor Me = new(255, 235, 130), Dim = new(150, 158, 176);
    private static readonly UiColor[] Runners =
    [
        new(255, 99, 99), new(92, 164, 255), new(110, 220, 120), new(255, 205, 80),
        new(220, 130, 255), new(255, 150, 60), new(90, 225, 225), new(255, 150, 200),
    ];

    private volatile View? _view;

    public UiSpace Space => UiSpace.GameScreen;
    public bool IsVisible => _view is not null;
    public void Show(View? view) => _view = view;
    public void Input(IReadOnlySet<ModKey> actions) { }

    public void Draw(UiCanvas canvas)
    {
        if (_view is not { } view) return;
        int height = 32 + view.Lanes.Count * 10 + view.Lines.Count * 12;
        int top = canvas.Height - height;
        canvas.Fill(new UiRect(0, top, canvas.Width, height), Panel);
        canvas.Fill(new UiRect(0, top, canvas.Width, 1), Edge);
        Text(view.Title, 5, top + 4, Title);
        Text(view.Right, canvas.Width - 5 - view.Right.Length * 6, top + 4, Me);

        int y = top + 16;
        foreach (string line in view.Lines)
        {
            Text(line, 5, y + 2, White);
            y += 12;
        }
        for (int i = 0; i < view.Lanes.Count; i++, y += 10) DrawLane(view.Lanes[i], Runners[i % Runners.Length], y);
        Text(view.Buttons, 5, canvas.Height - 11, Dim);

        void DrawLane(Lane lane, UiColor color, int laneTop)
        {
            Text(lane.Name.Length > 10 ? lane.Name[..10] : lane.Name, 5, laneTop, lane.Quit ? Dim : lane.IsMe ? Me : White);
            canvas.Fill(new UiRect(TrackLeft, laneTop + 9, TrackLength + 8, 1), Track);
            for (int square = 0; square < 5; square++)
                canvas.Fill(new UiRect(TrackLeft + TrackLength + 8 + square % 2 * 2, laneTop + square * 2, 2, 2), White);
            int x = TrackLeft + (int)(Math.Clamp(lane.Done, 0, 1) * TrackLength);
            if (lane.IsMe) canvas.Fill(new UiRect(x - 1, laneTop, 10, 10), White);
            canvas.Fill(new UiRect(x, laneTop + 1, 8, 8), lane.Quit ? Edge : color);
            int width = lane.Note.Length * 6;
            Text(lane.Note, x > canvas.Width / 2 ? x - 3 - width : x + 12, laneTop, lane.Quit ? Dim : White);
        }

        void Text(string text, int x, int textTop, UiColor color) => canvas.Text(UiCanvas.DefaultFont, 8, text, x, textTop, color);
    }
}
