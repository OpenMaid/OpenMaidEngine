using Ome.Engine.Model;
using Ome.Engine.Sys4;
using Xunit;

public class Sys4LoaderTests
{
    [Fact]
    [Trait("Category", "Workspace")]
    public void ParsesMenuBinLikeSys4load()
    {
        var table = OpcodeTableJson.Load(Paths.OpcodesJson);
        var s = Sys4Loader.Load(Path.Combine(Paths.Data1, "MENU.BIN"), table);
        // header F0..F5 from `sys4load MENU.BIN --summary`
        Assert.Equal(0x17, s.Header.LocalInt1);
        Assert.Equal(1, s.Header.LocalFloats);
        Assert.Equal(1, s.Header.LocalStrings1);
        Assert.Equal(2, s.Header.LocalInt2);
        Assert.Equal(1, s.Header.Unknown);
        Assert.Equal(1, s.Header.LocalStrings2);
        Assert.Equal(148, s.Instructions.Count);   // sys4load: 148 instructions
        Assert.Equal(3, s.Strings.Count);           // sys4load: 3 inline strings
        Assert.All(s.Instructions, ins => Assert.True(s.IndexByOffset.ContainsKey(ins.Offset)));
    }

    private static byte[] Synthetic(int f8, uint[] body, int f7 = 0)
    {
        var data = new byte[0x3c + body.Length * 4];
        System.Text.Encoding.ASCII.GetBytes("SYS4422 ").CopyTo(data, 0);
        BitConverter.GetBytes(0x1c).CopyTo(data, 8 + 6 * 4);
        BitConverter.GetBytes(f7).CopyTo(data, 8 + 7 * 4);
        BitConverter.GetBytes(f8).CopyTo(data, 8 + 8 * 4);
        for (int k = 0; k < body.Length; k++) BitConverter.GetBytes(body[k]).CopyTo(data, 0x3c + k * 4);
        return data;
    }

    // SYS3 design §4: the header's length field says how many tables follow, whatever the generation.
    [Theory]
    [InlineData("SYS3087", ScriptHeaderLayout.TwoTables)]
    [InlineData("SYS3288", ScriptHeaderLayout.ThreeTables)]
    [InlineData("SYS4422", ScriptHeaderLayout.ThreeTables)]
    public void AScriptOfEitherGenerationReadsWithTwoOrThreeTables(string abi, int headerLength)
    {
        OpcodeTable table = OpcodeTableJson.LoadEmbedded();
        byte[] bytes = ScriptAssembler.AssembleBytes(
            [(0x71, Zeros(table, 0x71)), (0x2, Zeros(table, 0x2))], ["text"], abi, headerLength);
        Assert.Equal(headerLength == ScriptHeaderLayout.ThreeTables ? 0x3c : 0x34, 0x20 + BitConverter.ToInt32(bytes, 0x20));

        Script script = Sys4Loader.Parse(bytes, table, "A.BIN");
        Assert.Equal(abi, script.EngineRevision);
        Assert.Equal([0x71, 0x2], script.Instructions.Select(instruction => instruction.Opcode));
        Assert.Equal([0], script.ReadMessageOffsets);
        Assert.Empty(script.ScriptCallOffsets);
        Assert.Empty(script.LocalCallOffsets);

        static Operand[] Zeros(OpcodeTable table, int opcode)
            => Enumerable.Repeat(new Operand(0, 0), table.Argc(opcode)).ToArray();
    }

    [Fact]
    public void AnAssembledSys5ScriptHoldsItsStringsInUtf16()
    {
        OpcodeTable table = OpcodeTableJson.LoadEmbedded();
        byte[] bytes = ScriptAssembler.AssembleBytes([(0x4, [new Operand(2, 0)]), (0x4, [new Operand(2, 1)])], ["한글", "é"], "SYS5502");
        Assert.True(bytes.AsSpan().StartsWith(System.Text.Encoding.Unicode.GetBytes("SYS5502 ")));
        Script script = Sys4Loader.Parse(bytes, table, "A.BIN");
        Assert.Equal("SYS5502", script.EngineRevision);
        Assert.Equal(["한글", "é"], script.Strings.Values);
    }

    [Theory]
    [InlineData("SYS6000 ", 0x1c, "bad magic")]
    [InlineData("SYS5502 ", 0x1c, "bad magic")]   // SYS5's, but not in its text
    [InlineData("SYS4422 ", 0, "unsupported header length 0x0")]
    [InlineData("SYS3087 ", 0x18, "unsupported header length 0x18")]
    public void AnotherFamilyOrHeaderLengthIsRefused(string magic, int headerLength, string problem)
    {
        byte[] data = Synthetic(1, [0x2]);
        System.Text.Encoding.ASCII.GetBytes(magic).CopyTo(data, 0);
        BitConverter.GetBytes(headerLength).CopyTo(data, 0x20);
        Assert.Contains(problem, Assert.Throws<InvalidDataException>(
            () => Sys4Loader.Parse(data, OpcodeTableJson.LoadEmbedded(), "BAD.BIN")).Message);
    }

    // F8 ends the code and locates T1: a value past the body is a malformed script, reported as such before the
    // code decoder indexes with it.
    [Theory]
    [InlineData(1000)]
    [InlineData(-1)]
    public void ACodeEndPastTheBodyIsInvalidData(int f8)
    {
        var table = OpcodeTableJson.Load(Paths.OpcodesJson);
        Assert.Throws<InvalidDataException>(() => Sys4Loader.Parse(Synthetic(f8, [0x2]), table, "BAD.BIN"));
    }

    [Fact]
    public void AnOffsetTableEntryPastInt32IsInvalidData()
    {
        var table = OpcodeTableJson.Load(Paths.OpcodesJson);
        // Code is one `ret` (0x2, no operands); T1 holds one entry at dword 1.
        Assert.Throws<InvalidDataException>(() =>
            Sys4Loader.Parse(Synthetic(1, [0x2, 0x80000000u], f7: 1), table, "BAD.BIN"));
    }
}
