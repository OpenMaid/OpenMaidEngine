using System.Buffers.Binary;
using System.Security.Cryptography;
using Ome.Engine.Sys4;

namespace Ome.Engine.Persistence;

public enum NativeSaveMagic
{
    S3SD,
    S4SD,
    /// <summary>SYS5's, whose file holds its text, the magic included, in UTF-16.</summary>
    S5SD,
}

public static class NativeSaveMagics
{
    /// <summary>How a save of this magic holds its text, in its header and in its payload.</summary>
    public static FileText Text(this NativeSaveMagic magic)
        => magic == NativeSaveMagic.S5SD ? FileText.Utf16 : FileText.Cp932;

    /// <summary>The magic a file starts with, or null when it is not a save.</summary>
    public static NativeSaveMagic? Of(ReadOnlySpan<byte> source)
    {
        foreach (NativeSaveMagic magic in Enum.GetValues<NativeSaveMagic>())
            if (magic.Text().StartsWith(source, magic.ToString())) return magic;
        return null;
    }
}

public readonly record struct NativeSystemTime(
    ushort Year,
    ushort Month,
    ushort DayOfWeek,
    ushort Day,
    ushort Hour,
    ushort Minute,
    ushort Second,
    ushort Milliseconds)
{
    public static NativeSystemTime FromLocalDateTime(DateTime value)
    {
        DateTime local = value.Kind == DateTimeKind.Local ? value : value.ToLocalTime();
        return new NativeSystemTime(
            (ushort)local.Year, (ushort)local.Month, (ushort)local.DayOfWeek, (ushort)local.Day,
            (ushort)local.Hour, (ushort)local.Minute, (ushort)local.Second, (ushort)local.Millisecond);
    }
}

public sealed record NativeSaveMetadata(
    NativeSaveMagic Magic,
    uint CompatibilityId,
    string GameId,
    NativeSystemTime Timestamp,
    uint AccumulatedPlaySeconds,
    int SaveVersion1,
    int SaveVersion2)
{
    /// <summary>How the save holds its text.</summary>
    public FileText Text => Magic.Text();
}

public sealed record NativeSaveDocument(
    NativeSaveMetadata Metadata,
    byte[] Payload,
    int BytesConsumed);

public sealed record NativeSaveEncodingOptions(uint XorSeed, ushort Multiplier)
{
    public static NativeSaveEncodingOptions Random()
    {
        Span<byte> random = stackalloc byte[6];
        RandomNumberGenerator.Fill(random);
        uint seed = BinaryPrimitives.ReadUInt32LittleEndian(random);
        ushort multiplier = (ushort)(BinaryPrimitives.ReadUInt16LittleEndian(random[4..]) | 1);
        return new NativeSaveEncodingOptions(seed, multiplier);
    }
}

/// <summary>
/// AGE's common wrapper used by shared SAVE.DAT and numbered SAVE##.DAT files.
/// Payload serializers own the bytes inside this wrapper; this class owns the native header,
/// integrity checks, optional LZSS layer, and reversible DWORD transform.
/// <para>The header is a magic of eight characters (the last four the writing engine's version), the game id in 0xe8
/// characters, and 0x34 bytes that hold no text. So SYS5's header, of UTF-16 characters, is SYS4's with everything
/// after the id 0xf0 bytes later; what follows the header is the same (docs/sys4-format-notes.md).</para>
/// </summary>
public static class NativeSaveContainerCodec
{
    public const int CodecFrameSize = 0x14;
    /// <summary>The header of a file whose characters are UTF-16, the longest.</summary>
    public const int LongestHeaderSize = 0x214;
    /// <summary>The game id is a NUL-terminated string of up to 0xe7 characters.</summary>
    public const int GameIdCharacters = 0xe8;
    // From the end of the game id.
    private const int TimestampAt = 0x18, PlaySecondsAt = 0x28, SaveVersion1At = 0x2c, SaveVersion2At = 0x30, AfterIdSize = 0x34;

