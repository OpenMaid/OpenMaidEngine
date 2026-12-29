using System.Runtime.InteropServices;
using System.Text;

namespace Ome.Engine.Sys4;

/// <summary>
/// How a generation's files hold text (SYS5 design, §4): in cp932 up to SYS4, in UTF-16 (little-endian) in SYS5. It says how
/// many bytes a character of a fixed-size field takes, from which the offset of everything after a name follows; how a magic
/// is compared and written; how a NUL-terminated string is read and written; and how a script holds its strings. A string of
/// the engine is a C# string either way.
/// </summary>
public sealed class FileText
{
    /// <summary>A magic is eight characters in every file of every generation.</summary>
    public const int MagicLength = 8;

    /// <summary>A byte a character. A two-byte character of cp932 takes two of a field's.</summary>
    public static FileText Cp932 { get; } = new("CP932", 1);

    /// <summary>A UTF-16 unit a character. A lone surrogate is kept as it is.</summary>
    public static FileText Utf16 { get; } = new("UTF-16", 2);

    private static readonly Encoding CatalogRead = CreateCp932(null), CatalogWrite = CreateCp932(EncoderFallback.ExceptionFallback);
    private static readonly Encoding Utf16File = new UnicodeEncoding(bigEndian: false, byteOrderMark: false);

    private FileText(string name, int characterSize)
    {
        Name = name;
        CharacterSize = characterSize;
    }

    public string Name { get; }

    /// <summary>The bytes one character of a field takes.</summary>
    public int CharacterSize { get; }

    /// <summary>The encoding of a whole text file, the settings file among them. AGE 5.02 writes its own without a byte
    /// order mark.</summary>
    public Encoding TextFile => this == Utf16 ? Utf16File : CatalogRead;

    public int MagicSize => MagicLength * CharacterSize;

    /// <summary>Whether <paramref name="data"/> starts with the characters of <paramref name="ascii"/>.</summary>
    public bool StartsWith(ReadOnlySpan<byte> data, string ascii)
    {
        if (data.Length < ascii.Length * CharacterSize) return false;
        for (int k = 0; k < ascii.Length; k++)
            if (UnitAt(data, k) != ascii[k]) return false;
        return true;
    }

    /// <summary>The magic at the start of a file, with its trailing space, up to a NUL.</summary>
    public string ReadMagic(ReadOnlySpan<byte> data) => ReadField(data[..Math.Min(MagicSize, data.Length)]);

    /// <summary>The bytes of a magic; <paramref name="magic"/> is filled up with spaces, or cut, to its eight characters.</summary>
    public byte[] MagicBytes(string magic)
    {
        string whole = magic.PadRight(MagicLength)[..MagicLength];
        return this == Utf16 ? UnitBytes(whole) : Encoding.ASCII.GetBytes(whole);
    }

    /// <summary>The text of a fixed-size field: up to its first NUL, whatever the bytes after it hold (the installed files
    /// have leftovers there), or all of it.</summary>
    public string ReadField(ReadOnlySpan<byte> field)
    {
        int nul = IndexOfNul(field);
        if (nul >= 0) field = field[..nul];
        return this == Utf16 ? UnitText(field) : CatalogRead.GetString(field);
    }

    /// <summary>Writes a fixed-size field, which must have room for a NUL after the text.</summary>
    public void WriteField(Span<byte> field, string text, string what)
    {
        byte[] bytes = this == Utf16 ? UnitBytes(text) : CatalogWrite.GetBytes(text);
        if (bytes.Length > field.Length - CharacterSize)
            throw new ArgumentException($"{what} is too long for its {field.Length}-byte field");
        bytes.CopyTo(field);
    }

    /// <summary>The byte offset of the first NUL character in <paramref name="data"/>, or −1.</summary>
    public int IndexOfNul(ReadOnlySpan<byte> data)
    {
        if (this != Utf16) return data.IndexOf((byte)0);
        int unit = MemoryMarshal.Cast<byte, char>(data).IndexOf('\0');
        return unit < 0 ? -1 : unit * 2;
    }

