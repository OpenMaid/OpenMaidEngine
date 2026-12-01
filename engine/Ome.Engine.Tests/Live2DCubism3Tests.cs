using System;
using System.Linq;
using System.Numerics;
using Ome.Engine.Devices;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Moc3;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Xunit;
using static Ome.Engine.Tests.Moc3TestWriter;

namespace Ome.Engine.Tests;

// AGE 4.85Q's Live2D slots under GfxRules.Live2DCubism3 (cubism3 design §3.3 to §3.5; Model/GfxState.Live2DCubism3.cs):
// the lowering of a Cubism 3 model into polygon items, the walk's order, and the ops that differ from 4.60B's. The
// screen and the canvas are 64 pixels square and the canvas one unit, so a point (x, y) in units lands at
// ((2x + 1) × 32, (1 - 2y) × 32).
public sealed class Live2DCubism3Tests
{
    private const long Handle = 10;

    // Three meshes: Normal (draw order 600, opacity 0.5), Added (400, additive) and Hidden (500, opacity 0). The file's
    // points run y down; the Core's flip turns (0, 0.25) into (0, -0.25), below the centre.
    internal static Moc3Model ThreeMeshes(byte normalFlags = 4)
    {
        var w = new Moc3TestWriter { PixelsPerUnit = 64f, OriginX = 32f, OriginY = 32f, Width = 64f, Height = 64f,
                                     DrawOrderMinimum = 400, DrawOrderMaximum = 600 };
        w.Bindings.Add(new());
        w.Parts.Add(new("PARTS", 0, [500f]));
        float[] uvs = [0f, 0f, 1f, 0f, 0f, 1f];
        w.Meshes.Add(new("Normal", 0, 0, -1, uvs, [0, 1, 2], [new MeshKeyform(0.5f, 600f, [0f, 0f, 0.25f, 0f, 0f, 0.25f])],
                         Flags: normalFlags));
        w.Meshes.Add(new("Added", 0, 0, -1, uvs, [0, 2, 1], [new MeshKeyform(1f, 400f, [-0.25f, 0f, 0f, 0f, -0.25f, -0.25f])],
                         Flags: 5));
        w.Meshes.Add(new("Hidden", 0, 0, -1, uvs, [0, 1, 2], [new MeshKeyform(0f, 500f, [0f, 0f, 0.25f, 0f, 0f, 0.25f])]));
        return Moc3Reader.Read(w.Build(), "test");
    }

    private static (Graphics Graphics, FrameClock Clock) WithModel(Moc3Model? model = null)
    {
        var clock = new FrameClock();
        var graphics = new Graphics(null, clock, new Sys4LogicalCanvas(64, 64)) { Live2DCubism3 = true };
        graphics.State.LoadLive2DCubism3Model(0, 0x1234, model ?? ThreeMeshes());
        graphics.State.LoadLive2DTexture(0, 0, 0x99);
        graphics.State.SetLive2DModelSlot(Handle, 0);
        return (graphics, clock);
    }

    [Fact]
    public void TheVisibleMeshesLowerInRenderOrderWithTheirOpacityAndBlend()
    {
        var (graphics, clock) = WithModel();

        FrameDescription frame = graphics.LowerFrame(clock.NowMs);

        // Added (render order 0), then Normal; Hidden's opacity is 0, and native's draw skips it.
        Assert.Equal(2, frame.Items.Count);
        Assert.All(frame.Items, item => Assert.Equal(FrameItemKind.Polygon, item.Kind));
        FramePolygonGeometry added = frame.Items[0].Polygon!, normal = frame.Items[1].Polygon!;
        Assert.Equal(FramePolygonBlend.Additive, added.Blend);
        Assert.Equal(FramePolygonBlend.Alpha, normal.Blend);
        Assert.Equal([1f, 0.5f], frame.Items.Select(item => item.Opacity));
        // No half pixel: Direct3D 11's pixel centres are the renderers'.
        Assert.Equal([(32f, 32f), (48f, 32f), (32f, 48f)], normal.Vertices.Select(v => (v.X, v.Y)));
        Assert.Equal([(0f, 0f), (1f, 0f), (0f, 1f)], normal.Vertices.Select(v => (v.U, v.V)));
        Assert.All(frame.Items, item => Assert.All(item.Polygon!.Vertices, v => Assert.Equal(0xffffffffu, v.Argb)));
        Assert.True(graphics.State.TryGetLive2DSlot(0)!.Cubism3!.Drawn);
    }

