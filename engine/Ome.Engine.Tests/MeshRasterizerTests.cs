using System;
using System.Numerics;
using Ome.Engine.Devices;
using Ome.Engine.Model;
using Xunit;

/// <summary>
/// <see cref="MeshRasterizer"/>: Direct3D 9's rules for AGE 4.43B's models and the image each blend gathers
/// (docs/superpowers/specs/2026-12-03-koukaku-models-design.md §3.4).
/// </summary>
public class MeshRasterizerTests
{
    private const int Size = 16;
    private const int CullCounterClockwise = 3, CullNone = 1;

    // A corner at screen pixel (x, y) with depth z and w = 1: clip x and y are the viewport's inverse.
    private static MeshCorner At(float x, float y, float z, Vector4 color, float u = 0, float v = 0, float w = 1)
        => new(new Vector4((x * 2f / Size - 1f) * w, (1f - y * 2f / Size) * w, z * w, w), color, new Vector2(u, v));

    private static readonly Vector4 White = Vector4.One;

    private static MeshRasterizer Walk()
    {
        var raster = new MeshRasterizer();
        raster.BeginWalk(Size, Size);
        return raster;
    }

    // A square of pixel corners (left, top) to (right, bottom), as two clockwise triangles sharing a diagonal.
    private static void Square(MeshRasterizer raster, float left, float top, float right, float bottom, float z,
                               Vector4 color, RgbaImage? texture = null, int cullMode = CullCounterClockwise)
    {
        raster.Draw(At(left, top, z, color, 0, 0), At(right, top, z, color, 1, 0), At(right, bottom, z, color, 1, 1),
                    texture, cullMode);
        raster.Draw(At(left, top, z, color, 0, 0), At(right, bottom, z, color, 1, 1), At(left, bottom, z, color, 0, 1),
                    texture, cullMode);
    }

    private static byte[] Pixel(RgbaImage image, int left, int top, int x, int y)
    {
        int at = ((y - top) * image.Width + x - left) * 4;
        return image.Pixels[at..(at + 4)];
    }

    [Fact]
    public void TheTopLeftRuleDrawsEachPixelOfASharedEdgeOnce()
    {
        MeshRasterizer raster = Walk();
        raster.BeginImage(FramePolygonBlend.Additive);
        // Corners on pixel centres: the left and top edges hold their pixels, the right and bottom do not.
        Square(raster, 2, 2, 6, 6, 0.5f, new Vector4(0.25f, 0.25f, 0.25f, 1));

        RgbaImage image = Assert.IsType<RgbaImage>(raster.EndImage(out int left, out int top));
        Assert.Equal((2, 2, 4, 4), (left, top, image.Width, image.Height));
        for (int y = 2; y < 6; y++)
            for (int x = 2; x < 6; x++)
                Assert.Equal(new byte[] { 64, 64, 64, 255 }, Pixel(image, left, top, x, y));
    }

    [Fact]
    public void D16KeepsTheNearerFaceWhicheverComesFirst()
    {
        var red = new Vector4(1, 0, 0, 1);
        var blue = new Vector4(0, 0, 1, 1);
        foreach (bool nearFirst in new[] { true, false })
        {
            MeshRasterizer raster = Walk();
            raster.BeginImage(FramePolygonBlend.Replace);
            if (nearFirst)
            {
                Square(raster, 2, 2, 6, 6, 0.2f, red);
                Square(raster, 2, 2, 6, 6, 0.6f, blue);
            }
            else
            {
                Square(raster, 2, 2, 6, 6, 0.6f, blue);
                Square(raster, 2, 2, 6, 6, 0.2f, red);
            }
            RgbaImage image = raster.EndImage(out int left, out int top)!;
            Assert.Equal(new byte[] { 255, 0, 0, 255 }, Pixel(image, left, top, 3, 3));
            Assert.Equal((ushort)MathF.Round(0.2f * 65535f), raster.DepthAt(3, 3));
        }

        // LESSEQUAL: a face at the same depth draws again, and the walk's depth lasts from image to image.
        MeshRasterizer again = Walk();
        again.BeginImage(FramePolygonBlend.Replace);
        Square(again, 2, 2, 6, 6, 0.4f, red);
        again.EndImage(out _, out _);
        again.BeginImage(FramePolygonBlend.Replace);
        Square(again, 2, 2, 6, 6, 0.4f, blue);
        Square(again, 2, 2, 6, 6, 0.41f, red);
        RgbaImage second = again.EndImage(out int l, out int t)!;
        Assert.Equal(new byte[] { 0, 0, 255, 255 }, Pixel(second, l, t, 4, 4));
    }

