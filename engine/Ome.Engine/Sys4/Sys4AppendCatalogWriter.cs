using System.Buffers.Binary;

namespace Ome.Engine.Sys4;

/// <summary>
/// Writes an append catalog (<c>APPENDnn.AAI</c>, of any generation: <see cref="CatalogHeaderLayout"/>) and its paired archive (<c>APPENDnn.ALF</c>), the layout
/// <see cref="Sys4AssetCatalog"/> reads and AGE mounts (docs/asset-resolution-re.md, "AAI append mount").
/// <list type="bullet">
/// <item>Header: the magic, the base catalog's title, the selector, the directory's expanded size twice (as the installed
/// APPEND01 has it), its packed size, the LZSS stream.</item>
/// <item>Directory: archive count and archive names, then file count and records (name, archive index, file number,
/// offset, size).</item>
/// <item>Archive: the files concatenated from offset 0, as in the installed APPEND01.ALF.</item>
/// </list>
/// Record <c>n</c> is addressed by packed id <c>(selector &lt;&lt; 24) | n</c>; native op 0x143 runs record 0 of every
/// mounted catalog at INIT2.
/// </summary>
public static class Sys4AppendCatalogWriter
{
    public sealed record File(string Name, byte[] Bytes);

    /// <param name="magic">The base catalog's append magic, such as <c>"S4AC422 "</c> (eight characters).</param>
    /// <param name="title">The base catalog's title; AGE mounts only an append catalog of the same game.</param>
    public static (byte[] Catalog, byte[] Archive) Write(string magic, string title, int selector, string archiveName,
                                                         IReadOnlyList<File> files)
    {
        if (selector is <= 0 or >= 0x80) throw new ArgumentOutOfRangeException(nameof(selector), "selector must be 1..127");
        if (files.Count == 0) throw new ArgumentException("an append catalog needs at least one file", nameof(files));

        SysGeneration generation = SysGeneration.All.FirstOrDefault(known => magic.StartsWith(known.AppendMagic, StringComparison.Ordinal))
            is { } found && magic.Length == FileText.MagicLength ? found
            : throw new ArgumentException("append magic must be eight characters starting with "
                + string.Join(" or ", SysGeneration.All.Select(known => known.AppendMagic)), nameof(magic));
        var fields = new Sys4CatalogFields(generation.Text);
        var (archive, offsets) = Sys4CatalogFields.Archive(files.Select(file => file.Bytes));
        var directory = new byte[4 + fields.ArchiveNameSize + 4 + files.Count * fields.RecordSize];
        BinaryPrimitives.WriteUInt32LittleEndian(directory, 1);
        generation.Text.WriteField(directory.AsSpan(4, fields.ArchiveNameSize), archiveName, "archive name");
        int p = 4 + fields.ArchiveNameSize;
        BinaryPrimitives.WriteUInt32LittleEndian(directory.AsSpan(p), (uint)files.Count);
        p += 4;
        for (int k = 0; k < files.Count; k++, p += fields.RecordSize)
            fields.Record(directory.AsSpan(p, fields.RecordSize), files[k].Name, 0, k, offsets[k],
                                     files[k].Bytes.Length);

        byte[] packed = Sys4CatalogFields.Pack(directory);
        CatalogHeaderLayout header = CatalogHeaderLayout.OfAppend(generation.Text);
        var catalog = new byte[header.StreamAt + packed.Length];
        generation.Text.MagicBytes(magic).CopyTo(catalog, 0);
        generation.Text.WriteField(catalog.AsSpan(header.TitleAt, header.TitleSize), title, "title");
        BinaryPrimitives.WriteUInt32LittleEndian(catalog.AsSpan(header.SelectorAt), (uint)selector);
        BinaryPrimitives.WriteUInt32LittleEndian(catalog.AsSpan(header.SizesAt), (uint)directory.Length);
        BinaryPrimitives.WriteUInt32LittleEndian(catalog.AsSpan(header.SizesAt + 4), (uint)directory.Length);
        BinaryPrimitives.WriteUInt32LittleEndian(catalog.AsSpan(header.PackedSizeAt), (uint)packed.Length);
        packed.CopyTo(catalog, header.StreamAt);
        return (catalog, archive);
    }
}
