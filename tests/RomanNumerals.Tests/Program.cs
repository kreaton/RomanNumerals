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
    Check(Roman.TryRead(text, out var number) && number == n, $"{text} is read as {n}, got {number}");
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

foreach (var (text, number) in new[] { ("IIII", 4), ("VIIII", 9), ("XXXX", 40), ("MDCCCCX", 1910) })
    Check(Roman.TryRead(text, out var read) && read == number, $"the old form {text} is read as {number}");
foreach (var text in new[] { "", "IC", "VX", "IIIII", "VV", "IXI", "MMMM", "xiv", "A" })
    Check(!Roman.TryRead(text, out _), $"'{text}' is not a numeral");
Check(Roman.Letters(" mcm-x4iv ") == "MCMXIV" && Roman.Letters(null) == "" && Roman.Digits("1 9a84") == "1984", "typed text is cleaned");

Check(Trainer.Ranges.Select(r => (r.From, r.To)).SequenceEqual([(1, 99), (100, 999), (1000, 1899), (1900, 2100)]), "the four ranges");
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
Check(trainer is { Verdict: Verdict.Solved, Streak: 1, Solved: 1 } && trainer.Best == 1, "a first-try answer counts in the streak");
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
loaded.Select(0);
Check(loaded.Best == 1 && trainer.RangeIndex == 2, "best streaks survive a save");

trainer.Select(Mode.Write);
trainer.Select(0);
Check(trainer is { Mode: Mode.Write, Best: 0, Streak: 0 }, "writing has best streaks of its own");
for (var i = 0; i < 2; i++, trainer.Next())
    trainer.Guess(trainer.Number);
trainer.Select(3);
loaded = new Trainer(new Random(4));
loaded.Load(trainer.Save());
Check(loaded is { Mode: Mode.Write, RangeIndex: 3 }, "mode and range survive a save");
loaded.Select(0);
Check(loaded.Best == 2, "the writing streak survives a save");
loaded.Select(Mode.Read);
Check(loaded.Best == 1, "the reading streak survives a save");

loaded = new Trainer(new Random(5));
loaded.Load("2;4,0,12");
Check(loaded is { Mode: Mode.Read, RangeIndex: 2, Best: 12 }, "storage from the first version is still read");
foreach (var junk in new[] { null, "", "x", "9;a,b", "-1;5", "1;2;3", "9;;;7", "x;a;b;c" })
    loaded.Load(junk);
Check(loaded is { Mode: Mode.Read, RangeIndex: 2, Best: 12 }, "damaged storage is ignored");

Console.WriteLine(failures == 0 ? $"All {checks} checks passed." : $"{failures} of {checks} checks failed.");
return failures;
