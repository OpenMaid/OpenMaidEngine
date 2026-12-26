using System.Buffers.Binary;
using System.Text;

namespace Ome.Engine.Sys4;

/// <summary>The fields a catalog's writers share (docs/sys4-format-notes.md): the directory's archive names and records, an
/// archive's content, and the compressed directory. Both generations and both kinds of catalog lay them out
/// alike.</summary>
internal static class Sys4CatalogFields
{
    public const int TitleSize = 256, ArchiveNameSize = 256, RecordSize = 80, NameSize = 64;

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

    /// <summary>One 80-byte record: 64 bytes of name, then the archive's index, the file's number in it, its offset and its
    /// size.</summary>
    public static void Record(Span<byte> row, string name, int archive, int number, uint offset, int size)
    {
        Text(row[..NameSize], name, $"record name {name}");
        BinaryPrimitives.WriteInt32LittleEndian(row[64..], archive);
        BinaryPrimitives.WriteInt32LittleEndian(row[68..], number);
        BinaryPrimitives.WriteUInt32LittleEndian(row[72..], offset);
        BinaryPrimitives.WriteInt32LittleEndian(row[76..], size);
    }

    /// <summary>A NUL-terminated cp932 field; the text must leave room for the terminator.</summary>
    public static void Text(Span<byte> field, string text, string what)
    {
        byte[] bytes = Cp932.GetBytes(text);
        if (bytes.Length >= field.Length) throw new ArgumentException($"{what} is too long for its {field.Length}-byte field");
        bytes.CopyTo(field);
    }

    /// <summary>The directory as the catalog stores it. AGE reads one whose packed size equals its size as uncompressed, and
    /// the port's reader does not, so such a directory is refused; its padded names always compress.</summary>
    public static byte[] Pack(byte[] directory)
    {
        byte[] packed = LzssEncoder.EncodeOrVerbatim(directory);
        return packed.Length < directory.Length ? packed
            : throw new InvalidOperationException("the catalog directory did not compress; AGE expects an LZSS stream");
    }

    private static Encoding Cp932 { get; } = CreateCp932();

    private static Encoding CreateCp932()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return Encoding.GetEncoding(932, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
    }
}
