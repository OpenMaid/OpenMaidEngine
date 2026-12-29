namespace Ome.Engine.Text;

/// <summary>What a build's string opcodes and its fixed-pitch text count as a character (<see cref="TextRules.Characters"/>).
/// </summary>
public enum TextCharacters
{
    /// <summary>cp932 bytes, one or two to a character (<see cref="Sys4.Cp932Text"/>): every SYS3 and SYS4 build.</summary>
    Cp932Bytes,

    /// <summary>UTF-16 units (<see cref="Utf16Text"/>): AGE 5.02.</summary>
    Utf16Units,
}

/// <summary>
/// AGE 5.02's string operations (docs/engine-re.md, "Characters in 5.02"). A length is a count of UTF-16 units, and a
/// position is a unit's, so an interval can take half of a surrogate pair, as native's does. Every string ends at its
/// first NUL.
/// </summary>
public static class Utf16Text
{
    /// <summary>The most units op 0x2c8 takes: it copies its source into 256 (0x4540c0).</summary>
    public const int PositionSubstringLimit = 255;

    // The characters GetStringTypeExW(CT_CTYPE3) gives C3_HALFWIDTH, which native asks for each one, in inclusive ranges.
    // Measured on Windows 10; the port carries the table so that a text is laid out alike on every system.
    private static readonly char[] HalfWidthRanges =
    [
        '\u0020', '\u007e', '\u00a2', '\u00a3', '\u00a5', '\u00a6', '\u00ac', '\u00ac', '\u00af', '\u00af', '\u20a9', '\u20a9',
        '\uff61', '\uffbe', '\uffc2', '\uffc7', '\uffca', '\uffcf', '\uffd2', '\uffd7', '\uffda', '\uffdc', '\uffe8', '\uffee',
    ];

    /// <summary>Whether a character takes one cell in place of two.</summary>
    public static bool IsHalfWidth(char unit)
    {
        for (int i = 0; i < HalfWidthRanges.Length && unit >= HalfWidthRanges[i]; i += 2)
            if (unit <= HalfWidthRanges[i + 1]) return true;
        return false;
    }

    /// <summary>Ops 0x1a6 (0x4531d0) and 0x2c6 (0x454070): the units.</summary>
    public static int Length(string value)
    {
        int nul = value.IndexOf('\0');
        return nul < 0 ? value.Length : nul;
    }

    /// <summary>Op 0x2c5 (0x459130): two cells for a character and one for a half-width one. A high surrogate takes the unit
    /// after it along, whatever that is.</summary>
    public static int Cells(string value)
    {
        int length = Length(value), cells = 0;
        for (int i = 0; i < length; i++)
        {
            cells += IsHalfWidth(value[i]) ? 1 : 2;
            if (char.IsHighSurrogate(value[i])) i++;
        }
        return cells;
    }

    /// <summary>Op 0x2c7 (0x459210): <paramref name="count"/> units from <paramref name="start"/>. A start at or past the end,
    /// or a count below 1, gives the empty string. A negative start is null: native's std::wstring throws out_of_range
    /// there.</summary>
    public static string? Substring(string value, int start, int count)
    {
        string text = value[..Length(value)];
        if (start >= text.Length || count < 1) return "";
        return start < 0 ? null : text.Substring(start, Math.Min(count, text.Length - start));
    }

    /// <summary>Op 0x2c8 (0x4540c0): the units at the positions from <paramref name="start"/> up to
    /// <paramref name="start"/> + <paramref name="count"/>. Null for a source past <see cref="PositionSubstringLimit"/>, which
    /// ends the program.</summary>
    public static string? PositionSubstring(string value, int start, int count)
    {
        int length = Length(value);
        if (length > PositionSubstringLimit) return null;
        int first = Math.Max(start, 0), end = Math.Min(unchecked(start + count), length);
        return first < end ? value[first..end] : "";
    }

    /// <summary>Op 0x1c5 (0x450c10): a string of more than <paramref name="limit"/> units keeps the limit less three, and three
    /// dots end it.</summary>
    public static string CutWithDots(string value, int limit) => Cut(value, limit, "．．．");

    /// <summary>Op 0x2c2 (0x450d60): as <see cref="CutWithDots"/> with the script's ending, over twice the limit's units: native
    /// kept the doubling its builds before 5.02 need to count bytes.</summary>
    public static string CutWithEnding(string value, int limit, string ending)
        => Cut(value, limit * 2L, ending[..Length(ending)]);

    // A limit too small for the ending keeps none of the text; native asks for a string of a negative size there.
    private static string Cut(string value, long limit, string ending)
    {
        int length = Length(value);
        return length <= limit ? value[..length] : value[..(int)Math.Clamp(limit - ending.Length, 0, length)] + ending;
    }
}
