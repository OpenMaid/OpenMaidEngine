using System.Buffers.Binary;

namespace Ome.Engine.Persistence;

/// <summary>The six global banks whole, in native's order: what a save of a build under
/// <see cref="SaveRules.BanksOnly"/> holds. The floats are their bits, and a pointer is the index of the cell it
/// names.</summary>
public sealed record NativeBanks(
    IReadOnlyList<int> Integers,
    IReadOnlyList<int> Floats,
    IReadOnlyList<string> Strings,
    IReadOnlyList<int> Pointers,
    IReadOnlyList<int> FloatPointers,
    IReadOnlyList<int> StringPointers);

/// <summary>
/// The logical payload of AGE 0.87D's saves (its op 0xaa, <c>0x405410</c> with version 1.0): six counts of dwords, then
/// the six banks, each as it lies in memory (docs/sys4-format-notes.md, "SYS3 catalogs and scripts").
/// </summary>
/// <remarks>
/// <para>The string bank is dwords too: string n starts at dword n and runs to its NUL over the cells after it, so a
/// script spaces its strings by their longest length. The port keeps a string whole at its own index, so a string is
/// written over the ones it reaches in index order, and read back at every dword that follows a NUL.</para>
/// <para>Native writes its pointers as addresses of the running process. The port writes the index of the cell
/// (<c>ScriptMemory.ReadBanks</c> says what a load makes of either).</para>
/// </remarks>
public static class NativeBanksSaveCodec
{
    private const int BankCount = 6;

    public static byte[] Encode(NativeBanks banks)
    {
        ArgumentNullException.ThrowIfNull(banks);
        int[] counts =
        [
            banks.Integers.Count, banks.Floats.Count, banks.Strings.Count,
            banks.Pointers.Count, banks.FloatPointers.Count, banks.StringPointers.Count,
        ];
        byte[] payload = new byte[checked((BankCount + counts.Sum()) * 4)];
        int at = Write(payload, 0, counts);
        at = Write(payload, at, banks.Integers);
        at = Write(payload, at, banks.Floats);
        WriteStrings(payload.AsSpan(at, banks.Strings.Count * 4), banks.Strings);
        at += banks.Strings.Count * 4;
        at = Write(payload, at, banks.Pointers);
        at = Write(payload, at, banks.FloatPointers);
        Write(payload, at, banks.StringPointers);
        return payload;
    }

    /// <summary>The banks of a payload whose counts are <paramref name="dimensions"/>. Native trusts the file's counts
    /// and copies that many dwords into banks of its own size; the port refuses a file with any others.</summary>
    public static NativeBanks Decode(ReadOnlySpan<byte> payload, NativeSaveBankDimensions dimensions)
    {
        ArgumentNullException.ThrowIfNull(dimensions);
        return Decode(payload, dimensions.ToArray());
    }

    /// <summary>The banks of a payload that says their sizes itself, for a tool that reads any file: refused unless its
    /// six counts are the rest of it, to the dword.</summary>
    public static NativeBanks Decode(ReadOnlySpan<byte> payload)
    {
        int at = 0;
        int[] counts = payload.Length >= BankCount * 4 ? Read(payload, ref at, BankCount) : [];
        if (counts.Length == 0 || counts.Any(count => count < 0)
            || (BankCount + counts.Sum(count => (long)count)) * 4 != payload.Length)
            throw new InvalidDataException("the payload is not six counts and the six banks they size");
        return Decode(payload, counts);
    }

    private static NativeBanks Decode(ReadOnlySpan<byte> payload, int[] expected)
    {
        if (payload.Length != checked((BankCount + expected.Sum()) * 4))
            throw new InvalidDataException(
                $"the save holds {payload.Length / 4 - BankCount} bank dwords, and the game's banks have {expected.Sum()}");
        int at = 0;
        int[] counts = Read(payload, ref at, BankCount);
        if (!counts.AsSpan().SequenceEqual(expected))
            throw new InvalidDataException(
                $"the save's banks have {string.Join(", ", counts)} dwords, and the game's {string.Join(", ", expected)}");
        int[] integers = Read(payload, ref at, counts[0]);
        int[] floats = Read(payload, ref at, counts[1]);
        string[] strings = ReadStrings(payload.Slice(at, counts[2] * 4));
        at += counts[2] * 4;
        return new NativeBanks(integers, floats, strings, Read(payload, ref at, counts[3]),
                               Read(payload, ref at, counts[4]), Read(payload, ref at, counts[5]));
    }

    private static int Write(Span<byte> payload, int at, IReadOnlyList<int> values)
    {
        for (int i = 0; i < values.Count; i++)
            BinaryPrimitives.WriteInt32LittleEndian(payload[(at + i * 4)..], values[i]);
        return at + values.Count * 4;
    }

    private static int[] Read(ReadOnlySpan<byte> payload, ref int at, int count)
    {
        var values = new int[count];
        for (int i = 0; i < count; i++) values[i] = BinaryPrimitives.ReadInt32LittleEndian(payload[(at + i * 4)..]);
        at += count * 4;
        return values;
    }

    private static void WriteStrings(Span<byte> bank, IReadOnlyList<string> strings)
    {
        for (int i = 0; i < strings.Count; i++)
        {
            if (strings[i].Length == 0) continue;
            Span<byte> cell = bank[(i * 4)..];
            byte[] bytes = Sys4.Sys4TextEncoding.Replacing.GetBytes(strings[i]);
            // A string that reaches the bank's end keeps its last byte for the NUL.
            int length = Math.Min(bytes.Length, cell.Length - 1);
            bytes.AsSpan(0, length).CopyTo(cell);
            cell[length] = 0;
        }
    }

    private static string[] ReadStrings(ReadOnlySpan<byte> bank)
    {
        var strings = new string[bank.Length / 4];
        for (int i = 0; i < strings.Length; i++)
        {
            int at = i * 4;
            strings[i] = "";
            if (at > 0 && bank[at - 1] != 0) continue;   // inside the string before it
            ReadOnlySpan<byte> cell = bank[at..];
            int end = cell.IndexOf((byte)0);
            strings[i] = Sys4.Sys4TextEncoding.Replacing.GetString(end < 0 ? cell : cell[..end]);
        }
        return strings;
    }
}
