using Lua;
using Lua.Runtime;

namespace Ome.Scripting.Lua;

/// <summary>
/// Source text as Lua-CSharp is given it: as the mod wrote it. (Lua-CSharp 0.5.8's lexer refused a hexadecimal integer
/// numeral that an operator or bracket follows directly, such as <c>t[0x100]</c>, and every chunk got a space after
/// one; the build from upstream's source reads them, plan §4.1.) The lexing helpers serve <see cref="LuaSourceScan"/>.
/// </summary>
internal static class LuaSource
{
    /// <summary>Load a chunk (compiles it, runs nothing).</summary>
    public static LuaClosure Load(LuaState state, string text, string chunkName, LuaTable environment)
        => state.Load(text.AsSpan(), chunkName, environment);

    private static bool IsNameChar(char c) => char.IsAsciiLetterOrDigit(c) || c == '_';

    /// <summary>Where a numeral ends, read as Lua 5.2's lexer reads one: digits, letters, points, and a sign after
    /// an exponent mark (e/E, or p/P after 0x).</summary>
    internal static int NumeralEnd(string text, int start, out bool hexInteger)
    {
        int n = text.Length;
        bool hex = text[start] == '0' && start + 1 < n && (text[start + 1] | 0x20) == 'x';
        int i = hex ? start + 2 : start;
        bool fraction = false, exponent = false;
        while (i < n)
        {
            char c = text[i];
            if ((hex && (c | 0x20) == 'p') || (!hex && (c | 0x20) == 'e'))
            {
                exponent = true;
                i++;
                if (i < n && text[i] is '+' or '-') i++;
            }
            else if (IsNameChar(c)) i++;
            else if (c == '.')
            {
                fraction = true;
                i++;
            }
            else break;
        }
        hexInteger = hex && !fraction && !exponent;
        return i;
    }

    /// <summary>The level of a long bracket opening at <paramref name="at"/> (<c>[[</c> is 0, <c>[==[</c> is 2), or
    /// -1.</summary>
    internal static int LongBracketLevel(string text, int at)
    {
        if (at >= text.Length || text[at] != '[') return -1;
        int i = at + 1;
        while (i < text.Length && text[i] == '=') i++;
        return i < text.Length && text[i] == '[' ? i - at - 1 : -1;
    }

    internal static int SkipLongBracket(string text, int at, int level)
    {
        string close = "]" + new string('=', level) + "]";
        int end = text.IndexOf(close, at + level + 2, StringComparison.Ordinal);
        return end < 0 ? text.Length : end + close.Length;
    }

    internal static int SkipToLineEnd(string text, int at)
    {
        int end = text.IndexOf('\n', at);
        return end < 0 ? text.Length : end;
    }

    internal static int SkipShortString(string text, int at)
    {
        char quote = text[at];
        int i = at + 1;
        while (i < text.Length)
        {
            char c = text[i];
            if (c == quote) return i + 1;
            if (c == '\n') return i;          // unterminated: the lexer reports it
            if (c != '\\') i++;
            else if (i + 1 < text.Length && text[i + 1] == 'z')
            {
                i += 2;                          // \z skips the white space after it, line ends too
                while (i < text.Length && char.IsWhiteSpace(text[i])) i++;
            }
            else i += 2;
        }
        return text.Length;
    }
}
