using System.Text;

namespace RomanNumerals.Models;

/// <summary>One decimal place of a numeral, e.g. "CM" for 900.</summary>
public readonly record struct RomanPart(string Letters, int Value);

/// <summary>Writes numbers from 1 to 3999 as standard (subtractive) Roman numerals.</summary>
public static class Roman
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
