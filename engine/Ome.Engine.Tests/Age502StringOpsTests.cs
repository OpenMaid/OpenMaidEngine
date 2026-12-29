using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using Ome.Engine.Hosting;
using Ome.Engine.Localization;
using Ome.Engine.Model;
using Ome.Engine.Sys4;
using Ome.Engine.Text;
using Ome.Engine.Vm;
using Xunit;

/// <summary>AGE 5.02's string opcodes, which count UTF-16 units where every earlier build counts cp932 bytes
/// (docs/engine-re.md, "Characters in 5.02"), and its op 0x19c.</summary>
public class Age502StringOpsTests
{
    private const int Imm = 0, Str = 2, GlobalInt = 3, GlobalString = 5;
    private const int Exit = 0x2, ShowText = 0x6e, DefineLayout = 0x70, Halved = 0x1a6, ReadMessage = 0x1c5, ReadMarked = 0x2c2,
                      Cells = 0x2c5, Characters = 0x2c6, Substring = 0x2c7, PositionSubstring = 0x2c8;

    // Every opcode: SYS5502 has only those 百千の定にかわたれし剋's scripts use, and none uses 0x1c5, 0x2c2, 0x2c6 and 0x2c8.
    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson);
    private static readonly EngineBuild Build = EngineBuilds.Age502 with { AbiId = Table.AbiId };

    private static Operand I(long value) => new(Imm, value);
    private static Operand S(int index) => new(Str, index);
    private static Operand G(int address) => new(GlobalInt, address);
    private static Operand GS(int address) => new(GlobalString, address);

    private static VirtualMachine Run(string text, params (int, Operand[])[] instructions)
        => Run(text, null, instructions);

    private static VirtualMachine Run(string text, TextPresenter? presenter, params (int, Operand[])[] instructions)
    {
        var ops = new List<(int, Operand[])>(instructions) { (Exit, []) };
        var vm = new VirtualMachine(ScriptAssembler.Assemble(Table, "STRINGS.BIN", ops, []), Table, new RecordingWaits(),
                                    new VmOptions(), build: Build);
        vm.Text.Presenter = presenter;
        vm.GlobalStrings[0x10] = text;
        vm.Run();
        return vm;
    }

    private static long[] Lengths(string text, TextPresenter? presenter = null)
    {
        VirtualMachine vm = Run(text, presenter,
            (Halved, [G(0x20), GS(0x10)]), (Cells, [G(0x21), GS(0x10)]), (Characters, [G(0x22), GS(0x10)]));
        Assert.Equal("exit", vm.HaltReason);
        return [vm.Globals[0x20], vm.Globals[0x21], vm.Globals[0x22]];
    }

    [Fact]
    public void ALengthIsTheUnitsAndTheCellsAreTheCharacters()
    {
        Assert.Equal([4, 6, 4], Lengths("漢字ab"));
        Assert.Equal([3, 3, 3], Lengths("ｱｲｳ"));
        Assert.Equal([1, 2, 1], Lengths("é"));             // no half-width character to Windows, as wide as a kanji
        Assert.Equal([3, 3, 3], Lengths("a😀"));            // two units, and one character of two cells
        Assert.Equal([2, 2, 2], Lengths("\ud842a"));       // a high surrogate alone takes the unit after it along
        Assert.Equal([1, 2, 1], Lengths("漢\0字"));
        Assert.Equal([0, 0, 0], Lengths(""));
    }

    [Fact]
    public void ATranslationIsMeasuredAsNativeWouldMeasureIt()
    {
        var presenter = new TextPresenter(new TextLanguage("en",
            [TextCatalog.Build("en", [TextEntry.Literal("アリア", "Café")])]));

        Assert.Equal([4, 5, 4], Lengths("アリア", presenter));
    }

    [Theory]
    [InlineData(0, 3, "Ver")]
    [InlineData(4, 3, "字ab")]
    [InlineData(3, 1, "漢")]
    [InlineData(5, 99, "ab")]
    [InlineData(7, 1, "")]        // a start at the end
    [InlineData(99, 1, "")]
    [InlineData(0, 0, "")]
    [InlineData(-1, 0, "")]       // the count is tested first
    [InlineData(-1, 2, null)]     // native's std::wstring throws
    public void ASubstringTakesUnits(int start, int count, string? expected)
    {
        VirtualMachine vm = Run("Ver漢字ab", (Substring, [GS(0x11), GS(0x10), I(start), I(count)]));

        if (expected == null) Assert.StartsWith("string-position: STRINGS.BIN@", vm.HaltReason);
        else Assert.Equal(("exit", expected), (vm.HaltReason, vm.GlobalStrings[0x11]));
    }

    [Theory]
    [InlineData(1, 2, "漢字")]
    [InlineData(-1, 3, "a漢")]    // positions 0 and 1 of -1 to 2
    [InlineData(2, 99, "字b")]
    [InlineData(0, 0, "")]
    [InlineData(-3, 2, "")]
    [InlineData(9, 1, "")]
    public void ASubstringByPositionTakesUnits(int start, int count, string expected)
    {
        VirtualMachine vm = Run("a漢字b", (PositionSubstring, [GS(0x11), GS(0x10), I(start), I(count)]));

        Assert.Equal(("exit", expected), (vm.HaltReason, vm.GlobalStrings[0x11]));
    }

    [Fact]
    public void ASubstringByPositionOfALongSourceEndsTheProgram()
    {
        (int, Operand[]) take = (PositionSubstring, [GS(0x11), GS(0x10), I(254), I(1)]);

        Assert.Equal("漢", Run(new string('漢', 255), take).GlobalStrings[0x11]);
        Assert.StartsWith("string-length: STRINGS.BIN@", Run(new string('漢', 256), take).HaltReason);
    }

    [Theory]
    [InlineData("一二三四五", 5, "一二三四五")]
    [InlineData("一二三四五", 4, "一．．．")]
    [InlineData("abcde", 4, "a．．．")]
    [InlineData("一二三四五", 2, "．．．")]
    public void ACutMessageEndsInDots(string text, int limit, string expected)
        => Assert.Equal(expected, Utf16Text.CutWithDots(text, limit));

    [Theory]
    [InlineData("一二三四", 2, "…", "一二三四")]
    [InlineData("一二三四五", 2, "…", "一二三…")]     // twice the limit, whatever the characters' width
    [InlineData("abcdefg", 3, "...", "abc...")]
    public void ACutMessageTakesTheScriptsEnding(string text, int limit, string ending, string expected)
        => Assert.Equal(expected, Utf16Text.CutWithEnding(text, limit, ending));

    [Fact]
    public void TheMessageOpcodesCutByUnits()
    {
        var script = ScriptAssembler.Assemble(Table, "HISTORY.BIN",
        [
            (DefineLayout, [I(1), I(640), I(160), I(0), I(430)]),
            (ShowText, [I(1), S(0)]),
            (ReadMessage, [GS(0x11), I(1), I(0), I(4)]),
            (ReadMarked, [GS(0x12), I(1), I(0), I(2), I(0), S(1)]),
            (ReadMarked, [GS(0x13), I(1), I(0), I(2), I(0), S(2)]),
            (Exit, []),
        ], ["abcde", "…", ""]);
        var vm = new VirtualMachine(script, Table, new RecordingWaits(), new VmOptions(), build: Build);

        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(["a．．．", "abc…", "abcde"], new[] { 0x11, 0x12, 0x13 }.Select(cell => vm.GlobalStrings[cell]));
    }

    [DllImport("kernel32", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern bool GetStringTypeW(uint infoType, char[] text, int length, [Out] ushort[] types);

    /// <summary>The port's table is what native asks Windows for (CT_CTYPE3's C3_HALFWIDTH).</summary>
    [Fact]
    public void TheHalfWidthCharactersAreWindowsOwn()
    {
        if (!OperatingSystem.IsWindows()) return;
        char[] all = [.. Enumerable.Range(1, 0xffff).Select(unit => (char)unit)];
        var types = new ushort[all.Length];
        Assert.True(GetStringTypeW(4, all, all.Length, types));

        Assert.Equal(all.Where((_, at) => (types[at] & 0x40) != 0).Select(unit => (int)unit),
                     all.Where(Utf16Text.IsHalfWidth).Select(unit => (int)unit));
    }

    /// <summary>Op 0x19c with the skip key held: 5.02 (0x453b80) starts fast-forward again, and 4.85Q does not.</summary>
    [Fact]
    public void ResumingTheSkipServiceKeepsAHeldKeysFastForward()
    {
        Assert.Equal((1, 0), (Skips(EngineBuilds.Age502, held: true), Skips(EngineBuilds.Age502, held: false)));
        Assert.Equal(0, Skips(EngineBuilds.Age485Q, held: true));

        static long Skips(EngineBuild build, bool held)
        {
            OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, build.AbiId);
            var script = ScriptAssembler.Assemble(table, "RESUME.BIN",
                [(0x19b, []), (0x19c, []), (0x1c7, [G(0x20)]), (Exit, [])], []);
            var vm = new VirtualMachine(script, table, new RecordingWaits(), new VmOptions(), build: build);
            vm.UpdateKeyboardVirtualKeyState(0x08, held);   // Backspace: action 6 in the default bindings
            vm.Run();
            return vm.Globals.GetValueOrDefault(0x20);
        }
    }
}
