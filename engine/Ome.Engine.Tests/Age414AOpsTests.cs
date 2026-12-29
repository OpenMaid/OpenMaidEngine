using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Persistence;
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

    /// <summary>The bytes around the pixels of a native SAVE01.STH and CG000000.BMP (2026-12-28).</summary>
    [Fact]
    public void ItsBmpsAreTheOnesD3dxWrites()
    {
        Assert.Equal(SaveBmpFormat.D3dx32, EngineBuilds.Age414A.Rules.Saves.BmpFormat);
        var image = new RgbaImage(1, 2, [1, 2, 3, 255, 4, 5, 6, 128]);
        byte[] expected =
        [
            (byte)'B', (byte)'M', 64, 0, 0, 0, 0, 0, 0, 0, 54, 0, 0, 0,
            40, 0, 0, 0, 1, 0, 0, 0, 2, 0, 0, 0, 1, 0, 32, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            0x12, 0x0b, 0, 0, 0x12, 0x0b, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
            6, 5, 4, 128, 3, 2, 1, 255, 0, 0,
        ];
        byte[] file = NumberedThumbnailCodec.Encode(image, SaveBmpFormat.D3dx32);
        Assert.Equal(expected, file);
        Assert.Equal(image.Pixels, NumberedThumbnailCodec.Decode(file).Pixels);

        string root = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(root);
        try
        {
            string? path = new ScreenshotBmpStore(() => root, format: SaveBmpFormat.D3dx32).Save(image, "");
            byte[] shot = File.ReadAllBytes(path!);
            Assert.Equal([6, 5, 4, 0, 3, 2, 1, 0, 0, 0], shot[54..]);   // the back buffer has no alpha
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    /// <summary>A native 蒼海の皇女たち exit's file (2026-12-28, the driver's sandbox).</summary>
    [Fact]
    public void ItsSettingsFileHasTheKeysNativeWrites()
    {
        string root = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(root);
        try
        {
            string path = Path.Combine(root, Sys4RegIniStore.FileName);
            var startup = Sys4StartupSettings.FromPairs([
                new("FONT", "ＭＳ 明朝"), new("ENABLEANTIFONT", "1"), new("FULLSCREENBIT", "32"), new("NOSETMUSIC", "3")]);
            Sys4RegIniStore store = Sys4RegIniStore.ForPath(startup, path, EngineBuilds.Age414A.Rules.Settings);
            store.SaveInt("display", "ScreenMode", 1);
            store.SaveInt("sound", "Volume0", 0);
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            string[] nativeLines =
            [
                "[display]", "UseDirectDrawEmuration=0", "UseWideSurface=0", "ScreenMode=1", "FullScreenBit=32",
                "UseIVideoWindow=1", "DeviceType=0", "VertexProcessing=0", "PresentInterval=0",
                "[sound]", "Sound=1", "Music=2", "SE=1", "Voice=1", "Movie=1", "UseDirectSound=1",
                "UseDirectSoundEmuration=1", "DirectSoundCooperativeLevel=1",
                "Volume0=0", "Volume1=-1", "Volume2=-1", "Volume3=-1", "Volume4=-1",
                "MusicFadeOnVoicePlaying=1", "MusicFadeOnVoicePlayingVolume=50",
                "[message]", "Font=ＭＳ 明朝", "RMouseEvent=0", "MessageSpeed=5", "MesWinAlpha=8", "UseAntiFont=1",
                "AutoMessageTime0=500", "AutoMessageTime1=2000", "ReadTextSkip=0",
                "[system]", "SaveBMPPath=", "UseMMX=1", "EffectSkipOnClick=0", "OutErrorLog=0",
            ];
            Assert.Equal(string.Join("\r\n", nativeLines) + "\r\n", File.ReadAllText(path, Encoding.GetEncoding(932)));
        }
        finally { Directory.Delete(root, recursive: true); }
    }

    private static VirtualMachine Run(string[] strings, params (int, Operand[])[] instructions)
        => Run(strings, EngineBuilds.Age414A, instructions);

    private static VirtualMachine Run(string[] strings, EngineBuild build, (int, Operand[])[] instructions)
    {
        var ops = new List<(int, Operand[])>(instructions) { (Exit, []) };
        OpcodeTable table = build.AbiId == "SYS4413" ? Table : OpcodeTableJson.Load(Paths.OpcodesJson, build.AbiId);
        var vm = new VirtualMachine(ScriptAssembler.Assemble(table, "AGE414A", ops, strings), table, new RecordingWaits(),
                                    build: build);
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

    /// <summary>Its op 0x23b erases nothing: the ones of a three-digit number stay under a one-digit number. 4.15D's
    /// erases the capacity first.</summary>
    [Fact]
    public void AShorterNumberLeavesTheLastDigitsOfTheOneBefore()
    {
        (int, Operand[])[] numbers =
        [
            (0x13a, [I(2), I(7), I(0), I(0), I(10), I(12)]),
            (0x23b, [I(200), I(2), I(999), I(5), I(6), I(3), I(4)]),
            (0x23b, [I(200), I(2), I(7), I(5), I(6), I(3), I(4)]),
        ];
        Assert.Equal([200L, 201, 202], Drawn(EngineBuilds.Age414A));
        Assert.Equal([200L], Drawn(EngineBuilds.Age415D));

        IEnumerable<long> Drawn(EngineBuild build)
        {
            VirtualMachine vm = Run([], build, numbers);
            return Enumerable.Range(200, 3).Select(handle => (long)handle).Where(handle => vm.Gfx.QuerySlot(handle) == 7);
        }
    }

    [Fact]
    public void ItBindsNoTextureBitAndNoPixelShader()
    {
        Assert.Equal(["TextureBit", "PixelShader"],
                     EngineBuilds.Age415D.Rules.Settings.BoundKeys.Except(EngineBuilds.Age414A.Rules.Settings.BoundKeys)
                         .Select(key => key.Key));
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
