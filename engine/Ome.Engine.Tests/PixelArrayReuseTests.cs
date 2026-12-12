using Ome.Engine.Devices;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Xunit;

/// <summary>
/// The graphics and movie natives use a large pixel array again only once nothing can read the image it was under
/// (memory check notes §2.9): an image handed to a frame, a capture or a transition never changes under its holder.
/// The pool is a checked one here, so an array that went back shows its poison to anything that still reads it.
/// </summary>
public class PixelArrayReuseTests
{
    // Surfaces large enough for the pool: 160 x 140 x 4 = 89,600 bytes.
    private const int W = 160, H = 140;
    private static readonly Sys4LogicalCanvas Canvas = new(W, H);

    private static (Graphics Graphics, FrameClock Clock, PixelArrayPool Pool) NewGraphics()
    {
        var clock = new FrameClock();
        var pool = new PixelArrayPool(@checked: true);
        return (new Graphics(HeadlessNativesTests.EmptyResources(), clock, Canvas, pixelArrays: pool), clock, pool);
    }

    private static byte[] Pixel(RgbaImage image, int x, int y)
        => image.Pixels.AsSpan((y * image.Width + x) * 4, 4).ToArray();

    private static void Fill(Graphics graphics, int slot, int rgb)
        => graphics.FillSurfaceRect(new SurfaceRectFill(slot, 0, 0, W, H, 255, rgb));

    [Fact]
    public void AShownImageKeepsItsPixelsWhileItsFrameIsValidAndItsArrayIsUsedAgainAfter()
    {
        var (graphics, clock, pool) = NewGraphics();
        graphics.CreateSurface(1, W, H);
        Fill(graphics, 1, 0xff0000);
        graphics.DrawTexture(0x10, 1, 0, 0, W, H, 0, 0);
        FrameDescription first = graphics.LowerFrame(clock.NowMs);
        RgbaImage shown = Assert.Single(first.Items).Pixels!;

        Fill(graphics, 1, 0x00ff00);   // the frame's image is copied, and the surface lets it go
        Assert.NotSame(shown, graphics.ReadSurfacePixels(1));
        Assert.Equal([255, 0, 0, 255], Pixel(shown, 3, 2));

        // The first description is valid until the call after next, so the image it holds is too.
        FrameDescription second = graphics.LowerFrame(clock.NowMs);
        Assert.NotSame(first, second);
        Assert.Equal([255, 0, 0, 255], Pixel(shown, 3, 2));
        Assert.Equal(0, pool.Use.Returns);

        // The call after next uses the first description again: nothing reads the image now, and its array goes back.
        Assert.Same(first, graphics.LowerFrame(clock.NowMs));
        Assert.Equal(1, pool.Use.Returns);

        // The next surface of that size is made in it, under a new image, cleared as a new array is.
        byte[] array = shown.Pixels;
        graphics.CreateSurface(2, W, H);
        RgbaImage next = graphics.ReadSurfacePixels(2)!;
        Assert.Same(array, next.Pixels);
        Assert.NotSame(shown, next);
        Assert.All(next.Pixels, value => Assert.Equal(0, value));
        Assert.Equal(1, pool.Use.Hits);
    }

    [Fact]
    public void AWriteBeforeAnyFrameLetsNothingGo()
    {
        var (graphics, clock, pool) = NewGraphics();
        graphics.CreateSurface(1, W, H);
        Fill(graphics, 1, 0xff0000);
        Fill(graphics, 1, 0x0000ff);   // in place: the surface still has the image it was created with
        graphics.LowerFrame(clock.NowMs);
        graphics.LowerFrame(clock.NowMs);

        Assert.Equal(0, pool.Use.Returns);
    }

    [Fact]
    public void AReleasedSurfacesArrayGoesBackAtTheNextLowering()
    {
        var (graphics, clock, pool) = NewGraphics();
        graphics.CreateSurface(1, W, H);
        byte[] array = graphics.ReadSurfacePixels(1)!.Pixels;

        graphics.ReleaseSurface(1);
        Assert.Equal(0, pool.Use.Returns);   // not inside the op
        graphics.LowerFrame(clock.NowMs);

        Assert.Equal(1, pool.Use.Returns);
        graphics.CreateSurface(3, W, H);
        Assert.Same(array, graphics.ReadSurfacePixels(3)!.Pixels);
    }

