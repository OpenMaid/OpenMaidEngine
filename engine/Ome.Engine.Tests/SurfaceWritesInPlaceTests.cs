using Ome.Engine.Devices;
using Ome.Engine.Diagnostics;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Xunit;

/// <summary>
/// A surface's own pixels are copied at most once between hand-outs (memory check notes §2.3): writes change the copy a
/// write made in place until a frame, a capture or a transition is given it, and an image once given out never changes.
/// </summary>
public class SurfaceWritesInPlaceTests
{
    private static readonly Sys4LogicalCanvas Canvas = new(16, 12);

    private static Graphics NewGraphics(FrameClock clock) => new(HeadlessNativesTests.EmptyResources(), clock, Canvas);

    private static byte[] Pixel(RgbaImage image, int x, int y)
        => image.Pixels.AsSpan((y * image.Width + x) * 4, 4).ToArray();

    [Fact]
    public void WritesBeforeAFrameShareOneImageAndAFrameKeepsWhatItWasGiven()
    {
        var clock = new FrameClock();
        Graphics graphics = NewGraphics(clock);
        graphics.CreateSurface(1, 4, 3);
        RgbaImage created = graphics.SurfacePixels(1)!;
        graphics.FillSurfaceRect(new SurfaceRectFill(1, 0, 0, 4, 3, 255, 0xff0000));
        graphics.FillSurfaceRect(new SurfaceRectFill(1, 1, 1, 1, 1, 255, 0x0000ff));
        Assert.Same(created, graphics.SurfacePixels(1));   // a blank surface no one holds is written in place

        graphics.DrawTexture(0x10, 1, 0, 0, 4, 3, 5, 6);
        RgbaImage shown = graphics.LowerFrame(clock.NowMs).Items.Single().Pixels!;
        Assert.Same(created, shown);

        graphics.FillSurfaceRect(new SurfaceRectFill(1, 0, 0, 1, 1, 255, 0x00ff00));
        RgbaImage copy = graphics.SurfacePixels(1)!;
        Assert.NotSame(shown, copy);                          // the frame's image is copied once...
        Assert.Equal([255, 0, 0, 255], Pixel(shown, 0, 0));   // ...and keeps what the frame was given
        Assert.Equal([0, 255, 0, 255], Pixel(copy, 0, 0));
        Assert.Equal([0, 0, 255, 255], Pixel(copy, 1, 1));

        graphics.CreateSurface(4, 1, 1);
        graphics.FillSurfaceRect(new SurfaceRectFill(4, 0, 0, 1, 1, 255, 0x00ff00));
        graphics.FillSurfaceRect(new SurfaceRectFill(1, 3, 2, 1, 1, 255, 0xffffff));
        graphics.CopySurfaceRect(new SurfaceRectCopy(4, 1, 0, 0, 1, 1, 2, 0));
        Assert.Same(copy, graphics.SurfacePixels(1));        // later writes change that copy in place
        Assert.Equal([0, 255, 0, 255], Pixel(copy, 2, 0));
        Assert.Equal([255, 0, 0, 255], Pixel(shown, 2, 0));
    }

    [Fact]
    public void ACopyWithinOneSurfaceReadsThePixelsFromBeforeIt()
    {
        var clock = new FrameClock();
        Graphics graphics = NewGraphics(clock);
        graphics.CreateSurface(2, 1, 4);
        for (int row = 0; row < 4; row++)
            graphics.FillSurfaceRect(new SurfaceRectFill(2, 0, row, 1, 1, 255, 0x10 * (row + 1)));

        // Rows 0 to 2 move down one: written top first into the same pixels, each row would read the one just written.
        graphics.CopySurfaceRect(new SurfaceRectCopy(2, 2, 0, 0, 1, 3, 0, 1));

        RgbaImage result = graphics.SurfacePixels(2)!;
        Assert.Equal([0, 0, 0x10, 255], Pixel(result, 0, 0));
        Assert.Equal([0, 0, 0x10, 255], Pixel(result, 0, 1));
        Assert.Equal([0, 0, 0x20, 255], Pixel(result, 0, 2));
        Assert.Equal([0, 0, 0x30, 255], Pixel(result, 0, 3));
    }

    [Fact]
    public void ALoadedPictureIsNeverWrittenInPlace()
    {
        var clock = new FrameClock();
        Graphics graphics = NewGraphics(clock);
        var picture = new RgbaImage(2, 2, new byte[16]);
        graphics.PublishSurfacePixels(3, picture);   // pixels the caller keeps (a movie's frame)
        graphics.FillSurfaceRect(new SurfaceRectFill(3, 0, 0, 1, 1, 255, 0xff0000));
        Assert.NotSame(picture, graphics.SurfacePixels(3));
        Assert.Equal(new byte[16], picture.Pixels);
    }
}
