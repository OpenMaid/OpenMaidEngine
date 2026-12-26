using System;
using System.Collections.Generic;
using System.IO;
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
/// AGE 4.82J's 3D scene (docs/engine-re.md, "4.82J's CMO meshes and leaves"): its DirectX Tool Kit lights, its
/// <c>.CMO</c> leaves drawn as BasicEffect draws them, its plain leaf step and its effects at Direct3D 11's pixel
/// centres, the rules <see cref="GfxRules.DirectXToolKitEffects"/>, <see cref="GfxRules.PlainLeafStep"/> and
/// <see cref="GfxRules.Direct3D11PixelCentres"/>. The models are written for the tests (<see cref="CmoTestFiles"/>),
/// but for the workspace tests, which read 天冥のコンキスタ's own.
/// </summary>
public class Age482JSceneEffectsTests
{
    private const int Width = 1024, Height = 576;
    private const int Imm = 0, Float = 1;
    private const int Exit = 0x2, SetLight = 0x32e, DisableLight = 0x32f;

    private static Graphics Graphics482J(uint seed = 3, ResourceMap? resources = null)
        => new(resources, new FrameClock(), new Sys4LogicalCanvas(Width, Height), gameRandom: new CrtRandom(seed))
        {
            CameraHandsEffectsTheView = EngineBuilds.Age482J.Rules.Gfx.CameraHandsEffectsTheView,
            DirectXToolKitEffects = EngineBuilds.Age482J.Rules.Gfx.DirectXToolKitEffects,
            PlainLeafStep = EngineBuilds.Age482J.Rules.Gfx.PlainLeafStep,
            Direct3D11PixelCentres = EngineBuilds.Age482J.Rules.Gfx.Direct3D11PixelCentres,
        };

    [Fact]
    public void Age482JsGraphicsRulesAre472sWithDirectXToolKitsEffectsThePlainStepAndDirect3D11sPixelCentres()
    {
        Assert.Equal(EngineBuilds.Age472.Rules.Gfx with
                     {
                         DirectXToolKitEffects = true, PlainLeafStep = true, Direct3D11PixelCentres = true,
                     },
                     EngineBuilds.Age482J.Rules.Gfx);
        Assert.False(EngineBuilds.Age472.Rules.Gfx.DirectXToolKitEffects);
        Assert.False(EngineBuilds.Age472.Rules.Gfx.PlainLeafStep);
        Assert.False(EngineBuilds.Age472.Rules.Gfx.Direct3D11PixelCentres);
        // gfx_set_view_look_at@0x4db830 hands the display the camera's transforms, as 4.43B's does.
        Assert.True(EngineBuilds.Age482J.Rules.Gfx.CameraHandsEffectsTheView);
    }

    private static Operand I(long value) => new(Imm, value);
    private static Operand F(float value) => new(Float, unchecked((uint)BitConverter.SingleToInt32Bits(value)));

    [Fact]
    public void TheLightOpsTakeThreeLightsKeepTheDirectionAndTraceAnyOther()
    {
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4482");
        var ops = new List<(int, Operand[])>
        {
            (SetLight, [I(2), I(1), F(1), F(2), F(3), F(0), F(-2), F(0), I(0xff), I(0xffeedd), F(100)]),
            (SetLight, [I(0), I(3), F(0), F(0), F(0), F(0), F(0), F(1), I(0xff), I(0x808080), F(1)]),
            (SetLight, [I(3), I(3), F(0), F(0), F(0), F(0), F(0), F(1), I(0xff), I(0x808080), F(1)]),
            (DisableLight, [I(0)]),
            (DisableLight, [I(-1)]),
            (Exit, []),
        };
        var waits = new RecordingWaits();
        Graphics graphics = Graphics482J();
        var vm = new VirtualMachine(ScriptAssembler.Assemble(table, "SETMAPTEX.BIN", ops, []), table, waits,
                                    build: EngineBuilds.Age482J, graphics: graphics);
        vm.Run();

        Assert.Equal("exit", vm.HaltReason);
        // gfx_set_light@0x4d8830 keeps the direction as given; the type, position and range are kept, unread.
        Assert.Equal(new Scene3DLight(1, (1, 2, 3), (0, -2, 0), 0xffffeedd, 100), graphics.Scene3D.Lights[2]);
        Assert.Null(graphics.Scene3D.Lights[0]);                 // op 0x32f disabled it
        Assert.Null(graphics.Scene3D.Lights[3]);                 // past the third: traced and ignored
        Assert.Collection(waits.Warnings,
            warning => Assert.Contains("「関数：SetLight エラー：無効なインデックス． Index=3」", warning),
            warning => Assert.Contains("「関数：EraseLight エラー：無効なインデックス． Index=-1」", warning));
    }