    [Fact]
    public void ColourAndTextureCoordinatesArePerspectiveCorrect()
    {
        MeshRasterizer raster = Walk();
        raster.BeginImage(FramePolygonBlend.Replace);
        // The second corner is four times as far (w = 4): its red counts a quarter as much at a pixel as its share
        // of the screen.
        MeshCorner a = At(1, 1, 0.5f, new Vector4(0, 0, 0, 1));
        MeshCorner b = At(14, 1, 0.5f, new Vector4(1, 0, 0, 1), w: 4);
        MeshCorner c = At(1, 14, 0.5f, new Vector4(0, 0, 0, 1));
        raster.Draw(a, b, c, null, CullCounterClockwise);
        RgbaImage image = raster.EndImage(out int left, out int top)!;

        foreach ((int x, int y) in new[] { (5, 3), (8, 2), (3, 8), (10, 4) })
        {
            // Screen barycentrics at the pixel centre, then the perspective division.
            float l1 = (x - 1) / 13f, l2 = (y - 1) / 13f, l0 = 1 - l1 - l2;
            float expected = l1 / 4 / (l0 + l1 / 4 + l2);
            Assert.InRange(Pixel(image, left, top, x, y)[0], (int)(expected * 255) - 1, (int)(expected * 255) + 2);
        }
    }

    [Fact]
    public void ATriangleIsClippedAtTheNearPlane()
    {
        MeshRasterizer raster = Walk();
        raster.BeginImage(FramePolygonBlend.Replace);
        // Depth runs from -1 at the left to 1 at the right: only the right half, z ≥ 0, is drawn.
        raster.Draw(At(0, 0, -1, White), At(16, 0, 1, White), At(16, 16, 1, White), null, CullCounterClockwise);
        RgbaImage image = raster.EndImage(out int left, out _)!;

        Assert.Equal(8, left);
        Assert.Equal(MeshRasterizer.FarDepth, raster.DepthAt(7, 1));
        Assert.Equal(0, raster.DepthAt(8, 1));
        Assert.True(raster.DepthAt(15, 1) > 0x7000);
        Assert.Equal(8, image.Width);
    }

    [Fact]
    public void ACounterClockwiseTriangleIsCulledUnlessTheModeIsNone()
    {
        MeshRasterizer raster = Walk();
        raster.BeginImage(FramePolygonBlend.Replace);
        // Clockwise on the screen is top left, top right, bottom right; this one runs the other way.
        raster.Draw(At(2, 2, 0.5f, White), At(10, 10, 0.5f, White), At(10, 2, 0.5f, White), null,
                    CullCounterClockwise);
        Assert.Null(raster.EndImage(out _, out _));

        raster.BeginImage(FramePolygonBlend.Replace);
        raster.Draw(At(2, 2, 0.5f, White), At(10, 10, 0.5f, White), At(10, 2, 0.5f, White), null, CullNone);
        Assert.NotNull(raster.EndImage(out _, out _));
    }

    [Theory]
    [InlineData(FramePolygonBlend.Additive, 0.7f, 255)]       // 0.3 + 0.4, alpha 1 where drawn
    [InlineData(FramePolygonBlend.Subtractive, 0.7f, 255)]
    [InlineData(FramePolygonBlend.Replace, 0.4f, 255)]        // the last fragment
    public void EachBlendGathersItsFragments(FramePolygonBlend blend, float red, int alpha)
    {
        MeshRasterizer raster = Walk();
        raster.BeginImage(blend);
        Square(raster, 2, 2, 6, 6, 0.5f, new Vector4(0.3f, 0, 0, 1));
        Square(raster, 2, 2, 6, 6, 0.5f, new Vector4(0.4f, 0, 0, 1));
        RgbaImage image = raster.EndImage(out int left, out int top)!;

        Assert.Equal(new byte[] { (byte)(red * 255 + 0.5f), 0, 0, (byte)alpha }, Pixel(image, left, top, 3, 3));
    }

    [Fact]
    public void AnAdditiveSumIsClampedOnceAndScaledByAlpha()
    {
        MeshRasterizer raster = Walk();
        raster.BeginImage(FramePolygonBlend.Additive);
        Square(raster, 2, 2, 6, 6, 0.5f, new Vector4(0.8f, 0.4f, 0, 0.5f));    // adds 0.4, 0.2
        Square(raster, 2, 2, 6, 6, 0.5f, new Vector4(0.8f, 0.4f, 0, 1f));      // adds 0.8, 0.4
        RgbaImage image = raster.EndImage(out int left, out int top)!;

        Assert.Equal(new byte[] { 255, 153, 0, 255 }, Pixel(image, left, top, 4, 4));
    }