    [Fact]
    public void AnImageACallerWasGivenIsNeverUsedAgain()
    {
        var (graphics, clock, pool) = NewGraphics();
        graphics.CreateSurface(1, W, H);
        Fill(graphics, 1, 0xff0000);
        RgbaImage held = graphics.SurfacePixels(1)!;   // the caller may keep it

        graphics.ReleaseSurface(1);
        for (int lowering = 0; lowering < 4; lowering++) graphics.LowerFrame(clock.NowMs);

        Assert.Equal(0, pool.Use.Returns);
        Assert.Equal([255, 0, 0, 255], Pixel(held, 0, 0));
    }

    [Fact]
    public void AnImageACallerWasGivenStaysTheirsThroughALaterWriteInPlace()
    {
        var (graphics, clock, pool) = NewGraphics();
        graphics.CreateSurface(1, W, H);
        RgbaImage held = graphics.SurfacePixels(1)!;   // the caller may keep it, and no frame was handed it
        Fill(graphics, 1, 0xff0000);                   // so the write is in place, and stores the same image again
        Assert.Same(held, graphics.ReadSurfacePixels(1));

        graphics.ReleaseSurface(1);
        for (int lowering = 0; lowering < 4; lowering++) graphics.LowerFrame(clock.NowMs);

        Assert.Equal(0, pool.Use.Returns);
        Assert.Equal([255, 0, 0, 255], Pixel(held, 0, 0));
    }

    [Fact]
    public void AnImageTakenAwayOrResolvedOutsideALoweringIsNeverUsedAgain()
    {
        var (graphics, clock, pool) = NewGraphics();
        graphics.CreateSurface(1, W, H);
        graphics.CreateSurface(2, W, H);
        RgbaImage taken = graphics.TakeSurfacePixels(1)!;
        RgbaImage resolved = graphics.ResolveSurfaceTexture(2, 0)!.Value.Image;

        graphics.ReleaseSurface(1);
        graphics.ReleaseSurface(2);
        for (int lowering = 0; lowering < 4; lowering++) graphics.LowerFrame(clock.NowMs);

        Assert.Equal(0, pool.Use.Returns);
        Assert.All(taken.Pixels, value => Assert.Equal(0, value));
        Assert.All(resolved.Pixels, value => Assert.Equal(0, value));
    }

    [Fact]
    public void AnImageATransitionKeepsIsNeverUsedAgain()
    {
        var (graphics, clock, pool) = NewGraphics();
        graphics.CreateSurface(1, W, H);
        Fill(graphics, 1, 0xff0000);
        // A fade of the surface: the transition draws the surface's image for as long as it runs.
        graphics.StartSurfaceBlackFade(1, 100, SurfaceBlackFadeDirection.ToBlack, forceEndpoint: false);
        FrameDescription frame = graphics.LowerFrame(clock.NowMs);
        RgbaImage fading = frame.ScreenTransition!.Source.Concat(frame.ScreenTransition.Target)
            .Single(item => item.Pixels != null).Pixels!;

        Fill(graphics, 1, 0x00ff00);   // the surface moves on to a copy
        for (int lowering = 0; lowering < 4; lowering++) graphics.LowerFrame(clock.NowMs);

        Assert.Equal(0, pool.Use.Returns);
        Assert.Equal([255, 0, 0, 255], Pixel(fading, 0, 0));
    }

    [Fact]
    public void ARenderTargetsPublicationsUseTheirArraysAgain()
    {
        var (graphics, clock, pool) = NewGraphics();
        GfxState gfx = graphics.State;
        graphics.CreateSurface(2, W, H);
        Fill(graphics, 2, 0x112233);
        gfx.BindDraw(10, 2, 0, 0, W, H, 0, 0);
        graphics.CreateSurface(5, W, H);
        gfx.SelectRenderTarget(5);

        // Each publication draws into a copy of the target's image and lets the earlier image go. The target is shown
        // by no frame here, so each array is back at the next lowering.
        graphics.PresentFrame();
        RgbaImage published = graphics.ReadSurfacePixels(5)!;
        byte[] publishedPixels = published.Pixels.ToArray();
        graphics.LowerFrame(clock.NowMs);
        long returnsAfterOne = pool.Use.Returns;
        graphics.PresentFrame();
        graphics.LowerFrame(clock.NowMs);
        graphics.PresentFrame();
        graphics.LowerFrame(clock.NowMs);

        Assert.True(returnsAfterOne >= 1);
        Assert.True(pool.Use.Returns >= 3);
        Assert.True(pool.Use.Hits >= 2);
        // The publication's picture is the same, whichever array holds it.
        Assert.Equal(publishedPixels, graphics.ReadSurfacePixels(5)!.Pixels);
        Assert.Equal([0x11, 0x22, 0x33, 255], graphics.PixelAt(5, 7, 7));
    }