    // A one-mesh model of the test triangle under one material, its corners' texture coordinate and colour as given.
    private static CmoModel Triangle(Vector4? diffuse = null, Vector4? emissive = null, string texture = "",
                                     Vector2 uv = default, uint rgba = 0xffffffff, Vector2[]? uvs = null)
    {
        CmoTestFiles.Vertex[] vertices = CmoTestFiles.Triangle(uv, rgba);
        if (uvs != null) vertices = vertices.Select((vertex, index) => vertex with { Uv = uvs[index] }).ToArray();
        var material = new CmoTestFiles.Material("M", diffuse ?? Vector4.One, Matrix4x4.Identity, texture)
        {
            Emissive = emissive ?? Vector4.UnitW,
        };
        return CmoModelDecoder.Decode(CmoTestFiles.Write(
            new CmoTestFiles.Mesh("Leaf", [material], [new(0, 0, 0, 0, 1)], [[0, 1, 2]], [vertices])), "LEAF.CMO");
    }

    private static readonly RgbaImage Picture = new(2, 2, Enumerable.Repeat((byte)0xff, 16).ToArray());

    // The camera ten units in front of the leaf at half height, op 0x33f's colour 0x806040, the lights given (index,
    // direction, colour), and one leaf of the model placed there.
    private static Graphics Scene(CmoModel model, float leafY = 2.5f, float scale = 1f, Vector3 rotation = default,
                                  params (int Index, (float X, float Y, float Z) Direction, uint Rgb)[] lights)
    {
        Graphics graphics = Graphics482J();
        graphics.SetCameraLookAt((0, 2.5f, -10), (0, 2.5f, 0));
        graphics.SetEffectBlendAndColor(0, 0xff806040);
        foreach (var light in lights) graphics.SetLight(light.Index, 3, (0, 0, 0), light.Direction, 0xff000000 | light.Rgb, 1);
        var textures = new Dictionary<string, Scene3DTexture>
        {
            ["LEAF.DDS"] = new("LEAF.DDS", Picture, 0x1f05),
        };
        graphics.Scene3D.SetMesh(0, new Scene3DMesh(1, "LEAF.CMO", Model: new Scene3DModel(model, textures)));
        graphics.SetEffectHandles(2, 2);
        graphics.SetLeafEffect(1, [0]);
        graphics.Scene3D.Leaf!.Place(0, new Scene3DLeaf(new Vector3(0, leafY, 0), Vector3.Zero, rotation, Vector3.Zero,
                                                        scale, 0));
        return graphics;
    }

    private static FrameItem LeafItem(Graphics graphics)
        => Assert.Single(graphics.LowerFrame(0).Items, item => item.Kind == FrameItemKind.Polygon);

    private static uint[] Colors(Graphics graphics) => LeafItem(graphics).Polygon!.Vertices.Select(v => v.Argb).ToArray();

    [Fact]
    public void ALeafIsProjectedThroughTheViewTheDisplayWasHandedWithDirect3D11sPixelCentres()
    {
        FramePolygonVertex[] corners = LeafItem(Scene(Triangle())).Polygon!.Vertices;

        // 0.1 / 10 · cot(π/8) · 288 = 6.95294 pixels from the centre, with no half pixel: Direct3D 11 puts a pixel's
        // centre at +0.5, as the renderers do.
        const float Off = 6.95294f;
        Assert.Equal(3, corners.Length);
        Assert.Equal((512f - Off, 288f + Off), (corners[0].X, corners[0].Y), new Near());
        Assert.Equal((512f, 288f - Off), (corners[1].X, corners[1].Y), new Near());
        Assert.Equal((512f + Off, 288f + Off), (corners[2].X, corners[2].Y), new Near());
    }

    // A graphics native under the pixel-centre rule given, the rest of its rules the older builds'.
    private static Graphics Centred(bool direct3D11, uint seed = 2)
        => new(null, new FrameClock(), new Sys4LogicalCanvas(Width, Height), gameRandom: new CrtRandom(seed))
        {
            Direct3D11PixelCentres = direct3D11,
        };

