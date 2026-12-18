namespace RomanNumerals.Models;

public sealed record NumberRange(int From, int To)
{
    public string Label => $"{From}–{To}";
}

public enum Verdict { Open, Wrong, Solved, Revealed }

/// <summary>The exercise: draws a number in the chosen range, checks answers and keeps the streak.</summary>
public sealed class Trainer
{
    public static readonly IReadOnlyList<NumberRange> Ranges = [new(1, 99), new(100, 999), new(1000, 2100)];

    private const int Remembered = 20;

    private readonly Random random;
    private readonly Queue<int> recent = new();
    private bool missed;

    public Trainer(Random? random = null)
    {
        this.random = random ?? Random.Shared;
        Next();
    }

    public int RangeIndex { get; private set; }
    public int Number { get; private set; }
    public Verdict Verdict { get; private set; }
    public int LastGuess { get; private set; }
    public int Solved { get; private set; }
    public int Streak { get; private set; }

    /// <summary>The longest streak in each range.</summary>
    public int[] Best { get; } = new int[Ranges.Count];

    public bool Finished => Verdict is Verdict.Solved or Verdict.Revealed;

    public void Select(int rangeIndex)
    {
        if (rangeIndex < 0 || rangeIndex >= Ranges.Count || rangeIndex == RangeIndex)
            return;
        RangeIndex = rangeIndex;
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
        Best[RangeIndex] = Math.Max(Best[RangeIndex], Streak);
    }

    public void Reveal()
    {
        if (Finished)
            return;
        Streak = 0;
        Verdict = Verdict.Revealed;
    }

    /// <summary>The chosen range and the best streaks, as kept in the browser: "1;4,0,12".</summary>
    public string Save() => $"{RangeIndex};{string.Join(',', Best)}";

    public void Load(string? saved)
    {
        if (saved?.Split(';') is not [var range, var best])
            return;
        var streaks = best.Split(',');
        for (var i = 0; i < Best.Length && i < streaks.Length; i++)
            if (int.TryParse(streaks[i], out var streak) && streak > 0)
                Best[i] = streak;
        if (int.TryParse(range, out var index))
            Select(index);
    }
}