    /// <summary>0x124 with cp932 text, 0x214 with UTF-16.</summary>
    public static int HeaderSize(FileText text) => CheckedLogicalLengthOffset(text) + AfterIdSize;
    /// <summary>The header and the codec's frame: where the encoded payload starts.</summary>
    public static int FixedPrefixSize(FileText text) => HeaderSize(text) + CodecFrameSize;
    /// <summary>Right after the game id (header +0xf0 with cp932 text): the byte length of the checked logical buffer (the payload plus its two CRC
    /// DWORDs). AGE's readers allocate <c>length / 4 + 1</c> DWORDs from it before decoding (shared
    /// <c>shared_profile_payload_read</c> and the numbered loader), so a zero makes them decode into a single DWORD
    /// and fail ("out of memory" on load). Every native file holds it; decoding does not need it.</summary>
    public static int CheckedLogicalLengthOffset(FileText text) => text.MagicSize + GameIdCharacters * text.CharacterSize;

    private const uint SeedIncrement = 0x0b0b0b0b;
    private const ushort MultiplierIncrement = 0x0b02;
    private const uint MsbPolynomial = 0x04c11db7;
    private const uint ReflectedPolynomial = 0xedb88320;

    public static byte[] Encode(
        ReadOnlySpan<byte> payload,
        NativeSaveMetadata metadata,
        NativeSaveEncodingOptions? options = null)
    {
        if ((payload.Length & 3) != 0)
            throw new ArgumentException("Native save payload length must be DWORD-aligned.", nameof(payload));
        if (metadata.SaveVersion2 < 0)
            throw new ArgumentOutOfRangeException(nameof(metadata), "SaveVersion2 cannot be negative.");

        options ??= NativeSaveEncodingOptions.Random();
        ValidateMultiplier(options.Multiplier);

        byte[] checkedLogical = new byte[payload.Length + 8];
        payload.CopyTo(checkedLogical.AsSpan(8));
        WriteLogicalChecksums(checkedLogical);

        byte[] transformInput = Compresses(metadata)
            ? BuildCompressedWrapper(checkedLogical)
            : checkedLogical;
        byte[] encoded = ExpandTransform(transformInput, options.XorSeed, options.Multiplier);

        int headerSize = HeaderSize(metadata.Text);
        byte[] result = new byte[checked(headerSize + CodecFrameSize + encoded.Length)];
        WriteHeader(result.AsSpan(0, headerSize), metadata);
        BinaryPrimitives.WriteUInt32LittleEndian(
            result.AsSpan(CheckedLogicalLengthOffset(metadata.Text)), checked((uint)checkedLogical.Length));
        Span<byte> frame = result.AsSpan(headerSize, CodecFrameSize);
        BinaryPrimitives.WriteUInt32LittleEndian(frame, checked((uint)(encoded.Length / 4)));
        BinaryPrimitives.WriteUInt32LittleEndian(frame[4..], Crc32Msb(encoded));
        BinaryPrimitives.WriteUInt32LittleEndian(frame[8..], Crc32Reflected(encoded));
        BinaryPrimitives.WriteUInt32LittleEndian(frame[12..], options.XorSeed);
        BinaryPrimitives.WriteUInt32LittleEndian(frame[16..], options.Multiplier);
        encoded.CopyTo(result.AsSpan(headerSize + CodecFrameSize));
        return result;
    }

