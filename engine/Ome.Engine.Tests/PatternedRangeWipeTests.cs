using System;
using System.Collections.Generic;
using System.Linq;
using Ome.Engine.Devices;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Xunit;

/// <summary>
/// Op 0x24f's range wipe (docs/engine-re.md, "Patterned retained-range transition opcode 0x24f"): the rectangles
/// native's composite copies each frame, with values recorded from native Kamidori 4.33G, and the frames the graphics
/// native lowers: the two ranges left to the command, the target surface composed, and the command object showing it.
/// </summary>
public class PatternedRangeWipeTests
{
    private static List<PatternedRangeWipeCopy> Copies(int mode, int thickness, long duration, long elapsed,
                                                       FrameRect effect, bool forced = false)
    {
        var copies = new List<PatternedRangeWipeCopy>();
        PatternedRangeWipe.Copies((SurfacePatternTransitionMode)mode, thickness, duration, elapsed, forced, effect,
                                  copies);
        return copies;
    }

    private static readonly FrameRect Screen = new(0, 0, 1024, 576);

    private static PatternedRangeWipeCopy A(int left, int top, int right, int bottom)
        => new(false, new FrameRect(left, top, right, bottom));

    private static PatternedRangeWipeCopy B(int left, int top, int right, int bottom)
        => new(true, new FrameRect(left, top, right, bottom));

    // ---- the geometry, as native Kamidori 4.33G copied it (SC0010's chapter card: 1390 ms over 1024 x 576) ----

    [Theory]
    [InlineData(0, 0)]
    [InlineData(21, 0)]
    [InlineData(22, 16)]
    [InlineData(43, 32)]
    [InlineData(695, 528)]
    [InlineData(1348, 1024)]
    [InlineData(1390, 1056)]   // the last frame: two steps past the far edge
    public void ModeZeroMovesItsEdgeAThicknessAStepOverTwoStepsMoreThanTheExtentHolds(long elapsed, int edge)
    {
        Assert.Equal([A(edge, 0, 1024, 576), B(0, 0, edge, 576)], Copies(0, 16, 1390, elapsed, Screen));
    }

    [Fact]
    public void ModesOneAndThreeAreAStepAheadAndModesTwoAndThreeMoveDown()
    {
        // Native stamped these starts 31, 22 and 1 ms early (its single-precision sum of start and delay).
        Assert.Equal([A(0, 0, 992, 576), B(992, 0, 1024, 576)], Copies(1, 16, 1390, 31, Screen));
        Assert.Equal([A(0, 0, 976, 576), B(976, 0, 1024, 576)], Copies(1, 16, 1390, 43, Screen));
        Assert.Equal([A(0, 9, 1024, 576), B(0, 0, 1024, 9)], Copies(2, 9, 1390, 22, Screen));
        Assert.Equal([A(0, 18, 1024, 576), B(0, 0, 1024, 18)], Copies(2, 9, 1390, 43, Screen));
        Assert.Equal([A(0, 0, 1024, 567), B(0, 567, 1024, 576)], Copies(3, 9, 1390, 1, Screen));
        Assert.Equal([A(0, 0, 1024, 558), B(0, 558, 1024, 576)], Copies(3, 9, 1390, 22, Screen));
    }

    [Fact]
    public void BeforeTheDelayEndsNothingOfRangeBShowsAndACommandWithNoModeCopiesNothing()
    {
        Assert.Equal([A(0, 0, 1024, 576), B(0, 0, 0, 576)], Copies(0, 16, 1390, -10, Screen));
        // Nothing is clamped: range B's rectangle is inverted, which the copy draws nothing of.
        Assert.Equal([A(-64, 0, 1024, 576), B(0, 0, -64, 576)], Copies(0, 16, 1390, -100, Screen));
        Assert.Empty(Copies(-1, 1, 0, 0, Screen));
        Assert.Empty(Copies(12, 16, 1390, 500, Screen));
    }

