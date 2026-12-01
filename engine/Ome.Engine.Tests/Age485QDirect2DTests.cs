using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using Ome.Engine.Devices;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Xunit;

/// <summary>
/// The Direct2D ops AGE 4.85Q's scripts add to 4.82J's (docs/engine-re.md, "天冥のコンキスタ against
/// 天結いラビリンスマイスター, triaged"): op 0x391's bitmap brush of a surface, op 0x393's polyline, and the translation
/// channel of ops 0x398 and 0x39b beside the scale channel; then the polyline and the bitmap brush through the frame
/// lowering and the reference renderer, on a screen of 64 × 64.
/// </summary>
public class Age485QDirect2DTests
{
    private const int Imm = 0, GlobalFloat = 4;
    private const int Exit = 0x2, MovFloat = 0x2d5;
    private const int SolidBrush = 0x384, BitmapBrush = 0x391, Polyline = 0x393;
    private const long Handle = 0x14051;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4485");

    private static Operand I(long value) => new(Imm, value);
    private static Operand F(float value) => new(1, unchecked((uint)BitConverter.SingleToInt32Bits(value)));
    private static Operand GF(int address) => new(GlobalFloat, address);

    private static (VirtualMachine Vm, RecordingWaits Waits) Run(Action<VirtualMachine>? setup,
                                                                 params (int, Operand[])[] ops)
    {
        var waits = new RecordingWaits();
        Script script = ScriptAssembler.Assemble(Table, "BTL.BIN", ops.Append((Exit, [])).ToList(), []);
        var vm = new VirtualMachine(script, Table, waits, new VmOptions(), build: EngineBuilds.Age485Q);
        setup?.Invoke(vm);
        vm.Run();
        return (vm, waits);
    }

    [Fact]
    public void OpThreeNineOneMakesABitmapBrushOfASurfaceAndTracesAnEmptyOne()
    {
        // BTL: `391 0x5b 0x2c` after the movie surface 0x2c is made; slot 0x5a's surface was never made here.
        var (vm, waits) = Run(vm => vm.Graphics.CreateSurface(0x2c, 400, 400),
                              (SolidBrush, [I(0x5a), I(0xff), I(0)]),
                              (BitmapBrush, [I(0x5b), I(0x2c)]),
                              (BitmapBrush, [I(0x5a), I(0x2b)]));

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(new GfxState.D2DBitmapBrush(0x2c), vm.Gfx.TryGetD2DBrush(0x5b));
        // The slot releases its brush before the surface is looked at.
        Assert.Null(vm.Gfx.TryGetD2DBrush(0x5a));
        Assert.Contains(waits.Warnings,
                        warning => warning.Contains("関数：CBMPBrush エラー：作成元テクスチャが作成されていません．BrushNo=90"));
    }

    [Fact]
    public void OpThreeNineThreeReadsItsPointsFromTwoFloatArraysAndRefusesFewerThanTwo()
    {
        float[] xs = [16, 416, 384, -16], ys = [0, 0, 400, 400];
        var ops = Enumerable.Range(0, 4).SelectMany(index => new (int, Operand[])[]
        {
            (MovFloat, [GF(0x10 + index), F(xs[index])]),
            (MovFloat, [GF(0x20 + index), F(ys[index])]),
        }).Append((Polyline, [I(Handle), I(0x5c), GF(0x10), GF(0x20), I(4), I(5)]))
          .Append((Polyline, [I(0x900), I(0x5c), GF(0x10), GF(0x20), I(1), I(0)]))
          .ToArray();

        var (vm, waits) = Run(null, ops);

        GfxState.GfxDrawing drawing = vm.Gfx.TryGetDrawing(Handle)!;
        Assert.True(drawing.Made);
        Assert.Equal((GfxState.D2DDrawingKind.Geometry, 0x5c, 5f), (drawing.Kind, drawing.BrushSlot, drawing.Stroke));
        Assert.Equal(new GfxState.D2DPolyline([new(16, 0), new(416, 0), new(384, 400), new(-16, 400)]),
                     drawing.Polyline);
        // A count under 2 traces ComDrawLine's error and makes no record.
        Assert.Null(vm.Gfx.TryGetDrawing(0x900));
        Assert.Contains(waits.Warnings, warning => warning.Contains("関数：ComDrawLine エラー：基点数1は不正です．"));
    }

    private static GfxState Drawing()
    {
        var gfx = new GfxState();
        gfx.AttachD2DPolyline(Handle, 0, [new(0, 0), new(10, 0), new(10, 10)], 0);
        return gfx;
    }

