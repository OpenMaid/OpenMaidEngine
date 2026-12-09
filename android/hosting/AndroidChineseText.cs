using System.Text;
using Ome.Engine.Localization;
using Ome.Engine.Model;
using Ome.Engine.Sys4;

namespace Ome.Android.Hosting;

/// <summary>
/// Chinese translations made in place for Windows: the patched scripts hold GBK (CP936) bytes and a hooked executable
/// draws them. The engine reads every script string through CP932, which keeps each byte (<see cref="Sys4TextEncoding"/>
/// encodes it back exactly), so the bytes can be recovered and read as GBK at the point a string is drawn. Scripts,
/// string lengths, History and saves keep the original bytes, as the patched Windows game keeps them.
/// </summary>
public static class AndroidChineseText
{
    public const string LanguageTag = "zh-hans";

    /// <summary>A script with at least this many GBK strings, making up most of its non-ASCII text, was translated.
    /// </summary>
    private const int MinimumStrings = 12;
    private const double MinimumShare = 0.6;

    private static readonly Encoding Gbk = CreateGbk();

    /// <summary>
    /// The GBK reading of a string the engine decoded as CP932, or null when it is not GBK Chinese. Japanese
    /// double-byte text only has lead bytes 81 to 9F and E0 to FC. Most GB 2312 lead bytes lie between those, where
    /// CP932 reads a half-width katakana; so Chinese needs such a katakana, and at least half of its GBK pairs in
    /// GB 2312's rows (translators also use GBK's other characters, such as Japanese forms of kanji).
    /// </summary>
    public static string? TryDecode(string text)
    {
        if (string.IsNullOrEmpty(text) || !text.Any(c => c is >= '｡' and <= 'ﾟ')) return null;

        byte[] bytes;
        try
        {
            bytes = Sys4TextEncoding.Strict.GetBytes(text);
        }
        catch (EncoderFallbackException)
        {
            return null;   // Not a string read from a script: it has characters CP932 lacks.
        }

        var decoded = new StringBuilder(bytes.Length);
        int pairs = 0, common = 0, run = 0;
        try
        {
            for (int i = 0; i < bytes.Length; i++)
            {
                byte lead = bytes[i];
                if (lead < 0x80) continue;
                if (lead is 0x80 or 0xff || i + 1 >= bytes.Length) return null;
                byte trail = bytes[i + 1];
                if (trail is < 0x40 or 0x7f or 0xff) return null;
                if (EngineCharacter(lead, trail) is { } character)
                {
                    decoded.Append(Gbk.GetString(bytes, run, i - run)).Append(character);
                    run = i + 2;
                }
                else
                {
                    pairs++;
                    // GB 2312: punctuation, kana and symbols in rows A1 to A9, hanzi in rows B0 to F7.
                    if (trail >= 0xa1 && (lead is >= 0xa1 and <= 0xa9 || lead is >= 0xb0 and <= 0xf7)) common++;
                }
                i++;
            }
            if (pairs == 0 || common * 2 < pairs) return null;
            decoded.Append(Gbk.GetString(bytes, run, bytes.Length - run));
        }
        catch (DecoderFallbackException)
        {
            return null;
        }
        string result = decoded.ToString();
        foreach (char c in result)
            if (c is >= '\ue000' and <= '\uf8ff') return null;   // Unassigned pairs map to private use.
        return result;
    }

    // The engine writes the digits and padding it builds itself in CP932 (a day number in front of a translated
    // "day"). GBK has only very rare hanzi at these codes, so read them as the engine meant them.
    private static char? EngineCharacter(byte lead, byte trail) => (lead, trail) switch
    {
        (0x81, 0x40) => '\u3000',
        (0x82, >= 0x4f and <= 0x58) => (char)('\uff10' + trail - 0x4f),
        (0x82, >= 0x60 and <= 0x79) => (char)('\uff21' + trail - 0x60),
        (0x82, >= 0x81 and <= 0x9a) => (char)('\uff41' + trail - 0x81),
        _ => null,
    };

    /// <summary>Whether one script's inline strings are mostly GBK Chinese.</summary>
    public static bool IsTranslatedScript(IEnumerable<string> strings)
    {
        int chinese = 0, other = 0;
        foreach (string text in strings)
        {
            if (!text.Any(c => c >= 0x80)) continue;
            if (TryDecode(text) != null) chinese++;
            else other++;
        }
        return chinese >= MinimumStrings && chinese >= (chinese + other) * MinimumShare;
    }

    /// <summary>
    /// Looks for translated scripts in the install, loose files first (where an in-place patch usually puts them), then
    /// scene scripts from the archives (for a repacked patch). Returns the first translated script's name, or null.
    /// Scripts are read through <paramref name="store"/> without marking them as opened.
    /// </summary>
    public static string? FindTranslatedScript(Sys4AssetCatalog catalog, IAssetStore store, OpcodeTable table,
                                               IReadOnlyList<string> looseRoots, int limit = 48,
                                               CancellationToken cancellation = default)
    {
        var loose = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string root in looseRoots)
        {
            try
            {
                foreach (string path in InstallFileNames.Enumerate(root, "*.BIN")) loose.Add(Path.GetFileName(path));
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                // A root that cannot be listed serves no loose scripts here; the archive sample still runs.
            }
        }

        var scripts = catalog.EnumerateScripts().Where(entry => !entry.Asset.IsPlaceholder && entry.Asset.Size > 0)
            .ToArray();
        var scenes = scripts.Where(entry => entry.Asset.Name.Contains("SC", StringComparison.OrdinalIgnoreCase));
        IEnumerable<PackedAssetEntry> sample =
            scenes.Where(entry => loose.Contains(entry.Asset.Name)).Take(limit)
                .Concat(scripts.Where(entry => loose.Contains(entry.Asset.Name)).Take(limit))
                .Concat(scenes.Take(limit / 4))
                .DistinctBy(entry => entry.PackedId);
        foreach (PackedAssetEntry entry in sample)
        {
            cancellation.ThrowIfCancellationRequested();
            try
            {
                Script script = Sys4Loader.Parse(store.ReadAll(entry.Asset), table, entry.Asset.Name,
                                                 unchecked((uint)entry.PackedId));
                if (IsTranslatedScript(script.Strings.Values)) return entry.Asset.Name;
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException
                                           or Sys4OpcodeDecodeException or ArgumentException
                                           or IndexOutOfRangeException or OverflowException)
            {
                // The game reports a broken script when it loads it; detection only skips it.
            }
        }
        return null;
    }

    private static Encoding CreateGbk()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
    }
}

/// <summary>Reads script text that is GBK as Chinese, after any catalog entry has had its say.</summary>
public sealed class AndroidGbkTextFilter : ITextFilter
{
    public string? Present(in TextFilterInput input)
        => input.CatalogText == null ? AndroidChineseText.TryDecode(input.Source) : null;
}
