using System.Buffers.Binary;
using Ome.Engine.Sys4;
using System.Text.RegularExpressions;

/// <summary>
/// A synthetic SYS4INI.BIN, or another generation's list by its magic: the catalog header (revision and title, a game's identity), the file list of one archive,
/// and the startup settings, packed as literal LZSS. <c>Sys4StartupSettingsTests</c> forwards to it, and the launcher's
/// tests compile this same file (launcher plan §5.12), so both build an install from one source.
/// </summary>
internal static class SyntheticCatalog
{
    /// <summary>A catalog listing <paramref name="fileNames"/>, each an empty entry of DATA.ALF, under the catalog
    /// revision <paramref name="magic"/> and <paramref name="title"/>.</summary>
    public static byte[] Build(IReadOnlyList<string> fileNames, string magic = "S4IC422 ", string title = "Synthetic")
        => Wrap(Expanded([], includeTrailer: true, fileNames, text: TextOf(magic)), magic, title);

    /// <summary>The scripts a profile's OMS modules run (<c>run NAME</c>), as catalog names: a synthetic install
    /// lists them so the modules' idioms build. The modules are the shipped base mod's (modding from a release spec
    /// §5.1), as the linker reads them.</summary>
    public static string[] ScriptsTheModulesRun(string profile)
        => (Ome.Mods.Linking.GameToolchain.Shipped(profile)?.Sources ?? [])
            .SelectMany(source => Regex.Matches(source.Text, @"\brun ([A-Z][A-Z0-9_]*)\b"))
            .Select(match => match.Groups[1].Value + ".BIN").Distinct().Order(StringComparer.Ordinal).ToArray();

    /// <summary>A catalog with <paramref name="fileNames"/> and the startup settings <paramref name="pairs"/>.</summary>
    public static byte[] Build(IReadOnlyList<string> fileNames, (string Key, string Value)[] pairs, string magic,
                               string title)
        => Wrap(Expanded(pairs, includeTrailer: true, fileNames, text: TextOf(magic)), magic, title);

    private static FileText TextOf(string magic)
        => SysGeneration.All.FirstOrDefault(known => magic.StartsWith(known.CatalogMagic, StringComparison.Ordinal))?.Text ?? FileText.Cp932;

    /// <param name="bgmTrackLists">The block after the directory, the BGM track lists (none by default).</param>
    public static byte[] Expanded(
        (string Key, string Value)[] pairs, bool includeTrailer = true, IReadOnlyList<string>? fileNames = null,
        byte[]? bgmTrackLists = null, FileText? text = null, (int File, string Face)[]? fonts = null)
    {
        text ??= FileText.Cp932;
        fileNames ??= ["@"];
        var blob = new List<byte>();
        AddU32(blob, 1);
        AddFixedString(blob, "DATA.ALF", 256, text);
        AddU32(blob, checked((uint)fileNames.Count));
        foreach (string fileName in fileNames)
        {
            AddFixedString(blob, fileName, 64, text);
            AddU32(blob, 0);
            AddU32(blob, 0);
            AddU32(blob, 0);
            AddU32(blob, 0);
        }
        if (!includeTrailer) return blob.ToArray();

        bgmTrackLists ??= [];
        AddU32(blob, checked((uint)bgmTrackLists.Length));   // the BGM track lists' bytes
        blob.AddRange(bgmTrackLists);
        var strings = new List<byte>();
        foreach (var pair in pairs)
        {
            AddCString(strings, pair.Key, text);
            AddCString(strings, pair.Value, text);
        }
        AddU32(blob, checked((uint)(strings.Count / text.CharacterSize)));   // in characters
        if (strings.Count == 0) return blob.ToArray();
        AddU32(blob, checked((uint)pairs.Length));
        blob.AddRange(strings);
        if (fonts == null) return blob.ToArray();
        var records = new List<byte>();
        foreach (var (file, face) in fonts)
        {
            AddU32(records, checked((uint)file));
            AddCString(records, face, text);
        }
        AddU32(blob, checked((uint)records.Count));   // in bytes
        blob.AddRange(records);
        return blob.ToArray();
    }

    public static byte[] Wrap(byte[] expanded, string magic = "S4IC422 ", string title = "Synthetic")
    {
        byte[] packed = LiteralLzss(expanded);
        FileText text = TextOf(magic);
        CatalogHeaderLayout header = CatalogHeaderLayout.OfList(text);
        var catalog = new byte[header.StreamAt + packed.Length];
        text.MagicBytes(magic).CopyTo(catalog, 0);
        text.WriteField(catalog.AsSpan(header.TitleAt, header.TitleSize), title, "title");
        BinaryPrimitives.WriteUInt32LittleEndian(catalog.AsSpan(header.SizesAt, 4),
                                                  checked((uint)expanded.Length));
        BinaryPrimitives.WriteUInt32LittleEndian(catalog.AsSpan(header.SizesAt + 4, 4),   // the installed lists have the size twice
                                                  checked((uint)expanded.Length));
        BinaryPrimitives.WriteUInt32LittleEndian(catalog.AsSpan(header.PackedSizeAt, 4),
                                                  checked((uint)packed.Length));
        packed.CopyTo(catalog, header.StreamAt);
        return catalog;
    }

    private static byte[] LiteralLzss(byte[] source)
    {
        var packed = new List<byte>();
        for (int offset = 0; offset < source.Length;)
        {
            int count = Math.Min(8, source.Length - offset);
            packed.Add((byte)((1 << count) - 1));
            for (int i = 0; i < count; i++) packed.Add(source[offset++]);
        }
        return packed.ToArray();
    }

    private static void AddFixedString(List<byte> target, string value, int length, FileText text)
    {
        var field = new byte[length * text.CharacterSize];
        text.WriteField(field, value, "test string");
        target.AddRange(field);
    }

    private static void AddCString(List<byte> target, string value, FileText text)
    {
        var field = new byte[(value.Length * 2 + 1) * text.CharacterSize];
        text.WriteField(field, value, "test string");
        target.AddRange(field.AsSpan(0, text.IndexOfNul(field) + text.CharacterSize));
    }

    private static void AddU32(List<byte> target, uint value)
    {
        int offset = target.Count;
        target.AddRange(new byte[4]);
        BinaryPrimitives.WriteUInt32LittleEndian(
            System.Runtime.InteropServices.CollectionsMarshal.AsSpan(target).Slice(offset, 4), value);
    }
}
