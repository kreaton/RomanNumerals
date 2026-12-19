namespace RomanNumerals.Models;

public sealed record NumberRange(int From, int To)
{
    public string Label => $"{From}–{To}";
}

/// <summary>Read: the numeral is carved, the answer is digits. Write: the other way round.</summary>
public enum Mode { Read, Write }

public enum Verdict { Open, Wrong, Solved, Revealed }

/// <summary>The exercise: draws a number in the chosen range, checks answers and keeps the streak.</summary>
public sealed class Trainer
{
    public static readonly IReadOnlyList<NumberRange> Ranges = [new(1, 99), new(100, 999), new(1000, 1899), new(1900, 2100)];

    private const int Remembered = 20;

    private readonly Random random;
    private readonly Queue<int> recent = new();
    private bool missed;

    public Trainer(Random? random = null)
    {
        this.random = random ?? Random.Shared;
        Next();
    }

    public Mode Mode { get; private set; }
    public int RangeIndex { get; private set; }
    public int Number { get; private set; }
    public Verdict Verdict { get; private set; }
    public int LastGuess { get; private set; }
    public int Solved { get; private set; }
    public int Streak { get; private set; }

    /// <summary>The longest streak in the chosen mode and range.</summary>
    public int Best => best[(int)Mode][RangeIndex];

    private readonly int[][] best = [new int[Ranges.Count], new int[Ranges.Count]];

    public bool Finished => Verdict is Verdict.Solved or Verdict.Revealed;

    public void Select(int rangeIndex)
    {
        if (rangeIndex < 0 || rangeIndex >= Ranges.Count || rangeIndex == RangeIndex)
            return;
        RangeIndex = rangeIndex;
        Streak = 0;
        Next();
    }

    public void Select(Mode mode)
    {
        if (!Enum.IsDefined(mode) || mode == Mode)
            return;
        Mode = mode;
        Streak = 0;
        Next();
    }

    /// <summary>Draws a new number, avoiding the ones seen most recently.</summary>
    public void Next()
    {
        var range = Ranges[RangeIndex];
        do Number = random.Next(range.From, range.To + 1);
        while (recent.Contains(Number));

        recent.Enqueue(Number);
        if (recent.Count > Remembered)
            recent.Dequeue();
        missed = false;
        Verdict = Verdict.Open;
    }

    public void Guess(int guess)
    {
        if (Finished)
            return;
        LastGuess = guess;
        if (guess != Number)
        {
            missed = true;
            Streak = 0;
            Verdict = Verdict.Wrong;
            return;
        }

        Verdict = Verdict.Solved;
        Solved++;
        if (missed)
            return; // solved, but only a first try counts towards the streak
        Streak++;
        best[(int)Mode][RangeIndex] = Math.Max(Best, Streak);
    }

    public void Reveal()
    {
        if (Finished)
            return;
        Streak = 0;
        Verdict = Verdict.Revealed;
    }

    /// <summary>
    /// Range, best streaks when reading, best streaks when writing, and mode, as kept in the browser: "1;4,0,12,0;2,0,0,0;1".
    /// </summary>
    public string Save() => $"{RangeIndex};{string.Join(',', best[0])};{string.Join(',', best[1])};{(int)Mode}";

    /// <summary>Also takes the first version's "range;streaks", from before there was a writing mode.</summary>
    public void Load(string? saved)
    {
        var fields = saved?.Split(';') ?? [];
        if (fields.Length is not (2 or 4))
            return;
        LoadStreaks(fields[1], best[0]);
        if (fields.Length == 4)
        {
            LoadStreaks(fields[2], best[1]);
            if (int.TryParse(fields[3], out var mode))
                Select((Mode)mode);
        }
        if (int.TryParse(fields[0], out var index))
            Select(index);
    }

    private static void LoadStreaks(string text, int[] into)
    {
        var streaks = text.Split(',');
        for (var i = 0; i < into.Length && i < streaks.Length; i++)
            if (int.TryParse(streaks[i], out var streak) && streak > 0)
                into[i] = streak;
    }
}
