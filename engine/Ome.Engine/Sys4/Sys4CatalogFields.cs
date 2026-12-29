using System.Buffers.Binary;

namespace Ome.Engine.Sys4;

/// <summary>The fields a catalog's writers share (docs/sys4-format-notes.md): the directory's archive names and records, an
/// archive's content, and the compressed directory. Every generation and both kinds of catalog lay them out
/// alike, in characters of the generation's size.</summary>
internal sealed class Sys4CatalogFields(FileText text)
{
    public FileText Text { get; } = text;

    /// <summary>An archive's name, 256 characters.</summary>
    public int ArchiveNameSize => 256 * Text.CharacterSize;
    /// <summary>A record's name, 64 characters, which four numbers follow.</summary>
    public int NameSize => 64 * Text.CharacterSize;
    public int RecordSize => NameSize + 16;

    /// <summary>Files as an archive holds them, one after another from offset 0, as in the installed APPEND01.ALF.</summary>
    /// <returns>The archive, and each file's offset in it.</returns>
    public static (byte[] Archive, uint[] Offsets) Archive(IEnumerable<byte[]> files)
    {
        var archive = new MemoryStream();
        var offsets = new List<uint>();
        foreach (byte[] bytes in files)
        {
            offsets.Add(checked((uint)archive.Length));
            archive.Write(bytes);
        }
        return (archive.ToArray(), [.. offsets]);
    }

    /// <summary>One record: the name, then the archive's index, the file's number in it, its offset and its
    /// size.</summary>
    public void Record(Span<byte> row, string name, int archive, int number, uint offset, int size)
    {
        Text.WriteField(row[..NameSize], name, $"record name {name}");
        BinaryPrimitives.WriteInt32LittleEndian(row[NameSize..], archive);
        BinaryPrimitives.WriteInt32LittleEndian(row[(NameSize + 4)..], number);
        BinaryPrimitives.WriteUInt32LittleEndian(row[(NameSize + 8)..], offset);
        BinaryPrimitives.WriteInt32LittleEndian(row[(NameSize + 12)..], size);
    }

    /// <summary>The directory as the catalog stores it. AGE reads one whose packed size equals its size as uncompressed, and
    /// the port's reader does not, so such a directory is refused; its padded names always compress.</summary>
    public static byte[] Pack(byte[] directory)
    {
        byte[] packed = LzssEncoder.EncodeOrVerbatim(directory);
        return packed.Length < directory.Length ? packed
            : throw new InvalidOperationException("the catalog directory did not compress; AGE expects an LZSS stream");
    }
}
