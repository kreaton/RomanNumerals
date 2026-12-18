// Checks the model code without a browser. The exit code is the number of failed checks.
using RomanNumerals.Models;

int checks = 0, failures = 0;
void Check(bool ok, string what)
{
    checks++;
    if (ok) return;
    failures++;
    Console.WriteLine($"FAILED: {what}");
}

foreach (var (number, text) in new[]
{
    (1, "I"), (4, "IV"), (9, "IX"), (14, "XIV"), (40, "XL"), (49, "XLIX"), (88, "LXXXVIII"), (90, "XC"), (99, "XCIX"),
    (100, "C"), (400, "CD"), (444, "CDXLIV"), (888, "DCCCLXXXVIII"), (999, "CMXCIX"),
    (1000, "M"), (1888, "MDCCCLXXXVIII"), (1984, "MCMLXXXIV"), (2026, "MMXXVI"), (2100, "MMC"), (3999, "MMMCMXCIX"),
})
    Check(Roman.Write(number) == text, $"{number} is {text}, got {Roman.Write(number)}");

// Read every numeral back with an independent rule: a letter before a larger one is subtracted.
var letters = new Dictionary<char, int> { ['I'] = 1, ['V'] = 5, ['X'] = 10, ['L'] = 50, ['C'] = 100, ['D'] = 500, ['M'] = 1000 };
int Read(string s) => s.Select((c, i) => i + 1 < s.Length && letters[c] < letters[s[i + 1]] ? -letters[c] : letters[c]).Sum();
for (var n = 1; n <= Roman.Max; n++)
{
    var text = Roman.Write(n);
    Check(Read(text) == n, $"{text} reads back as {n}");
    Check(Roman.Parts(n).Sum(p => p.Value) == n && string.Concat(Roman.Parts(n).Select(p => p.Letters)) == text, $"the parts of {n} add up");
    var lines = Roman.Lines(n, 7);
    Check(string.Concat(lines) == text && lines.Count <= 2 && (text.Length > 7 || lines.Count == 1), $"the lines of {n} are whole");
}

foreach (var bad in new[] { 0, -1, 4000 })
{
    var refused = false;
    try { Roman.Write(bad); } catch (ArgumentOutOfRangeException) { refused = true; }
    Check(refused, $"{bad} is refused");
}

var trainer = new Trainer(new Random(1));
for (var r = 0; r < Trainer.Ranges.Count; r++)
{
    trainer.Select(r);
    var range = Trainer.Ranges[r];
    var seen = new HashSet<int>();
    for (var i = 0; i < 20000; i++, trainer.Next())
        seen.Add(trainer.Number);
    Check(seen.Min() == range.From && seen.Max() == range.To, $"{range.Label} draws exactly its range, ends included");
}

trainer = new Trainer(new Random(2));
trainer.Guess(trainer.Number);
Check(trainer is { Verdict: Verdict.Solved, Streak: 1, Solved: 1 } && trainer.Best[0] == 1, "a first-try answer counts in the streak");
trainer.Guess(trainer.Number);
Check(trainer.Solved == 1, "a solved numeral cannot be solved twice");
trainer.Next();
trainer.Guess(trainer.Number + 1);
Check(trainer is { Verdict: Verdict.Wrong, Streak: 0 }, "a wrong answer ends the streak");
trainer.Guess(trainer.Number);
Check(trainer is { Verdict: Verdict.Solved, Streak: 0, Solved: 2 }, "a second try solves it without a streak");
trainer.Next();
trainer.Reveal();
trainer.Guess(trainer.Number);
Check(trainer is { Verdict: Verdict.Revealed, Solved: 2 }, "a revealed numeral is not solved");

trainer.Select(2);
var loaded = new Trainer(new Random(3));
loaded.Load(trainer.Save());
Check(loaded.RangeIndex == 2 && loaded.Best[0] == 1, "range and best streaks survive a save");
foreach (var junk in new[] { null, "", "x", "9;a,b", "-1;5", "1;2;3" })
    loaded.Load(junk);
Check(loaded.RangeIndex == 2, "damaged storage is ignored");

Console.WriteLine(failures == 0 ? $"All {checks} checks passed." : $"{failures} of {checks} checks failed.");
return failures;
