using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Text.Json;
using Ome.Engine.Sys4;
using Xunit;

/// <summary>
/// The <c>.X</c> reader's hierarchy for AGE 4.43B's models and its pose
/// (docs/superpowers/specs/2026-12-03-koukaku-models-design.md §2.3, §2.6 and §3.1), on synthetic files; and an offline
/// check against Frida's dumps of native's own loads of 魔導巧殻's eleven files.
/// </summary>
public class XModelTests
{
    private static byte[] Text(string body) => Encoding.ASCII.GetBytes("xof 0303txt 0032\n" + body);

    private const string Identity = "1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1;;";

    private static string Material(string diffuse, string texture = "")
        => $"Material {{ {diffuse};; 0.5; 0.9;0.9;0.9;; 0.1;0.2;0.3;; {texture} }}";

    // One triangle a material by default, in a frame of its own.
    private static string TriangleMesh(string name = "", string extra = "", string materials = "")
        => $$"""
             Mesh {{name}} {
              4; 0;0;0;, 1;0;0;, 0;1;0;, 1;1;0;;
              2; 3;0,1,2;, 3;1,3,2;;
              MeshNormals { 1; 0;0;-1;; 2; 3;0,0,0;, 3;0,0,0;; }
              {{(materials.Length > 0 ? materials : $"MeshMaterialList {{ 1; 2; 0,0;; {Material("1;0;0;1")} }}")}}
              {{extra}}
             }
             """;

    private static string Frame(string name, string body, string matrix = Identity)
        => $"Frame {name} {{ FrameTransformMatrix {{ {matrix} }} {body} }}\n";

    private static void Near(Matrix4x4 expected, Matrix4x4 actual, float tolerance = 1e-5f)
    {
        for (int row = 0; row < 4; row++)
            for (int column = 0; column < 4; column++)
                Assert.True(Math.Abs(expected[row, column] - actual[row, column]) <= tolerance,
                            $"[{row},{column}] expected {expected[row, column]}, got {actual[row, column]}");
    }

    private static Matrix4x4[] Pose(XModel model, double seconds)
    {
        var local = new Matrix4x4[model.Frames.Count];
        model.Pose(seconds, local);
        return local;
    }

