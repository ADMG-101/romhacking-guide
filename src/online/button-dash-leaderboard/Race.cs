namespace ButtonDash;

/// <summary>One race. Every PC runs it from the same buttons and the same seed, so it comes out the same on all of them.</summary>
internal sealed class Race(int seats, uint seed)
{
    private const int ButtonA = 1;
    private const int FramesAfterTheWinner = 5 * 60, MostFrames = 60 * 60;

    private readonly bool[] _held = new bool[seats];
    private int _frames, _wonAt = -1;

    /// <summary>How many taps the race takes: a different number each time, the same on every PC.</summary>
    public int Length { get; } = 60 + (int)(seed % 21);
    public int[] Taps { get; } = new int[seats];
    public int[] Places { get; } = new int[seats];   // 0 until the seat has finished
    public bool[] Quit { get; } = new bool[seats];
    public bool IsOver { get; private set; }

    /// <summary>Plays one frame. Each seat has two bytes, with a bit for each button it holds.</summary>
    public void Play(ReadOnlySpan<byte> inputs)
    {
        int place = Places.Count(p => p > 0) + 1;   // two who finish in the same frame share a place
        for (int seat = 0; seat < seats; seat++)
        {
            bool held = (inputs[seat * 2] & ButtonA) != 0;
            if (held && !_held[seat] && Places[seat] == 0 && ++Taps[seat] == Length)
            {
                Places[seat] = place;
                if (_wonAt < 0) _wonAt = _frames;
            }
            _held[seat] = held;
        }

        _frames++;
        bool everyoneIsDone = Enumerable.Range(0, seats).All(seat => Places[seat] > 0 || Quit[seat]);
        if (everyoneIsDone || (_wonAt >= 0 && _frames - _wonAt > FramesAfterTheWinner) || _frames >= MostFrames) Finish();
    }

    /// <summary>Sums up the race in a number. Two PCs whose races differ get different ones.</summary>
    public ulong Hash()
    {
        ulong hash = 14695981039346656037;
        for (int seat = 0; seat < seats; seat++)
        {
            foreach (int value in (int[])[Taps[seat], Places[seat], Quit[seat] ? 1 : 0])
                hash = (hash ^ (uint)value) * 1099511628211;
        }
        return hash;
    }

    /// <summary>Gives the seats that didn't finish the places after the others, by how far they got.</summary>
    private void Finish()
    {
        int finished = Places.Count(p => p > 0);
        int[] rest = [.. Enumerable.Range(0, seats).Where(seat => Places[seat] == 0)];
        foreach (int seat in rest) Places[seat] = finished + 1 + rest.Count(other => Taps[other] > Taps[seat]);
        IsOver = true;
    }
}