    [Fact]
    public void ARangeDrawnIntoAnImageLeavesTheSurfacesItReadTheirOwn()
    {
        var (graphics, clock, pool) = NewGraphics();
        GfxState gfx = graphics.State;
        graphics.CreateSurface(2, W, H);
        Fill(graphics, 2, 0x112233);
        gfx.BindDraw(10, 2, 0, 0, W, H, 0, 0);
        var destination = new RgbaImage(W, H, new byte[W * H * 4]);

        // The draw reads surface 2's image and keeps nothing of it.
        Assert.Equal(1, graphics.DrawObjectRange(destination, gfx.SnapshotVisibleObjects(), 10, 1));
        graphics.ReleaseSurface(2);
        graphics.LowerFrame(clock.NowMs);

        Assert.Equal(1, pool.Use.Returns);
        Assert.Equal([0x11, 0x22, 0x33, 255], Pixel(destination, 5, 5));
    }

    // ---- movie frames ----

    private static RgbaImage MovieFrame(byte value)
    {
        var pixels = new byte[W * H * 4];
        Array.Fill(pixels, value);
        return new RgbaImage(W, H, pixels);
    }

    [Fact]
    public void AMovieFrameItsDecoderHandedOverIsUsedAgainOnceNoFrameShowsIt()
    {
        var decoder = new FakeMovieDecoder { StopTimeMs = 1000, HandsOverFrames = true };
        var rig = new MovieRig(_ => decoder, pixelArrays: new PixelArrayPool(@checked: true));
        PixelArrayPool pool = rig.Graphics.PixelArrays;
        var clock = new FrameClock();
        rig.Graphics.CreateSurface(9, W, H);
        rig.Graphics.DrawTexture(0x10, 9, 0, 0, W, H, 0, 0);
        rig.Movies.PlayToSurface("BTL", 0x2be3, 9, 2, 0);
        RgbaImage one = MovieFrame(1), two = MovieFrame(2), three = MovieFrame(3);

        decoder.Frame = one;
        rig.ServiceFrame();
        RgbaImage shown = Assert.Single(rig.Graphics.LowerFrame(clock.NowMs).Items).Pixels!;   // lowering 1
        Assert.Same(one, shown);
        long returnsBefore = pool.Use.Returns;

        decoder.Frame = two;
        rig.ServiceFrame();                        // the playback's newest frame is the second; the first is let go
        rig.Graphics.LowerFrame(clock.NowMs);      // lowering 2: the first frame's description may still be drawn
        Assert.Equal(returnsBefore, pool.Use.Returns);
        Assert.All(one.Pixels, value => Assert.Equal(1, value));

        decoder.Frame = three;
        rig.ServiceFrame();
        rig.Graphics.LowerFrame(clock.NowMs);      // lowering 3 uses the first description again
        Assert.Equal(returnsBefore + 1, pool.Use.Returns);
        Assert.All(two.Pixels, value => Assert.Equal(2, value));   // the second frame is still its own
    }

    [Fact]
    public void AMovieFrameItsDecoderKeepsIsNeverUsedAgain()
    {
        var decoder = new FakeMovieDecoder { StopTimeMs = 1000 };   // keeps its frames, as far as the engine knows
        var rig = new MovieRig(_ => decoder, pixelArrays: new PixelArrayPool(@checked: true));
        PixelArrayPool pool = rig.Graphics.PixelArrays;
        var clock = new FrameClock();
        rig.Graphics.CreateSurface(9, W, H);
        rig.Graphics.DrawTexture(0x10, 9, 0, 0, W, H, 0, 0);
        rig.Movies.PlayToSurface("BTL", 0x2be3, 9, 2, 0);
        long returnsBefore = pool.Use.Returns;
        RgbaImage one = MovieFrame(1);

        decoder.Frame = one;
        rig.ServiceFrame();
        rig.Graphics.LowerFrame(clock.NowMs);
        decoder.Frame = MovieFrame(2);
        rig.ServiceFrame();
        for (int lowering = 0; lowering < 4; lowering++) rig.Graphics.LowerFrame(clock.NowMs);

        Assert.Equal(returnsBefore, pool.Use.Returns);
        Assert.All(one.Pixels, value => Assert.Equal(1, value));
    }