    [Fact]
    public void TheAlphaBlendCompositesTheFragmentsOverEachOther()
    {
        MeshRasterizer raster = Walk();
        raster.BeginImage(FramePolygonBlend.Alpha);
        // Untextured: the corner colour and its alpha. Red at 0.5, then blue at 0.5 over it.
        Square(raster, 2, 2, 6, 6, 0.5f, new Vector4(1, 0, 0, 0.5f));
        Square(raster, 2, 2, 6, 6, 0.5f, new Vector4(0, 0, 1, 0.5f));
        RgbaImage image = raster.EndImage(out int left, out int top)!;

        // Alpha 0.75; premultiplied red 0.25 and blue 0.5, so straight 1/3 and 2/3. Over a frame pixel P that gives
        // P·0.25 + (0.25, 0, 0.5): native's two blends one after the other.
        Assert.Equal(new byte[] { 85, 0, 170, 191 }, Pixel(image, left, top, 3, 3));
    }

    [Fact]
    public void ATexelIsMultipliedByTheCornerColourAndSampledBilinearlyAndWrapped()
    {
        // Two texels: black, then white with alpha 0.5.
        var texture = new RgbaImage(2, 1, [0, 0, 0, 255, 255, 255, 255, 128]);
        MeshRasterizer raster = Walk();
        raster.BeginImage(FramePolygonBlend.Replace);
        // Texture coordinates 0 to 1 across 8 pixels: pixel x samples u = (x - 4) / 8 at its centre.
        raster.Draw(At(4, 4, 0.5f, new Vector4(1, 0.5f, 1, 1), 0, 0), At(12, 4, 0.5f, new Vector4(1, 0.5f, 1, 1), 1, 0),
                    At(12, 12, 0.5f, new Vector4(1, 0.5f, 1, 1), 1, 1), texture, CullCounterClockwise);
        RgbaImage image = raster.EndImage(out int left, out int top)!;

        // At x = 8, u = 0.5: halfway between the texel centres (0.25 and 0.75), so (0.5, 0.25, 0.5) of white.
        Assert.Equal(new byte[] { 128, 64, 128, 255 }, Pixel(image, left, top, 8, 5));
        // At x = 4, u = 0: the left edge, halfway between texel 0 and texel 1 wrapped round.
        Assert.Equal(new byte[] { 128, 64, 128, 255 }, Pixel(image, left, top, 4, 4));
        // At x = 6, u = 0.25: texel 0's centre, black.
        Assert.Equal(new byte[] { 0, 0, 0, 255 }, Pixel(image, left, top, 6, 5));
    }

    [Fact]
    public void APolygonsDepthHidesALaterModelWhereItCovers()
    {
        MeshRasterizer raster = Walk();
        // A polygon square from (2, 2) to (6, 6) in canvas pixels, at z 0, covers pixels 2 to 5: native draws its corners
        // half a pixel up and left, at Direct3D 9's pixel centres.
        FramePolygonVertex P(float x, float y) => new(x, y, 0xffffffff, 0, 0);
        raster.WriteDepth([P(2, 2), P(6, 2), P(6, 6), P(2, 2), P(6, 6), P(2, 6)], [0, 0, 0, 0, 0, 0]);
        Assert.Equal(0, raster.DepthAt(2, 2));
        Assert.Equal(0, raster.DepthAt(5, 5));
        Assert.Equal(MeshRasterizer.FarDepth, raster.DepthAt(6, 5));
        Assert.Equal(MeshRasterizer.FarDepth, raster.DepthAt(1, 2));

        raster.BeginImage(FramePolygonBlend.Replace);
        Square(raster, 0, 0, 10, 10, 0.1f, White);
        RgbaImage image = raster.EndImage(out int left, out int top)!;
        Assert.Equal(0, Pixel(image, left, top, 3, 3)[3]);           // hidden
        Assert.Equal(255, Pixel(image, left, top, 7, 3)[3]);         // drawn
    }

    [Fact]
    public void AnImageStartsEmptyAfterTheLast()
    {
        MeshRasterizer raster = Walk();
        raster.BeginImage(FramePolygonBlend.Additive);
        Square(raster, 2, 2, 6, 6, 0.5f, new Vector4(0.5f, 0, 0, 1));
        raster.EndImage(out _, out _);

        raster.BeginImage(FramePolygonBlend.Additive);
        Square(raster, 4, 4, 8, 8, 0.4f, new Vector4(0.25f, 0, 0, 1));
        RgbaImage image = raster.EndImage(out int left, out int top)!;
        Assert.Equal((4, 4), (left, top));
        Assert.Equal(64, Pixel(image, left, top, 4, 4)[0]);
    }
}
