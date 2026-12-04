using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using Ome.Engine.Devices;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Xunit;

/// <summary>
/// AGE 4.43B's models in the port (docs/superpowers/specs/2026-12-03-koukaku-models-design.md §3.2 to §3.4): the mesh
/// slot's model and pictures, and the walk and lowering that draw them. Synthetic files only.
/// </summary>
public class MeshModelTests
{
    private static byte[] Text(string body) => Encoding.ASCII.GetBytes("xof 0303txt 0032\n" + body);

    // A square in the z = 0 plane, facing -z, with two materials: the first textured with EF002.BMP, the second with
    // EF009.BMP, which the catalog lacks.
    private static readonly byte[] Square = Text("""
        Frame Top { FrameTransformMatrix { 1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1;; }
         Mesh Square {
          4; -1;-1;0;, -1;1;0;, 1;1;0;, 1;-1;0;;
          2; 3;0,1,2;, 3;0,2,3;;
          MeshNormals { 1; 0;0;-1;; 2; 3;0,0,0;, 3;0,0,0;; }
          MeshTextureCoords { 4; 0;1;, 0;0;, 1;0;, 1;1;; }
          MeshMaterialList { 2; 2; 0,1;;
           Material { 1;1;1;1;; 0; 0;0;0;; 0;0;0;; TextureFilename { "EF002.BMP"; } }
           Material { 1;1;1;1;; 0; 0;0;0;; 0;0;0;; TextureFilename { "EF009.BMP"; } }
          }
         }
        }
        """);

    // Record 0 the script every catalog starts with; 1 the model; 2 its picture, a BMP under the AGF name.
    private static readonly (string Name, byte[] Bytes)[] Records =
    [
        ("SYSTEM4.BIN", [0x53, 0x59, 0x53, 0x34]),
        ("SQUARE.X", Square),
        ("EF002.AGF", Bmp24(2, 1, [(10, 20, 30), (40, 50, 60)])),
    ];

    private static ResourceMap Resources()
    {
        var catalog = Sys4AssetCatalog.Parse(SyntheticCatalog.Build(Records.Select(record => record.Name).ToArray()));
        return new ResourceMap(catalog, new Bytes(Records.ToDictionary(record => record.Name, record => record.Bytes)));
    }

    [Fact]
    public void ALoadKeepsTheModelWithItsPicturesAndANewClock()
    {
        var printed = new List<string>();
        var graphics = new Graphics(Resources(), new FrameClock(), new Sys4LogicalCanvas(16, 16), print: printed.Add);

        Assert.True(graphics.LoadMesh(1, 3, out string name));
        Assert.Equal("SQUARE.X", name);
        Scene3DHierarchy first = Assert.IsType<Scene3DHierarchy>(graphics.Scene3D.Meshes[3].Hierarchy);
        XModelMesh mesh = Assert.Single(first.Model.Root.Meshes);
        // EF002.BMP opens EF002.AGF, a BMP here, and Direct3D's X8R8G8B8 makes every texel's alpha 1.
        Scene3DTexture texture = Assert.IsType<Scene3DTexture>(first.TextureOf(mesh.Materials[0]));
        Assert.Equal("EF002.AGF", texture.Name);
        Assert.Equal(2, texture.AssetId);
        Assert.Equal(new byte[] { 30, 20, 10, 255, 60, 50, 40, 255 }, texture.Image.Pixels);
        // EF009.BMP is not in the catalog: its material draws untextured, and the port says so once.
        Assert.Null(first.TextureOf(mesh.Materials[1]));
        Assert.Equal(0, first.Clock);

        first.Clock = 1.5;
        Assert.True(graphics.LoadMesh(1, 3, out _));
        Scene3DHierarchy second = graphics.Scene3D.Meshes[3].Hierarchy!;
        Assert.NotSame(first, second);
        Assert.True(second.Generation > first.Generation);
        Assert.Equal(0, second.Clock);      // a new controller starts at 0
        Assert.Single(printed, line => line.Contains("EF009.BMP"));
    }

