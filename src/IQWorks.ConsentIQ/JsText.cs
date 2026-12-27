using System.Globalization;
using System.Text;

namespace IQWorks.ConsentIQ;

/// <summary>
/// String.prototype.trim and toLowerCase as ECMAScript defines them, which the server applies before it
/// checks an identity token. .NET's own Trim, \s and ToLowerInvariant differ at the edges: they treat
/// U+0085 as whitespace, leave U+FEFF, and map every capital sigma and U+0130 by simple case mapping.
/// </summary>
internal static class JsText
{
    /// <summary>ECMAScript WhiteSpace and LineTerminator, as a regex character class body.</summary>
    internal const string WhitespaceClass = @"\t\n\v\f\r \u00A0\u1680\u2000-\u200A\u2028\u2029\u202F\u205F\u3000\uFEFF";

    internal static bool IsWhitespace(char c) => c switch
    {
        '\t' or '\n' or '\v' or '\f' or '\r' or ' ' or '\u00A0' or '\u1680' or '\u2028' or '\u2029'
            or '\u202F' or '\u205F' or '\u3000' or '\uFEFF' => true,
        _ => c >= '\u2000' && c <= '\u200A',
    };

    internal static string Trim(string value)
    {
        var start = 0;
        var end = value.Length;
        while (start < end && IsWhitespace(value[start]))
        {
            start++;
        }
        while (end > start && IsWhitespace(value[end - 1]))
        {
            end--;
        }
        return value[start..end];
    }

    internal static string ToLower(string value)
    {
        var result = new StringBuilder(value.Length);
        for (var i = 0; i < value.Length;)
        {
            var rune = Rune.GetRuneAt(value, i);
            if (rune.Value == 0x0130)
            {
                result.Append("i\u0307");
            }
            else if (rune.Value == 0x03A3)
            {
                result.Append(IsFinalSigma(value, i) ? '\u03C2' : '\u03C3');
            }
            else
            {
                result.Append(Rune.ToLowerInvariant(rune).ToString());
            }
            i += rune.Utf16SequenceLength;
        }
        return result.ToString();
    }

    // Unicode's Final_Sigma: a cased letter before (skipping case-ignorables) and none after.
    private static bool IsFinalSigma(string value, int index)
    {
        var before = false;
        for (var i = index; i > 0;)
        {
            var rune = PreviousRune(value, ref i);
            if (IsCaseIgnorable(rune))
            {
                continue;
            }
            before = IsCased(rune);
            break;
        }
        if (!before)
        {
            return false;
        }
        for (var i = index + 1; i < value.Length;)
        {
            var rune = Rune.GetRuneAt(value, i);
            i += rune.Utf16SequenceLength;
            if (IsCaseIgnorable(rune))
            {
                continue;
            }
            return !IsCased(rune);
        }
        return true;
    }

    private static Rune PreviousRune(string value, ref int index)
    {
        index--;
        if (index > 0 && char.IsLowSurrogate(value[index]) && char.IsHighSurrogate(value[index - 1]))
        {
            index--;
        }
        return Rune.GetRuneAt(value, index);
    }

    private static bool IsCased(Rune rune)
    {
        var category = Rune.GetUnicodeCategory(rune);
        if (category is UnicodeCategory.UppercaseLetter or UnicodeCategory.LowercaseLetter or UnicodeCategory.TitlecaseLetter)
        {
            return true;
        }
        // Other_Lowercase and Other_Uppercase outside those categories.
        var v = rune.Value;
        return v is 0x00AA or 0x00BA or 0x0345
            || (v >= 0x02B0 && v <= 0x02B8) || (v >= 0x02C0 && v <= 0x02C1) || (v >= 0x02E0 && v <= 0x02E4)
            || (v >= 0x1D2C && v <= 0x1D6A) || (v >= 0x2160 && v <= 0x217F) || (v >= 0x24B6 && v <= 0x24E9);
    }

    private static bool IsCaseIgnorable(Rune rune)
    {
        var category = Rune.GetUnicodeCategory(rune);
        if (category is UnicodeCategory.NonSpacingMark or UnicodeCategory.EnclosingMark or UnicodeCategory.Format
            or UnicodeCategory.ModifierLetter or UnicodeCategory.ModifierSymbol)
        {
            return true;
        }
        // Word_Break MidLetter, MidNumLet and Single_Quote.
        return rune.Value is 0x0027 or 0x002E or 0x003A or 0x00B7 or 0x0387 or 0x055F or 0x05F4 or 0x2018 or 0x2019
            or 0x2024 or 0x2027 or 0xFE13 or 0xFE52 or 0xFE55 or 0xFF07 or 0xFF0E or 0xFF1A;
    }
}