    [Fact]
    public void AForcedCommandOrOneWithNoDurationShowsRangeBInTheEffectRectangle()
    {
        var effect = new FrameRect(10, 20, 110, 220);
        Assert.Equal([new PatternedRangeWipeCopy(true, effect)], Copies(5, 16, 1390, 3, effect, forced: true));
        Assert.Equal([new PatternedRangeWipeCopy(true, effect)], Copies(9, 16, 0, 0, effect));
    }

    [Theory]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(10)]
    [InlineData(11)]
    public void TheStripModesEndWithRangeBOverTheWholeEffectRectangle(int mode)
    {
        // An effect rectangle off the origin whose extents are no multiple of the thickness.
        var effect = new FrameRect(30, 40, 30 + 100, 40 + 70);
        var shown = new bool[200, 200];
        foreach (PatternedRangeWipeCopy copy in Copies(mode, 16, 1000, 1000, effect))
        {
            FrameRect r = copy.Rect;
            for (int y = Math.Max(r.Top, 0); y < Math.Min(r.Bottom, 200); y++)
                for (int x = Math.Max(r.Left, 0); x < Math.Min(r.Right, 200); x++)
                    shown[x, y] = copy.FromRangeB;
        }
        for (int y = effect.Top; y < effect.Bottom; y++)
            for (int x = effect.Left; x < effect.Right; x++)
                Assert.True(shown[x, y], $"({x},{y})");
    }

    // ---- the graphics native ----

    private static RgbaImage Image(int width, int height, byte value)
    {
        var pixels = new byte[width * height * 4];
        Array.Fill(pixels, value);
        for (int index = 3; index < pixels.Length; index += 4) pixels[index] = 255;
        return new RgbaImage(width, height, pixels);
    }

    // An 8 x 2 screen over a background of 50: object 100 (range B) shows 200, object 101 (range A) shows 10, and
    // object 102 shows surface 6, the wipe's target, over the whole screen.
    private static (Graphics Graphics, FrameClock Clock) Card(int mode, int thickness, long delay, long duration,
                                                             int targetWidth = 8, int commandX = 0)
    {
        var clock = new FrameClock();
        var graphics = new Graphics(null, clock, new Sys4LogicalCanvas(8, 2));
        GfxState gfx = graphics.State;
        graphics.CreateSurface(2, 8, 2);
        graphics.PublishSurfacePixels(2, Image(8, 2, 50));
        graphics.CreateSurface(4, 8, 2);
        graphics.PublishSurfacePixels(4, Image(8, 2, 200));
        graphics.CreateSurface(5, 8, 2);
        graphics.PublishSurfacePixels(5, Image(8, 2, 10));
        gfx.BindDraw(90, 2, 0, 0, 8, 2, 0, 0);
        gfx.BindDraw(100, 4, 0, 0, 8, 2, 0, 0);
        gfx.BindDraw(101, 5, 0, 0, 8, 2, 0, 0);
        graphics.CreateSurface(6, targetWidth, 2, kind: 1);
        graphics.PrepareTransitionTarget(6);
        gfx.QueuePatternedSurfaceTransition(102, 6, 101, 1, 100, 1, mode, thickness, delay, duration);
        gfx.BindDraw(102, 6, 0, 0, targetWidth, 2, commandX, 0);
        return (graphics, clock);
    }

    private static byte[] Reds(Graphics graphics, long nowMs)
    {
        var renderer = new ReferenceRenderer(new Sys4LogicalCanvas(8, 2));
        renderer.Draw(graphics.LowerFrame(nowMs));
        return Enumerable.Range(0, 8).Select(x => renderer.Pixels[x * 4]).ToArray();
    }

    [Fact]
    public void TheFramesShowRangeBBehindTheEdgeAndRangeAAheadOfIt()
    {
        // Mode 0 over 8 pixels in steps of 2: six steps of 100 ms.
        (Graphics graphics, FrameClock clock) = Card(0, 2, 100, 600);
        long start = clock.NowMs;
        Assert.Equal(1, graphics.State.StartForegroundTransitions(start));

        Assert.Equal(new byte[] { 10, 10, 10, 10, 10, 10, 10, 10 }, Reds(graphics, start + 50));    // in the delay
        Assert.Equal(new byte[] { 10, 10, 10, 10, 10, 10, 10, 10 }, Reds(graphics, start + 199));
        Assert.Equal(new byte[] { 200, 200, 10, 10, 10, 10, 10, 10 }, Reds(graphics, start + 200));
        Assert.Equal(new byte[] { 200, 200, 200, 200, 200, 200, 10, 10 }, Reds(graphics, start + 450));
        Assert.Equal(new byte[] { 200, 200, 200, 200, 200, 200, 200, 200 }, Reds(graphics, start + 700));
        // The target surface holds what the command composed.
        Assert.Equal((byte)200, graphics.SurfacePixels(6)!.Pixels[0]);
    }

    [Fact]
    public void TheStripsGrowAPixelAStep()
    {
        // Mode 4, strips of 4 over 8 pixels: three strips, the first before the left edge, and five steps of 100 ms.
        (Graphics graphics, FrameClock clock) = Card(4, 4, 0, 500);
        long start = clock.NowMs;
        graphics.State.StartForegroundTransitions(start);

        Assert.Equal(new byte[] { 10, 10, 10, 10, 10, 10, 10, 10 }, Reds(graphics, start + 50));
        Assert.Equal(new byte[] { 200, 10, 10, 10, 200, 10, 10, 10 }, Reds(graphics, start + 100));
        Assert.Equal(new byte[] { 200, 200, 200, 10, 200, 200, 200, 10 }, Reds(graphics, start + 300));
        Assert.Equal(new byte[] { 200, 200, 200, 200, 200, 200, 200, 200 }, Reds(graphics, start + 400));
    }

    [Fact]
    public void AForcedCommandShowsRangeBAndErasingTheCommandGivesTheRangesBackToTheWalk()
    {
        (Graphics graphics, FrameClock clock) = Card(0, 2, 0, 600);
        GfxState gfx = graphics.State;
        long start = clock.NowMs;
        gfx.StartForegroundTransitions(start);
        Assert.Equal(new byte[] { 200, 200, 10, 10, 10, 10, 10, 10 }, Reds(graphics, start + 100));

        Assert.Equal(1, gfx.CompleteForegroundTransitions(start + 100));
        Assert.Equal(new byte[] { 200, 200, 200, 200, 200, 200, 200, 200 }, Reds(graphics, start + 100));

        // With the command gone, the walk draws the ranges again: object 101 over object 100, under the target's last
        // pixels, which object 102 still shows.
        gfx.EraseRange(102, 1);
        Assert.Equal(new byte[] { 10, 10, 10, 10, 10, 10, 10, 10 }, Reds(graphics, start + 100));
    }

    [Fact]
    public void ACommandWithNoModeHidesBothRangesAndDrawsNothing()
    {
        // A thickness below 1 queues the command with mode -1: native's composite clears the target and copies
        // nothing, and the ranges stay out of the frame's walk.
        (Graphics graphics, FrameClock clock) = Card(0, 0, 0, 600);
        graphics.State.StartForegroundTransitions(clock.NowMs);
        Assert.Equal(new byte[] { 50, 50, 50, 50, 50, 50, 50, 50 }, Reds(graphics, clock.NowMs + 100));
    }

    [Fact]
    public void TheCopiesLandInTheTargetFromTheEffectRectanglesCorner()
    {
        // A 4-pixel target shown at x = 2: the effect rectangle is 2..6 on the screen, and what the captures hold there
        // lands in the target from its own corner, so the command object shows it where it was captured (native
        // Kamidori with a 640-pixel portrait at x = 192: the wipe ran over the portrait's own columns).
        (Graphics graphics, FrameClock clock) = Card(0, 2, 0, 400, targetWidth: 4, commandX: 2);
        long start = clock.NowMs;
        graphics.State.StartForegroundTransitions(start);
        Assert.Equal(new byte[] { 50, 50, 10, 10, 10, 10, 50, 50 }, Reds(graphics, start));
        Assert.Equal(new byte[] { 50, 50, 200, 200, 10, 10, 50, 50 }, Reds(graphics, start + 100));
        Assert.Equal(new byte[] { 50, 50, 200, 200, 200, 200, 50, 50 }, Reds(graphics, start + 400));
    }
}