    [Fact]
    public void AFolderInATextureNameFindsNoRecord()
    {
        ResourceMap resources = Resources();

        Assert.NotNull(resources.ResolveMeshTexture("ef002.bmp"));
        Assert.Null(resources.ResolveMeshTexture(@"tex\EF002.BMP"));
    }

    // ---- the walk and the lowering (spec §3.3, §3.4) ----

    private const int Canvas = 64;

    // A white square of half-size 1 in its frame's z = 0 plane, facing -z, wound clockwise as the camera sees it; with
    // an animation that moves it along x over one second, when asked.
    private static XModel SquareModel(bool animated = false, string diffuse = "1;1;1;1")
        => XMeshDecoder.DecodeModel(Text($$"""
            Frame Top { FrameTransformMatrix { 1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1;; }
             Mesh Square {
              4; -1;-1;0;, -1;1;0;, 1;1;0;, 1;-1;0;;
              2; 3;0,1,2;, 3;0,2,3;;
              MeshNormals { 1; 0;0;-1;; 2; 3;0,0,0;, 3;0,0,0;; }
              MeshMaterialList { 1; 2; 0,0;; Material { {{diffuse}};; 0; 0;0;0;; 0;0;0;; } }
             }
            }
            {{(animated
                ? "AnimationSet Move { Animation { { Top } AnimationKey { 2; 2; 0;3;0,0,0;;, 4800;3;1,0,0;;; } } }"
                : "")}}
            """), "SQUARE.X");

    // A graphics native at 64 × 64 with white ambient light, and slot 0 holding the model: the camera at the origin
    // looks down +z.
    private static Graphics Scene(XModel model, out FrameClock clock)
    {
        clock = new FrameClock();
        var graphics = new Graphics(null, clock, new Sys4LogicalCanvas(Canvas, Canvas));
        graphics.SetAmbientLight(0xffffffff);
        Hold(graphics, 0, model);
        return graphics;
    }

    private static void Hold(Graphics graphics, int slot, XModel model)
    {
        graphics.Scene3D.SetMesh(slot, new Scene3DMesh(1, "SQUARE.X", Hierarchy: new Scene3DHierarchy(
            model, new Dictionary<string, Scene3DTexture>(), slot + 1)));
        graphics.State.SetMeshSlotModel(slot, true, model.IsAnimated);
    }

    // A model of slot 0 at handle, five units in front of the camera.
    private static void Place(GfxState gfx, long handle, int slot = 0, long blend = 0, long argb = 0xffffff)
    {
        gfx.SetModelMesh(handle, slot);
        gfx.SetModelColor(handle, blend, 0xff, argb);
        gfx.SetModelTranslation(handle, 0, 0, 5);
    }

    private static GfxState.PolygonVertex[] PolygonSquare(float x0, float y0, float x1, float y1)
        =>
        [
            new(x0, y0, 0, 0xff0000ff, 0, 0), new(x1, y0, 0, 0xff0000ff, 1, 0),
            new(x0, y1, 0, 0xff0000ff, 0, 1), new(x1, y1, 0, 0xff0000ff, 1, 1),
        ];

    [Fact]
    public void TheWalkTakesAModelBeforeAPolygonAndAnObjectOfItsHandleAndSkipsAnEmptySlot()
    {
        Graphics graphics = Scene(SquareModel(), out FrameClock clock);
        GfxState gfx = graphics.State;
        graphics.CreateSurface(2, 4, 4);
        graphics.PublishSurfacePixels(2, GraphicsTestSupport.Image(4, 4, (_, _) => [200, 100, 50, 255]));
        gfx.BindDraw(10, 2, 0, 0, 4, 4, 0, 0);
        gfx.CreatePolygon(10, PolygonSquare(0, 0, 4, 4), 0);
        Place(gfx, 10);
        Place(gfx, 11, slot: 7);           // slot 7 holds nothing: skipped, as native skips it, silently

        IReadOnlyList<RenderObject> walk = gfx.SnapshotVisibleObjects(clock.NowMs);

        Assert.Equal(3, walk.Count);
        Assert.Equal((10L, 0), (walk[0].Handle, walk[0].Mesh!.Value.Slot));
        Assert.NotNull(walk[1].Polygon);
        Assert.True(walk[2] is { Mesh: null, Polygon: null, Handle: 10 });
        // Its world: op 0x337's translation, since a transform op has run.
        Assert.Equal(5f, walk[0].Mesh!.Value.World.M43);
        Assert.False(walk[0].TimeVarying);
    }