    public static NativeSaveDocument Decode(ReadOnlySpan<byte> source)
    {
        NativeSaveMetadata metadata = ReadMetadata(source);
        int prefixSize = FixedPrefixSize(metadata.Text);
        if (source.Length < prefixSize)
            throw new InvalidDataException("Native save container is shorter than its fixed header.");
        ReadOnlySpan<byte> frame = source.Slice(prefixSize - CodecFrameSize, CodecFrameSize);
        uint encodedDwordCount = BinaryPrimitives.ReadUInt32LittleEndian(frame);
        if ((encodedDwordCount & 1) != 0)
            throw new InvalidDataException("Native save encoded DWORD count is not even.");
        if (encodedDwordCount > int.MaxValue / 4)
            throw new InvalidDataException("Native save encoded DWORD count is too large.");
        int encodedLength = (int)encodedDwordCount * 4;
        if (encodedLength > source.Length - prefixSize)
            throw new InvalidDataException("Native save encoded payload is truncated.");

        ReadOnlySpan<byte> encoded = source.Slice(prefixSize, encodedLength);
        uint expectedMsb = BinaryPrimitives.ReadUInt32LittleEndian(frame[4..]);
        uint expectedReflected = BinaryPrimitives.ReadUInt32LittleEndian(frame[8..]);
        if (Crc32Msb(encoded) != expectedMsb || Crc32Reflected(encoded) != expectedReflected)
            throw new InvalidDataException("Native save encoded payload checksum mismatch.");

        uint seed = BinaryPrimitives.ReadUInt32LittleEndian(frame[12..]);
        uint storedMultiplier = BinaryPrimitives.ReadUInt32LittleEndian(frame[16..]);
        if ((storedMultiplier & 0xffff0000) != 0)
            throw new InvalidDataException("Native save multiplier contains unexpected high bits.");
        ushort multiplier = (ushort)storedMultiplier;
        ValidateMultiplier(multiplier);

        byte[] transformInput = InverseTransform(encoded, seed, multiplier);
        byte[] checkedLogical = Compresses(metadata)
            ? DecodeCompressedWrapper(transformInput)
            : transformInput;
        if (checkedLogical.Length < 8 || (checkedLogical.Length & 3) != 0)
            throw new InvalidDataException("Native save logical payload has an invalid length.");

        ReadOnlySpan<byte> payload = checkedLogical.AsSpan(8);
        uint logicalMsb = BinaryPrimitives.ReadUInt32LittleEndian(checkedLogical);
        uint logicalReflected = BinaryPrimitives.ReadUInt32LittleEndian(checkedLogical.AsSpan(4));
        if (Crc32Msb(payload) != logicalMsb || Crc32Reflected(payload) != logicalReflected)
            throw new InvalidDataException("Native save logical payload checksum mismatch.");

        return new NativeSaveDocument(
            metadata,
            payload.ToArray(),
            checked(prefixSize + encodedLength));
    }

    /// <summary>Whether the logical buffer goes through the LZSS wrapper: where the major version, SaveVersion1 at
    /// header +0x11c, is 2 or more. The writer (4.24J save_container_encode_and_write@0x42fac0, 4.15D 0x42a6f0) tests
    /// the argument it stores at +0x11c, and the reader (4.24J 0x42ff80) the major version it expects; 戦女神ZERO's
    /// 3.0 is compressed (docs/sys4-format-notes.md).</summary>
    public static bool Compresses(NativeSaveMetadata metadata) => metadata.SaveVersion1 >= 2;

    /// <summary>Read only the fixed native header, matching metadata-query opcode 0x1a0.</summary>
    public static NativeSaveMetadata ReadMetadata(ReadOnlySpan<byte> source)
    {
        NativeSaveMagic magic = NativeSaveMagics.Of(source)
            ?? throw new InvalidDataException("Native save magic is invalid.");
        int size = HeaderSize(magic.Text());
        if (source.Length < size)
            throw new InvalidDataException("Native save container is shorter than its metadata header.");
        return ReadHeader(source[..size], magic);
    }

    public static uint Crc32Msb(ReadOnlySpan<byte> data)
    {
        uint crc = uint.MaxValue;
        foreach (byte value in data)
        {
            crc ^= (uint)value << 24;
            for (int bit = 0; bit < 8; bit++)
                crc = (crc & 0x80000000) != 0 ? crc << 1 ^ MsbPolynomial : crc << 1;
        }
        return ~crc;
    }

    public static uint Crc32Reflected(ReadOnlySpan<byte> data)
    {
        uint crc = uint.MaxValue;
        foreach (byte value in data)
        {
            crc ^= value;
            for (int bit = 0; bit < 8; bit++)
                crc = (crc & 1) != 0 ? crc >> 1 ^ ReflectedPolynomial : crc >> 1;
        }
        return ~crc;
    }

