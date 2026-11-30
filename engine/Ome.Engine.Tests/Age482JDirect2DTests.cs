using System;
using System.Linq;
using System.Numerics;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Xunit;

/// <summary>
/// AGE 4.82J's Direct2D drawing, milestone 1 of docs/superpowers/specs/2026-11-30-direct2d-drawing-design.md (§3.1,
/// §3.2): the handlers' slots and operand reads, native's traces and the halts for indices native does not check, the
/// drawings' lifetime beside the other maps, and the drawing's scale channel (docs/engine-re.md, "4.82J's Direct2D
/// drawing").
/// </summary>
public class Age482JDirect2DTests
{
    private const int Imm = 0, Float = 1, Str = 2, GlobalInt = 3, GlobalFloat = 4;
    private const int Exit = 0x2, MovFloat = 0x2d5, SetAnimationControl = 0x242;
    private const int SolidBrush = 0x384, RadialBrush = 0x386, TextFormat = 0x387, Alignment = 0x388, TextLayout = 0x389,
                      AttachText = 0x38f, AttachEllipse = 0x390, ReleaseBrush = 0x392, SetScale = 0x396,
                      AnimateScale = 0x399;
    private const long Handle = 0x76c;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4482");

    private static Operand I(long value) => new(Imm, value);
    private static Operand F(float value) => new(Float, unchecked((uint)BitConverter.SingleToInt32Bits(value)));
    private static Operand S(int index) => new(Str, index);
    private static Operand G(int address) => new(GlobalInt, address);
    private static Operand GF(int address) => new(GlobalFloat, address);

    private static (VirtualMachine Vm, RecordingWaits Waits) Run(string[] strings, int fontLineSpacePer,
                                                                 params (int, Operand[])[] ops)
    {
        var waits = new RecordingWaits();
        Script script = ScriptAssembler.Assemble(Table, "GAMESTART.BIN", ops.Append((Exit, [])).ToList(), strings);
        var vm = new VirtualMachine(script, Table, waits, new VmOptions(FontLineSpacePer: fontLineSpacePer),
                                    build: EngineBuilds.Age482J);
        vm.Run();
        return (vm, waits);
    }

    private static (VirtualMachine Vm, RecordingWaits Waits) Run(params (int, Operand[])[] ops)
        => Run([], 0, ops);

    [Fact]
    public void ASolidBrushPacksItsAlphaOverTheColourAndTheSlotReleasesIt()
    {
        // op 0x384@0x441830 keeps an alpha above 255 at 255 and drops the colour's high byte.
        var (vm, _) = Run((SolidBrush, [I(1), I(0x1ff), I(0x12345678)]), (SolidBrush, [I(2), I(0x80), I(0xffdc90)]));
        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(new GfxState.D2DSolidBrush(0xff345678), vm.Gfx.TryGetD2DBrush(1));
        Assert.Equal(new GfxState.D2DSolidBrush(0x80ffdc90), vm.Gfx.TryGetD2DBrush(2));

        (vm, _) = Run((SolidBrush, [I(1), I(0xff), I(0xffffff)]), (ReleaseBrush, [I(1)]));
        Assert.Null(vm.Gfx.TryGetD2DBrush(1));
    }

