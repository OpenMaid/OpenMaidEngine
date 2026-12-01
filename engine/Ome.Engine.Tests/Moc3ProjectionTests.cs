using Ome.Engine.Moc3;
using Xunit;
using static Ome.Engine.Tests.Moc3TestWriter;

namespace Ome.Engine.Tests;

// The matrix AGE 4.85Q draws a model with (Moc3/Moc3Projection.cs; docs/engine-re.md, "4.85Q's Live2D", "The draw"),
// on a canvas like labyrinth's: 16:9, one unit high, its origin in the middle.
public sealed class Moc3ProjectionTests
{
    private static Moc3Model Canvas()
    {
        var w = new Moc3TestWriter { PixelsPerUnit = 900f, OriginX = 800f, OriginY = 450f, Width = 1600f, Height = 900f };
        w.Bindings.Add(new());
        w.Parts.Add(new("Part", 0, [500f]));
        float[] triangle = [0f, 0f, 1f, 0f, 0f, 1f];
        w.Meshes.Add(new("Mesh", 0, 0, -1, triangle, [0, 1, 2], [new MeshKeyform(1f, 500f, triangle)]));
        return Moc3Reader.Read(w.Build(), "test");
    }

    private static (float X, float Y) Screen(float[] matrix, float x, float y, int width = 1600, int height = 900)
        => Moc3Projection.ToScreen(matrix, x, y, width, height);

    [Fact]
    public void WithTheIdentityTheCanvasFillsTheScreenCentred()
    {
        Moc3Model model = Canvas();
        float scale = Moc3Projection.ModelScale(model);
        Assert.Equal(2f, scale);

        float[] matrix = Moc3Projection.Build(model, ref scale, 1f, 1f, 0f, 0f, 1600, 900);

        // (2 x h / w, 2 y) in clip space: the origin at the centre, half a unit up at the top, the canvas's half width
        // at the right edge.
        Assert.Equal(2f * (900f / 1600f), matrix[0]);
        Assert.Equal(2f, matrix[5]);
        Assert.Equal((800f, 450f), Screen(matrix, 0f, 0f));
        Assert.Equal((800f, 0f), Screen(matrix, 0f, 0.5f));
        Assert.Equal(1600f, Screen(matrix, 800f / 900f, 0f).X, 3);
        Assert.Equal(2f, scale);
    }

    [Fact]
    public void TheTranslationIsInPixelsWithYUpAndTheScaleIsTheMatrixs()
    {
        Moc3Model model = Canvas();
        float scale = Moc3Projection.ModelScale(model);

        float[] moved = Moc3Projection.Build(model, ref scale, 1f, 1f, 160f, 90f, 1600, 900);
        Assert.Equal(160f / (1600f * 0.5f), moved[12]);
        Assert.Equal(90f / (900f * 0.5f), moved[13]);
        (float x, float y) = Screen(moved, 0f, 0f);
        Assert.Equal(960f, x, 3);
        Assert.Equal(360f, y, 3);

        float[] halved = Moc3Projection.Build(model, ref scale, 0.5f, 0.5f, 0f, 0f, 1600, 900);
        Assert.Equal((800f, 225f), Screen(halved, 0f, 0.5f));
    }

    [Fact]
    public void AScreenTallerThanWideFitsTheCanvasToItsWidthForGood()
    {
        Moc3Model model = Canvas();
        float scale = Moc3Projection.ModelScale(model);

        float[] matrix = Moc3Projection.Build(model, ref scale, 1f, 1f, 0f, 0f, 900, 1600);

        // The model matrix takes a width of 2 (cubism_CubismModelMatrix_set_width@0x563b70), and the y scale is w / h.
        Assert.Equal(2f / (1600f / 900f), scale);
        Assert.Equal(scale, matrix[0]);
        Assert.Equal(scale * (900f / 1600f), matrix[5]);
        Assert.Equal(900f, Screen(matrix, 800f / 900f, 0f, 900, 1600).X, 3);

        Moc3Projection.Build(model, ref scale, 1f, 1f, 0f, 0f, 1600, 900);
        Assert.Equal(2f / (1600f / 900f), scale);
    }

    [Fact]
    public void ALetterboxedScreenScalesByItsSizeOverTheBackBuffers()
    {
        Moc3Model model = Canvas();
        float scale = Moc3Projection.ModelScale(model);

        float[] matrix = Moc3Projection.Build(model, ref scale, 1f, 1f, 100f, 50f, 1600, 900, 2000, 1000, 1600, 900);

        Assert.Equal(2f * (1f * (900f / 1600f) * (1600f / 2000f)), matrix[0]);
        Assert.Equal(2f * ((900f / 1000f) * 1f), matrix[5]);
        Assert.Equal(100f * (1600f / 2000f) / 800f, matrix[12]);
        Assert.Equal(50f * (900f / 1000f) / 450f, matrix[13]);
    }
}