    [Theory]
    [InlineData(false, 0.5)]
    [InlineData(true, 0.0)]
    public void ASnowflakesCornersLandHalfAPixelUpAndLeftAtDirect3D11sPixelCentres(bool direct3D11, double half)
    {
        Graphics graphics = Centred(direct3D11);
        graphics.PublishSurfacePixels(40, Picture);
        graphics.SetSnowEffect(1, 40, 1f, 1);
        graphics.Scene3D.Snow!.Place(0, new Scene3DSnowFlake(new Vector3(0, 0, 10), 0.05f));

        FramePolygonVertex[] corners = Assert.Single(graphics.LowerFrame(0).Items).Polygon!.Vertices;

        // 0.05 / 10 · cot(π/8) · 288 = 3.47647 pixels either side of the centre, where the viewport puts it under
        // Direct3D 11 (CSO resource 0xd6 projects with the display's projection alone) and half a pixel right and down
        // of it under Direct3D 9, whose pixel centre is the corner.
        const double Off = 3.47647;
        Assert.Equal(512 + half - Off, corners[0].X, 3);
        Assert.Equal(288 + half - Off, corners[0].Y, 3);
        Assert.Equal(512 + half + Off, corners.Max(corner => corner.X), 3);
        Assert.Equal(288 + half + Off, corners.Max(corner => corner.Y), 3);
    }

    [Theory]
    [InlineData(false, 512)]
    [InlineData(true, 511)]
    public void ARainStreakLightsTheColumnItsPixelCentresGive(bool direct3D11, int column)
    {
        Graphics graphics = Centred(direct3D11);
        graphics.SetCameraLookAt((0, 2.5f, -10), (0, 2.5f, 0));
        graphics.SetAmbientLight(0xffffffff);
        graphics.SetRainEffect(1);
        graphics.Scene3D.Rain!.Place(0, new Scene3DRainDrop(new Vector3(0, 2.5f, 0), Vector3.Zero, Vector3.Zero,
                                                            Vector3.Zero, 1f, false, 0, 0));
        graphics.SetEffectHandles(0, 0);
        var renderer = new ReferenceRenderer(new Sys4LogicalCanvas(Width, Height));

        renderer.Draw(graphics.LowerFrame(0));

        // A tall streak on the screen's centre line, a pixel wide either way. Under Direct3D 9 it runs from x 512 to 513
        // and covers column 512, whose centre is 512.5; under Direct3D 11 from 511.5 to 512.5, and the top-left rule
        // gives it column 511, whose centre is on its left edge, and not 512, whose centre is on its right.
        int Red(int x) => renderer.Pixels[(288 * Width + x) * 4];
        Assert.Equal([column], Enumerable.Range(509, 6).Where(x => Red(x) > 0));
    }

    private sealed class Near : IEqualityComparer<(float, float)>
    {
        public bool Equals((float, float) a, (float, float) b)
            => Math.Abs(a.Item1 - b.Item1) < 1e-3 && Math.Abs(a.Item2 - b.Item2) < 1e-3;
        public int GetHashCode((float, float) value) => 0;
    }

    [Theory]
    // BasicEffect: (Σ max(0, -L·N) C · D + E + D) · α, D op 0x33f's (128, 96, 64) / 255, the ambient light white.
    [InlineData(0f, 0f, 1f, 1f, 0xffc09060u)]       // light 0 (128 / 255) shines on the face: D · 1.502
    [InlineData(0f, 0f, -1f, 1f, 0xff806040u)]      // from behind it: D alone
    [InlineData(0f, 0f, 0.5f, 1f, 0xffa07850u)]     // a direction of half a unit gives half the light: kept as given
    [InlineData(0f, 0f, 1f, 2f, 0xffc09060u)]       // scaled by 2: the normal is normalized again
    public void ALeafIsLitAsBasicEffectLightsItWithOp33fsColour(float x, float y, float z, float scale, uint argb)
    {
        Assert.All(Colors(Scene(Triangle(), scale: scale, lights: (0, (x, y, z), 0x808080))),
                   color => Assert.Equal(argb, color));
    }