    [Fact]
    public void TheModelColourColoursEveryVertexAndAPartsOpacityTheItem()
    {
        var (graphics, clock) = WithModel();
        graphics.State.SetLive2DCubism3Color(0, 0x804020);
        graphics.State.SetLive2DCubism3PartOpacity(0, "PARTS", 0.5f);
        graphics.State.SetLive2DCubism3PartOpacity(0, "NONE", 0f);

        FrameDescription frame = graphics.LowerFrame(clock.NowMs);

        Assert.All(frame.Items, item => Assert.All(item.Polygon!.Vertices, v => Assert.Equal(0xff804020u, v.Argb)));
        Assert.Equal([0.5f, 0.25f], frame.Items.Select(item => item.Opacity));
    }

    [Fact]
    public void AMeshThatIsNotDoubleSidedLosesItsClockwiseTriangles()
    {
        // Native's rasterizer culls back faces with counter-clockwise fronts; Normal's triangle runs clockwise on the
        // y-down screen.
        var (graphics, clock) = WithModel(ThreeMeshes(normalFlags: 0));

        FrameDescription frame = graphics.LowerFrame(clock.NowMs);

        // Normal keeps no triangle, and the lowering makes no item of it.
        Assert.Equal([3], frame.Items.Select(item => item.Polygon!.Vertices.Length));
    }

    [Fact]
    public void TheRecordsTranslationMovesTheModelInPixelsWithYUp()
    {
        var (graphics, clock) = WithModel();
        graphics.State.SetLive2DModelTranslation(Handle, 8f, 4f, 0f);

        FrameDescription frame = graphics.LowerFrame(clock.NowMs);

        Assert.Equal([(40f, 28f), (56f, 28f), (40f, 44f)], frame.Items[1].Polygon!.Vertices.Select(v => (v.X, v.Y)));
    }

    [Fact]
    public void AtOneHandleTheRecordDrawsBeforeTheDrawing()
    {
        // gfx_render_frame_walk@0x4eade0 takes a drawing first only while its handle is below the Live2D record's.
        var (graphics, clock) = WithModel();
        graphics.State.SetD2DBrush(0, new GfxState.D2DSolidBrush(0xff00ff00));
        graphics.State.AttachD2DEllipse(Handle, 0, 32, 32, 10, 10, 0);

        var objects = graphics.State.SnapshotVisibleObjects(clock.NowMs);

        Assert.Equal(2, objects.Count);
        Assert.NotNull(objects[0].Live2D);
        Assert.NotNull(objects[1].Drawing);
    }

    // ---- wrapped coordinates and masks (cubism3 design §3.7) ----

    // A square from (x0, y0) to (x1, y1) in pixels as two triangles, its texture coordinates from (u0, 0) to (u1, 1).
    private static FramePolygonVertex[] Quad(float x0, float y0, float x1, float y1, uint argb, float u0 = 0f,
                                             float u1 = 1f)
        =>
        [
            new(x0, y0, argb, u0, 0f), new(x1, y0, argb, u1, 0f), new(x0, y1, argb, u0, 1f),
            new(x1, y0, argb, u1, 0f), new(x1, y1, argb, u1, 1f), new(x0, y1, argb, u0, 1f),
        ];