    /// <summary>A string as a save holds it: its characters and a NUL. A character the text lacks becomes <c>?</c>, so a name
    /// typed into the port never fails a save; cp932 keeps every byte a script string can hold.</summary>
    public byte[] TerminatedBytes(string text)
        => this == Utf16 ? UnitBytes(text + '\0') : Sys4TextEncoding.Replacing.GetBytes(text + '\0');

    /// <summary>The next of the NUL-terminated strings in <paramref name="blob"/>, or null when it ends before a NUL.</summary>
    public string? ReadTerminated(ReadOnlySpan<byte> blob, ref int at)
    {
        if (at < 0 || at > blob.Length) return null;
        ReadOnlySpan<byte> rest = blob[at..];
        int end = IndexOfNul(rest);
        if (end < 0) return null;
        at += end + CharacterSize;
        return this == Utf16 ? UnitText(rest[..end]) : Sys4TextEncoding.Replacing.GetString(rest[..end]);
    }

    /// <summary>
    /// A script's inline (operand type 2) string at <paramref name="start"/>: dwords stored XOR 0xFFFFFFFF, characters up to
    /// the first NUL. Native AGE reads every character before the NUL (vm_operand_read_string_buffer@0x418ff0 in SYS4433) and
    /// checks none, so every such string decodes and encodes back as it was, cp932's through <see cref="Sys4TextEncoding"/>.
    /// Only a string with no NUL within the limit is refused.
    /// </summary>
    /// <returns>The text and how many dwords it takes; null and 0 for one that is refused.</returns>
    public (string? Text, int NDwords) DecodeScriptString(IReadOnlyList<uint> dwords, int start, int limit = 4096)
    {
        int end = Math.Min(start + limit, dwords.Count);
        var raw = new List<byte>();
        for (int j = start; j < end; j++)
        {
            uint value = dwords[j] ^ 0xFFFFFFFFu;
            for (int shift = 0; shift < 32; shift += 8) raw.Add((byte)(value >> shift));
            ReadOnlySpan<byte> bytes = CollectionsMarshal.AsSpan(raw);
            int nul = IndexOfNul(bytes[^4..]);
            if (nul < 0) continue;
            bytes = bytes[..(bytes.Length - 4 + nul)];
            return (this == Utf16 ? UnitText(bytes) : Sys4TextEncoding.Strict.GetString(bytes), j - start + 1);
        }
        return (null, 0);
    }

    /// <summary>A string as a script holds it: its characters, a NUL, zeros up to a dword, each dword XOR 0xFFFFFFFF.</summary>
    /// <param name="replace">Write <c>?</c> for a character the text cannot hold instead of throwing
    /// <see cref="EncoderFallbackException"/>. UTF-16 holds every one.</param>
    public uint[] EncodeScriptString(string text, bool replace = false)
    {
        byte[] bytes = this == Utf16 ? UnitBytes(text) : (replace ? Sys4TextEncoding.Replacing : Sys4TextEncoding.Strict).GetBytes(text);
        var padded = new byte[(bytes.Length + CharacterSize + 3) / 4 * 4];
        bytes.CopyTo(padded, 0);
        var dwords = new uint[padded.Length / 4];
        for (int k = 0; k < dwords.Length; k++) dwords[k] = BitConverter.ToUInt32(padded, k * 4) ^ 0xFFFFFFFFu;
        return dwords;
    }

    public override string ToString() => Name;

    private int UnitAt(ReadOnlySpan<byte> data, int index)
        => this == Utf16 ? data[index * 2] | data[index * 2 + 1] << 8 : data[index];

    // Not through Encoding.Unicode, which replaces a lone surrogate.
    private static string UnitText(ReadOnlySpan<byte> bytes) => new(MemoryMarshal.Cast<byte, char>(bytes));
    private static byte[] UnitBytes(string text) => MemoryMarshal.AsBytes(text.AsSpan()).ToArray();

    private static Encoding CreateCp932(EncoderFallback? strict)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        return strict == null ? Encoding.GetEncoding(932) : Encoding.GetEncoding(932, strict, DecoderFallback.ExceptionFallback);
    }
}