    [Fact]
    public void AColourPastOneIsLoweredAgainInTheOverflowBlend()
    {
        // Op 0x33f's default white lit by light 0 at 128 / 255: 1.502, which native's pixel shader multiplies the texel
        // by. The port draws the texel once at 1, alpha blended, and adds it again at 0.502.
        Graphics graphics = Scene(Triangle(texture: "leaf.dds"), lights: (0, (0, 0, 1), 0x808080));
        graphics.SetEffectBlendAndColor(0, 0xffffffff);
        FrameItem[] parts = graphics.LowerFrame(0).Items.Where(item => item.Kind == FrameItemKind.Polygon).ToArray();
        Assert.Equal(2, parts.Length);
        Assert.Equal((FramePolygonBlend.Alpha, FramePolygonBlend.Additive), (parts[0].Polygon!.Blend, parts[1].Polygon!.Blend));
        Assert.All(parts[0].Polygon!.Vertices, corner => Assert.Equal(0xffffffffu, corner.Argb));
        Assert.All(parts[1].Polygon!.Vertices, corner => Assert.Equal(0xff808080u, corner.Argb));
        Assert.Same(Picture, parts[1].Pixels);
        Assert.Equal(parts[0].Polygon!.Vertices.Select(v => (v.X, v.Y, v.U, v.V)),
                     parts[1].Polygon!.Vertices.Select(v => (v.X, v.Y, v.U, v.V)));

        // A reverse subtract takes the overflow away too.
        graphics.SetEffectBlendAndColor(3, 0xffffffff);
        Assert.Equal([FramePolygonBlend.Subtractive, FramePolygonBlend.Subtractive],
                     graphics.LowerFrame(0).Items.Where(item => item.Kind == FrameItemKind.Polygon)
                             .Select(item => item.Polygon!.Blend));
    }

    [Fact]
    public void TheLeafLightsAreTheFirstThreeOfAnyTypeAndOp32dDoesNotReachThem()
    {
        // Light 0 from behind and light 2 at a quarter: (64 / 255) · D on top of D, as half of light 0 would give.
        Graphics graphics = Scene(Triangle(), lights: [(0, (0, 0, -1), 0x808080), (2, (0, 0, 1), 0x404040)]);
        graphics.SetAmbientLight(0xff000000);               // gfx+0xd910 only: the display's ambient stays white
        Assert.All(Colors(graphics), color => Assert.Equal(0xffa07850u, color));

        graphics.SetLight(1, 1, (0, 0, 0), (0, 0, 1), 0xff808080, 1);    // a point light's type is not read
        graphics.DisableLight(2);
        Assert.All(Colors(graphics), color => Assert.Equal(0xffc09060u, color));
    }

    [Fact]
    public void ALeafsAnglesArePitchYawAndRoll()
    {
        // Pitch π/4 about x turns the normal (0, 0, -1) to (0, 0.707, -0.707), which a light shining down reaches:
        // D · (1 + 0.502 · 0.707). Read as yaw, it would turn about y and the light would miss it.
        Graphics graphics = Scene(Triangle(), rotation: new Vector3(MathF.PI / 4, 0, 0), lights: (0, (0, -1, 0), 0x808080));
        Assert.All(Colors(graphics), color => Assert.Equal(0xffad8257u, color));
    }

    [Fact]
    public void TheFadeIsTheEffectsAlphaAndScalesItsColourToo()
    {
        // sin(3π/4) = 0.7071 at y = 1.25: alpha 180 and D · 0.7071, as BasicEffect multiplies its diffuse colour by
        // its alpha.
        Assert.All(Colors(Scene(Triangle(), leafY: 1.25f)), color => Assert.Equal(0xb45b442du, color));
        Assert.All(Colors(Scene(Triangle(), leafY: 5f)), color => Assert.Equal(0u, color));     // at the top: sin 0
    }

    [Fact]
    public void TheMaterialsEmissiveColourAddsAndTheVertexColourMultiplies()
    {
        Assert.All(Colors(Scene(Triangle(emissive: new Vector4(0.25f, 0, 0, 1)))),
                   color => Assert.Equal(0xffc06040u, color));
        // R8G8B8A8 0x80ff80ff: (1, 0.5, 1) and alpha 128 / 255.
        Assert.All(Colors(Scene(Triangle(rgba: 0x80ff80ff))), color => Assert.Equal(0x80803040u, color));
    }

