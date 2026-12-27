using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Persistence;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;

/// <summary>
/// Where AGE 3.09H, a build of 2003, draws, waits and saves otherwise than 3.37C (docs/engine-re.md, "AGE 3.09H"): the
/// clip rectangles only the plain copy and the blends of three surfaces keep to, the wheel, Auto's times of 0, the
/// settings file's keys, and no record of the messages read.
/// </summary>
public class Age309HRulesTests
{
    private const int Exit = 0x2, Stretch = 0xb, Create = 0xd, Copy = 0x11, SetClip = 0x15, BlendColour = 0x1e,
                      BlendTwo = 0x1f, Fill = 0x20, Mirror = 0x17, Blur = 0x37;
    private const int Red = 0xff0000, Blue = 0x0000ff, White = 0xffffff;
    private const int Width = 8, Height = 6;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3309");

    private static (int, Operand[]) Op(int op, params long[] values)
        => (op, values.Select(value => new Operand(0, value)).ToArray());

    private static (Graphics Graphics, RecordingWaits Host) Run(params (int, Operand[])[] ops)
    {
        var graphics = new Graphics(HeadlessNativesTests.EmptyResources(), new FrameClock(),
                                    new Sys4LogicalCanvas(Width, Height), pictures: EngineBuilds.Age309H.Rules.Gfx.Pictures);
        Script script = ScriptAssembler.Assemble(Table, "DRAW", ops.Append((Exit, [])).ToList(), []);
        var host = new RecordingWaits();
        var vm = new VirtualMachine(script, Table, host, build: EngineBuilds.Age309H, graphics: graphics);
        vm.Run();
        Assert.Equal("exit", vm.HaltReason);
        return (graphics, host);
    }

    private static int[] Row(Graphics graphics, int surface, int y)
        => Enumerable.Range(0, Width).Select(x => Sys3TextPlayer.At(graphics, surface, x, y)).ToArray();

    [Fact]
    public void OnlyTheCopyAndTheBlendsOfThreeKeepToTheClipRectangles()
    {
        var (graphics, host) = Run(
            Op(Create, 60, 4, 4, 0), Op(Fill, 60, 0, 0, 4, 4, Red),
            Op(SetClip, 1, 2, 1, 4, 3),
            Op(Fill, 1, -1, 0, Width + 3, Height, Blue),                       // cut to the whole surface
            Op(Copy, 60, 1, 0, 0, 4, 4, 0, 0, 1),
            Op(Stretch, 60, 1, 0, 0, 2, 1, 0, 5, 4, 1, 1),
            Op(SetClip, 2, 2, 0, 3, 6), Op(BlendTwo, 1, 1, 2, 0, 1, Width, 1, 0, 1, Width, 1, 0));
        Assert.Empty(host.Warnings);
        Assert.Equal(Enumerable.Repeat(Blue, Width), Row(graphics, 1, 0));
        Assert.Equal([Blue, Blue, Red, Red, Blue, Blue, Blue, Blue], Row(graphics, 1, 1));
        Assert.Equal([Red, Red, Red, Red, Blue, Blue, Blue, Blue], Row(graphics, 1, 5));
        Assert.Equal([0, 0, Red, Red, Blue, 0, 0, 0], Row(graphics, 2, 1));
    }

    [Fact]
    public void AStretchedCopyAndAColourBlendAreRefusedAtAnEdge()
    {
        var (graphics, host) = Run(
            Op(Create, 60, 4, 4, 0), Op(Fill, 60, 0, 0, 4, 4, White),
            Op(Stretch, 60, 1, 0, 0, 4, 4, 2, 0, 8, 4, 1),
            Op(BlendColour, 60, 1, 0, 0, 4, 4, 8, 0),
            Op(BlendColour, 60, 1, 1, 0, 4, 4, 8, 0));
        Assert.Equal(2, host.Warnings.Count);
        // The one that fits is 3.37C's MMX blend.
        Assert.Equal([0x7f7f7f, 0x7f7f7f, 0x7f7f7f, 0x7f7f7f, 0, 0, 0, 0], Row(graphics, 1, 3));
    }

    [Fact]
    public void ASurfaceIsTurnedOverInPlace()
    {
        var (graphics, host) = Run(
            Op(Fill, 1, 0, 0, Width, Height, Blue), Op(Fill, 1, 0, 0, 2, 1, Red),
            Op(Mirror, 1, 1), Op(Copy, 1, 2, 0, 0, Width, Height, 0, 0, 1), Op(Mirror, 2, 2));
        Assert.Empty(host.Warnings);
        Assert.Equal([Blue, Blue, Blue, Blue, Blue, Blue, Red, Red], Row(graphics, 1, 0));
        Assert.Equal(Enumerable.Repeat(Blue, Width), Row(graphics, 1, Height - 1));
        Assert.Equal(Enumerable.Repeat(Blue, Width), Row(graphics, 2, 0));
        Assert.Equal([Blue, Blue, Blue, Blue, Blue, Blue, Red, Red], Row(graphics, 2, Height - 1));
        Assert.False(graphics.HoldsPictureSurface(0x20));       // which held the copy

        Assert.Equal(2, Run(Op(Mirror, 60, 1), Op(Mirror, 100, 1)).Host.Warnings.Count);
    }