    [Fact]
    public void TheTranslationAnimationWaitsItsDelayThenBlendsItsValuesLinearly()
    {
        // BTL: `398 h 0 600`, then `39B h 100 800 0 0` slides the drawing up from 600 pixels below.
        GfxState gfx = Drawing();
        gfx.SetDrawingTranslation(Handle, 0, 600);
        gfx.AnimateDrawingTranslation(Handle, 100, 800, 0, 0);
        GfxState.GfxDrawing drawing = gfx.TryGetDrawing(Handle)!;
        Assert.True(drawing.TransformOn);
        Assert.True(gfx.HasActiveTimedPresentation(5000));              // armed, its start not yet taken

        gfx.SnapshotVisibleObjects(1000);                                // the first draw takes the start
        Assert.Equal(Matrix3x2.CreateTranslation(0, 600), drawing.Evaluate(1100, out bool running));
        Assert.True(running);                                            // the delay holds the matrix
        Assert.Equal(Matrix3x2.CreateTranslation(0, 300), drawing.Evaluate(1500, out running));
        Assert.True(running);
        Assert.Equal(600f, drawing.TranslateY);                          // the values do not move while it runs

        Assert.Equal(Matrix3x2.Identity, drawing.Evaluate(1900, out running));
        Assert.False(running);
        Assert.Equal((0f, false, 0L, 0L), (drawing.TranslateY, drawing.Animating, drawing.StartMs,
                                           drawing.TranslationDurationMs));
    }

    [Fact]
    public void TheChannelsShareTheirStartAndComposeTheScaleThenTheTranslation()
    {
        // BTL: the cut-in's frames are scaled 200% about the origin, then moved 104 pixels down.
        GfxState gfx = Drawing();
        gfx.SetDrawingScale(Handle, 0, 0, 2, 2);
        gfx.SetDrawingTranslation(Handle, 0, 104);
        GfxState.GfxDrawing drawing = gfx.TryGetDrawing(Handle)!;
        Assert.Equal(new Matrix3x2(2, 0, 0, 2, 0, 104), drawing.Evaluate(0, out _));

        gfx.AnimateDrawingScale(Handle, 0, 200, 0, 0, 1, 1);
        gfx.SnapshotVisibleObjects(1000);
        // Op 0x39b clears the shared start, so the scale channel counts again from the next draw.
        gfx.AnimateDrawingTranslation(Handle, 0, 200, 10, 104);
        Assert.Equal(new Matrix3x2(2, 0, 0, 2, 0, 104), drawing.Evaluate(1100, out bool running));
        Assert.True(running);
        Assert.Equal(new Matrix3x2(1.5f, 0, 0, 1.5f, 5, 104), drawing.Evaluate(1200, out running));

        // The complete-all request (op 0x243) ends both at their targets.
        gfx.ResetAnimClock();
        Assert.Equal((false, 1f, 10f), (drawing.Animating, drawing.ScaleX, drawing.TranslateX));
        Assert.Equal(new Matrix3x2(1, 0, 0, 1, 10, 104), drawing.Evaluate(1250, out running));
        Assert.False(running);
    }

    [Fact]
    public void AnUnmadeDrawingTakesATranslationButNoAnimation()
    {
        var gfx = new GfxState();
        gfx.SetDrawingTranslation(0x900, 5, 6);
        gfx.AnimateDrawingTranslation(0x901, 0, 100, 5, 6);

        Assert.Equal((false, true, 5f), (gfx.TryGetDrawing(0x900)!.Made, gfx.TryGetDrawing(0x900)!.TransformOn,
                                         gfx.TryGetDrawing(0x900)!.TranslateX));
        Assert.Equal((false, false, false), (gfx.TryGetDrawing(0x901)!.Made, gfx.TryGetDrawing(0x901)!.Animating,
                                             gfx.TryGetDrawing(0x901)!.TransformOn));
    }