    [Fact]
    public void AModelIsAnImageItemWithItsBlendOverTheBoxItDraws()
    {
        Graphics graphics = Scene(SquareModel(diffuse: "1;0.5;0.25;1"), out FrameClock clock);
        Place(graphics.State, 10, blend: 1, argb: 0xffffff);

        FrameDescription frame = graphics.LowerFrame(clock.NowMs);

        FrameItem item = Assert.Single(frame.Items);
        Assert.Equal((FrameItemKind.Texture, Graphics.MeshModelAssetId, true, 10L, BlendKind.Additive),
                     (item.Kind, item.AssetId, item.Dynamic, item.DynamicKey, item.Blend));
        // The square at z = 5 spans ±1/5 · cot(22.5°) of the view: about 15 pixels each side of the centre.
        RgbaImage image = item.Pixels!;
        Assert.InRange(image.Width, 30, 32);
        Assert.Equal(image.Width, image.Height);
        Assert.Equal((32 - image.Width / 2.0, 32 - image.Height / 2.0), (item.Matrix.TX, item.Matrix.TY), new Within(1));
        // The material's diffuse lit by white ambient light, alpha 1 where drawn.
        Assert.Equal(new byte[] { 255, 128, 64, 255 }, image.Pixels.AsSpan((image.Width * 4 + 4) * 4, 4).ToArray());

        var reference = new ReferenceRenderer(new Sys4LogicalCanvas(Canvas, Canvas));
        reference.Draw(frame);
        Assert.Equal(new byte[] { 255, 128, 64 }, reference.Pixels.AsSpan((32 * Canvas + 32) * 4, 3).ToArray());
        Assert.Equal(new byte[] { 0, 0, 0 }, reference.Pixels.AsSpan((2 * Canvas + 2) * 4, 3).ToArray());
    }

    [Fact]
    public void EachDrawAdvancesItsSlotByTheFrameDeltaAndThePinHoldsIt()
    {
        Graphics graphics = Scene(SquareModel(animated: true), out FrameClock clock);
        GfxState gfx = graphics.State;
        Place(gfx, 10);
        Place(gfx, 20);                   // a second model of the same slot
        Scene3DHierarchy slot = graphics.Scene3D.Meshes[0].Hierarchy!;
        Assert.True(gfx.SnapshotVisibleObjects(0).All(entry => entry.TimeVarying));
        Assert.True(gfx.ConsumePresentationReasons(100).HasFlag(GfxPresentationReason.ContinuousChannel));

        gfx.ConsumePresentationReasons(116);
        graphics.LowerFrame(116);
        Assert.Equal(0.032, slot.Clock, 9);  // 16 ms, once for each model

        gfx.PinModelTime(0.25);
        gfx.ConsumePresentationReasons(132);
        graphics.LowerFrame(132);
        Assert.Equal(0.25, slot.Clock);
        Assert.False(gfx.ConsumePresentationReasons(148).HasFlag(GfxPresentationReason.ContinuousChannel));
        Assert.True(gfx.SnapshotVisibleObjects(148).All(entry => !entry.TimeVarying));

        // The pose follows the clock: at 0.25 s the square has moved a quarter of a unit to the right.
        FrameItem at = Assert.Single(graphics.LowerFrame(148).Items, item => item.DynamicKey == 10);
        gfx.PinModelTime(0);
        FrameItem start = Assert.Single(graphics.LowerFrame(148).Items, item => item.DynamicKey == 10);
        Assert.True(at.Matrix.TX > start.Matrix.TX);
    }