    [Fact]
    public void ARadialGradientReadsItsThreeArraysAndRefusesFewerThanTwoStops()
    {
        // SELACT's vignette: three stops from a float array and two integer arrays.
        float[] positions = [0f, 0.6f, 1f];
        long[] alphas = [0, 0x40, 0x1c0], colors = [0x000000, 0x102030, 0x7f405060];
        var ops = Enumerable.Range(0, 3).SelectMany(index => new (int, Operand[])[]
        {
            (MovFloat, [GF(0x10 + index), F(positions[index])]),
            (0x55, [G(0x400 + index), I(alphas[index])]),
            (0x55, [G(0x410 + index), I(colors[index])]),
        }).Append((RadialBrush, [I(0), GF(0x10), G(0x400), G(0x410), I(3), I(800), I(450), I(0), I(0), I(200), I(100)]))
          .ToArray();
        var (vm, _) = Run(ops);

        var brush = Assert.IsType<GfxState.D2DRadialGradientBrush>(vm.Gfx.TryGetD2DBrush(0));
        Assert.Equal(new GfxState.D2DRadialGradientBrush(
            [new(0f, 0x00000000), new(0.6f, 0x40102030), new(1f, 0xc0405060)], 800, 450, 0, 0, 200, 100), brush);

        // A count of 1 traces ComCRadialBrush's error and leaves the slot as it was.
        (vm, RecordingWaits waits) = Run((SolidBrush, [I(0), I(0xff), I(0)]),
            (RadialBrush, [I(0), GF(0x10), G(0x400), G(0x410), I(1), I(0), I(0), I(0), I(0), I(1), I(1)]));
        Assert.Equal(new GfxState.D2DSolidBrush(0xff000000), vm.Gfx.TryGetD2DBrush(0));
        Assert.Contains(waits.Warnings, warning => warning.Contains("関数：ComCRadialBrush エラー：基点数1は不正です．"));
    }

    [Theory]
    [InlineData(0, 24f)]      // the baseline at 80% of the line
    [InlineData(80, 24f)]     // 天冥のコンキスタ's FONTLINESPACE: 80 × 30 / 100
    [InlineData(50, 15f)]
    public void ATextFormatSpacesItsLinesUniformlyWhenAsked(int fontLineSpacePer, float baseline)
    {
        string family = new('游', 40);
        var (vm, _) = Run([family, "メイリオ"], fontLineSpacePer,
                          (TextFormat, [I(1), S(0), I(0x14), I(400), I(5), I(0), I(1), I(10)]),
                          (TextFormat, [I(2), S(1), F(18.5f), I(700), I(5), I(1), I(0), I(10)]));

        GfxState.D2DTextFormat uniform = vm.Gfx.TryGetD2DTextFormat(1)!;
        Assert.Equal(new string('游', 31), uniform.Family);           // 32 UTF-16 units with the terminator
        Assert.Equal((20f, 400, 5, 0), (uniform.Size, uniform.Weight, uniform.Stretch, uniform.Style));
        Assert.Equal(30f, uniform.LineHeight);                         // the size plus the extra
        Assert.Equal(baseline, uniform.Baseline!.Value, 4);
        Assert.Equal((0, 0), (uniform.TextAlignment, uniform.ParagraphAlignment));

        GfxState.D2DTextFormat plain = vm.Gfx.TryGetD2DTextFormat(2)!;
        Assert.Equal(("メイリオ", 18.5f, 700, 1), (plain.Family, plain.Size, plain.Weight, plain.Style));
        Assert.Null(plain.LineHeight);
        Assert.Null(plain.Baseline);
    }

    [Fact]
    public void AlignmentsSetEachValueThatIsNotNegativeAndALayoutKeepsTheFormatItCopied()
    {
        var (vm, waits) = Run(["名前"], 0,
            (TextFormat, [I(1), S(0), I(20), I(400), I(5), I(0), I(1), I(0)]),
            (TextLayout, [I(3), I(1), I(490), I(120), S(0), I(0x746c6664)]),
            (Alignment, [I(1), I(2), I(1)]),
            (Alignment, [I(1), I(-1), I(2)]),
            (Alignment, [I(4), I(0), I(0)]));

        GfxState.D2DTextFormat format = vm.Gfx.TryGetD2DTextFormat(1)!;
        Assert.Equal((2, 2), (format.TextAlignment, format.ParagraphAlignment));
        Assert.Equal((0, 0), (vm.Gfx.TryGetD2DTextLayout(3)!.Format.TextAlignment,
                              vm.Gfx.TryGetD2DTextLayout(3)!.Format.ParagraphAlignment));
        Assert.Contains(waits.Warnings, warning => warning.Contains(
            "関数：SetTextAlign エラー：テキストフォーマットが作成されていません． FormatNo=4"));
    }

