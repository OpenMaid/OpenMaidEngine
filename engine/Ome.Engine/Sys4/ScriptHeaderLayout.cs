namespace Ome.Engine.Sys4;

/// <summary>What the header of a new script says where the script itself does not decide it, as the games' own compiler of
/// that ABI wrote it (vm-map/opcodes.toml, the ABI layer).</summary>
/// <param name="Length">The length field, F6: <c>script_header_length</c>.</param>
/// <param name="SpareLocals">How many slots each local bank has beyond the ones the script uses: <c>spare_local_count</c>.</param>
public sealed record ScriptHeaderForm(int Length = ScriptHeaderLayout.ThreeTables, int SpareLocals = 1);

/// <summary>The size of a script's header, which the header states itself: its length field (F6) counts the bytes from
/// itself to the body, a count and an offset for each table. AGE 0.87D's scripts have two tables, T1 and T2; every later
/// engine's have T3, the local calls, too. A new script takes the length its ABI has
/// (<see cref="Model.OpcodeTable.ScriptHeader"/>).</summary>
public static class ScriptHeaderLayout
{
    /// <summary>The two values the length field has in the games' scripts.</summary>
    public const int TwoTables = 0x14, ThreeTables = 0x1C;

    /// <summary>The header fields F0 to F12; a header of two tables ends at F10.</summary>
    public const int MaxFields = 13;

    private const int LengthField = 6;

    /// <summary>The fewest bytes a script of any generation has: enough to read its magic and its length field in cp932.</summary>
    public const int SmallestSize = FileText.MagicLength + (LengthField + 1) * 4;

    /// <summary>Where the fields start, after the magic.</summary>
    public static int FieldsAt(FileText text) => text.MagicSize;

    /// <summary>Where the length field is.</summary>
    public static int LengthFieldAt(FileText text) => FieldsAt(text) + LengthField * 4;

    public static bool IsKnown(long length) => length is TwoTables or ThreeTables;

    /// <summary>Where the body starts, in bytes.</summary>
    public static int BodyAt(FileText text, int length) => LengthFieldAt(text) + length;

    public static int FieldCount(int length) => LengthField + length / 4;

    /// <summary>Whether the header has the third table, T3 (local-call sites).</summary>
    public static bool HasLocalCallTable(int length) => length == ThreeTables;

    /// <summary>The length field of a script file, checked: one of the two known values, with a body behind it.</summary>
    public static int Read(ReadOnlySpan<byte> script, FileText text, string name)
    {
        if (script.Length < LengthFieldAt(text) + 4) throw new InvalidDataException($"{name}: too small");
        int length = System.Buffers.Binary.BinaryPrimitives.ReadInt32LittleEndian(script[LengthFieldAt(text)..]);
        if (!IsKnown(length)) throw new InvalidDataException($"{name}: unsupported header length 0x{length:x}");
        if (script.Length < BodyAt(text, length)) throw new InvalidDataException($"{name}: too small");
        return length;
    }
}
