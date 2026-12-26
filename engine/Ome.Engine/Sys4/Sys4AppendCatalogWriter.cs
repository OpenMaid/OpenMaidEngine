using System.Buffers.Binary;
using System.Text;

namespace Ome.Engine.Sys4;

/// <summary>
/// Writes an append catalog (<c>APPENDnn.AAI</c>, S4AC or S3AC, which share one layout) and its paired archive (<c>APPENDnn.ALF</c>), the layout
/// <see cref="Sys4AssetCatalog"/> reads and AGE mounts (docs/asset-resolution-re.md, "AAI append mount").
/// <list type="bullet">
/// <item>Header: 8-byte magic, the base catalog's 256-byte title, the selector at 0x108, the directory's expanded
/// size at 0x10c and 0x110 (the installed APPEND01 repeats it), its packed size at 0x114, the LZSS stream at 0x118.</item>
/// <item>Directory: archive count and 256-byte archive names, then file count and 80-byte records (64-byte name,
/// archive index, file number, offset, size).</item>
/// <item>Archive: the files concatenated from offset 0, as in the installed APPEND01.ALF.</item>
/// </list>
/// Record <c>n</c> is addressed by packed id <c>(selector &lt;&lt; 24) | n</c>; native op 0x143 runs record 0 of every
/// mounted catalog at INIT2.
/// </summary>
public static class Sys4AppendCatalogWriter
{
    private const int HeaderSize = 0x118;

    public sealed record File(string Name, byte[] Bytes);

    /// <param name="magic">The base catalog's append magic, such as <c>"S4AC422 "</c> (eight bytes).</param>
    /// <param name="title">The base catalog's title; AGE mounts only an append catalog of the same game.</param>
    public static (byte[] Catalog, byte[] Archive) Write(string magic, string title, int selector, string archiveName,
                                                         IReadOnlyList<File> files)
    {
        if (selector is <= 0 or >= 0x80) throw new ArgumentOutOfRangeException(nameof(selector), "selector must be 1..127");
        if (files.Count == 0) throw new ArgumentException("an append catalog needs at least one file", nameof(files));

        var (archive, offsets) = Sys4CatalogFields.Archive(files.Select(file => file.Bytes));
        var directory = new byte[4 + Sys4CatalogFields.ArchiveNameSize + 4 + files.Count * Sys4CatalogFields.RecordSize];
        BinaryPrimitives.WriteUInt32LittleEndian(directory, 1);
        Sys4CatalogFields.Text(directory.AsSpan(4, Sys4CatalogFields.ArchiveNameSize), archiveName, "archive name");
        int p = 4 + Sys4CatalogFields.ArchiveNameSize;
        BinaryPrimitives.WriteUInt32LittleEndian(directory.AsSpan(p), (uint)files.Count);
        p += 4;
        for (int k = 0; k < files.Count; k++, p += Sys4CatalogFields.RecordSize)
            Sys4CatalogFields.Record(directory.AsSpan(p, Sys4CatalogFields.RecordSize), files[k].Name, 0, k, offsets[k],
                                     files[k].Bytes.Length);

        byte[] packed = Sys4CatalogFields.Pack(directory);
        var catalog = new byte[HeaderSize + packed.Length];
        byte[] magicBytes = Encoding.ASCII.GetBytes(magic);
        if (magicBytes.Length != 8 || SysGeneration.OfAppendCatalog(magicBytes) == null)
            throw new ArgumentException("append magic must be eight bytes starting with "
                + string.Join(" or ", SysGeneration.All.Select(generation => generation.AppendMagic)), nameof(magic));
        magicBytes.CopyTo(catalog, 0);
        Sys4CatalogFields.Text(catalog.AsSpan(8, Sys4CatalogFields.TitleSize), title, "title");
        BinaryPrimitives.WriteUInt32LittleEndian(catalog.AsSpan(0x108), (uint)selector);
        BinaryPrimitives.WriteUInt32LittleEndian(catalog.AsSpan(0x10c), (uint)directory.Length);
        BinaryPrimitives.WriteUInt32LittleEndian(catalog.AsSpan(0x110), (uint)directory.Length);
        BinaryPrimitives.WriteUInt32LittleEndian(catalog.AsSpan(0x114), (uint)packed.Length);
        packed.CopyTo(catalog, HeaderSize);
        return (catalog, archive);
    }
}
