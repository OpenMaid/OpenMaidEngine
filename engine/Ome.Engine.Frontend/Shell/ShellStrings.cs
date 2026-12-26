using System.Reflection;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using Ome.Engine.Localization;
using Ome.Engine.Model;
using Ome.Engine.Natives;

namespace Ome.Engine.Frontend.Shell;

/// <summary>
/// The shell's keyed text (docs/superpowers/specs/2026-11-09-engine-shell-design.md, §6): one table per language,
/// embedded in this assembly as <c>Shell/Strings/&lt;language&gt;.json</c>. The keys name what a string is for, not
/// its text. Japanese keeps AGERC's wording, half-width katakana included, and takes AGE's own boxes' wording from
/// <see cref="AgeBoxText"/>; English is our own. A key a table lacks falls back to Japanese.
/// <para>Packages supply more (localization spec §11): their <c>[[engine]]</c> entries for a language go in front of
/// the embedded table for it, along the language's fallback chain, then the embedded Japanese
/// (<see cref="Load(string?, IReadOnlyList{string}, IReadOnlyList{EngineTextLayer}, ICollection{string}?)"/>).</para>
/// </summary>
public sealed partial class ShellStrings
{
    public const string FallbackLanguage = "ja";

    /// <summary>The languages with an embedded table, the fallback first.</summary>
    public static IReadOnlyList<string> Languages { get; } = ["ja", "en"];

    /// <summary>The Japanese table: what the driver reports, whatever the player's language (spec §8).</summary>
    public static ShellStrings Japanese { get; } = new(FallbackLanguage, JapaneseTable(), null, embedded: true);

    /// <summary>The Japanese of an AGERC that writes its katakana full-width (<c>ShellRules.FullWidthKatakana</c>, AGE
    /// 4.72): every text of <see cref="Japanese"/> with its half-width katakana widened
    /// (<see cref="WidenKatakana"/>), but for the texts <c>Strings/ja-full-width.json</c> gives as 4.72 writes them.
    /// </summary>
    public static ShellStrings FullWidthJapanese { get; } =
        new(FallbackLanguage, FullWidthTable(), null, embedded: true);

    /// <summary>The Japanese of an engine whose menu bar holds the settings themselves
    /// (<c>ShellRules.SettingsInMenu</c>, AGE 0.87D): <see cref="Japanese"/> with the texts
    /// <c>Strings/ja-settings-in-menu.json</c> gives as 0.87D's menu writes them.</summary>
    public static ShellStrings SettingsInMenuJapanese { get; } =
        new(FallbackLanguage, With(new(Japanese._table, StringComparer.Ordinal), "ja-settings-in-menu"), null,
            embedded: true);

    private readonly IReadOnlyDictionary<string, string> _table;
    private readonly ShellStrings? _fallback;
    private readonly bool _embedded;   // the engine's own table for its language, not a package's or a game's text

    public ShellStrings(string language, IReadOnlyDictionary<string, string> table, ShellStrings? fallback)
        : this(language, table, fallback, embedded: false)
    {
    }

    private ShellStrings(string language, IReadOnlyDictionary<string, string> table, ShellStrings? fallback, bool embedded)
    {
        Language = language;
        _table = table;
        _fallback = fallback;
        _embedded = embedded;
    }

    public string Language { get; }

    /// <summary>This table's own keys, without the fallback's.</summary>
    public IEnumerable<string> Keys => _table.Keys;

    /// <summary>The table for <paramref name="language"/> (case ignored), or the Japanese one when there is none.</summary>
    public static ShellStrings Load(string? language)
    {
        string wanted = (language ?? "").Trim().ToLowerInvariant();
        if (wanted == FallbackLanguage || ReadTable(wanted) is not { } table) return Japanese;
        return new ShellStrings(wanted, table, Japanese, embedded: true);
    }

    /// <summary>The Japanese table the driver reports for an engine build's shell (spec §8).</summary>
    public static ShellStrings JapaneseFor(ShellRules rules) =>
        rules.FullWidthKatakana ? FullWidthJapanese : rules.SettingsInMenu ? SettingsInMenuJapanese : Japanese;

    /// <summary>These tables for an engine build's shell: with <see cref="JapaneseFor"/> in place of the embedded
    /// Japanese where its rules give another. A package's or a game's entries stay as they are written.</summary>
    public ShellStrings For(ShellRules rules) =>
        JapaneseFor(rules) is var own && ReferenceEquals(own, Japanese) ? this : WithJapanese(own);