    [Fact]
    public void ALeafIsTexturedByItsMaterialsDiffuseTextureMovedByWholeTexturesToWrapLikeNatives()
    {
        // HAPPA.CMO's baked coordinates run below 0; native's sampler wraps, a polygon item's clamps.
        CmoModel model = Triangle(texture: "leaf.dds", uvs: [new(0, -1), new(0.5f, 0), new(1, -1)]);

        FrameItem item = LeafItem(Scene(model));

        Assert.Same(Picture, item.Pixels);
        Assert.Equal((0x1f05, false, -1L), (item.AssetId, item.Dynamic, item.ColorKey));
        Assert.Equal([new(0, 0), new(0.5f, 1), new(1, 0)], item.Polygon!.Vertices.Select(v => new Vector2(v.U, v.V)));
        Assert.Null(LeafItem(Scene(Triangle())).Pixels);         // no diffuse texture
    }

    [Fact]
    public void TheLeavesAreDrawnFarthestFirstAndEachModelsOpaquePartsBeforeItsAlphaParts()
    {
        Graphics graphics = Scene(Triangle());
        graphics.SetLeafEffect(2, [0]);
        // Leaf 0 nearer the camera (z -2, left), leaf 1 farther (z 3, right).
        graphics.Scene3D.Leaf!.Place(0, new Scene3DLeaf(new Vector3(-1, 2.5f, -2), Vector3.Zero, Vector3.Zero,
                                                        Vector3.Zero, 1, 0));
        graphics.Scene3D.Leaf!.Place(1, new Scene3DLeaf(new Vector3(1, 2.5f, 3), Vector3.Zero, Vector3.Zero,
                                                        Vector3.Zero, 1, 0));
        FrameItem[] leaves = graphics.LowerFrame(0).Items.Where(item => item.Kind == FrameItemKind.Polygon).ToArray();
        Assert.Equal(2, leaves.Length);
        Assert.True(leaves[0].Polygon!.Vertices[0].X > 512 && leaves[1].Polygon!.Vertices[0].X < 512);

        // An alpha part (diffuse alpha below 1) comes after the opaque parts of every mesh, whatever the file's order.
        var alpha = new CmoTestFiles.Material("Alpha", new Vector4(1, 1, 1, 0.5f), Matrix4x4.Identity);
        var opaque = new CmoTestFiles.Material("Opaque", Vector4.One, Matrix4x4.Identity);
        CmoModel model = CmoModelDecoder.Decode(CmoTestFiles.Write(
            new CmoTestFiles.Mesh("First", [alpha], [new(0, 0, 0, 0, 1)], [[0, 1, 2]],
                                  [CmoTestFiles.Triangle(Vector2.Zero, 0xff0000ff)]),
            new CmoTestFiles.Mesh("Second", [opaque], [new(0, 0, 0, 0, 1)], [[0, 1, 2]],
                                  [CmoTestFiles.Triangle(Vector2.Zero, 0xffff0000)])), "TWO.CMO");
        uint[] reds = Scene(model).LowerFrame(0).Items.Where(item => item.Kind == FrameItemKind.Polygon)
                                  .Select(item => (item.Polygon!.Vertices[0].Argb >> 16) & 0xff).ToArray();
        Assert.Equal([0u, 0x80u], reds);       // Second (blue only, red 0) first, then First (red)
    }

    [Fact]
    public void TheLeavesDrawInOp33fsBlendAndNotAtAllWhileAMeshHasNoModel()
    {
        Graphics graphics = Scene(Triangle());
        graphics.SetEffectBlendAndColor(1, 0xff806040);
        Assert.Equal(FramePolygonBlend.Additive, LeafItem(graphics).Polygon!.Blend);

        graphics.Scene3D.SetMesh(0, new Scene3DMesh(1, "LEAF.CMO"));     // a headless load: no model
        graphics.SetLeafEffect(1, [0]);
        Assert.Empty(graphics.LowerFrame(0).Items);
    }

    // The game's generator from the same seed, read as native's leaf code reads it.
    private sealed class Draws(uint seed, int skip)
    {
        private readonly CrtRandom _random = Skip(new CrtRandom(seed), skip);
        private static CrtRandom Skip(CrtRandom random, int count)
        {
            for (int draw = 0; draw < count; draw++) random.Next();
            return random;
        }
        public float Unit() => (float)(_random.Next() % 100 / 100.0);
        public float Centered() => (float)(Unit() - 0.5);
    }

