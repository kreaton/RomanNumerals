using System.Text;
using System.Text.RegularExpressions;

namespace RomanNumerals.Models;

/// <summary>One decimal place of a numeral, e.g. "CM" for 900.</summary>
public readonly record struct RomanPart(string Letters, int Value);

/// <summary>Writes numbers from 1 to 3999 as standard (subtractive) Roman numerals.</summary>
public static partial class Roman
{
    public const int Max = 3999;

    private static readonly (int Value, string Letters)[] Symbols =
    [
        (1000, "M"), (900, "CM"), (500, "D"), (400, "CD"), (100, "C"), (90, "XC"),
        (50, "L"), (40, "XL"), (10, "X"), (9, "IX"), (5, "V"), (4, "IV"), (1, "I"),
    ];

    public static string Write(int number)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(number, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(number, Max);

        var text = new StringBuilder();
        foreach (var (value, letters) in Symbols)
            for (; number >= value; number -= value)
                text.Append(letters);
        return text.ToString();
    }

    /// <summary>What was typed, with everything but digits left out.</summary>
    public static string Digits(string? typed) => string.Concat((typed ?? "").Where(char.IsAsciiDigit));

    /// <summary>What was typed, in capitals and with everything but the seven letters left out.</summary>
    public static string Letters(string? typed) => string.Concat((typed ?? "").ToUpperInvariant().Where("IVXLCDM".Contains));

    // Also takes the additive forms of old stones and clock faces: IIII, VIIII, XXXX.
    [GeneratedRegex("^M{0,3}(CM|CD|D?C{0,4})(XC|XL|L?X{0,4})(IX|IV|V?I{0,4})$", RegexOptions.CultureInvariant)]
    private static partial Regex WellFormed();

    /// <summary>Reads a numeral in capitals. IIII is read as 4, but IC or VX is refused.</summary>
    public static bool TryRead(string text, out int number)
    {
        number = 0;
        if (text.Length == 0 || !WellFormed().IsMatch(text))
            return false;
        for (var at = 0; at < text.Length;)
        {
            // The pairs (CM, XC, IV ...) stand before their first letter in the list, so they are found first.
            var (value, letters) = Symbols.First(s => string.CompareOrdinal(text, at, s.Letters, 0, s.Letters.Length) == 0);
            number += value;
            at += letters.Length;
        }
        return true;
    }

    /// <summary>1984 becomes M 1000, CM 900, LXXX 80, IV 4. Places holding a zero are left out.</summary>
    public static IReadOnlyList<RomanPart> Parts(int number)
    {
        var parts = new List<RomanPart>();
        for (var place = 1000; place > 0; place /= 10)
            if (number / place % 10 * place is > 0 and var value)
                parts.Add(new(Write(value), value));
        return parts;
    }

    /// <summary>
    /// The numeral as one line, or as two when it is longer than <paramref name="maxLetters"/>.
    /// It breaks between two places where the halves come out most even, so CM or XL is never torn apart.
    /// </summary>
    public static IReadOnlyList<string> Lines(int number, int maxLetters)
    {
        var text = Write(number);
        var parts = Parts(number);
        if (text.Length <= maxLetters || parts.Count < 2)
            return [text];

        var best = 0;
        for (int i = 0, at = 0; i < parts.Count - 1; i++)
        {
            at += parts[i].Letters.Length;
            if (best == 0 || Math.Abs(text.Length - 2 * at) < Math.Abs(text.Length - 2 * best))
                best = at;
        }
        return [text[..best], text[best..]];
    }
}