    /// <summary>These tables with <see cref="FullWidthJapanese"/> in place of the embedded Japanese at the chain's end.
    /// </summary>
    public ShellStrings WithFullWidthKatakana() => WithJapanese(FullWidthJapanese);

    private ShellStrings WithJapanese(ShellStrings japanese)
    {
        if (_fallback == null)
            return _embedded && Language == FallbackLanguage ? japanese : this;
        ShellStrings fallback = _fallback.WithJapanese(japanese);
        return ReferenceEquals(fallback, _fallback) ? this : new ShellStrings(Language, _table, fallback, _embedded);
    }

    /// <summary>
    /// These tables with a game's own words (<paramref name="text"/>, by language, as a profile's <c>textEntry</c> has
    /// them) right above the engine's table for each language, so a package's entry for a key still wins and the
    /// engine's own text is the last resort. A language the chain lacks gets none of the game's words.
    /// </summary>
    public ShellStrings WithGameText(IReadOnlyDictionary<string, System.Collections.Immutable.ImmutableDictionary<string, string>> text)
    {
        if (text.Count == 0) return this;
        ShellStrings? fallback = _fallback?.WithGameText(text);
        var self = new ShellStrings(Language, _table, fallback, _embedded);
        return _embedded && text.TryGetValue(Language, out var words) && words.Count > 0
            ? new ShellStrings(Language, words, self, embedded: false)
            : self;
    }

    /// <summary>
    /// The tables for a language with the stack's engine text (localization spec §11): for each language of
    /// <paramref name="lookup"/> (the language, then its fallbacks), the entries <paramref name="layers"/> holds for
    /// it, then its embedded table; then the embedded Japanese. An entry whose key the engine does not have, or whose
    /// text does not take the Japanese text's arguments, is left out, with a line in <paramref name="problems"/>.
    /// </summary>
    public static ShellStrings Load(string? language, IReadOnlyList<string> lookup, IReadOnlyList<EngineTextLayer> layers,
                                    ICollection<string>? problems = null)
    {
        string wanted = (language ?? "").Trim().ToLowerInvariant();
        ShellStrings strings = Japanese;
        foreach (string tag in (lookup.Count > 0 ? lookup : [wanted]).Reverse())
        {
            if (tag != FallbackLanguage && ReadTable(tag) is { } embedded)
                strings = new ShellStrings(tag, embedded, strings, embedded: true);
            var entries = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (EngineTextLayer layer in layers.Where(layer => layer.Language == tag))
                foreach (var (key, value) in layer.Entries)
                {
                    if (EntryProblem(key, value.Text) is { } problem) problems?.Add($"{value.Origin}: {problem}");
                    else entries[key] = value.Text;
                }
            if (entries.Count > 0) strings = new ShellStrings(tag, entries, strings);
        }
        return strings;
    }

    /// <summary>The embedded table for <paramref name="language"/> (Japanese with AGE's boxes), or null when the
    /// engine has none.</summary>
    public static IReadOnlyDictionary<string, string>? Embedded(string language)
        => language == FallbackLanguage ? Japanese._table : ReadTable(language);

    /// <summary>Why a package may not set <paramref name="key"/> to <paramref name="text"/>, or null when it may: the
    /// engine has no such key, or the text names an argument the Japanese does not take or does not format.</summary>
    public static string? EntryProblem(string key, string text)
    {
        if (!Japanese.TryGet(key, out string? japanese)) return $"the engine has no text '{key}'";
        int[] takes = Arguments(japanese) ?? [];
        if (takes.Length == 0) return null;
        if (Arguments(text) is not { } uses)
            return $"'{key}' does not format: write a literal brace as {{{{ or }}}}";
        if (uses.Except(takes).ToArray() is { Length: > 0 } extra)
            return $"'{key}' takes {string.Join(", ", takes.Select(n => $"{{{n}}}"))}, not "
                   + string.Join(", ", extra.Select(n => $"{{{n}}}"));
        return null;
    }

    /// <summary>The text for <paramref name="key"/>: this table's, else the fallback's, else the key itself, so a
    /// missing string shows where it belongs.</summary>
    public string this[string key] => TryGet(key, out string? text) ? text : key;

    public bool TryGet(string key, [System.Diagnostics.CodeAnalysis.NotNullWhen(true)] out string? text)
    {
        if (_table.TryGetValue(key, out text)) return true;
        if (_fallback != null) return _fallback.TryGet(key, out text);
        text = null;
        return false;
    }

