using System.Buffers.Binary;

namespace Ome.Engine.Sys4;

/// <summary>
/// Writes a game's file list (<c>SYS3INI.BIN</c>) with new files after its own, for an engine that has the one list and
/// reads it whatever its length (<see cref="NewFiles.LongerList"/>; docs/engine-re.md, "ARCGameEngine 0.87D"). Everything
/// the installed list holds stays as it is: its header, archive names, records, and what follows them (the music list and
/// the settings). The new archives' names go after the game's, each new record at its number. A number before the last that
/// no file has gets an empty record: the name <c>@</c>, at the offset that means "in no archive".
/// </summary>
public static class Sys4LongerListWriter
{
    /// <summary>The sizes in the header: the directory's as it was before compression, its size once expanded, and its
    /// packed size, before the stream itself.</summary>
    private const int SizesOffset = 0x12c, StreamOffset = SizesOffset + 12;
    private const string EmptyName = "@";

    /// <summary>A new file: the number the game's scripts use for it, and its record's name.</summary>
    public sealed record File(int Number, string Name, byte[] Bytes);

    /// <summary>An archive beside the game's own, and the new files it holds.</summary>
    public sealed record Archive(string Name, IReadOnlyList<File> Files);

    /// <param name="installed">The installed list's bytes.</param>
    /// <returns>The longer list, and each archive's bytes in the order given.</returns>
    public static (byte[] List, IReadOnlyList<byte[]> Archives) Write(byte[] installed, IReadOnlyList<Archive> archives,
                                                                      string name = "SYS3INI.BIN")
    {
        // Reading it whole first refuses what is not a list, with the reader's own words.
        Sys4AssetCatalog list = Sys4AssetCatalog.Parse(installed, name);
        if (list.PackId != 0) throw new ArgumentException($"{name} is an append catalog, not a game's list", nameof(installed));
        int own = list.RawSlots.Count, ownArchives = list.Archives.Count;
        var files = archives.SelectMany(archive => archive.Files).ToList();
        if (files.Count == 0) throw new ArgumentException("a longer list needs at least one new file", nameof(archives));
        if (files.FirstOrDefault(file => file.Number < own) is { } taken)
            throw new ArgumentException($"{taken.Name} has number {taken.Number}, which the list's own {own} records use", nameof(archives));
        if (files.GroupBy(file => file.Number).FirstOrDefault(group => group.Count() > 1) is { } twice)
            throw new ArgumentException($"{string.Join(" and ", twice.Select(file => file.Name))} both have number {twice.Key}", nameof(archives));

        int packedSize = BinaryPrimitives.ReadInt32LittleEndian(installed.AsSpan(SizesOffset + 8));
        byte[] directory = LzssDecoder.Decode(installed.AsSpan(StreamOffset, packedSize),
                                              BinaryPrimitives.ReadInt32LittleEndian(installed.AsSpan(SizesOffset)), name);
        int archivesEnd = 4 + ownArchives * Sys4CatalogFields.ArchiveNameSize;
        int recordsEnd = archivesEnd + 4 + own * Sys4CatalogFields.RecordSize;
        int count = files.Max(file => file.Number) + 1;
        var longer = new byte[directory.Length + archives.Count * Sys4CatalogFields.ArchiveNameSize
                              + (count - own) * Sys4CatalogFields.RecordSize];

        BinaryPrimitives.WriteInt32LittleEndian(longer, ownArchives + archives.Count);
        directory.AsSpan(4, archivesEnd - 4).CopyTo(longer.AsSpan(4));
        int p = archivesEnd;
        foreach (Archive archive in archives)
        {
            Sys4CatalogFields.Text(longer.AsSpan(p, Sys4CatalogFields.ArchiveNameSize), archive.Name, "archive name");
            p += Sys4CatalogFields.ArchiveNameSize;
        }
        BinaryPrimitives.WriteInt32LittleEndian(longer.AsSpan(p), count);
        p += 4;
        directory.AsSpan(archivesEnd + 4, recordsEnd - archivesEnd - 4).CopyTo(longer.AsSpan(p));
        Span<byte> RowOf(int number) => longer.AsSpan(p + number * Sys4CatalogFields.RecordSize, Sys4CatalogFields.RecordSize);
        for (int number = own; number < count; number++)
            Sys4CatalogFields.Record(RowOf(number), EmptyName, 0, 0, uint.MaxValue, 0);
        var contents = new List<byte[]>();
        for (int k = 0; k < archives.Count; k++)
        {
            var (bytes, offsets) = Sys4CatalogFields.Archive(archives[k].Files.Select(file => file.Bytes));
            contents.Add(bytes);
            for (int j = 0; j < offsets.Length; j++)
            {
                File file = archives[k].Files[j];
                RowOf(file.Number).Clear();
                Sys4CatalogFields.Record(RowOf(file.Number), file.Name, ownArchives + k, j, offsets[j], file.Bytes.Length);
            }
        }
        directory.AsSpan(recordsEnd).CopyTo(longer.AsSpan(p + count * Sys4CatalogFields.RecordSize));

        byte[] packed = Sys4CatalogFields.Pack(longer);
        var written = new byte[StreamOffset + packed.Length];
        installed.AsSpan(0, SizesOffset).CopyTo(written);
        BinaryPrimitives.WriteInt32LittleEndian(written.AsSpan(SizesOffset), longer.Length);
        BinaryPrimitives.WriteInt32LittleEndian(written.AsSpan(SizesOffset + 4), longer.Length);
        BinaryPrimitives.WriteInt32LittleEndian(written.AsSpan(SizesOffset + 8), packed.Length);
        packed.CopyTo(written, StreamOffset);
        return (written, contents);
    }
}