    [Fact]
    public void AMoviesLastFrameStaysItsSurfacesPictureAfterTheMovieEnds()
    {
        // Flags 2: the surface keeps what the movie drew last. The frame passes from the playback to the surface, and
        // its array goes back only when the surface lets it go and no frame shows it.
        var decoder = new FakeMovieDecoder { StopTimeMs = 1000, HandsOverFrames = true };
        var rig = new MovieRig(_ => decoder, pixelArrays: new PixelArrayPool(@checked: true));
        PixelArrayPool pool = rig.Graphics.PixelArrays;
        var clock = new FrameClock();
        rig.Graphics.CreateSurface(9, W, H);
        rig.Graphics.DrawTexture(0x10, 9, 0, 0, W, H, 0, 0);
        rig.Movies.PlayToSurface("BTL", 0x2be3, 9, 2, 0);
        RgbaImage last = MovieFrame(7);
        decoder.Frame = last;
        rig.ServiceFrame();
        decoder.IsCompleted = true;
        rig.ServiceFrame();
        Assert.False(rig.Movies.IsSurfaceActive(9));
        long returnsBefore = pool.Use.Returns;

        for (int lowering = 0; lowering < 4; lowering++)
            Assert.Same(last, Assert.Single(rig.Graphics.LowerFrame(clock.NowMs).Items).Pixels);
        Assert.Equal(returnsBefore, pool.Use.Returns);
        Assert.All(last.Pixels, value => Assert.Equal(7, value));

        rig.Graphics.ReleaseSurface(9);
        rig.Graphics.LowerFrame(clock.NowMs);
        Assert.Equal(returnsBefore, pool.Use.Returns);   // the frame before this one showed it
        rig.Graphics.LowerFrame(clock.NowMs);
        Assert.Equal(returnsBefore + 1, pool.Use.Returns);
    }

    [Fact]
    public void AMaskMoviesFrameGoesBackOnceItsGreenIsReadAndItsCaptureIsTheSurfacesOwn()
    {
        var decoder = new FakeMovieDecoder { StopTimeMs = 1000, HandsOverFrames = true };
        var rig = new MovieRig(_ => decoder, pixelArrays: new PixelArrayPool(@checked: true));
        PixelArrayPool pool = rig.Graphics.PixelArrays;
        var clock = new FrameClock();
        rig.Graphics.CreateSurface(45, W, H);
        rig.Graphics.DrawTexture(0x10, 45, 0, 0, W, H, 0, 0);
        var request = new MovieMaskTransitionRequest(11, 45, 10, 1, 0, 0, W, H, 0, 0x325e, 0, 1000);
        rig.Movies.PlayMaskTransition("SC0000", request);
        long returnsBefore = pool.Use.Returns;

        RgbaImage frame = MovieFrame(0x80);
        byte[] array = frame.Pixels;
        decoder.Frame = frame;
        rig.ServiceFrame();

        // The frame's green became the capture's alpha, and nothing holds the frame: its array went back at once, and
        // the capture with that alpha, the surface's new image, was made in it.
        Assert.Equal(returnsBefore + 1, pool.Use.Returns);
        Assert.Same(array, rig.Graphics.ReadSurfacePixels(45)!.Pixels);
        RgbaImage masked = Assert.Single(rig.Graphics.LowerFrame(clock.NowMs).Items).Pixels!;
        Assert.Same(array, masked.Pixels);
        byte[] maskedPixels = masked.Pixels.ToArray();

        // The next frame's capture replaces it; the one a frame showed stays whole until that frame's description is
        // used again.
        decoder.Frame = MovieFrame(0x40);
        rig.ServiceFrame();
        rig.Graphics.LowerFrame(clock.NowMs);
        Assert.Equal(maskedPixels, masked.Pixels);
        long returnsNow = pool.Use.Returns;
        rig.Graphics.LowerFrame(clock.NowMs);
        Assert.Equal(returnsNow + 1, pool.Use.Returns);
    }
}
