using System.Text;
using Ome.Engine.Model;
namespace Ome.Engine.Sys4;

/// <summary>Assembles a SYS4 script from instructions + strings — the inverse of <see cref="Sys4Loader"/>.
/// Used to synthesize deterministic test scenes (so regression tests exercise real op handling instead
/// of running a real scene in a crippled mode) and as groundwork for the Phase-D modding assembler.
///
/// <para>A string operand is written as <c>new Operand(2, stringIndex)</c>; the assembler lays strings
/// out immediately after the code and patches each such operand's value to the string's dword offset,
/// exactly as the compiler does. Strings are cp932, null-terminated, stored XOR-0xFFFFFFFF per dword
/// (matching <see cref="Sys4StringCodec"/>).</para></summary>
public static class ScriptAssembler
{
    private const int StringArgType = 2;
    private static readonly Encoding Cp932 = Sys4TextEncoding.Replacing;

    /// <summary>A script of <paramref name="table"/>'s ABI, parsed with that table.</summary>
    public static Script Assemble(OpcodeTable table, string name,
                                  IReadOnlyList<(int Op, Operand[] Args)> instrs, IReadOnlyList<string> strings)
        => Sys4Loader.Parse(AssembleBytes(instrs, strings, table.AbiId, table.ScriptHeader.Length), table, name);

    /// <param name="abiId">The script ABI the header's magic names, as the compiler writes it (OmsCanonical): an ABI
    /// such as <c>SYS4433</c>. A table of no script ABI (the opcode catalog, a test's own table) gets the bare family magic
    /// <c>SYS4</c>.</param>
    /// <param name="headerLength">The header's length field: AGE 0.87D's scripts lack the third table, T3, which is empty
    /// here either way.</param>
    public static byte[] AssembleBytes(IReadOnlyList<(int Op, Operand[] Args)> instrs, IReadOnlyList<string> strings,
                                       string abiId, int headerLength = ScriptHeaderLayout.ThreeTables)
    {
        ArgumentNullException.ThrowIfNull(abiId);
        string magic = SysGeneration.All.Any(generation => abiId.StartsWith(generation.ScriptFamily, StringComparison.Ordinal))
                       && abiId.Length <= 8 ? abiId : SysGeneration.Sys4.ScriptFamily;
        int codeLen = 0;
        foreach (var ins in instrs) codeLen += 1 + 2 * ins.Args.Length;
        var messageOffsets = new List<uint>();
        int instructionOffset = 0;
        foreach (var ins in instrs)
        {
            if (ins.Op == 0x71) messageOffsets.Add((uint)instructionOffset);
            instructionOffset += 1 + 2 * ins.Args.Length;
        }

        // Encode strings; record each string's starting dword offset (relative to body start).
        var strDwords = new List<uint>();
        var strOffset = new int[strings.Count];
        for (int i = 0; i < strings.Count; i++)
        {
            strOffset[i] = codeLen + messageOffsets.Count + strDwords.Count;
            strDwords.AddRange(EncodeString(strings[i]));
        }

        var body = new List<uint>(codeLen + strDwords.Count);
        foreach (var ins in instrs)
        {
            body.Add((uint)ins.Op);
            foreach (var arg in ins.Args)
            {
                long val = arg.Type == StringArgType ? strOffset[(int)arg.Value] : arg.Value;
                body.Add((uint)arg.Type);
                body.Add((uint)val);
            }
        }
        body.AddRange(messageOffsets);
        body.AddRange(strDwords);

        int headerSize = ScriptHeaderLayout.BodyAt(headerLength);
        var fields = new int[ScriptHeaderLayout.MaxFields];
        fields[6] = headerLength;                  // F6 = bytes from itself to the body
        fields[7] = messageOffsets.Count;            // F7 = T1/read-message boundary count
        fields[8] = codeLen;                       // F8 = code end / T1 table start
        fields[10] = codeLen + messageOffsets.Count;
        fields[12] = codeLen + messageOffsets.Count;

        var bytes = new byte[headerSize + body.Count * 4];
        Encoding.ASCII.GetBytes(magic.PadRight(8)).CopyTo(bytes, 0);
        for (int k = 0; k < ScriptHeaderLayout.FieldCount(headerLength); k++)
            BitConverter.GetBytes(fields[k]).CopyTo(bytes, ScriptHeaderLayout.FieldsAt + k * 4);
        for (int i = 0; i < body.Count; i++) BitConverter.GetBytes(body[i]).CopyTo(bytes, headerSize + i * 4);
        return bytes;
    }

    private static IEnumerable<uint> EncodeString(string text)
    {
        var raw = new List<byte>(Cp932.GetBytes(text)) { 0 };   // null terminator
        while (raw.Count % 4 != 0) raw.Add(0);
        for (int i = 0; i < raw.Count; i += 4)
        {
            uint le = (uint)(raw[i] | raw[i + 1] << 8 | raw[i + 2] << 16 | raw[i + 3] << 24);
            yield return le ^ 0xFFFFFFFFu;
        }
    }
}
