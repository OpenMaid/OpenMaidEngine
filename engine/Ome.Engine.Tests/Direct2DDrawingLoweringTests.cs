using System.Collections.Generic;
using System.Linq;
using Ome.Engine.Devices;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Text;
using Xunit;

/// <summary>
/// AGE 4.82J's Direct2D drawings through the frame lowering and the reference renderer
/// (docs/superpowers/specs/2026-11-30-direct2d-drawing-design.md §3.4): a text layout with a solid brush at an origin,
/// an ellipse filled and stroked, a radial gradient, a scaled drawing, a slot remade between two frames, and a held
/// snapshot keeping what it showed. The screen is 64 × 64.
/// </summary>
public class Direct2DDrawingLoweringTests
{
    private const long Handle = 0x76c;

    private static (Graphics Graphics, FrameClock Clock, List<string> Printed) Native(bool glyphs = true)
    {
        var clock = new FrameClock();
        var printed = new List<string>();
        var graphics = new Graphics(null, clock, new Sys4LogicalCanvas(64, 64), print: printed.Add)
        {
            DrawingGlyphs = glyphs ? () => new DirectWriteLayoutTests.FixedAdvanceRasterizer() : null,
        };
        return (graphics, clock, printed);
    }

    private static void TextDrawing(GfxState state, uint argb = 0xffff0000, float x = 5, float y = 7)
    {
        state.SetD2DBrush(1, new GfxState.D2DSolidBrush(argb));
        var format = new GfxState.D2DTextFormat("游ゴシック", 10, 400, 5, 0, null, null);
        state.SetD2DTextFormat(1, format);
        state.SetD2DTextLayout(2, new GfxState.D2DTextLayout("AB", format, 100, 100, 0));
        state.AttachD2DTextLayout(Handle, 1, 2, x, y, 0);
    }

    private static byte[] Draw(FrameDescription frame)
    {
        var renderer = new ReferenceRenderer(new Sys4LogicalCanvas(64, 64));
        renderer.Draw(frame);
        return renderer.Pixels;
    }

    private static (byte R, byte G, byte B) At(byte[] pixels, int x, int y)
    {
        int at = (y * 64 + x) * 4;
        return (pixels[at], pixels[at + 1], pixels[at + 2]);
    }

    [Fact]
    public void ATextLayoutDrawsItsGlyphsWithItsBrushAtItsOrigin()
    {
        var (graphics, clock, _) = Native();
        TextDrawing(graphics.State);

        FrameDescription frame = graphics.LowerFrame(clock.NowMs);

        FrameItem item = Assert.Single(frame.Items);
        Assert.Equal((FrameItemKind.Texture, Graphics.DrawingAssetId, true, Handle),
                     (item.Kind, item.AssetId, item.Dynamic, item.DynamicKey));
        // Two glyphs of 10 × 10: the baseline at the origin's y plus the font's ascent, each mask's top 8 above it.
        Assert.Equal((20, 10), (item.Width, item.Height));
        Assert.Equal(new Affine2D(1, 0, 0, 1, 5, 8), item.Matrix);
        byte[] pixels = Draw(frame);
        Assert.Equal((255, 0, 0), At(pixels, 5, 8));
        Assert.Equal((255, 0, 0), At(pixels, 24, 17));
        Assert.Equal((0, 0, 0), At(pixels, 25, 8));
        Assert.Equal((0, 0, 0), At(pixels, 5, 18));
    }

    [Fact]
    public void AnEllipseFillsOrStrokesWithAntiAliasedEdges()
    {
        var (graphics, clock, _) = Native();
        graphics.State.SetD2DBrush(0, new GfxState.D2DSolidBrush(0xff00ff00));
        // The edge at x 42.5, through the middle of pixel 42.
        graphics.State.AttachD2DEllipse(Handle, 0, 32, 32, 10.5f, 10.5f, 0);

        byte[] filled = Draw(graphics.LowerFrame(clock.NowMs));
        Assert.Equal((0, 255, 0), At(filled, 32, 32));
        Assert.Equal((0, 255, 0), At(filled, 40, 32));
        Assert.InRange(At(filled, 42, 32).G, 100, 155);       // half covered
        Assert.Equal((0, 0, 0), At(filled, 44, 32));

        graphics.State.AttachD2DEllipse(Handle, 0, 32, 32, 10.5f, 10.5f, 2);
        byte[] stroked = Draw(graphics.LowerFrame(clock.NowMs));
        Assert.Equal((0, 0, 0), At(stroked, 32, 32));
        Assert.Equal((0, 0, 0), At(stroked, 37, 32));
        Assert.True(At(stroked, 42, 32).G > 200);
        Assert.Equal((0, 0, 0), At(stroked, 44, 32));
    }