    private static void WriteHeader(Span<byte> header, NativeSaveMetadata metadata)
    {
        header.Clear();
        FileText text = metadata.Text;
        WriteMagic(header, metadata);

        if (metadata.GameId.Contains('\0'))
            throw new ArgumentException("Native save game id cannot contain NUL.", nameof(metadata));
        int afterId = CheckedLogicalLengthOffset(text);
        text.WriteField(header[text.MagicSize..afterId], metadata.GameId, "the native save game id");

        Span<byte> numbers = header[afterId..], systemTime = numbers[TimestampAt..PlaySecondsAt];
        BinaryPrimitives.WriteUInt16LittleEndian(systemTime, metadata.Timestamp.Year);
        BinaryPrimitives.WriteUInt16LittleEndian(systemTime[2..], metadata.Timestamp.Month);
        BinaryPrimitives.WriteUInt16LittleEndian(systemTime[4..], metadata.Timestamp.DayOfWeek);
        BinaryPrimitives.WriteUInt16LittleEndian(systemTime[6..], metadata.Timestamp.Day);
        BinaryPrimitives.WriteUInt16LittleEndian(systemTime[8..], metadata.Timestamp.Hour);
        BinaryPrimitives.WriteUInt16LittleEndian(systemTime[10..], metadata.Timestamp.Minute);
        BinaryPrimitives.WriteUInt16LittleEndian(systemTime[12..], metadata.Timestamp.Second);
        BinaryPrimitives.WriteUInt16LittleEndian(systemTime[14..], metadata.Timestamp.Milliseconds);
        BinaryPrimitives.WriteUInt32LittleEndian(numbers[PlaySecondsAt..], metadata.AccumulatedPlaySeconds);
        BinaryPrimitives.WriteInt32LittleEndian(numbers[SaveVersion1At..], metadata.SaveVersion1);
        BinaryPrimitives.WriteInt32LittleEndian(numbers[SaveVersion2At..], metadata.SaveVersion2);
    }

    private static NativeSaveMetadata ReadHeader(ReadOnlySpan<byte> header, NativeSaveMagic magic)
    {
        FileText text = magic.Text();
        uint compatibilityId = 0;
        for (int i = 0; i < 4; i++) compatibilityId |= (uint)header[(4 + i) * text.CharacterSize] << i * 8;
        int afterId = CheckedLogicalLengthOffset(text);
        ReadOnlySpan<byte> gameIdField = header[text.MagicSize..afterId];
        if (text.IndexOfNul(gameIdField) < 0)
            throw new InvalidDataException("Native save game id is not NUL-terminated.");
        string gameId = text.ReadField(gameIdField);

        ReadOnlySpan<byte> numbers = header[afterId..], systemTime = numbers[TimestampAt..PlaySecondsAt];
        var timestamp = new NativeSystemTime(
            BinaryPrimitives.ReadUInt16LittleEndian(systemTime),
            BinaryPrimitives.ReadUInt16LittleEndian(systemTime[2..]),
            BinaryPrimitives.ReadUInt16LittleEndian(systemTime[4..]),
            BinaryPrimitives.ReadUInt16LittleEndian(systemTime[6..]),
            BinaryPrimitives.ReadUInt16LittleEndian(systemTime[8..]),
            BinaryPrimitives.ReadUInt16LittleEndian(systemTime[10..]),
            BinaryPrimitives.ReadUInt16LittleEndian(systemTime[12..]),
            BinaryPrimitives.ReadUInt16LittleEndian(systemTime[14..]));

        return new NativeSaveMetadata(
            magic,
            compatibilityId,
            gameId,
            timestamp,
            BinaryPrimitives.ReadUInt32LittleEndian(numbers[PlaySecondsAt..]),
            BinaryPrimitives.ReadInt32LittleEndian(numbers[SaveVersion1At..]),
            BinaryPrimitives.ReadInt32LittleEndian(numbers[SaveVersion2At..]));
    }

    private static byte[] BuildCompressedWrapper(ReadOnlySpan<byte> checkedLogical)
    {
        byte[] stored = LzssEncoder.EncodeOrVerbatim(checkedLogical);
        int nativeDwordCount = checked(stored.Length / 4 + 0x0d);
        byte[] wrapper = new byte[checked(nativeDwordCount * 4)];
        BinaryPrimitives.WriteUInt32LittleEndian(wrapper, checked((uint)checkedLogical.Length));
        BinaryPrimitives.WriteUInt32LittleEndian(wrapper.AsSpan(4), checked((uint)checkedLogical.Length));
        BinaryPrimitives.WriteUInt32LittleEndian(wrapper.AsSpan(8), checked((uint)stored.Length));
        stored.CopyTo(wrapper.AsSpan(12));
        return wrapper;
    }

