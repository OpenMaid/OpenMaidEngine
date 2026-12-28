using System.Collections.Generic;
using System.Linq;
using System.Text;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Xunit;

/// <summary>
/// The ops of 蒼海の皇女たち's scripts the port had no handler for, each as /soukai/4.14A's handler leaves it
/// (docs/engine-re.md, 蒼海の皇女たち). Op 0x245's seek is in MoviesNativeTests.
/// </summary>
public class Age414AOpsTests
{
    private const int Imm = 0, Str = 2, GlobalString = 5;
    private const int Exit = 0x2, ShowText = 0x6e, DefineLayout = 0x70, ReadMessage = 0x1c5, ReadMarked = 0x2c2;
    private const int Mirror = 0x237, Seek = 0x245;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4413");
    private static readonly Encoding Cp932 = Sys4TextEncoding.Replacing;

    private static Operand I(long value) => new(Imm, value);
    private static Operand S(int index) => new(Str, index);

    private static VirtualMachine Run(string[] strings, params (int, Operand[])[] instructions)
    {
        var ops = new List<(int, Operand[])>(instructions) { (Exit, []) };
        var vm = new VirtualMachine(ScriptAssembler.Assemble(Table, "AGE414A", ops, strings), Table, new RecordingWaits(),
                                    build: EngineBuilds.Age414A);
        vm.Run();
        return vm;
    }

    private static AdvTextHistory RubyHistory()
    {
        var history = new AdvTextHistory();
        history.DefineLayout(1, 640, 160, 80, 430);
        history.AppendText(1, 0, "蒼海の", AdvTextStyle.Default,
            rows: [new AdvTextRow(0, 3, 40, 0, 140, 24, WrapsAfter: false)],
            ruby: [new AdvRubyGlyph(0, "う", new AdvRetainedGlyphRecord(1, 0, -8, 700, 0)),
                   new AdvRubyGlyph(0, "み", new AdvRetainedGlyphRecord(1, 0, -8, 700, 0))]);
        history.AppendText(1, 1, "皇女", AdvTextStyle.Default);
        return history;
    }

    [Theory]
    [InlineData(0, "蒼海の皇女")]
    [InlineData(6, "蒼海の皇女")]   // the marks alone, without flag 1, add nothing
    [InlineData(1, "蒼海のうみ皇女")]
    [InlineData(3, "蒼海の（うみ）皇女")]
    [InlineData(5, "蒼海の《うみ》皇女")]
    [InlineData(7, "蒼海の（うみ）皇女")]   // flag 2 goes before flag 4
    public void AMarkedMessageTakesItsRubyByTheFlags(int flags, string expected)
        => Assert.Equal(expected, RubyHistory().MessageText(0, flags));

    [Fact]
    public void AMessageHasEveryRecordAndAnIndexOutsideTheRecordsNone()
    {
        Assert.Equal("蒼海のうみ皇女", RubyHistory().MessageText(0));
        Assert.Equal("", RubyHistory().MessageText(99));
        Assert.Equal("", RubyHistory().MessageText(-1));
    }

    [Theory]
    [InlineData("あいうえお", 5, "…", "あいうえお")]      // as long as the limit: whole
    [InlineData("あいうえおか", 5, "…", "あいうえ…")]    // the ending counts toward the limit
    [InlineData("あいうえおか", 5, "．．．", "あい．．．")]
    [InlineData("あいうえおか", 1, "．．．", "．．．")]      // an ending longer than the limit stands alone
    public void ACutTextKeepsWhatTheEndingLeaves(string text, int limit, string ending, string expected)
        => Assert.Equal(expected, Cp932Text.CutWithEnding(text, limit, ending, Cp932));

    [Theory]
    [InlineData(true, false, new byte[] { 2, 1, 4, 3, 6, 5 })]
    [InlineData(false, true, new byte[] { 5, 6, 3, 4, 1, 2 })]
    [InlineData(true, true, new byte[] { 6, 5, 4, 3, 2, 1 })]
    public void AMirroredSurfaceSwapsItsPixels(bool horizontal, bool vertical, byte[] expected)
    {
        var graphics = new Graphics(HeadlessNativesTests.EmptyResources(), new FrameClock(), new Sys4LogicalCanvas(16, 12));
        graphics.CreateSurface(1, 2, 3);
        for (int i = 0; i < 6; i++)
            graphics.FillSurfaceRect(new SurfaceRectFill(1, i % 2, i / 2, 1, 1, 255, i + 1));

        Assert.True(graphics.MirrorSurface(1, horizontal, vertical));

        Assert.Equal(expected, graphics.SurfacePixels(1)!.Pixels.Where((_, at) => at % 4 == 2));
        Assert.False(graphics.MirrorSurface(2, true, true));   // no surface there
    }

    [Fact]
    public void TheOpsRunAndAnEmptySlotIsPassedOver()
    {
        VirtualMachine vm = Run(["…"],
            (Mirror, [I(9), I(1)]),
            (Seek, [I(9), I(1500)]),
            (ReadMessage, [new Operand(GlobalString, 3), I(0), I(-1), I(15)]),
            (ReadMarked, [new Operand(GlobalString, 4), I(0), I(-1), I(15), I(0), S(0)]));
        Assert.Equal("exit", vm.HaltReason);
    }
}