    [Fact]
    public void ARadialGradientMixesItsStopsFromTheCentreToTheRadii()
    {
        var (graphics, clock, _) = Native();
        graphics.State.SetD2DBrush(0, new GfxState.D2DRadialGradientBrush(
            [new(1f, 0xff0000ff), new(0f, 0xffff0000)], 32, 32, 0, 0, 20, 20));
        graphics.State.AttachD2DEllipse(Handle, 0, 32, 32, 30, 30, 0);

        byte[] pixels = Draw(graphics.LowerFrame(clock.NowMs));

        // Its stops sorted by position: red at the centre, blue on the radii and beyond (clamped).
        Assert.True(At(pixels, 32, 32).R > 240);
        var middle = At(pixels, 42, 32);                        // half way out: as much of each
        Assert.InRange(middle.R, 110, 145);
        Assert.InRange(middle.B, 110, 145);
        Assert.Equal((0, 0, 255), At(pixels, 56, 32));
    }

    [Fact]
    public void TheTransformMovesTheImageAndKeepsIt()
    {
        var (graphics, clock, _) = Native();
        TextDrawing(graphics.State);
        FrameItem plain = Assert.Single(graphics.LowerFrame(clock.NowMs).Items);

        graphics.State.SetDrawingScale(Handle, 0, 0, 2, 2);
        FrameItem scaled = Assert.Single(graphics.LowerFrame(clock.NowMs).Items);

        Assert.Equal(new Affine2D(2, 0, 0, 2, 10, 16), scaled.Matrix);
        Assert.Same(plain.Pixels, scaled.Pixels);
        Assert.Equal((255, 0, 0), At(Draw(graphics.LowerFrame(clock.NowMs)), 40, 30));
    }

    [Fact]
    public void ASlotRemadeBetweenTwoFramesMakesTheImageAgain()
    {
        var (graphics, clock, _) = Native();
        TextDrawing(graphics.State);
        FrameItem first = Assert.Single(graphics.LowerFrame(clock.NowMs).Items);
        Assert.Same(first.Pixels, Assert.Single(graphics.LowerFrame(clock.NowMs).Items).Pixels);

        graphics.State.SetD2DBrush(1, new GfxState.D2DSolidBrush(0xff0000ff));
        FrameItem second = Assert.Single(graphics.LowerFrame(clock.NowMs).Items);

        Assert.NotSame(first.Pixels, second.Pixels);
        Assert.Equal((0, 0, 255), At(Draw(graphics.LowerFrame(clock.NowMs)), 5, 8));
    }

    [Fact]
    public void AHeldSnapshotKeepsWhatItShowed()
    {
        var (graphics, clock, _) = Native();
        TextDrawing(graphics.State);
        IReadOnlyList<RenderObject> held = graphics.State.SnapshotVisibleObjects(clock.NowMs);

        graphics.State.SetD2DBrush(1, new GfxState.D2DSolidBrush(0xff0000ff));
        graphics.State.SetD2DTextLayout(2, null);

        D2DDrawingRenderState drawing = Assert.Single(held, entry => entry.Drawing != null).Drawing!;
        Assert.Equal(new GfxState.D2DSolidBrush(0xffff0000), drawing.Content.Brush);
        Assert.Equal("AB", drawing.Content.Layout!.Text);
    }

    [Fact]
    public void AnEmptySlotOrNoRasterizerDrawsNothingAndSaysSoOnce()
    {
        var (graphics, clock, printed) = Native();
        TextDrawing(graphics.State);
        graphics.State.SetD2DTextLayout(2, null);
        Assert.Empty(graphics.LowerFrame(clock.NowMs).Items);
        Assert.Empty(graphics.LowerFrame(clock.NowMs).Items);
        Assert.Equal(["[d2d] drawing 1900 draws nothing, as AGE traces " +
                      "「関数：DrawD2DText エラー：テキストレイアウトが作成されていません． LayoutNo=2」"], printed);

        (graphics, clock, printed) = Native(glyphs: false);
        TextDrawing(graphics.State);
        graphics.State.SetD2DBrush(0, new GfxState.D2DSolidBrush(0xffffffff));
        graphics.State.AttachD2DEllipse(0x900, 0, 32, 32, 4, 4, 0);
        // The ellipse still draws.
        FrameItem item = Assert.Single(graphics.LowerFrame(clock.NowMs).Items);
        Assert.Equal(0x900, item.DynamicKey);
        Assert.Single(printed, line => line.Contains("no glyph rasterizer"));
    }

    [Fact]
    public void DrawingsEnterTheWalkInHandleOrderWithoutAnObject()
    {
        // gfx_render_frame_objects@0x4ceae0 merges the drawings into the walk by handle, and a drawing's draw reads no
        // object, so a handle with none draws (GAMESTART's never bind a surface).
        var (graphics, clock, _) = Native();
        graphics.State.SetD2DBrush(0, new GfxState.D2DSolidBrush(0xff00ff00));
        graphics.State.AttachD2DEllipse(10, 0, 32, 32, 4, 4, 0);
        graphics.State.AttachD2DEllipse(5, 0, 8, 8, 4, 4, 0);

        IReadOnlyList<RenderObject> visible = graphics.State.SnapshotVisibleObjects(clock.NowMs);

        Assert.Equal([5L, 10L], visible.Where(entry => entry.Drawing != null).Select(entry => entry.Handle));
    }
}