    private static byte[] DecodeCompressedWrapper(ReadOnlySpan<byte> wrapper)
    {
        if (wrapper.Length < 12)
            throw new InvalidDataException("Native save compressed wrapper is truncated.");
        uint originalLength = BinaryPrimitives.ReadUInt32LittleEndian(wrapper);
        uint consumedLength = BinaryPrimitives.ReadUInt32LittleEndian(wrapper[4..]);
        uint storedLength = BinaryPrimitives.ReadUInt32LittleEndian(wrapper[8..]);
        if (originalLength != consumedLength)
            throw new InvalidDataException("Native save LZSS wrapper length fields disagree.");
        if (originalLength > int.MaxValue || storedLength > int.MaxValue ||
            storedLength > (uint)(wrapper.Length - 12))
            throw new InvalidDataException("Native save LZSS wrapper length is invalid.");

        ReadOnlySpan<byte> stored = wrapper.Slice(12, (int)storedLength);
        return storedLength == originalLength
            ? stored.ToArray()
            : LzssDecoder.Decode(stored, (int)originalLength, "native save LZSS");
    }

    private static byte[] ExpandTransform(ReadOnlySpan<byte> source, uint seed, ushort multiplier)
    {
        if ((source.Length & 3) != 0)
            throw new InvalidDataException("Native save transform input is not DWORD-aligned.");
        byte[] encoded = new byte[checked(source.Length * 2)];
        for (int input = 0, output = 0; input < source.Length; input += 4, output += 8)
        {
            uint mixed = BinaryPrimitives.ReadUInt32LittleEndian(source[input..]) ^ seed;
            BinaryPrimitives.WriteUInt32LittleEndian(encoded.AsSpan(output), (mixed >> 16) * multiplier);
            BinaryPrimitives.WriteUInt32LittleEndian(encoded.AsSpan(output + 4), (mixed & 0xffff) * multiplier);
            seed = unchecked(seed + SeedIncrement);
            multiplier = unchecked((ushort)(multiplier + MultiplierIncrement));
        }
        return encoded;
    }

    private static byte[] InverseTransform(ReadOnlySpan<byte> encoded, uint seed, ushort multiplier)
    {
        if ((encoded.Length & 7) != 0)
            throw new InvalidDataException("Native save encoded transform length is invalid.");
        byte[] source = new byte[encoded.Length / 2];
        for (int input = 0, output = 0; input < encoded.Length; input += 8, output += 4)
        {
            uint highProduct = BinaryPrimitives.ReadUInt32LittleEndian(encoded[input..]);
            uint lowProduct = BinaryPrimitives.ReadUInt32LittleEndian(encoded[(input + 4)..]);
            if (highProduct % multiplier != 0 || lowProduct % multiplier != 0)
                throw new InvalidDataException("Native save transform product is not exactly divisible.");
            uint high = highProduct / multiplier;
            uint low = lowProduct / multiplier;
            if (high > ushort.MaxValue || low > ushort.MaxValue)
                throw new InvalidDataException("Native save transform quotient exceeds 16 bits.");

            uint mixed = high << 16 | low;
            BinaryPrimitives.WriteUInt32LittleEndian(source.AsSpan(output), mixed ^ seed);
            seed = unchecked(seed + SeedIncrement);
            multiplier = unchecked((ushort)(multiplier + MultiplierIncrement));
        }
        return source;
    }

    private static void WriteLogicalChecksums(Span<byte> checkedLogical)
    {
        ReadOnlySpan<byte> payload = checkedLogical[8..];
        BinaryPrimitives.WriteUInt32LittleEndian(checkedLogical, Crc32Msb(payload));
        BinaryPrimitives.WriteUInt32LittleEndian(checkedLogical[4..], Crc32Reflected(payload));
    }

    // The magic's four characters, then the engine version's: "424J" is the compatibility id 0x4a343234.
    private static void WriteMagic(Span<byte> header, NativeSaveMetadata metadata)
    {
        string name = metadata.Magic.ToString();
        int size = metadata.Text.CharacterSize;
        for (int i = 0; i < 4; i++)
        {
            header[i * size] = (byte)name[i];
            header[(4 + i) * size] = (byte)(metadata.CompatibilityId >> i * 8);
        }
    }

    private static void ValidateMultiplier(ushort multiplier)
    {
        if (multiplier == 0 || (multiplier & 1) == 0)
            throw new InvalidDataException("Native save multiplier must be a nonzero odd value.");
    }
}