    // A row of greys 0x10, 0x20 to 0x80, blurred with four samples each: at -4, -2, 0 and 4.
    [Fact]
    public void ABlurTakesTheMeanOfSamplesAlongTheRow()
    {
        (int, Operand[])[] greys = [.. Enumerable.Range(0, Width).Select(x => Op(Fill, 1, x, 0, 1, 1, 0x101010 * (x + 1)))];
        var (graphics, host) = Run([.. greys, Op(Blur, 1, 2, 0, 0, Width, 1, 0, 2, Width, 1, 2)]);
        Assert.Empty(host.Warnings);
        // The fifth: 0x10 + 0x30 + 0x50, and 0x80, the row's last pixel, for the one behind it.
        Assert.Equal(new[] { 32, 40, 48, 60, 68, 80, 92, 104 }.Select(grey => grey * 0x010101), Row(graphics, 2, 2));
        Assert.Equal(new int[Width], Row(graphics, 2, 1));
    }

    [Fact]
    public void WhatABlurDropsIsCarriedOnThroughTheRectangle()
    {
        var (graphics, _) = Run(
            Op(Fill, 1, 0, 0, 1, 2, 0x000001),
            Op(Blur, 1, 2, 0, 0, Width, 2, 0, 0, Width, 2, 2));
        // The sums are 3, 2, 2, 1, 1, 0, 0, 0 in each row; the first row's leave 1 for the second.
        Assert.Equal([0, 1, 0, 1, 0, 0, 0, 0], Row(graphics, 2, 0));
        Assert.Equal([1, 0, 1, 0, 0, 0, 0, 0], Row(graphics, 2, 1));
    }

    [Theory]
    [InlineData(1, 1, 0, 2)]        // the same surface twice
    [InlineData(1, 2, 0, 0)]        // no shift
    [InlineData(1, 2, 0, 1)]        // with which native never ends
    [InlineData(1, 2, 1, 2)]        // past the right edge
    [InlineData(60, 2, 0, 2)]       // nothing to read
    public void ABlurIsRefused(int source, int destination, int x, int shift)
    {
        var (graphics, host) = Run(
            Op(Fill, 1, 0, 0, Width, Height, Red),
            Op(Blur, source, destination, x, 0, Width, Height, 0, 0, Width, Height, shift));
        Assert.Single(host.Warnings);
        Assert.Equal(new int[Width], Row(graphics, 2, 0));
    }

    [Fact]
    public void ItReadsTheWheelAndKeepsATimedSequencesGrid()
    {
        Assert.True(EngineBuilds.Age309H.Rules.Input is { ReadsWheel: true, CatchUpKeepsTime: true, SequencesPollHeldInput: false });
        Assert.True(EngineBuilds.Age337C.Rules.Input is { ReadsWheel: false, CatchUpKeepsTime: false });
    }

    [Fact]
    public void AnAutoTimeOfZeroTurnsThePageAtOnce()
    {
        AutoRules rules = EngineBuilds.Age309H.Rules.Auto;
        Assert.Equal((1L, 1L, 2L, 2000L), (rules.TimedDelay(0), rules.ZeroDelay(0), rules.TimedDelay(2), rules.TimedDelay(2000)));
        Assert.Equal(0, EngineBuilds.Age337C.Rules.Auto.ZeroDelay(0));      // which its timer runs as 100
        Assert.False(rules.ToggleEndsWait);     // and turning Auto on leaves a text wait running
    }

    [Fact]
    public void TheSettingsFileHasTheKeysAndTheOrderOfItsOwn()
    {
        // As native 3.09H wrote a new SYS3REG.INI (2026-12-26).
        Assert.Equal(
            "display: UseDirectDrawEmuration UseWideSurface ScreenMode FullScreenBit; "
            + "sound: Sound Music SE Voice UseDirectSound UseDirectSoundEmuration DirectSoundCooperativeLevel "
            + "Volume0 Volume1 Volume2 Volume3 MusicFadeOnVoicePlaying MusicFadeOnVoicePlayingVolume; "
            + "message: Font RMouseEvent MessageSpeed MesWinAlpha UseAntiFont AutoMessageTime0 AutoMessageTime1; "
            + "system: SaveBMPPath UseMMX EffectSkipOnClick OutErrorLog",
            string.Join("; ", EngineBuilds.Age309H.Rules.Settings.BoundKeys.GroupBy(key => key.Section)
                .Select(section => $"{section.Key}: {string.Join(" ", section.Select(key => key.Key))}")));
    }

    [Fact]
    public void ItKeepsNoRecordOfTheMessagesRead()
    {
        SaveRules saves = EngineBuilds.Age309H.Rules.Saves;
        Assert.Equal(("309H", false, true), (saves.VersionStamp, saves.KeepsReadText, EngineBuilds.Age337C.Rules.Saves.KeepsReadText));

        string root = Directory.CreateTempSubdirectory("ome-309h-").FullName;
        try
        {
            var identity = new NativeSaveIdentity(NativeSaveMagic.S3SD, 1, "幻燐の姫将軍2", 2, 0);
            var store = new DirectoryNativeDatStore(root, identity);
            var profile = new SharedProfile { KeepsReadText = saves.KeepsReadText };
            profile.Save(store, default, 5);
            Assert.Equal(["SAVE.DAT"], Directory.EnumerateFiles(root).Select(Path.GetFileName));
            // A file another build left there is not looked at.
            File.WriteAllBytes(Path.Combine(root, DirectoryNativeDatStore.ReadTextFileName), [1, 2, 3]);
            Assert.Empty(new SharedProfile { KeepsReadText = false }.LoadRecovering(store));
            Assert.NotEmpty(new SharedProfile().LoadRecovering(store));
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }
}
