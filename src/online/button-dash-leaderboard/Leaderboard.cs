using System.Text.Json;
using ADMG101.ModApi.Netplay;

namespace ButtonDash;

/// <summary>The season's best players, and the fastest tapper from the server's own code.</summary>
internal sealed class Leaderboard(INetplayRoom room, string mode)
{
    private const int Shown = 5;

    // The server answers later, on another thread, so these are only looked at once they're done
    private Task<IReadOnlyList<NetplayBoardRow>>? _askedRows;
    private Task<string>? _askedFastest;

    // The last answers, shown until newer ones are there
    private IReadOnlyList<NetplayBoardRow>? _rows;
    private string _fastest = "{}";

    public bool IsOpen { get; set; }

    /// <summary>Whether the server the player joined keeps a season for this mode.</summary>
    public bool Exists => _rows is not null;

    public void Load()
    {
        _askedRows = room.SeasonBoardAsync(mode);
        _askedFastest = room.AskServerAsync("fastest_tapper", "{}");
    }

    /// <summary>Takes the answers that have come. Called once a frame.</summary>
    public void Update()
    {
        if (_askedRows is { IsCompletedSuccessfully: true }) _rows = _askedRows.Result;
        if (_askedFastest is { IsCompletedSuccessfully: true }) _fastest = _askedFastest.Result;
    }

    /// <summary>The first five, and this player when they're further down.</summary>
    public string[] Lines()
    {
        if (_rows is not { Count: > 0 }) return ["Nobody has points yet."];
        var best = _rows.Where((row, i) => i < Shown || row.IsMe)
            .Select(row => $"{row.Place,3} {Short(row.Name),-10} {row.Points} points");
        return [.. best, .. Fastest()];
    }

    private IEnumerable<string> Fastest()
    {
        using var json = JsonDocument.Parse(_fastest);
        if (json.RootElement.TryGetProperty("name", out var name))
        {
            double taps = json.RootElement.GetProperty("tenths").GetInt32() / 10.0;
            yield return $"Fastest: {Short(name.GetString()!)}, {taps:0.0} taps a second";
        }
    }

    private static string Short(string name) => name.Length > 10 ? name[..10] : name;
}