    /// <summary>The argument indices a format string names, or null when it does not format (a lone brace).</summary>
    private static int[]? Arguments(string text)
    {
        string bare = text.Replace("{{", "").Replace("}}", "");
        var uses = new SortedSet<int>();
        string rest = FormatItem().Replace(bare, match =>
        {
            uses.Add(int.Parse(match.Groups[1].Value, System.Globalization.CultureInfo.InvariantCulture));
            return "";
        });
        return rest.Contains('{') || rest.Contains('}') ? null : [.. uses];
    }

    [GeneratedRegex(@"\{(\d{1,2})(?:,-?\d+)?(?::[^{}]*)?\}")]
    private static partial Regex FormatItem();

    private static Dictionary<string, string> JapaneseTable()
    {
        Dictionary<string, string> table = ReadTable(FallbackLanguage)!;
        foreach (var (key, text) in AgeBoxText.Japanese) table.Add(key, text);     // one home: not also in ja.json
        return table;
    }

    private static Dictionary<string, string> FullWidthTable()
    {
        var table = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var (key, text) in Japanese._table) table[key] = WidenKatakana(text);
        return With(table, "ja-full-width");
    }

    /// <summary><paramref name="table"/> with the texts of <c>Strings/&lt;<paramref name="name"/>&gt;.json</c>, which
    /// holds only keys the table has.</summary>
    private static Dictionary<string, string> With(Dictionary<string, string> table, string name)
    {
        foreach (var (key, text) in ReadResource(name)!)
        {
            if (!table.ContainsKey(key)) throw new InvalidDataException($"{name}.json names no text '{key}'");
            table[key] = text;
        }
        return table;
    }

    // Half-width katakana U+FF61 to U+FF9D and their full-width forms, as NFKC maps them.
    private const string HalfWidthKana =
        "｡｢｣､･ｦｧｨｩｪｫｬｭｮｯｰｱｲｳｴｵｶｷｸｹｺｻｼｽｾｿﾀﾁﾂﾃﾄﾅﾆﾇﾈﾉﾊﾋﾌﾍﾎﾏﾐﾑﾒﾓﾔﾕﾖﾗﾘﾙﾚﾛﾜﾝ";
    private const string FullWidthKana =
        "。「」、・ヲァィゥェォャュョッーアイウエオカキクケコサシスセソタチツテトナニヌネノハヒフヘホマミムメモヤユヨラリルレロワン";
    private const string Voiceable = "カキクケコサシスセソタチツテトハヒフヘホウワヲ";
    private const string Voiced = "ガギグゲゴザジズゼゾダヂヅデドバビブベボヴヷヺ";
    private const string SemiVoiceable = "ハヒフヘホ";

    /// <summary><paramref name="text"/> with its half-width katakana widened as NFKC widens them: a voiced or
    /// semi-voiced mark joins the kana before it where the pair has one character (ｶﾞ ガ, ﾊﾟ パ, ｳﾞ ヴ, ﾜﾞ ヷ). A mark
    /// that joins nothing stays half-width, as 4.72's オートメッセージﾞ keeps one, and every other character is kept.
    /// </summary>
    public static string WidenKatakana(string text)
    {
        if (text.AsSpan().IndexOfAnyInRange('\uff61', '\uff9f') < 0) return text;
        var widened = new StringBuilder(text.Length);
        foreach (char c in text)
        {
            int kana = HalfWidthKana.IndexOf(c);
            if (kana >= 0)
            {
                widened.Append(FullWidthKana[kana]);
                continue;
            }
            int voiceable = widened.Length > 0 ? Voiceable.IndexOf(widened[^1]) : -1;
            char before = widened.Length > 0 ? widened[^1] : '\0';
            if (c == '\uff9e' && voiceable >= 0)
                widened[^1] = Voiced[voiceable];
            else if (c == '\uff9f' && SemiVoiceable.Contains(before))
                widened[^1] = (char)(before + 2);
            else
                widened.Append(c);
        }
        return widened.ToString();
    }

    private static Dictionary<string, string>? ReadTable(string language)
        => Languages.Contains(language) ? ReadResource(language) : null;

    private static Dictionary<string, string>? ReadResource(string name)
    {
        using Stream? stream = Assembly.GetExecutingAssembly()
            .GetManifestResourceStream($"Ome.Engine.Frontend.Shell.Strings.{name}.json");
        return stream == null ? null : JsonSerializer.Deserialize(stream, TableJsonContext.Default.DictionaryStringString);
    }

    /// <summary>The tables' metadata, source-generated: the engine ships compiled with NativeAOT, where reflection-based
    /// serialization is off.</summary>
    [JsonSerializable(typeof(Dictionary<string, string>))]
    private sealed partial class TableJsonContext : JsonSerializerContext;
}