    [Fact]
    public void ATextLayoutMakesBackslashNALineFeedAndReleasesItsSlotBeforeItsChecks()
    {
        var (vm, waits) = Run(["一行目\\n二行目", ""], 0,
            (TextFormat, [I(1), S(0), I(20), I(400), I(5), I(0), I(1), I(0)]),
            (TextLayout, [I(1), I(1), I(490), I(120), S(0), I(0x746c6664)]),
            (TextLayout, [I(2), I(1), I(490), I(120), S(0), I(0)]),
            (TextLayout, [I(3), I(1), I(490), I(120), S(0), I(0)]),
            (TextLayout, [I(2), I(1), I(490), I(120), S(1), I(0)]),
            (TextLayout, [I(3), I(5), I(490), I(120), S(0), I(0)]));

        GfxState.D2DTextLayout layout = vm.Gfx.TryGetD2DTextLayout(1)!;
        Assert.Equal("一行目\n二行目", layout.Text);
        Assert.Equal((490f, 120f, 0x746c6664L), (layout.MaxWidth, layout.MaxHeight, layout.Feature));
        // An empty text and an empty format leave their slots empty, with native's traces.
        Assert.Null(vm.Gfx.TryGetD2DTextLayout(2));
        Assert.Null(vm.Gfx.TryGetD2DTextLayout(3));
        Assert.Contains(waits.Warnings, warning => warning.Contains("関数：CTextLayout エラー：空文字が指定されました． FormatNo=1"));
        Assert.Contains(waits.Warnings, warning => warning.Contains(
            "関数：CTextLayout エラー：テキストフォーマットが作成されていません． FormatNo=5"));
    }

    [Theory]
    [InlineData(SolidBrush, 10)]
    [InlineData(ReleaseBrush, -1)]
    [InlineData(TextLayout, 100)]
    public void ASlotOutsideItsTableHalts(int op, long slot)
    {
        (int, Operand[]) instruction = op switch
        {
            SolidBrush => (op, [I(slot), I(0xff), I(0)]),
            ReleaseBrush => (op, [I(slot)]),
            _ => (op, [I(slot), I(1), I(10), I(10), S(0), I(0)]),
        };
        var (vm, _) = Run(["x"], 0, instruction);
        Assert.StartsWith("index-out-of-range:", vm.HaltReason);
    }

    [Fact]
    public void TheAttachOpsMakeTheDrawingAndOtherOpsMakeAnUnmadeRecord()
    {
        var (vm, _) = Run(
            (AttachText, [I(Handle), I(1), I(1), I(0xd7), I(0x2a8), I(0)]),
            (AttachEllipse, [I(0x61a80), I(0), I(800), I(450), I(920), I(920), I(0)]),
            (AttachText, [I(0x61a81), I(1), I(7), I(0), I(0), I(4)]),
            (AttachEllipse, [I(0x61a81), I(2), I(1), I(2), I(3), I(4), I(2)]),
            (SetAnimationControl, [I(0x10), I(1)]),
            (SetScale, [I(0x11), I(800), I(450), I(100), I(0)]),
            (AnimateScale, [I(0x12), I(0), I(200), I(800), I(450), I(100), I(100)]));

        GfxState.GfxDrawing text = vm.Gfx.TryGetDrawing(Handle)!;
        Assert.True(text.Made);
        Assert.Equal((GfxState.D2DDrawingKind.TextLayout, 1, 1, 215f, 680f, 0L),
                     (text.Kind, text.BrushSlot, text.LayoutSlot, text.X, text.Y, text.Options));
        GfxState.GfxDrawing ellipse = vm.Gfx.TryGetDrawing(0x61a80)!;
        Assert.Equal((GfxState.D2DDrawingKind.Ellipse, 800f, 450f, 920f, 920f, 0f),
                     (ellipse.Kind, ellipse.X, ellipse.Y, ellipse.RadiusX, ellipse.RadiusY, ellipse.Stroke));
        // An ellipse keeps the layout slot the record held.
        Assert.Equal((GfxState.D2DDrawingKind.Ellipse, 7), (vm.Gfx.TryGetDrawing(0x61a81)!.Kind,
                                                          vm.Gfx.TryGetDrawing(0x61a81)!.LayoutSlot));
        // Op 0x242 and the scale ops make records that draw nothing; op 0x399 arms only a made drawing.
        Assert.Equal((false, 1L), (vm.Gfx.TryGetDrawing(0x10)!.Made, vm.Gfx.TryGetDrawing(0x10)!.AnimationControl));
        Assert.Equal((false, true), (vm.Gfx.TryGetDrawing(0x11)!.Made, vm.Gfx.TryGetDrawing(0x11)!.TransformOn));
        Assert.Equal((false, false), (vm.Gfx.TryGetDrawing(0x12)!.Made, vm.Gfx.TryGetDrawing(0x12)!.Animating));
    }