    [Fact]
    public void AWrappedTextureRepeatsWhereAClampedOneKeepsItsEdge()
    {
        byte[] texture = [255, 0, 0, 255, 0, 0, 255, 255, 0, 255, 0, 255];          // red, blue, green
        byte[] Draw(float u0, float u1, FramePolygonAddressing addressing)
        {
            var pixels = new byte[6 * 1 * 4];
            SoftwareAffineRasterizer.DrawPolygonRgba(pixels, 6, 1, Quad(0, 0, 6, 1, 0xffffffff, u0, u1),
                                                     FramePolygonBlend.Replace, 1f, texture, 3, 1, null, 0, 0,
                                                     addressing);
            return pixels;
        }

        Assert.Equal(Draw(0f, 1f, FramePolygonAddressing.Wrap), Draw(1f, 2f, FramePolygonAddressing.Wrap));
        // Clamped, every pixel past the texture's right edge is its last texel.
        byte[] clamped = Draw(1f, 2f, FramePolygonAddressing.Clamp);
        Assert.All(Enumerable.Range(0, 6), x => Assert.Equal([0, 255, 0, 255], clamped.AsSpan(x * 4, 4).ToArray()));
        // Wrapped, the first pixel blends the last texel into the first, as a repeating sampler does.
        byte[] wrapped = Draw(0f, 1f, FramePolygonAddressing.Wrap);
        Assert.Equal([191, 64, 0, 255], wrapped.AsSpan(0, 4).ToArray());
    }

    [Fact]
    public void AMasksCoverageMultipliesTheSourceAlphaAtThePixelsCentre()
    {
        // Coverage 0 on the left texel and 1 on the right, over the four pixels' width.
        var coverage = new RgbaImage(2, 1, [255, 255, 255, 0, 255, 255, 255, 255]);
        var mask = new FramePolygonMask(coverage, 1, new Affine2D(0.25, 0, 0, 1, 0, 0));
        var pixels = new byte[4 * 1 * 4];

        SoftwareAffineRasterizer.DrawPolygonRgba(pixels, 4, 1, Quad(0, 0, 4, 1, 0xffffffff), FramePolygonBlend.Alpha,
                                                 1f, null, 0, 0, null, 0, 0, mask: mask);

        Assert.Equal([0, 0, 0, 0], pixels.AsSpan(0, 4).ToArray());
        Assert.Equal([255, 255, 255, 255], pixels.AsSpan(12, 4).ToArray());
        Assert.InRange(pixels[4], 1, 254);                                          // between the texels
    }

