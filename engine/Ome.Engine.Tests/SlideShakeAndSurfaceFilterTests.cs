using System;
using System.Collections.Generic;
using System.Linq;
using Ome.Engine.Devices;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Xunit;

/// <summary>
/// The surface effects AGE 4.24J's 蒼海のヴァルキュリア adds to the ones other games run: op 0x2f's spirals and op 0x30's
/// sliding bands (docs/engine-re.md, "The spirals and the slides"), op 0x2a's shake ("The shake"), and ops 0x33 and 0x37
/// ("The grey copy and the blur").
/// </summary>
public class SlideShakeAndSurfaceFilterTests
{
    private const int Source = 0x40, Destination = 0x41;
    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4422");

    private static Operand I(long value) => new(0, value);

    // MSVC rand() from seed 1: 41, 18467, 6334, 26500, 19169, 15724, 11478, 29358, 26962, 24464, ...
    private static CrtRandom SeedOne() => new(1);

    // ---- the spirals ----

    [Fact]
    public void TheSpiralsRunInwardsFromTheTopLeftTileAndFinishWithTheirLastTile()
    {
        CrtRandom random = SeedOne();
        (int, int)[] Tiles(int style) => LegacyTileReveal.Plan(48, 48, 16, 1, style, random).Tiles
                                                         .Select(rect => (rect.Left / 16, rect.Top / 16)).ToArray();

        Assert.Equal([(0, 0), (1, 0), (2, 0), (2, 1), (2, 2), (1, 2), (0, 2), (0, 1), (1, 1)], Tiles(5));
        Assert.Equal([(0, 0), (0, 1), (0, 2), (1, 2), (2, 2), (2, 1), (2, 0), (1, 0), (1, 1)], Tiles(6));
        Assert.Equal(0, random.Draws);
        Assert.Equal(9, LegacyTileReveal.Plan(48, 48, 16, 1, 5, random).FinishPeriods(0));
    }

    [Theory]
    [InlineData(5)]
    [InlineData(6)]
    public void ASpiralCopiesEachTileOfTheScreenOnce(int style)
    {
        LegacyTileReveal plan = LegacyTileReveal.Plan(1024, 576, 32, 1, style, SeedOne());

        Assert.Equal(32 * 18, plan.Tiles.Count);
        Assert.Equal(32 * 18, plan.Tiles.Distinct().Count());
    }

    // ---- the slides ----

    private static FrameRevealBand[] Shown(LegacySlideReveal plan, long periods)
    {
        var bands = new List<FrameRevealBand>();
        plan.Bands(periods, bands);
        return bands.ToArray();
    }

    [Fact]
    public void ASlideStartsABandWhenItsDrawsFindOneInTime()
    {
        // Two rows of 4, 8 wide, 4 pixels a tick. Tick 1 draws 41, row 1. Tick 2 draws 18467, row 1 again, and 6334,
        // row 0, but on its last try, which starts nothing. Tick 3 draws 26500, row 0. Ticks 4 to 6 draw twice each and
        // find no row left; tick 6 finds both in place.
        CrtRandom random = SeedOne();
        LegacySlideReveal plan = LegacySlideReveal.Plan(8, 8, 4, 2, 7, random);

        Assert.Equal(6, plan.FinishPeriods);
        Assert.Equal(10, random.Draws);
        Assert.Empty(Shown(plan, 0));
        Assert.Empty(Shown(plan, 1));                                  // the first copy is 0 pixels in
        Assert.Equal([new FrameRevealBand(new FrameRect(0, 4, 4, 8), -4, 0)], Shown(plan, 2));
        Assert.Equal([new FrameRevealBand(new FrameRect(0, 4, 8, 8), 0, 0)], Shown(plan, 3));
        Assert.Equal([new FrameRevealBand(new FrameRect(0, 4, 8, 8), 0, 0),
                      new FrameRevealBand(new FrameRect(0, 0, 4, 4), -4, 0)], Shown(plan, 4));
    }