    private static GfxState Drawing(long handle = Handle)
    {
        var gfx = new GfxState();
        gfx.AttachD2DTextLayout(handle, 1, 1, 10, 20, 0);
        return gfx;
    }

    [Fact]
    public void ADrawingLivesAsAPolygonDoes()
    {
        // The erase drops it.
        GfxState gfx = Drawing();
        gfx.Release(Handle);
        Assert.Null(gfx.TryGetDrawing(Handle));

        // The clone copies it whole, with or without an object at the source, and the copy is its own.
        gfx = Drawing();
        gfx.SetDrawingScale(Handle, 800, 450, 1, 0);
        Assert.True(gfx.CloneObject(Handle, 0x900));
        GfxState.GfxDrawing copy = gfx.TryGetDrawing(0x900)!;
        Assert.Equal((true, 10f, 20f, true), (copy.Made, copy.X, copy.Y, copy.TransformOn));
        copy.X = 99;
        Assert.Equal(10f, gfx.TryGetDrawing(Handle)!.X);

        // The swap exchanges objects only.
        gfx.SwapObjects(Handle, 0x901);
        Assert.NotNull(gfx.TryGetDrawing(Handle));
        Assert.Null(gfx.TryGetDrawing(0x901));

        // Op 0x1f6 and op 0x9 empty the map.
        gfx.ClearRetainedObjects();
        Assert.Equal(0, gfx.DrawingCount);
        gfx = Drawing();
        gfx.ResetSceneContext();
        Assert.Equal(0, gfx.DrawingCount);

        // The brush and text slots stay through both.
        gfx.SetD2DBrush(1, new GfxState.D2DSolidBrush(0xffffffff));
        gfx.ClearRetainedObjects();
        gfx.ResetSceneContext();
        Assert.NotNull(gfx.TryGetD2DBrush(1));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ANumberedLoadClearsTheDrawingsWhereTheCatalogSaysSo(bool createObjectBit1)
    {
        // 0x4353d0 calls retained_gfx_objects_clear@0x4c4200 under set:CreateObject bit 1; a save holds no drawing.
        Graphics graphics = Graphics.Headless();
        graphics.State.AttachD2DTextLayout(Handle, 1, 1, 0, 0, 0);
        graphics.State.SetD2DBrush(1, new GfxState.D2DSolidBrush(0xffffffff));

        graphics.ReadSaveRecords(graphics.State.CapturePersistenceSnapshot(), releaseAllSurfaces: false,
                                 createObjectBit1);

        Assert.Equal(createObjectBit1 ? 0 : 1, graphics.State.DrawingCount);
        Assert.NotNull(graphics.State.TryGetD2DBrush(1));
    }

    [Fact]
    public void OpThreeNineSixScalesAboutItsCentreAtOnce()
    {
        var (vm, _) = Run((AttachText, [I(Handle), I(1), I(1), I(0), I(0), I(0)]),
                          (SetScale, [I(Handle), I(800), I(450), I(50), I(200)]));
        GfxState.GfxDrawing drawing = vm.Gfx.TryGetDrawing(Handle)!;
        Assert.True(drawing.TransformOn);
        Assert.Equal((0.5f, 2f, 800f, 450f), (drawing.ScaleX, drawing.ScaleY, drawing.CenterX, drawing.CenterY));
        Assert.Equal(new Matrix3x2(0.5f, 0, 0, 2f, 400f, -450f), drawing.ScaleMatrix);
    }

    [Fact]
    public void TheScaleAnimationWaitsItsDelayThenBlendsItsValuesLinearly()
    {
        // SHOWPOP: 100% by 0% about the screen's centre, then open to 100% by 100% over 200 ms.
        GfxState gfx = Drawing();
        gfx.SetDrawingScale(Handle, 800, 450, 1, 0);
        gfx.AnimateDrawingScale(Handle, 100, 200, 800, 450, 1, 1);
        GfxState.GfxDrawing drawing = gfx.TryGetDrawing(Handle)!;
        Assert.True(gfx.HasActiveTimedPresentation(5000));              // armed, its start not yet taken

        gfx.SnapshotVisibleObjects(1000);                                // the first draw takes the start
        Assert.Equal(1000, drawing.StartMs);
        Assert.Equal(new Matrix3x2(1, 0, 0, 0, 0, 450), drawing.Evaluate(1100, out bool running));
        Assert.True(running);                                            // the delay holds the matrix

        // Half way: the y scale is half, the centre unchanged.
        Assert.Equal(new Matrix3x2(1, 0, 0, 0.5f, 0, 225), drawing.Evaluate(1200, out running));
        Assert.True(running);
        Assert.Equal(0f, drawing.ScaleY);                                // the values do not move while it runs
        Assert.True(gfx.HasActiveTimedPresentation(1200));
        Assert.False(gfx.HasActiveTimedPresentation(1300));

        // At its end the targets become the values and the animation stops.
        Assert.Equal(Matrix3x2.Identity, drawing.Evaluate(1300, out running));
        Assert.False(running);
        Assert.Equal((1f, 1f, false, 0L, 0L), (drawing.ScaleX, drawing.ScaleY, drawing.Animating, drawing.StartMs,
                                               drawing.ScaleDurationMs));
        Assert.Equal((0f, 0f), (drawing.TargetScaleX, drawing.TargetScaleY));
    }

    [Fact]
    public void OnlyADrawnDrawingSteps()
    {
        // gfx_object_draw_d2d@0x4ce940 evaluates the transform, and the walk draws only a made drawing: a record op 0x242
        // made keeps an armed channel (set here by hand, as no op arms an unmade one) where it was.
        GfxState gfx = Drawing();
        gfx.SetOneShotAnimationControl(0x900, 0);
        GfxState.GfxDrawing unmade = gfx.TryGetDrawing(0x900)!;
        unmade.Animating = true;
        unmade.ScaleDurationMs = 100;
        gfx.AnimateDrawingScale(Handle, 0, 100, 0, 0, 2, 2);

        gfx.SnapshotVisibleObjects(500);
        gfx.SnapshotVisibleObjects(700);

        Assert.Equal((false, 2f), (gfx.TryGetDrawing(Handle)!.Animating, gfx.TryGetDrawing(Handle)!.ScaleX));
        Assert.Equal((true, 0L), (unmade.Animating, unmade.StartMs));
    }

    [Fact]
    public void TheCompleteAllRequestEndsTheAnimationUnlessOpTwoFourTwoExemptsIt()
    {
        GfxState gfx = Drawing();
        gfx.AttachD2DTextLayout(0x900, 1, 1, 0, 0, 0);
        gfx.SetOneShotAnimationControl(0x900, 1);
        gfx.AnimateDrawingScale(Handle, 0, 1000, 0, 0, 2, 2);
        gfx.AnimateDrawingScale(0x900, 0, 1000, 0, 0, 3, 3);
        gfx.SnapshotVisibleObjects(1000);

        // The exempt one keeps out of the effect wait too.
        Assert.True(gfx.HasActiveTimedPresentation(1500));
        gfx.ResetAnimClock();                                            // op 0x243
        GfxState.GfxDrawing ended = gfx.TryGetDrawing(Handle)!, exempt = gfx.TryGetDrawing(0x900)!;
        Assert.Equal((false, 2f), (ended.Animating, ended.ScaleX));
        Assert.True(exempt.Animating);
        Assert.False(gfx.HasActiveTimedPresentation(1500));

        // Its own end clears the control word's bit 0, as native's evaluation does.
        exempt.Evaluate(2000, out _);
        Assert.Equal((false, 0L, 3f), (exempt.Animating, exempt.AnimationControl, exempt.ScaleX));
    }
}