    [Fact]
    public void AFramesMeshKeepsItsSpaceTextureCoordinatesAndTextureName()
    {
        const string coordinates = "MeshTextureCoords { 4; 0;0;, 1;0;, 0;1;, 1;1;; }";
        string materials = $"MeshMaterialList {{ 2; 2; 1,0;; {Material("1;0;0;1")} "
                           + $"{Material("0;0;1;0.5", "TextureFilename { \"EF002.BMP\"; }")} }}";
        XModel model = XMeshDecoder.DecodeModel(Text(
            Frame("Top", Frame("Child", TriangleMesh("Tri", coordinates, materials)),
                  "2,0,0,0,0,2,0,0,0,0,2,0,5,6,7,1;;")), "TWO.X");

        Assert.Equal("Top", model.Root.Name);
        Assert.Equal(Matrix4x4.CreateScale(2) * Matrix4x4.CreateTranslation(5, 6, 7), model.Root.Transform);
        XModelFrame child = Assert.Single(model.Root.Children);
        XModelMesh mesh = Assert.Single(child.Meshes);
        Assert.Equal("Tri", mesh.Name);
        // The positions stay in the frame's space; the triangles are grouped by material, material 0's first.
        Assert.Equal([0, 1], mesh.TriangleMaterials);
        Assert.Equal(new Vector3(1, 0, 0), mesh.Vertices[mesh.Indices[0]].Position);
        Assert.Equal(new Vector2(1, 1), mesh.Vertices[mesh.Indices[1]].TextureCoordinate);
        Assert.Equal(new Vector3(0, 0, -1), mesh.Vertices[mesh.Indices[0]].Normal);
        Assert.Null(mesh.Materials[0].TextureName);
        Assert.Equal("EF002.BMP", mesh.Materials[1].TextureName);
        Assert.Equal(new Vector4(0, 0, 1, 0.5f), mesh.Materials[1].Ambient);   // the ambient is the diffuse
        Assert.Equal(["EF002.BMP"], model.TextureNames());
        Assert.Null(model.Animation);
        Assert.False(model.IsAnimated);
    }

    [Fact]
    public void SeveralTopLevelFramesGetAnUnnamedRootAndALooseMeshAFrameOfItsOwn()
    {
        XModel model = XMeshDecoder.DecodeModel(Text(
            TriangleMesh("Loose") + Frame("A", "") + Frame("B", "")), "TOP.X");

        Assert.Equal("", model.Root.Name);
        Assert.Equal(["", "A", "B"], model.Root.Children.Select(frame => frame.Name));
        Assert.Equal("Loose", Assert.Single(model.Root.Children[0].Meshes).Name);
        // The collapsed mesh still reads the same file.
        Assert.Equal(2, XMeshDecoder.Decode(Text(TriangleMesh("Loose") + Frame("A", "")), "TOP.X").TriangleCount);
    }

    [Fact]
    public void TheDrawOrderWalksASiblingBeforeTheFirstChild()
    {
        // Root R with children f1 (child f1a), f2 (child f2a), f3 (child f3a).
        string tree = Frame("R", Frame("f1", Frame("f1a", TriangleMesh())) + Frame("f2", Frame("f2a", ""))
                                 + Frame("f3", Frame("f3a", "")));
        XModel model = XMeshDecoder.DecodeModel(Text(tree), "ORDER.X");

        Assert.Equal(["R", "f1", "f1a", "f2", "f2a", "f3", "f3a"], model.Frames.Select(frame => frame.Name));
        Assert.Equal(["R", "f1", "f2", "f3", "f3a", "f2a", "f1a"], model.DrawOrder.Select(frame => frame.Name));
    }

    private const string Ticks = "AnimTicksPerSecond { 100; }\n";

    private static string Keys(int type, params string[] keys)
        => $"AnimationKey {{ {type}; {keys.Length}; {string.Join(",", keys)}; }}";

    private static string Animation(string frame, params string[] keys)
        => $"Animation {{ {{ {frame} }} {string.Join(" ", keys)} }}";

    [Fact]
    public void ChannelKeysAreStoredAsD3DXStoresThem()
    {
        XModel model = XMeshDecoder.DecodeModel(Text(Ticks + Frame("A", TriangleMesh()) + $$"""
            AnimationSet Moves {
             {{Animation("A",
                 Keys(0, "0;4;1,0,0,0;;", "200;4;0.70710678,0,0,0.70710678;;"),
                 Keys(1, "0;3;1,1,1;;", "100;3;2,2,2;;"),
                 Keys(2, "-1;3;1,2,3;;"))}}
            }
            """), "KEYS.X");

        XModelAnimationSet set = Assert.IsType<XModelAnimationSet>(model.Animation);
        Assert.Equal("Moves", set.Name);
        Assert.Equal(100, set.TicksPerSecond);
        XModelAnimation animation = Assert.Single(set.Animations);
        Assert.Same(model.Root, animation.Frame);
        // The file's (w, x, y, z), conjugated as GetSRT gives it back.
        Assert.Equal(new Quaternion(0, 0, -0.70710678f, 0.70710678f), animation.Rotation[1].Value);
        Assert.Equal(new XVectorKey(100, new Vector3(2)), animation.Scale[1]);
        // A key time is a DWORD: -1 is 2^32 - 1.
        Assert.Equal(4294967295f, animation.Translation[0].Time);
        // The period is the largest key over every channel.
        Assert.Equal(4294967295f / 100f, (float)set.Period);
    }

    [Fact]
    public void AFileWithoutTicksPlaysAt4800AndTrackZeroPlaysTheLastSet()
    {
        string sets = $"AnimationSet First {{ {Animation("A", Keys(2, "0;3;0,0,0;;", "4800;3;1,0,0;;"))} }}\n"
                      + $"AnimationSet Last {{ {Animation("A", Keys(2, "0;3;0,0,0;;", "2400;3;0,1,0;;"))} }}\n";
        XModel model = XMeshDecoder.DecodeModel(Text(Frame("A", TriangleMesh()) + sets), "SETS.X");

        XModelAnimationSet set = Assert.IsType<XModelAnimationSet>(model.Animation);
        Assert.Equal("Last", set.Name);
        Assert.Equal(XMeshDecoder.DefaultTicksPerSecond, set.TicksPerSecond);
        Assert.Equal(0.5, set.Period);
        Assert.True(model.IsAnimated);
    }

    [Fact]
    public void APlainMatrixKeyDecomposesIntoItsScaleTurnAndMove()
    {
        Quaternion turn = Quaternion.Normalize(new Quaternion(0.2f, -0.4f, 0.3f, 0.8f));
        Matrix4x4 matrix = Matrix4x4.CreateScale(3, 2, 0.5f) * Matrix4x4.CreateFromQuaternion(turn)
                           * Matrix4x4.CreateTranslation(4, 5, 6);
        XModelAnimation animation = MatrixKeyed(matrix);

        Assert.Equal(new Vector3(3, 2, 0.5f), animation.Scale[0].Value, new Vector3Comparer(1e-5f));
        Quaternion rotation = animation.Rotation[0].Value;
        Assert.True(Math.Abs(Math.Abs(Quaternion.Dot(rotation, turn)) - 1) < 1e-5f);
        Assert.Equal(new Vector3(4, 5, 6), animation.Translation[0].Value);
        Near(matrix, animation.MatrixAt(0));
    }

    [Fact]
    public void ADegenerateMatrixKeyRebuildsItsRowsAsD3DXDoes()
    {
        // Rows: x scaled by 2, y and z collapsed to nothing. Row a (x) stays; row b (y) becomes row a × the basis axis
        // of row a's smallest component (z, by the ranking's ties: |y| = |z| = 0), and row c is a × b.
        Matrix4x4 matrix = new(2, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 2, 3, 1);
        XModelAnimation animation = MatrixKeyed(matrix);

        Assert.Equal(new Vector3(2, 0, 0), animation.Scale[0].Value);
        Vector3 rowB = Vector3.Cross(Vector3.UnitX, Vector3.UnitZ);   // ranking (0, 1, 2) keeps z as the smallest
        Assert.Equal(new Vector3(0, -1, 0), rowB);
        Vector3 rowC = Vector3.Cross(Vector3.UnitX, rowB);
        Quaternion expected = D3DXRotation(Vector3.UnitX, rowB, rowC);
        Assert.Equal(expected, animation.Rotation[0].Value);
    }

    [Fact]
    public void ANegativeDeterminantNegatesTheLargestScale()
    {
        Matrix4x4 matrix = Matrix4x4.CreateScale(-3, 1, 1) * Matrix4x4.CreateTranslation(1, 0, 0);
        XModelAnimation animation = MatrixKeyed(matrix);

        Assert.Equal(new Vector3(-3, 1, 1), animation.Scale[0].Value);
        Near(matrix, animation.MatrixAt(0));
    }

    [Fact]
    public void TheHemispherePassKeepsEachMatrixKeysTurnBesideTheOneBefore()
    {
        // 100° and 260° about z: D3DXQuaternionRotationMatrix gives both a positive w, so they lie in opposite
        // hemispheres until the pass negates the second.
        Matrix4x4 first = Matrix4x4.CreateRotationZ(100 * MathF.PI / 180);
        Matrix4x4 second = Matrix4x4.CreateRotationZ(260 * MathF.PI / 180);
        XModelAnimation animation = MatrixKeyed(first, second);

        Assert.True(Quaternion.Dot(animation.Rotation[0].Value, animation.Rotation[1].Value) > 0);
        // So the midpoint turns through 180°, not back through 0°.
        Near(Matrix4x4.CreateRotationZ(MathF.PI), animation.MatrixAt(50), 1e-5f);
    }

    [Fact]
    public void AnAnimationMixingMatrixKeysWithOthersIsRefused()
    {
        string key = Keys(4, $"0;16;{Identity.TrimEnd(';')};;");
        var error = Assert.Throws<XMeshFormatException>(() => XMeshDecoder.DecodeModel(Text(Frame("A", TriangleMesh())
            + $"AnimationSet S {{ {Animation("A", key, Keys(2, "0;3;0,0,0;;"))} }}"), "MIX.X"));
        Assert.Contains("mixes matrix keys", error.Message);
    }

    private static XModelAnimation MatrixKeyed(params Matrix4x4[] matrices)
    {
        string Values(Matrix4x4 m) => string.Join(",", Enumerable.Range(0, 16).Select(
            index => m[index / 4, index % 4].ToString("R", System.Globalization.CultureInfo.InvariantCulture)));
        string[] keys = matrices.Select((matrix, index) => $"{index * 100};16;{Values(matrix)};;").ToArray();
        XModel model = XMeshDecoder.DecodeModel(Text(Ticks + Frame("A", TriangleMesh())
                                                     + $"AnimationSet S {{ {Animation("A", Keys(4, keys))} }}"), "M.X");
        return Assert.Single(Assert.IsType<XModelAnimationSet>(model.Animation).Animations);
    }

    // D3DXQuaternionRotationMatrix's branch for a matrix whose trace is not above 0, by hand.
    private static Quaternion D3DXRotation(Vector3 r0, Vector3 r1, Vector3 r2)
    {
        float[,] m = { { r0.X, r0.Y, r0.Z }, { r1.X, r1.Y, r1.Z }, { r2.X, r2.Y, r2.Z } };
        float trace = m[0, 0] + m[1, 1] + m[2, 2];
        if (trace > 0)
        {
            float w = MathF.Sqrt(trace + 1) * 0.5f, s = 0.25f / w;
            return new Quaternion((m[1, 2] - m[2, 1]) * s, (m[2, 0] - m[0, 2]) * s, (m[0, 1] - m[1, 0]) * s, w);
        }
        int i = m[0, 0] < m[1, 1] ? 1 : 0;
        if (m[i, i] < m[2, 2]) i = 2;
        int j = (i + 1) % 3, k = (j + 1) % 3;
        var q = new float[3];
        q[i] = MathF.Sqrt(m[i, i] - m[j, j] - m[k, k] + 1) * 0.5f;
        float scale = 0.25f / q[i];
        q[j] = (m[j, i] + m[i, j]) * scale;
        q[k] = (m[k, i] + m[i, k]) * scale;
        return new Quaternion(q[0], q[1], q[2], (m[j, k] - m[k, j]) * scale);
    }

    [Fact]
    public void ThePoseLerpsNlerpsWrapsAndHoldsItsEnds()
    {
        // A: rotation only, identity to a 270° turn about z written in the far hemisphere. B: scale keys at 20 and 60.
        XModel model = XMeshDecoder.DecodeModel(Text(Ticks
            + Frame("A", TriangleMesh() + Frame("B", "", "1,0,0,0,0,1,0,0,0,0,1,0,9,9,9,1;;"),
                    "2,0,0,0,0,2,0,0,0,0,2,0,5,6,7,1;;")
            + $$"""
                AnimationSet S {
                 {{Animation("A", Keys(0, "0;4;1,0,0,0;;", "100;4;-0.70710678,0,0,-0.70710678;;"))}}
                 {{Animation("B", Keys(1, "20;3;1,1,1;;", "60;3;2,3,4;;"))}}
                }
                """), "POSE.X");
        int a = model.Frames.Single(frame => frame.Name == "A").Index;
        int b = model.Frames.Single(frame => frame.Name == "B").Index;
        Assert.Equal(1.0, model.Animation!.Period);

        // No shortest-path flip: the midpoint is a 135° turn. The lacking channels are the identity, so A's own
        // scale and move are gone.
        Near(Matrix4x4.CreateRotationZ(135 * MathF.PI / 180), Pose(model, 0.5)[a]);
        // Nlerp, not slerp, at a quarter: normalize(0.75 q0 + 0.25 q1).
        Quaternion quarter = Quaternion.Normalize(new Quaternion(0, 0, 0.25f * 0.70710678f, 0.75f - 0.25f * 0.70710678f));
        Near(Matrix4x4.CreateFromQuaternion(quarter), Pose(model, 0.25)[a]);
        // B holds its first key before it and its last after it; lerps between; wraps with the period.
        Near(Matrix4x4.Identity, Pose(model, 0.1)[b]);
        Near(Matrix4x4.CreateScale(1.5f, 2, 2.5f), Pose(model, 0.4)[b]);
        Near(Matrix4x4.CreateScale(2, 3, 4), Pose(model, 0.9)[b]);
        Near(Matrix4x4.CreateScale(1.5f, 2, 2.5f), Pose(model, 1.4)[b]);
    }

    [Fact]
    public void FramesWithoutAnAnimationKeepTheirMatrixAndTheLaterOfTwoNamesIsDriven()
    {
        XModel model = XMeshDecoder.DecodeModel(Text(TriangleMesh()
            + Frame("Twin", "", "1,0,0,0,0,1,0,0,0,0,1,0,1,0,0,1;;")
            + Frame("Twin", "", "1,0,0,0,0,1,0,0,0,0,1,0,2,0,0,1;;")
            + $"AnimationSet S {{ {Animation("Twin", Keys(2, "0;3;0,0,0;;", "4800;3;0,0,9;;"))} }}"), "TWIN.X");
        Matrix4x4[] pose = Pose(model, 0.5);

        Assert.Equal(Matrix4x4.CreateTranslation(1, 0, 0), pose[model.Root.Children[1].Index]);
        Assert.Equal(Matrix4x4.CreateTranslation(0, 0, 4.5f), pose[model.Root.Children[2].Index]);
    }

    [Fact]
    public void AMeshWithoutNormalsGetsD3DXsAreaWeightedNormals()
    {
        // A probe's numbers on native: the fan of three faces around vertex 0.
        XModel model = XMeshDecoder.DecodeModel(Text("""
            Mesh {
             5; 0;0;0;, 4;0;0;, 0;1;0;, 0;0;2;, -1;-1;0.5;;
             3; 3;0,1,2;, 3;0,2,3;, 3;0,3,4;;
             MeshMaterialList { 1; 1; 0;; Material { 1;0.5;0.25;1;; 0; 0;0;0;; 0;0;0;; } }
            }
            """), "NORMALS.X");
        XModelMesh mesh = Assert.Single(model.Root.Meshes);   // the loose mesh's own frame is the only top-level one
        Vector3 NormalAt(Vector3 position) => mesh.Vertices.First(vertex => vertex.Position == position).Normal;

        var comparer = new Vector3Comparer(1e-5f);
        Assert.Equal(new Vector3(0.666667f, -0.333333f, 0.666667f), NormalAt(Vector3.Zero), comparer);
        Assert.Equal(new Vector3(0.447214f, 0, 0.894427f), NormalAt(new Vector3(0, 1, 0)), comparer);
        Assert.Equal(new Vector3(0.894427f, -0.447214f, 0), NormalAt(new Vector3(0, 0, 2)), comparer);
    }

    private sealed class Vector3Comparer(float tolerance) : IEqualityComparer<Vector3>
    {
        public bool Equals(Vector3 x, Vector3 y) => Vector3.Distance(x, y) <= tolerance;
        public int GetHashCode(Vector3 obj) => 0;
    }

    /// <summary>
    /// Native's own loads of 魔導巧殻's eleven <c>.X</c> files, dumped with Frida on 2026-12-03 into
    /// <c>build/games/koukaku/model-dumps</c> (spec §2.6 and §7): the frames in D3DX's link order, each mesh's buffers,
    /// the stored keys, and each frame's matrix after <c>SetTrackPosition</c> on a grid of 1/120 s. The reader and the
    /// pose must give the same. Skips where the dumps are absent.
    /// </summary>
    [Trait("Category", "Workspace")]
    [Trait("Profile", "koukaku")]
    [Fact]
    public void TheInstalledFilesMatchNativesOwnLoads()
    {
        string dumps = Path.Combine(Paths.GameBuild("koukaku"), "model-dumps");
        if (!Directory.Exists(dumps)) return;
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("koukaku");
        string sys4Ini = Path.Combine(gameRoot, "SYS4INI.BIN");
        Assert.True(File.Exists(sys4Ini), $"koukaku install not found at {gameRoot}");
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs);
        var store = new Sys4AssetStore(catalog, gameRoot, gameRoot);
        int files = 0;
        foreach (string dumpPath in Directory.GetFiles(dumps, "*.X.json").Order(StringComparer.Ordinal))
        {
            using JsonDocument dump = JsonDocument.Parse(File.ReadAllText(dumpPath));
            JsonElement root = dump.RootElement;
            string name = root.GetProperty("name").GetString()!;
            AssetEntry entry = Assert.IsType<AssetEntry>(catalog.ResolveName(name));
            XModel model = XMeshDecoder.DecodeModel(store.ReadAll(entry), name);
            CheckAgainstDump(model, root, name);
            files++;
        }
        Assert.Equal(11, files);
    }

    private static void CheckAgainstDump(XModel model, JsonElement root, string name)
    {
        JsonElement[] frames = root.GetProperty("frames").EnumerateArray().ToArray();
        Assert.Equal(frames.Select(frame => frame.GetProperty("name").GetString() ?? ""),
                     model.DrawOrder.Select(frame => frame.Name));
        for (int index = 0; index < frames.Length; index++)
        {
            XModelFrame frame = model.DrawOrder[index];
            Near(Matrix(frames[index].GetProperty("initial")), frame.Transform, 1e-6f);
            JsonElement[] containers = frames[index].GetProperty("containers").EnumerateArray().ToArray();
            Assert.Equal(containers.Length, frame.Meshes.Count);
            for (int at = 0; at < containers.Length; at++) CheckMesh(frame.Meshes[at], containers[at], $"{name} {frame.Name}");
        }
        if (!root.TryGetProperty("animation", out JsonElement animation))
        {
            Assert.Null(model.Animation);
            return;
        }
        XModelAnimationSet set = Assert.IsType<XModelAnimationSet>(model.Animation);
        Assert.Equal(animation.GetProperty("period").GetDouble(), set.Period, 6);
        Assert.Equal(animation.GetProperty("ticks").GetDouble(), set.TicksPerSecond);
        foreach (JsonElement stored in animation.GetProperty("animations").EnumerateArray())
        {
            string frameName = stored.GetProperty("name").GetString()!;
            XModelAnimation ours = set.Animations.Single(candidate => candidate.FrameName == frameName);
            JsonElement keys = stored.GetProperty("keys");
            CheckVectorKeys(ours.Scale, keys.GetProperty("scale"), $"{name} {frameName} scale");
            CheckVectorKeys(ours.Translation, keys.GetProperty("translation"), $"{name} {frameName} translation");
            float[][] rotations = keys.GetProperty("rotation").EnumerateArray().Select(Floats).ToArray();
            Assert.Equal(rotations.Length, ours.Rotation.Count);
            for (int key = 0; key < rotations.Length; key++)
            {
                // D3DX stores the conjugate of what GetSRT gives back.
                Quaternion expected = new(-rotations[key][1], -rotations[key][2], -rotations[key][3], rotations[key][4]);
                Assert.Equal(rotations[key][0], ours.Rotation[key].Time);
                Assert.True((expected - ours.Rotation[key].Value).Length() <= 2e-6f,
                            $"{name} {frameName} rotation {key}: {expected} vs {ours.Rotation[key].Value}");
            }
        }
        var local = new Matrix4x4[model.Frames.Count];
        foreach (JsonElement sample in root.GetProperty("samples").EnumerateArray())
        {
            double seconds = sample.GetProperty("t").GetDouble();
            model.Pose(seconds, local);
            JsonElement[] matrices = sample.GetProperty("m").EnumerateArray().ToArray();
            for (int index = 0; index < matrices.Length; index++)
            {
                Matrix4x4 expected = Matrix(matrices[index]);
                float scale = Math.Max(1, MaxAbs(expected));
                Near(expected, local[model.DrawOrder[index].Index], 2e-5f * scale);
            }
        }
    }

    private static void CheckMesh(XModelMesh mesh, JsonElement container, string what)
    {
        int fvf = container.GetProperty("fvf").GetInt32();
        Assert.True(fvf is 0x12 or 0x112, $"{what}: FVF {fvf:x}");   // position, normal, and one texture coordinate
        float[] vertexFloats = Floats(container.GetProperty("vertexFloats"));
        int stride = container.GetProperty("stride").GetInt32() / 4;
        int[] indices = container.GetProperty("indices").EnumerateArray().Select(value => value.GetInt32()).ToArray();
        int[] attributes = container.GetProperty("attributes").EnumerateArray().Select(value => value.GetInt32()).ToArray();
        Assert.Equal(attributes.Length, mesh.TriangleCount);
        Assert.Equal(attributes, mesh.TriangleMaterials);
        for (int corner = 0; corner < indices.Length; corner++)
        {
            int at = indices[corner] * stride;
            XModelVertex ours = mesh.Vertices[mesh.Indices[corner]];
            Close(new Vector3(vertexFloats[at], vertexFloats[at + 1], vertexFloats[at + 2]), ours.Position, what);
            // A triangle that repeats a position covers no pixel, and D3DX splits its corners' normals its own way
            // (EF004.X has two): only its positions are compared.
            int first = corner / 3 * 3;
            Vector3 a = mesh.Vertices[mesh.Indices[first]].Position, b = mesh.Vertices[mesh.Indices[first + 1]].Position,
                    c = mesh.Vertices[mesh.Indices[first + 2]].Position;
            if (a == b || b == c || a == c) continue;
            Close(new Vector3(vertexFloats[at + 3], vertexFloats[at + 4], vertexFloats[at + 5]), ours.Normal, what);
            Vector2 coordinate = fvf == 0x112 ? new Vector2(vertexFloats[at + 6], vertexFloats[at + 7]) : Vector2.Zero;
            Assert.True(Vector2.Distance(coordinate, ours.TextureCoordinate) <= 1e-6f, what);
        }
        JsonElement[] materials = container.GetProperty("materials").EnumerateArray().ToArray();
        Assert.Equal(materials.Length, mesh.Materials.Count);
        for (int index = 0; index < materials.Length; index++)
        {
            float[] f = Floats(materials[index].GetProperty("floats"));
            XModelMaterial material = mesh.Materials[index];
            Assert.True(Vector4.Distance(new Vector4(f[0], f[1], f[2], f[3]), material.Diffuse) <= 1e-6f, what);
            Assert.True(Vector4.Distance(new Vector4(f[4], f[5], f[6], f[7]), material.Ambient) <= 1e-6f, what);
            Close(new Vector3(f[8], f[9], f[10]), material.Specular, what);
            Close(new Vector3(f[12], f[13], f[14]), material.Emissive, what);
            Assert.True(Math.Abs(f[16] - material.Power) <= 1e-6f, what);
            Assert.Equal(materials[index].GetProperty("texture").ValueKind != JsonValueKind.Null,
                         material.TextureName != null);
        }
    }

    private static void CheckVectorKeys(IReadOnlyList<XVectorKey> ours, JsonElement stored, string what)
    {
        float[][] keys = stored.EnumerateArray().Select(Floats).ToArray();
        Assert.Equal(keys.Length, ours.Count);
        for (int key = 0; key < keys.Length; key++)
        {
            Assert.Equal(keys[key][0], ours[key].Time);
            var expected = new Vector3(keys[key][1], keys[key][2], keys[key][3]);
            Assert.True(Vector3.Distance(expected, ours[key].Value) <= 1e-5f * Math.Max(1, expected.Length()),
                        $"{what} {key}: {expected} vs {ours[key].Value}");
        }
    }

    private static void Close(Vector3 expected, Vector3 actual, string what)
        => Assert.True(Vector3.Distance(expected, actual) <= 1e-6f * Math.Max(1, expected.Length()),
                       $"{what}: {expected} vs {actual}");

    private static float[] Floats(JsonElement array) => array.EnumerateArray().Select(value => value.GetSingle()).ToArray();

    private static Matrix4x4 Matrix(JsonElement array)
    {
        float[] m = Floats(array);
        return new Matrix4x4(m[0], m[1], m[2], m[3], m[4], m[5], m[6], m[7], m[8], m[9], m[10], m[11],
                             m[12], m[13], m[14], m[15]);
    }

    private static float MaxAbs(Matrix4x4 m)
    {
        float max = 0;
        for (int row = 0; row < 4; row++)
            for (int column = 0; column < 4; column++) max = Math.Max(max, Math.Abs(m[row, column]));
        return max;
    }
}