    [Fact]
    public void ThePlainStepDrawsTheJitterButKeepsNoneAndAFallenLeafStaysAtItsRespawnsHeight()
    {
        Graphics graphics = Graphics482J(seed: 11);
        graphics.Scene3D.SetMesh(0, new Scene3DMesh(1, "A.CMO"));
        graphics.SetLeafEffect(1, [0]);
        Scene3DLeafEffect effect = graphics.Scene3D.Leaf!;
        Assert.True(effect.PlainStep);
        var velocity = new Vector3(0.001f, -0.01f, 0.002f);
        effect.Place(0, new Scene3DLeaf(new Vector3(0, 2.5f, 0), velocity, Vector3.Zero, Vector3.Zero, 1, 0));

        effect.Step(graphics.GameRandom, 1);
        Assert.Equal(velocity, effect.Leaves[0].Velocity);          // leaf_particle_step@0x49d050 drops both jitters
        Assert.Equal(new Vector3(0.001f, 2.49f, 0.002f), effect.Leaves[0].Position);
        Assert.Equal(14L + 2, graphics.GameRandom.Draws);

        // Below the floor: the respawn's fourteen draws, its height kept.
        effect.Place(0, new Scene3DLeaf(new Vector3(0, 0.005f, 0), velocity, Vector3.Zero, Vector3.Zero, 1, 0));
        effect.Step(graphics.GameRandom, 1);
        var draws = new Draws(11, 14 + 2 + 2);
        float x = draws.Centered() * 10f, y = draws.Unit() * 5f, z = draws.Centered() * 10f;
        Assert.Equal(new Vector3(x, y, z), effect.Leaves[0].Position);
        Assert.Equal(14L + 2 + 2 + 14, graphics.GameRandom.Draws);

        // 4.72's step, for contrast, adds the jitter and moves a respawned leaf to the top.
        var older = new Graphics(null, new FrameClock(), new Sys4LogicalCanvas(16, 16), gameRandom: new CrtRandom(11));
        older.Scene3D.SetMesh(0, new Scene3DMesh(1, "A.X"));
        older.SetLeafEffect(1, [0]);
        older.Scene3D.Leaf!.Place(0, new Scene3DLeaf(new Vector3(0, 0.005f, 0), velocity, Vector3.Zero, Vector3.Zero, 1, 0));
        older.Scene3D.Leaf.Step(older.GameRandom, 1);
        Assert.Equal(Scene3DLeafEffect.Height, older.Scene3D.Leaf.Leaves[0].Position.Y);
    }