    // A mask mesh, the left half of a square, with an opacity of 0, and the square, masked by it: a point (x, y) of the
    // file lands at ((2x + 1) × 32, (1 + 2y) × 32).
    private static Moc3Model Masked(byte maskedFlags = 4)
    {
        var w = new Moc3TestWriter { PixelsPerUnit = 64f, OriginX = 32f, OriginY = 32f, Width = 64f, Height = 64f,
                                     DrawOrderMinimum = 400, DrawOrderMaximum = 600 };
        w.Bindings.Add(new());
        w.Parts.Add(new("PARTS", 0, [500f]));
        float[] uvs = [0f, 0f, 1f, 0f, 0f, 1f, 1f, 1f];
        ushort[] square = [0, 1, 2, 1, 3, 2];
        w.Meshes.Add(new("Mask", 0, 0, -1, uvs, square,
                         [new MeshKeyform(0f, 500f, [-0.25f, -0.25f, 0f, -0.25f, -0.25f, 0.25f, 0f, 0.25f])]));
        w.Meshes.Add(new("Square", 0, 0, -1, uvs, square,
                         [new MeshKeyform(1f, 600f, [-0.25f, -0.25f, 0.25f, -0.25f, -0.25f, 0.25f, 0.25f, 0.25f])],
                         Flags: maskedFlags, Masks: [0]));
        return Moc3Reader.Read(w.Build(), "test");
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AMaskedMeshDrawsOnlyWhereItsMasksCover(bool inverted)
    {
        var (graphics, clock) = WithModel(Masked(inverted ? (byte)12 : (byte)4));

        FrameDescription frame = graphics.LowerFrame(clock.NowMs);

        // The mask mesh's opacity is 0, so the square alone is drawn, masked and wrapped.
        FramePolygonGeometry square = Assert.Single(frame.Items).Polygon!;
        Assert.NotNull(square.Mask);
        Assert.Equal(FramePolygonAddressing.Wrap, square.Addressing);
        var reference = new ReferenceRenderer(new Sys4LogicalCanvas(64, 64));
        reference.Draw(frame);
        byte At(int x, int y) => reference.Pixels[(y * 64 + x) * 4];
        Assert.Equal(inverted ? 0 : 255, At(20, 32));                              // under the mask
        Assert.Equal(inverted ? 255 : 0, At(44, 32));                              // the square's right half
        Assert.Equal(0, At(8, 32));                                                // outside the square
    }

    [Fact]
    public void MeshesWithTheSameMasksInAnyOrderShareAGroup()
    {
        var w = new Moc3TestWriter();
        w.Bindings.Add(new());
        w.Parts.Add(new("PARTS", 0, [500f]));
        float[] uvs = [0f, 0f, 1f, 0f, 0f, 1f];
        MeshKeyform[] keyforms = [new MeshKeyform(1f, 500f, [0f, 0f, 0.25f, 0f, 0f, 0.25f])];
        foreach (string id in new[] { "A", "B" }) w.Meshes.Add(new(id, 0, 0, -1, uvs, [0, 1, 2], keyforms));
        w.Meshes.Add(new("AB", 0, 0, -1, uvs, [0, 1, 2], keyforms, Masks: [0, 1]));
        w.Meshes.Add(new("BA", 0, 0, -1, uvs, [0, 1, 2], keyforms, Masks: [1, 0]));
        w.Meshes.Add(new("JustA", 0, 0, -1, uvs, [0, 1, 2], keyforms, Masks: [0]));

        (int[][] groups, int[] meshGroups) = GfxState.Live2DCubism3MaskGroups(Moc3Reader.Read(w.Build(), "test"));

        Assert.Equal([[0, 1], [0]], groups);
        Assert.Equal([-1, -1, 0, 0, 1], meshGroups);
    }

    // ---- the ops under the rule ----

    private const int Exit = 0x2, LoadModel = 0x341, LoadTexture = 0x345, RotateOp = 0x348, RotationTween = 0x34c,
                      LoadMotion = 0x34e, ColorOp = 0x34f, StopMotions = 0x350, PartOpacity = 0x351,
                      FadeOverride = 0x352;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4485");

    private static Operand I(long value) => new(0, value);
    private static Operand F(float value) => new(1, unchecked((uint)BitConverter.SingleToInt32Bits(value)));

    private static (VirtualMachine Vm, RecordingWaits Host) Run(params (int, Operand[])[] ops)
    {
        var all = ops.Append((Exit, Array.Empty<Operand>())).ToList();
        var script = ScriptAssembler.Assemble(Table, "AGE485Q", all, ["PARTS"]);
        var host = new RecordingWaits();
        var graphics = new Graphics(null, new FrameClock(), new Sys4LogicalCanvas(1600, 900)) { Live2DCubism3 = true };
        var vm = new VirtualMachine(script, Table, host, build: EngineBuilds.Age485Q, graphics: graphics);
        vm.Run();
        return (vm, host);
    }

    [Fact]
    public void Age485QsGraphicsRulesAre482JsWithCubism3()
    {
        // 4.85Q's other graphics rules are its Direct2D slot counts and op 0x9's slot release (the triage's).
        Assert.Equal(EngineBuilds.Age482J.Rules.Gfx with
                     {
                         D2DBrushSlots = 100, D2DTextFormatSlots = 100, D2DTextLayoutSlots = 1000,
                         SceneResetReleasesLive2DSlots = true, Live2DCubism3 = true,
                     },
                     EngineBuilds.Age485Q.Rules.Gfx);
        Assert.False(EngineBuilds.Age460B.Rules.Gfx.Live2DCubism3);
    }

    [Fact]
    public void BtlsOpsKeepTheMotionsAndTheFadeOverrideInSeconds()
    {
        // BTL: the model and its texture, 352 <slot> 0 0, then 34E <motion> 0 <slot> 1 (cubism3 design §3.4).
        var (vm, host) = Run(
            (LoadModel, [I(0x4c8e), I(2)]),
            (LoadTexture, [I(0x4f9a), I(2), I(0)]),
            (FadeOverride, [I(2), I(0), I(0)]),
            (FadeOverride, [I(2), I(1), I(250)]),
            (FadeOverride, [I(2), I(1), I(-1)]),                  // a negative duration changes nothing
            (LoadMotion, [I(0x5274), I(0), I(2), I(-1)]),         // any loop operand but 0 loops
            (LoadMotion, [I(0x5275), I(1), I(2), I(0)]));

        Assert.Equal("exit", vm.HaltReason);
        Assert.Empty(host.Diagnostics);
        GfxState.Live2DSlot slot = vm.Gfx.TryGetLive2DSlot(2)!;
        GfxState.Live2DCubism3Model model = slot.Cubism3!;
        Assert.Equal(0x4f9a, slot.Textures[0]);
        Assert.Equal((0x5274L, 0x5275L, true, 1L), (model.MotionA, model.MotionB, model.Loop, model.Which));
        Assert.Equal((0f, 0.25f), (model.FadeIn, model.FadeOut));
    }

    [Fact]
    public void AFailedTextureIsReportedAndTheScriptGoesOn()
    {
        // op_0x345_load_live2d_texture@0x45f7f0 shows its own message box and goes on: a slot with no model, and a
        // texture number of 10 or more.
        var (vm, host) = Run(
            (LoadTexture, [I(0x4f9a), I(4), I(0)]),
            (LoadModel, [I(0x4c8e), I(4)]),
            (LoadTexture, [I(0x4f9a), I(4), I(10)]),
            (LoadTexture, [I(0x4f9b), I(4), I(1)]));

        Assert.Equal("exit", vm.HaltReason);
        Assert.Empty(host.Diagnostics);
        Assert.Equal(2, host.Warnings.Count(w => w.Contains("L2Dテクスチャファイル")));
        Assert.Equal([-1L, 0x4f9b], vm.Gfx.TryGetLive2DSlot(4)!.Textures.Take(2));
    }

    [Fact]
    public void TheEmptiedOpsDoNothingAndTheSlotOpsLeaveAnEmptySlotAlone()
    {
        var (vm, host) = Run(
            (RotateOp, [I(Handle), F(0f), F(0f), F(1f), F(45f)]),
            (RotationTween, [I(Handle), I(0), I(100), F(0f), F(0f), F(1f), F(45f)]),
            (ColorOp, [I(3), I(0x804020)]),
            (StopMotions, [I(3)]),
            (PartOpacity, [I(3), new Operand(2, 0), I(128)]),
            (FadeOverride, [I(3), I(0), I(100)]));

        Assert.Equal("exit", vm.HaltReason);
        Assert.Empty(host.Diagnostics);
        Assert.Null(vm.Gfx.TryGetLive2DSlot(3));
        Assert.Null(vm.Gfx.TryGetLive2DModel(Handle));
    }

    [Fact]
    public void Op0x350StopsALoadedSlotsMotions()
    {
        var (vm, _) = Run((LoadModel, [I(0x4c8e), I(1)]), (LoadMotion, [I(0x5275), I(1), I(1), I(0)]),
                          (StopMotions, [I(1)]));

        Assert.Equal(0L, vm.Gfx.TryGetLive2DSlot(1)!.Cubism3!.Which);
    }

    [Fact]
    public void Op0x34fSetsTheModelColour()
    {
        var (vm, _) = Run((LoadModel, [I(0x4c8e), I(1)]), (ColorOp, [I(1), I(0x804020)]));

        Assert.Equal(new Vector3(0x80 / 255f, 0x40 / 255f, 0x20 / 255f), vm.Gfx.TryGetLive2DSlot(1)!.Cubism3!.ModelColor);
    }
}