    private static (Graphics Graphics, FrameClock Clock, List<string> Printed) Native()
    {
        var clock = new FrameClock();
        var printed = new List<string>();
        return (new Graphics(null, clock, new Sys4LogicalCanvas(64, 64), print: printed.Add), clock, printed);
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

    private static readonly Vector2[] Square = [new(10, 10), new(50, 10), new(50, 50), new(10, 50)];

    [Fact]
    public void APolylineFillsItsClosedFigureOrStrokesItsOpenOne()
    {
        var (graphics, clock, _) = Native();
        graphics.State.SetD2DBrush(0, new GfxState.D2DSolidBrush(0xff00ff00));
        graphics.State.AttachD2DPolyline(Handle, 0, Square, 0);

        byte[] filled = Draw(graphics.LowerFrame(clock.NowMs));
        Assert.Equal((0, 255, 0), At(filled, 30, 30));
        Assert.Equal((0, 255, 0), At(filled, 10, 30));                  // the fill closes the figure
        Assert.Equal((0, 255, 0), At(filled, 49, 49));
        Assert.Equal((0, 0, 0), At(filled, 50, 30));
        Assert.Equal((0, 0, 0), At(filled, 9, 30));

        // A stroke 2 wide: three segments about their lines, the open side not drawn, flat caps.
        graphics.State.AttachD2DPolyline(Handle, 0, Square, 2);
        byte[] stroked = Draw(graphics.LowerFrame(clock.NowMs));
        Assert.Equal((0, 255, 0), At(stroked, 30, 10));
        Assert.Equal((0, 255, 0), At(stroked, 30, 9));
        Assert.Equal((0, 255, 0), At(stroked, 50, 30));
        Assert.Equal((0, 255, 0), At(stroked, 50, 50));                 // the mitred corner
        Assert.Equal((0, 0, 0), At(stroked, 30, 30));
        Assert.Equal((0, 0, 0), At(stroked, 10, 30));                   // the open side
        Assert.Equal((0, 0, 0), At(stroked, 8, 10));                    // the flat cap
    }

    [Fact]
    public void AnEdgeThroughAPixelCoversHalfOfIt()
    {
        var (graphics, clock, _) = Native();
        graphics.State.SetD2DBrush(0, new GfxState.D2DSolidBrush(0xff00ff00));
        graphics.State.AttachD2DPolyline(Handle, 0, [new(10, 10), new(40.5f, 10), new(40.5f, 40), new(10, 40)], 0);

        Assert.InRange(At(Draw(graphics.LowerFrame(clock.NowMs)), 40, 20).G, 120, 135);
    }

    [Fact]
    public void ABitmapBrushShowsWhatItsSurfaceHoldsAtTheDraw()
    {
        var (graphics, clock, printed) = Native();
        graphics.CreateSurface(5, 4, 4);
        // Texels 0 and 1 of each row red, 2 and 3 blue.
        byte[] pixels = new byte[4 * 4 * 4];
        for (int texel = 0; texel < 16; texel++)
            (pixels[texel * 4], pixels[texel * 4 + 2], pixels[texel * 4 + 3]) =
                texel % 4 < 2 ? ((byte)255, (byte)0, (byte)255) : ((byte)0, (byte)255, (byte)255);
        Assert.True(graphics.ReplaceSurfacePixels(5, new RgbaImage(4, 4, pixels)));
        graphics.State.SetD2DBrush(0, new GfxState.D2DBitmapBrush(5));
        graphics.State.AttachD2DPolyline(Handle, 0, [new(0, 0), new(8, 0), new(8, 8), new(0, 8)], 0);

        byte[] frame = Draw(graphics.LowerFrame(clock.NowMs));
        Assert.Equal((255, 0, 0), At(frame, 1, 0));                    // a texel's centre: that texel alone
        Assert.Equal((0, 0, 255), At(frame, 2, 3));
        Assert.Equal((0, 0, 255), At(frame, 7, 7));                    // past the bitmap: its edge texel, clamped
        Assert.Equal((255, 0, 0), At(frame, 0, 7));

        // Moved by op 0x398's translation, the image is kept and only the matrix changes.
        FrameItem before = Assert.Single(graphics.LowerFrame(clock.NowMs).Items);
        graphics.State.SetDrawingTranslation(Handle, 20, 0);
        FrameItem moved = Assert.Single(graphics.LowerFrame(clock.NowMs).Items);
        Assert.Same(before.Pixels, moved.Pixels);
        Assert.Equal(before.Matrix.TX + 20, moved.Matrix.TX);

        // New pixels in the surface (a movie's next frame) make the image again.
        Array.Fill<byte>(pixels, 255);
        Assert.True(graphics.ReplaceSurfacePixels(5, new RgbaImage(4, 4, pixels)));
        Assert.Equal((255, 255, 255), At(Draw(graphics.LowerFrame(clock.NowMs)), 21, 0));

        // A surface released under the brush draws nothing, which is said once.
        graphics.ReleaseSurface(5);
        Assert.Empty(graphics.LowerFrame(clock.NowMs).Items);
        Assert.Empty(graphics.LowerFrame(clock.NowMs).Items);
        Assert.Single(printed, line => line.Contains("its bitmap brush's surface 5 holds nothing"));
    }
}