    // 天冥のコンキスタ's two models, as SETMAPTEX loads them for the field's leaves (weather kinds 3 and 4).
    private static (Graphics Graphics, ResourceMap Resources, Sys4AssetCatalog Catalog) Installed()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("tenmei");
        string sys4Ini = Path.Combine(gameRoot, "SYS4INI.BIN");
        Assert.True(File.Exists(sys4Ini), $"tenmei install not found at {gameRoot}");
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs);
        var resources = new ResourceMap(catalog, new Sys4AssetStore(catalog, gameRoot, gameRoot));
        return (Graphics482J(resources: resources), resources, catalog);
    }

    [Trait("Category", "Workspace")]
    [Trait("Profile", "tenmei")]
    [Fact]
    public void TheInstalledGamesLeafAndFireModelsLoadWithTheirTexture()
    {
        var (graphics, resources, _) = Installed();
        AssetEntry happa = Assert.IsType<AssetEntry>(resources.ResolveName("HAPPA.CMO"));
        AssetEntry fire = Assert.IsType<AssetEntry>(resources.ResolveName("FIRE.CMO"));

        Assert.True(graphics.LoadMesh(happa.PackedId, 0, out string name));
        Assert.Equal("HAPPA.CMO", name, ignoreCase: true);
        Scene3DModel leaf = Assert.IsType<Scene3DModel>(graphics.Scene3D.Meshes[0].Model);
        CmoMesh mesh = Assert.Single(leaf.Model.Meshes);
        Assert.Equal(318, Assert.Single(mesh.VertexBuffers).Length);
        Assert.Equal(318, Assert.Single(mesh.IndexBuffers).Length);
        Assert.Equal(106, Assert.Single(mesh.Submeshes).PrimitiveCount);
        CmoMaterial material = Assert.Single(mesh.Materials);
        Assert.Equal((0.588f, 1f), (material.Diffuse.X, material.Diffuse.W), new NearPair());
        Assert.Equal(Vector4.UnitW, material.Specular);           // so the effect factory disables specular
        Scene3DTexture texture = Assert.IsType<Scene3DTexture>(leaf.TextureOf(material));
        Assert.Equal((64, 64), (texture.Image.Width, texture.Image.Height));
        Assert.Equal("_FBX_LEAF_HAPPA01.PNG.DDS", texture.Name, ignoreCase: true);
        // The UV transform turns v to -v: every baked v is at most 0.
        Assert.All(mesh.VertexBuffers[0], vertex => Assert.True(vertex.TexCoord.Y <= 0));

        Assert.True(graphics.LoadMesh(fire.PackedId, 1, out _));
        CmoModel flames = graphics.Scene3D.Meshes[1].Model!.Model;
        Assert.Equal([30, 30, 36, 24], flames.Meshes.Select(part => part.VertexBuffers[0].Length));
        Assert.All(flames.Meshes, part => Assert.Same(CmoModelDecoder.DefaultMaterial, Assert.Single(part.Materials)));
        Assert.Empty(flames.TextureNames());

        // A record that is no CMO fails the load, releases the slot and names the file for native's error.
        AssetEntry picture = Assert.IsType<AssetEntry>(resources.ResolveName(texture.Name));
        Assert.False(graphics.LoadMesh(picture.PackedId, 1, out string failed));
        Assert.Equal(texture.Name, failed);
        Assert.False(graphics.Scene3D.Meshes.ContainsKey(1));
    }

    [Trait("Category", "Workspace")]
    [Trait("Profile", "tenmei")]
    [Fact]
    public void TheInstalledLeafModelLowersIntoATexturedLeaf()
    {
        var (graphics, resources, _) = Installed();
        AssetEntry happa = Assert.IsType<AssetEntry>(resources.ResolveName("HAPPA.CMO"));
        Assert.True(graphics.LoadMesh(happa.PackedId, 0, out _));
        // SETMAPTEX's weather kind 4 (SETMAPTEX@0x2dc..0x33a): the camera, light 0 and the effect, no op 0x33f.
        graphics.SetCameraLookAt((0, 4, -8), (0, 1, 0));
        graphics.SetLight(0, 3, (0, 0, 0), (1, -0.3f, 1), 0x00cc9966, 1000);
        graphics.SetEffectHandles(0x30958, 0x30958);
        graphics.SetLeafEffect(1, [0]);
        graphics.Scene3D.Leaf!.Place(0, new Scene3DLeaf(new Vector3(0, 2.5f, 0), Vector3.Zero, Vector3.Zero,
                                                        Vector3.Zero, 1, 0));

        FrameItem[] parts = graphics.LowerFrame(0).Items.Where(item => item.Kind == FrameItemKind.Polygon).ToArray();

        // The leaf, and the colour the light adds past 1 if any face is lit.
        Assert.InRange(parts.Length, 1, 2);
        FrameItem item = parts[0];
        Assert.Equal(FramePolygonBlend.Alpha, item.Polygon!.Blend);
        Assert.All(parts.Skip(1), overflow => Assert.Equal(FramePolygonBlend.Additive, overflow.Polygon!.Blend));
        Assert.Equal((64, 64), (item.Pixels!.Width, item.Pixels.Height));
        Assert.InRange(item.Polygon.Vertices.Length, 3, 318);
        Assert.Equal(0, item.Polygon.Vertices.Length % 3);
        Assert.All(item.Polygon.Vertices, corner => Assert.InRange(corner.V, 0f, 1f));
        // White diffuse under the white ambient light is at least 1: the leaf item draws the texture's own colours.
        Assert.All(item.Polygon.Vertices, corner => Assert.Equal(0xffffffffu, corner.Argb));
    }

    private sealed class NearPair : IEqualityComparer<(float, float)>
    {
        public bool Equals((float, float) a, (float, float) b)
            => Math.Abs(a.Item1 - b.Item1) < 1e-3 && Math.Abs(a.Item2 - b.Item2) < 1e-3;
        public int GetHashCode((float, float) value) => 0;
    }
}