    [Fact]
    public void APolygonBeforeAModelHidesItThereAndOneAfterItDoesNot()
    {
        foreach ((long polygon, bool hidden) in new[] { (5L, true), (20L, false) })
        {
            Graphics graphics = Scene(SquareModel(), out FrameClock clock);
            graphics.State.CreatePolygon(polygon, PolygonSquare(0, 0, Canvas, Canvas), 0);
            Place(graphics.State, 10);

            FrameDescription frame = graphics.LowerFrame(clock.NowMs);

            // The polygon at z 0 writes depth 0 over the canvas: a model after it passes nowhere and draws no item.
            Assert.Equal(hidden ? 0 : 1, frame.Items.Count(item => item.AssetId == Graphics.MeshModelAssetId));
        }
    }

    [Fact]
    public void ARangePresentDrawsNoModelAndAFrameRenderIntoATargetDoes()
    {
        Graphics graphics = Scene(SquareModel(), out FrameClock clock);
        GfxState gfx = graphics.State;
        Place(gfx, 10);
        IReadOnlyList<RenderObject> walk = gfx.SnapshotVisibleObjects(clock.NowMs);
        var plain = new RgbaImage(Canvas, Canvas, new byte[Canvas * Canvas * 4]);

        Assert.Equal(0, graphics.DrawObjectRange(plain, walk, 0, 100, sceneEffects: true));
        Assert.Equal(1, graphics.DrawObjectRange(plain, walk, 0, 100, sceneEffects: true, drawModels: true));
        Assert.Equal(255, plain.Pixels[(32 * Canvas + 32) * 4]);

        // Op 0x20c into a render target draws it into the surface; op 0x222 does not.
        graphics.CreateSurface(3, Canvas, Canvas);
        gfx.SelectRenderTarget(3);
        graphics.PresentObjectRange(0, 100);
        Assert.Equal(0, graphics.SurfacePixels(3)!.Pixels[(32 * Canvas + 32) * 4]);
        graphics.PresentFrame();
        Assert.Equal(255, graphics.SurfacePixels(3)!.Pixels[(32 * Canvas + 32) * 4]);
    }

    private sealed class Within(double tolerance) : IEqualityComparer<(double, double)>
    {
        public bool Equals((double, double) a, (double, double) b)
            => Math.Abs(a.Item1 - b.Item1) <= tolerance && Math.Abs(a.Item2 - b.Item2) <= tolerance;
        public int GetHashCode((double, double) value) => 0;
    }

    // A 24-bit bottom-up BMP of one row or more, each texel (blue, green, red).
    internal static byte[] Bmp24(int width, int height, (byte B, byte G, byte R)[] texels)
    {
        int stride = (width * 3 + 3) & ~3;
        var bytes = new byte[54 + stride * height];
        bytes[0] = (byte)'B';
        bytes[1] = (byte)'M';
        BitConverter.GetBytes(bytes.Length).CopyTo(bytes, 2);
        BitConverter.GetBytes(54).CopyTo(bytes, 10);
        BitConverter.GetBytes(40).CopyTo(bytes, 14);
        BitConverter.GetBytes(width).CopyTo(bytes, 18);
        BitConverter.GetBytes(height).CopyTo(bytes, 22);
        BitConverter.GetBytes((ushort)1).CopyTo(bytes, 26);
        BitConverter.GetBytes((ushort)24).CopyTo(bytes, 28);
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                (byte b, byte g, byte r) = texels[(height - 1 - y) * width + x];
                int at = 54 + y * stride + x * 3;
                (bytes[at], bytes[at + 1], bytes[at + 2]) = (b, g, r);
            }
        return bytes;
    }

    private sealed class Bytes(Dictionary<string, byte[]> files) : IAssetStore
    {
        public Stream Open(AssetEntry entry) => new MemoryStream(ReadAll(entry));
        public byte[] ReadAll(AssetEntry entry) => files[entry.Name];
        public (byte[] Bytes, bool Png) ReadImage(AssetEntry entry) => (ReadAll(entry), false);
    }
}