    [Theory]
    [InlineData(8, 4, 4, 8, 8, 4, 0)]      // from the right
    [InlineData(9, 4, 0, 8, 4, 0, -4)]     // from the top
    [InlineData(10, 4, 4, 8, 8, 0, 4)]     // from the bottom
    public void TheOtherEdgesMirrorTheFirst(int style, int left, int top, int right, int bottom, int offsetX, int offsetY)
    {
        LegacySlideReveal plan = LegacySlideReveal.Plan(8, 8, 4, 2, style, SeedOne());

        Assert.Equal([new FrameRevealBand(new FrameRect(left, top, right, bottom), offsetX, offsetY)], Shown(plan, 2));
    }

    [Theory]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(11)]
    [InlineData(12)]
    public void EverySlideEndsOnTheWholeSurfaceAndNeverShowsAPixelFromOutsideIt(int style)
    {
        const int width = 32, height = 24;
        LegacySlideReveal plan = LegacySlideReveal.Plan(width, height, 8, 3, style, new CrtRandom(5));
        for (int period = 0; period <= plan.FinishPeriods; period++)
        {
            byte[] target = Numbered(width, height), source = new byte[target.Length];
            LegacyScreenTransitionComposite.RevealTargetOverSource(target, source, width, height, [], Shown(plan, period));
            if (period == plan.FinishPeriods) Assert.Equal(Numbered(width, height), target);
            else if (period == 0) Assert.All(target.Chunk(4), pixel => Assert.Equal(new byte[] { 0, 0, 0, 255 }, pixel));
        }
    }

    // Pixel (x, y) reads x + 1, y + 1, 9.
    private static byte[] Numbered(int width, int height)
    {
        var pixels = new byte[width * height * 4];
        for (int at = 0; at < width * height; at++)
            (pixels[at * 4], pixels[at * 4 + 1], pixels[at * 4 + 2], pixels[at * 4 + 3])
                = ((byte)(at % width + 1), (byte)(at / width + 1), 9, 255);
        return pixels;
    }

    [Fact]
    public void ASlantedBandMovesAPixelARowAndDrawsNothingFromOutsideTheTarget()
    {
        byte[] target = Numbered(6, 4), source = new byte[target.Length];

        LegacyScreenTransitionComposite.RevealTargetOverSource(
            target, source, 6, 4, [], [new FrameRevealBand(new FrameRect(0, 1, 2, 4), 1, 1, 1)]);

        (int, int) At(int x, int y) => (target[(y * 6 + x) * 4], target[(y * 6 + x) * 4 + 1]);
        Assert.Equal((0, 0), At(0, 1));      // its target pixel is at x = -1
        Assert.Equal((1, 1), At(1, 1));
        Assert.Equal((0, 0), At(2, 1));
        Assert.Equal((1, 2), At(1, 2));
        Assert.Equal((2, 2), At(2, 2));
        Assert.Equal((0, 0), At(1, 3));
        Assert.Equal((3, 3), At(3, 3));
    }

    [Fact]
    public void ASlideThatNativeNeverEndsIsNamed()
    {
        Assert.Null(LegacySlideReveal.NeverEnds(1024, 576, 16, 100, 8));
        Assert.Contains("a step of -1", LegacySlideReveal.NeverEnds(1024, 576, 16, -1, 8));
        Assert.Contains("a tile of 576 leaves 1", LegacySlideReveal.NeverEnds(1024, 576, 576, 1, 8));
        // Style 10 counts the rows for its columns.
        Assert.Contains("a tile of 512 leaves 1", LegacySlideReveal.NeverEnds(1024, 576, 512, 1, 10));
        Assert.Null(LegacySlideReveal.NeverEnds(1024, 576, 512, 1, 9));
    }

    // ---- the shake ----

    [Fact]
    public void TheShakeSwingsAsItsCounterRunsDownToThePlace()
    {
        Assert.Equal(27, LegacySurfaceShake.Periods(26));
        Assert.Equal(1, LegacySurfaceShake.Periods(-3));
        Assert.Equal((0, 20), LegacySurfaceShake.At(6, 0, 1));
        Assert.Equal((20, 0), LegacySurfaceShake.At(6, 1, 1));
        Assert.Equal((20, 20), LegacySurfaceShake.At(6, 2, 1));
        Assert.Equal((20, -20), LegacySurfaceShake.At(19, 2, 1));     // across it takes half the swing
        Assert.Equal((0, 5), LegacySurfaceShake.At(6, 0, 6));
        Assert.Equal((0, 0), LegacySurfaceShake.At(6, 0, 7));
        Assert.Equal((0, 0), LegacySurfaceShake.At(6, 0, 99));
        Assert.Equal(new FrameRevealBand(new FrameRect(0, 5, 8, 8), 0, 5), LegacySurfaceShake.Band(8, 8, (0, 5)));
        Assert.Equal(new FrameRevealBand(new FrameRect(0, 0, 3, 8), -5, 0), LegacySurfaceShake.Band(8, 8, (-5, 0)));
    }

    private static RgbaImage Image(int width, int height, byte value)
    {
        var pixels = new byte[width * height * 4];
        Array.Fill(pixels, value);
        for (int index = 3; index < pixels.Length; index += 4) pixels[index] = 255;
        return new RgbaImage(width, height, pixels);
    }

    // A screen whose surface 5 holds a captured frame that is all 200, under a live frame that is all 10.
    private static (Graphics Graphics, FrameClock Clock) SurfaceFiveOverTen(int width, int height)
    {
        var clock = new FrameClock();
        var graphics = new Graphics(null, clock, new Sys4LogicalCanvas(width, height), gameRandom: SeedOne());
        GfxState gfx = graphics.State;
        graphics.CreateSurface(2, width, height);
        graphics.PublishSurfacePixels(2, Image(width, height, 200));
        graphics.CreateSurface(3, width, height);
        graphics.PublishSurfacePixels(3, Image(width, height, 10));
        graphics.CreateSurface(5, width, height);
        gfx.BindDraw(20, 2, 0, 0, width, height, 0, 0);
        gfx.SelectRenderTarget(5);
        graphics.PresentFrame();
        gfx.SelectRenderTarget(-1);
        gfx.BindDraw(30, 3, 0, 0, width, height, 0, 0);
        return (graphics, clock);
    }

    [Fact]
    public void TheShakesFramesShowTheSurfaceMovedOverBlack()
    {
        // 4 x 24, up and down from a count of 1: 5 pixels down, then in its place, which ends it.
        (Graphics graphics, FrameClock clock) = SurfaceFiveOverTen(4, 24);
        var renderer = new ReferenceRenderer(new Sys4LogicalCanvas(4, 24));
        byte Red(int y) => renderer.Pixels[y * 4 * 4];

        ScreenTransitionStart start = graphics.StartSurfaceShake(new SurfaceShakeRequest(5, 100, 1, 0), false);
        Assert.Equal(200, start.DurationMs);
        Assert.Equal(new byte[] { 0, 0, 0, 255 }, graphics.SurfacePixels(0x20)!.Pixels[..4]);

        renderer.Draw(graphics.LowerFrame(clock.NowMs + 50));
        Assert.Equal(10, Red(0));                                       // the frame that was there, until the first period
        renderer.Draw(graphics.LowerFrame(clock.NowMs + 150));
        Assert.Equal([0, 0, 200, 200], new[] { Red(0), Red(4), Red(5), Red(23) });
        Assert.False(graphics.ScreenTransitionDue(clock.NowMs + 199));
        Assert.True(graphics.ScreenTransitionDue(clock.NowMs + 200));

        Assert.True(graphics.SkipScreenTransition());
        Assert.True(graphics.ScreenTransitionDue(clock.NowMs));
    }

    [Fact]
    public void TheSlidesFramesShowTheBandsOverTheFrameAndASkipEndsThem()
    {
        (Graphics graphics, FrameClock clock) = SurfaceFiveOverTen(8, 8);
        var renderer = new ReferenceRenderer(new Sys4LogicalCanvas(8, 8));

        ScreenTransitionStart start = graphics.StartSurfaceTileReveal(new SurfaceTileTransitionRequest(5, 100, 4, 2, 7), false);
        Assert.Equal(600, start.DurationMs);
        renderer.Draw(graphics.LowerFrame(clock.NowMs + 250));
        Assert.Equal([10, 200, 10], new[] { (0, 0), (3, 4), (4, 4) }.Select(p => (int)renderer.Pixels[(p.Item2 * 8 + p.Item1) * 4]));

        Assert.True(graphics.SkipScreenTransition());
        Assert.True(graphics.ScreenTransitionDue(clock.NowMs));
    }

    // ---- op 0x32's clip ----

    [Fact]
    public void AScaledCopyLosesTheSamePartOfBothRectangles()
    {
        // DEBUGADV2's: 190 rows into 800, of which the surface holds 576. 224 x 0.2375 = 53.2 rows go.
        Assert.Equal((60, 137, 0, 576), Graphics.ClipScaledAxis(60, 190, 576, 0, 800, 576));
        // 10 of 40 columns before the destination's edge take 5 of 20; 6 past the source's end take 12 of the rest.
        Assert.Equal((5, 9, 0, 18), Graphics.ClipScaledAxis(0, 20, 14, -10, 40, 100));
    }

    // ---- the grey copy and the blur ----

    private static Graphics WithSource(params (int R, int G, int B, int A)[] row) => WithSource(0, row);

    private static Graphics WithSource(long kind, params (int R, int G, int B, int A)[] row)
    {
        var graphics = new Graphics(null, new FrameClock(), new Sys4LogicalCanvas(1024, 576));
        graphics.CreateSurface(Source, row.Length, 1, kind);
        byte[] pixels = graphics.SurfacePixels(Source)!.Pixels;
        for (int x = 0; x < row.Length; x++)
            (pixels[x * 4], pixels[x * 4 + 1], pixels[x * 4 + 2], pixels[x * 4 + 3])
                = ((byte)row[x].R, (byte)row[x].G, (byte)row[x].B, (byte)row[x].A);
        return graphics;
    }

    private static (int R, int G, int B, int A)[] Row(Graphics graphics, int slot)
        => graphics.SurfacePixels(slot)!.Pixels.Chunk(4).Select(p => ((int)p[0], (int)p[1], (int)p[2], (int)p[3])).ToArray();

    [Fact]
    public void TheGreyCopyTakesTheLuminanceAndTheSourcesAlpha()
    {
        Graphics graphics = WithSource((200, 0, 0, 100), (0, 200, 0, 0), (0, 0, 200, 255), (1, 2, 3, 4));
        graphics.CreateSurface(Destination, 3, 1);

        // Cut to both surfaces: column 0 is left alone and there is no column 3.
        Assert.Null(graphics.GraySurfaceRect(new SurfaceGrayCopy(Source, Destination, 1, -5, 90, 90)));
        Assert.Equal([(0, 0, 0, 0), (117, 117, 117, 0), (22, 22, 22, 255)], Row(graphics, Destination));

        graphics = WithSource(1, (200, 0, 0, 100));
        graphics.CreateSurface(Destination, 1, 1);
        Assert.Null(graphics.GraySurfaceRect(new SurfaceGrayCopy(Source, Destination, 0, 0, 1, 1)));
        Assert.Equal([(59, 59, 59, 255)], Row(graphics, Destination));

        Assert.Equal("関数：MonoToneTexture エラー：処理対象のテクスチャが作成されていません． TEXTURE=80",
                     graphics.GraySurfaceRect(new SurfaceGrayCopy(Source, 0x50, 0, 0, 1, 1)));
    }

    private static SurfaceBlurCopy Blur(int width, int radius, int source = Source, int destination = Destination)
        => new(source, destination, 0, 0, width, 1, 0, 0, width, 1, radius);

    [Fact]
    public void TheBlurAveragesARowWithItsPixelCountedThreeTimes()
    {
        Graphics graphics = WithSource((100, 0, 0, 255), (0, 50, 0, 255), (0, 0, 250, 0), (0, 0, 10, 255));
        graphics.CreateSurface(Destination, 4, 1);

        Assert.Equal(SurfaceBlurOutcome.Copied, graphics.BlurSurfaceRect(Blur(4, 1)).Outcome);

        // Fifths; the column past an edge is the edge's, and the pixel of alpha 0 counts as black.
        Assert.Equal([(80, 10, 0, 255), (20, 30, 0, 204), (0, 10, 2, 102), (0, 0, 8, 204)], Row(graphics, Destination));

        // A render target keeps the colour of alpha 0, and the averaged alpha is written to it.
        graphics.CreateSurface(Destination, 4, 1, 1);
        Assert.Equal(SurfaceBlurOutcome.Copied, graphics.BlurSurfaceRect(Blur(4, 1)).Outcome);
        Assert.Equal((0, 10, 152, 102), Row(graphics, Destination)[2]);
    }

    [Fact]
    public void TheBlursRefusalsTraceAndWhatNativeCannotRunIsNamed()
    {
        Graphics graphics = WithSource((1, 2, 3, 4), (1, 2, 3, 4));
        graphics.CreateSurface(Destination, 4, 1);
        void Refused(SurfaceBlurCopy copy, string trace)
            => Assert.Equal(new SurfaceBlurResult(SurfaceBlurOutcome.Refused, "関数：BlurTexture エラー：" + trace),
                            graphics.BlurSurfaceRect(copy));

        Refused(Blur(2, 1, source: 0x50), "転送元のテクスチャが作成されていません． TEXTURE=80");
        Refused(Blur(2, 1, destination: 0x50), "転送先のテクスチャが作成されていません． TEXTURE=80");
        Refused(Blur(2, 0, destination: Source), "転送先と転送元が同じですtexture = 64");
        Refused(Blur(2, 0), "dotの指定が不正ですdot = 0");
        Refused(Blur(3, 1), "転送元の座標が不正です (0,0)-(3,1)");
        Assert.Equal(SurfaceBlurOutcome.DividesByZero, graphics.BlurSurfaceRect(Blur(2, -1)).Outcome);
        Assert.Equal(SurfaceBlurOutcome.ReadsPastSource, graphics.BlurSurfaceRect(
            new SurfaceBlurCopy(Source, Destination, 0, 0, 2, 1, 0, 0, 4, 1, 1)).Outcome);
    }

    // ---- the handlers ----

    private static (VirtualMachine Vm, RecordingWaits Host) Run(bool fastForward, params (string Op, long[] Operands)[] ops)
        => Run(fastForward, new Graphics(null, new FrameClock(), new Sys4LogicalCanvas(1024, 576)), ops);

    private static (VirtualMachine Vm, RecordingWaits Host) Run(bool fastForward, Graphics graphics,
                                                                params (string Op, long[] Operands)[] ops)
    {
        var instructions = ops.Select(op => (Table.ByLabel(op.Op)!.Value, op.Operands.Select(I).ToArray())).ToList();
        instructions.Add((0x2, Array.Empty<Operand>()));
        var host = new RecordingWaits();
        var vm = new VirtualMachine(ScriptAssembler.Assemble(Table, "EFFECTS.BIN", instructions, []), Table, host,
                                    build: EngineBuilds.Age424J,
                                    skipAndAuto: fastForward ? TestSkipAndAuto.HoldingFastForward() : null,
                                    graphics: graphics);
        vm.Run();
        return (vm, host);
    }

    [Fact]
    public void TheHandlersPassTheirStylesAndTraceAKindTheyDoNotHave()
    {
        (VirtualMachine vm, RecordingWaits host) = Run(false,
            ("u004195A0", [2, 10, 32, 1]), ("u00419670", [2, 10, 16, 100, 1]), ("u00418E60", [2, 3, 780, 0]),
            ("u004195A0", [2, 10, 32, 2]), ("u00419670", [2, 10, 16, 100, 6]), ("u00418E60", [2, 3, 780, 3]));

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal([new SurfaceTileTransitionRequest(2, 10, 32, 1, 6), new SurfaceTileTransitionRequest(2, 10, 16, 100, 8)],
                     host.SurfaceTileTransitions);
        Assert.Equal([(new SurfaceShakeRequest(2, 3, 780, 0), false)], host.SurfaceShakes);
        Assert.Collection(host.Warnings,
            warning => Assert.Contains("「関数：ComEfLp エラー：Typeは0から1の間にしてください」", warning),
            warning => Assert.Contains("「関数：ComEfRL エラー：Typeは0から5の間にしてください」", warning),
            warning => Assert.Contains("「関数：ComEfSk エラー：Typeは0から2の間にしてください」", warning));
    }

    [Fact]
    public void UnderFastForwardTheyFinishAtOnce()
    {
        (VirtualMachine vm, RecordingWaits host) = Run(true,
            ("u004195A0", [2, 10, 32, 1]), ("u00419670", [2, 10, 16, -1, 1]), ("u00418E60", [2, 3, 780, 0]));

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal([true, true], host.SurfaceTileForceEndpoints);
        Assert.True(Assert.Single(host.SurfaceShakes).ForceEndpoint);
    }

    [Theory]
    [InlineData("u00419670", new long[] { 2, 10, 16, -1, 1 }, "a step of -1")]
    [InlineData("u00419670", new long[] { 2, 10, 576, 1, 0 }, "a tile of 576 leaves 1")]
    [InlineData("u004195A0", new long[] { 2, 10, -16, 0 }, "a tile of -16")]
    public void WhatNativeCannotRunHalts(string op, long[] operands, string reason)
    {
        (VirtualMachine vm, RecordingWaits host) = Run(false, (op, operands));

        Assert.StartsWith("tile-transition-unrunnable: EFFECTS.BIN@0x0 ", vm.HaltReason);
        Assert.Contains(reason, vm.HaltReason);
        Assert.Empty(host.SurfaceTileTransitions);
    }

    [Fact]
    public void TheSurfaceOpsAddEachExtentToItsOriginAndReportARefusal()
    {
        Graphics graphics = WithSource((100, 0, 0, 255), (0, 100, 0, 255), (0, 0, 100, 255));
        graphics.CreateSurface(Destination, 3, 1);

        (VirtualMachine vm, RecordingWaits host) = Run(false, graphics,
            ("u00419900", [Source, Destination, 1, 0, 1, 1]), ("u00419C90", [Source, 0x50, 0, 0, 3, 1, 0, 0, 3, 1, 1]));
        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal([(0, 0, 0, 0), (58, 58, 58, 255), (0, 0, 0, 0)], Row(graphics, Destination));
        Assert.Contains("「関数：BlurTexture エラー：転送先のテクスチャが作成されていません． TEXTURE=80」", Assert.Single(host.Warnings));

        (vm, _) = Run(false, graphics, ("u00419C90", [Source, Destination, 1, 0, 2, 1, 1, 0, 2, 1, 1]));
        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal((0, 80, 20, 255), Row(graphics, Destination)[1]);

        (vm, _) = Run(false, graphics, ("u00419C90", [Source, Destination, 0, 0, 3, 1, 0, 0, 3, 1, -1]));
        Assert.StartsWith("blur-radius-negative: EFFECTS.BIN@0x0 ", vm.HaltReason);
    }
}
