using System.Globalization;
using System.Numerics;
using System.Text;

namespace Ome.Engine.Sys4;

/// <summary>A material of a Direct3D <c>.X</c> mesh: its face colour (the diffuse, alpha included), its power, and its
/// specular and emissive colours, each channel 0 to 1 as the file writes it.</summary>
public sealed record XMeshMaterial(Vector4 Diffuse, float Power, Vector3 Specular, Vector3 Emissive);

/// <summary>A vertex of a decoded mesh: a position and a normal, in the mesh's space after its frames.</summary>
public readonly record struct XMeshVertex(Vector3 Position, Vector3 Normal);

/// <summary>A Direct3D <c>.X</c> file as D3DX's <c>D3DXLoadMeshFromX</c> gives it: one mesh, the file's frames
/// collapsed into it (docs/superpowers/specs/2026-11-20-title-leaves-design.md §3). A vertex is a position with one
/// of its normals, as D3DX splits them; the triangles are sorted by material, which is the order a subset draw takes
/// them in.</summary>
public sealed class XMesh
{
    internal XMesh(XMeshVertex[] vertices, int[] indices, int[] triangleMaterials, XMeshMaterial[] materials)
    {
        VertexArray = vertices;
        IndexArray = indices;
        TriangleMaterialArray = triangleMaterials;
        MaterialArray = materials;
    }

    internal XMeshVertex[] VertexArray { get; }
    internal int[] IndexArray { get; }
    internal int[] TriangleMaterialArray { get; }
    internal XMeshMaterial[] MaterialArray { get; }

    public IReadOnlyList<XMeshVertex> Vertices => VertexArray;
    /// <summary>Three vertex indices a triangle.</summary>
    public IReadOnlyList<int> Indices => IndexArray;
    /// <summary>Each triangle's material: ascending, as the triangles are sorted by it.</summary>
    public IReadOnlyList<int> TriangleMaterials => TriangleMaterialArray;
    public IReadOnlyList<XMeshMaterial> Materials => MaterialArray;
    public int TriangleCount => TriangleMaterialArray.Length;
}

/// <summary>A file the <c>.X</c> reader refuses: not a text <c>.X</c> file, or one it cannot parse.</summary>
public sealed class XMeshFormatException(string message) : FormatException(message);

/// <summary>
/// The reader for text Direct3D <c>.X</c> files (<c>xof 0302txt</c> or <c>0303txt</c>, 32- or 64-bit floats), which
/// AGE 4.38D's op 0x329 loads (創刻のアテリアル's <c>LEAF0.X</c> and <c>LEAF1.X</c>).
/// </summary>
/// <remarks>
/// <para>It reads <c>Frame</c>, <c>FrameTransformMatrix</c>, <c>Mesh</c>, <c>MeshNormals</c>, <c>MeshMaterialList</c>
/// and <c>Material</c>, top-level materials named by reference included, and for <see cref="DecodeModel"/> also
/// <c>MeshTextureCoords</c>, <c>TextureFilename</c>, <c>AnimTicksPerSecond</c> and <c>AnimationSet</c>. It skips
/// templates and every other data object by its braces.</para>
/// <para>Frames collapse as D3DX documents it: each mesh's positions are multiplied by the product of its frames'
/// matrices, its normals by that product's inverse transpose, then normalized (how D3DX transforms the normals was not
/// read). A face of more than three corners becomes a fan. A mesh with no <c>MeshNormals</c> has zero normals, as a
/// vertex format without them lights with none. Several meshes become one, their materials in file order.</para>
/// <para>A binary or compressed file (<c>bin </c>, <c>tzip</c>, <c>bzip</c>) is refused: no shipped game has one.</para>
/// </remarks>
public static class XMeshDecoder
{
    private const int HeaderLength = 16;
    /// <summary>D3DX's ticks per second for a file without <c>AnimTicksPerSecond</c>.</summary>
    public const int DefaultTicksPerSecond = 4800;

    /// <summary>The file as <c>D3DXLoadMeshFromX</c> gives it: one mesh, the frames collapsed into it.</summary>
    public static XMesh Decode(byte[] bytes, string name) => Read(bytes, name).BuildCollapsed();

    /// <summary>The file as <c>D3DXLoadMeshHierarchyFromX</c> gives it: D3DX's frame tree with its meshes, and the
    /// animation set track 0 plays (<see cref="XModel"/>). Throws <see cref="XMeshFormatException"/> where
    /// <see cref="Decode"/> does, and for an animation that mixes matrix keys with other keys.</summary>
    public static XModel DecodeModel(byte[] bytes, string name) => Read(bytes, name).BuildModel();

    /// <summary>Both <see cref="Decode"/> and <see cref="DecodeModel"/>, from one parse.</summary>
    public static (XMesh Mesh, XModel Model) DecodeMeshAndModel(byte[] bytes, string name)
    {
        Parser parser = Read(bytes, name);
        return (parser.BuildCollapsed(), parser.BuildModel());
    }

    private static Parser Read(byte[] bytes, string name)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        if (bytes.Length < HeaderLength || Encoding.ASCII.GetString(bytes, 0, 4) != "xof ")
            throw new XMeshFormatException($"{name}: not a Direct3D .X file (no 'xof ' signature)");
        string version = Encoding.ASCII.GetString(bytes, 4, 4);
        string format = Encoding.ASCII.GetString(bytes, 8, 4);
        string floatSize = Encoding.ASCII.GetString(bytes, 12, 4);
        if (format != "txt ")
            throw new XMeshFormatException($"{name}: a '{format.TrimEnd()}' .X file; only text .X files are read");
        if (version != "0302" && version != "0303")
            throw new XMeshFormatException($"{name}: .X version {version}; versions 0302 and 0303 are read");
        if (floatSize != "0032" && floatSize != "0064")
            throw new XMeshFormatException($"{name}: .X float size {floatSize}; 0032 and 0064 are read");
        var parser = new Parser(Encoding.Latin1.GetString(bytes, HeaderLength, bytes.Length - HeaderLength), name);
        parser.Parse();
        return parser;
    }

    private enum TokenKind { End, Name, Number, String, Guid, OpenBrace, CloseBrace, Semicolon, Comma, Bracket }

    private readonly record struct Token(TokenKind Kind, string Text, int Line);

    private sealed record RawMaterial(XMeshMaterial Material, string? Texture);

    private sealed class RawMesh
    {
        public string Name = "";
        public Vector3[] Positions = [];
        public int[][] Faces = [];
        public Vector3[]? Normals;
        public int[][]? NormalFaces;
        public Vector2[]? TextureCoordinates;
        public int[]? FaceMaterials;
        public bool Skinned;
        public List<RawMaterial> Materials = new();
    }

    private sealed class FrameNode
    {
        public string Name = "";
        public Matrix4x4 Matrix = Matrix4x4.Identity;
        /// <summary>The unnamed frame D3DX's hierarchy loader makes for a top-level <c>Mesh</c>: the collapsed mesh
        /// takes that mesh from the root's own list instead.</summary>
        public bool MeshWrapper;
        public readonly List<RawMesh> Meshes = new();
        public readonly List<FrameNode> Children = new();
    }

    private sealed class RawAnimation
    {
        public string? FrameName;
        public XVectorKey[]? Scale;
        public XRotationKey[]? Rotation;
        public XVectorKey[]? Translation;
        public bool MatrixKeys;
        public bool ChannelKeys;
    }

    private sealed record RawAnimationSet(string Name, List<RawAnimation> Animations);

    private sealed class Parser(string text, string name)
    {
        private int _at;
        private int _line = 1;
        private Token? _peeked;
        private readonly Dictionary<string, RawMaterial> _namedMaterials = new(StringComparer.Ordinal);
        private readonly FrameNode _root = new();
        private readonly List<RawAnimationSet> _animationSets = new();
        private int? _ticksPerSecond;

        public void Parse()
        {
            while (Peek().Kind != TokenKind.End)
            {
                Token token = Next();
                if (token.Kind != TokenKind.Name) throw Error(token, "a data object's type");
                if (token.Text == "template") SkipTemplate();
                else ParseObject(token.Text, _root, topLevel: true);
            }
        }

        public XMesh BuildCollapsed()
        {
            var placed = new List<(RawMesh Mesh, Matrix4x4 Matrix)>();
            Collect(_root, Matrix4x4.Identity, placed);
            if (placed.Count == 0) throw new XMeshFormatException($"{name}: the file holds no Mesh");
            return Build(placed);
        }

        private static void Collect(FrameNode frame, Matrix4x4 parent, List<(RawMesh, Matrix4x4)> placed)
        {
            // Row vectors, as Direct3D's: a frame's matrix applies before its parent's.
            Matrix4x4 matrix = frame.Matrix * parent;
            foreach (RawMesh mesh in frame.Meshes) placed.Add((mesh, matrix));
            foreach (FrameNode child in frame.Children)
                if (!child.MeshWrapper) Collect(child, matrix, placed);
        }

        // D3DXLoadMeshHierarchyFromX's tree (spec §2.3): one top-level frame is the root; more get an unnamed root.
        public XModel BuildModel()
        {
            if (!HasMesh(_root)) throw new XMeshFormatException($"{name}: the file holds no Mesh");
            XModelFrame root;
            if (_root.Children.Count == 1) root = ModelFrame(_root.Children[0]);
            else
            {
                root = new XModelFrame("", Matrix4x4.Identity, []);
                foreach (FrameNode child in _root.Children) root.ChildList.Add(ModelFrame(child));
            }
            var order = new List<XModelFrame>();
            XModel.WalkLinks(root, [root], 0, order);
            // D3DX registers the frames' names in its link order; a later frame of a name takes the animation.
            var byName = new Dictionary<string, XModelFrame>(StringComparer.Ordinal);
            foreach (XModelFrame frame in order) byName[frame.Name] = frame;
            XModelAnimationSet? set = null;
            // D3DX lists the sets in reverse, and track 0 plays the first it lists: the file's last.
            if (_animationSets.Count > 0)
            {
                RawAnimationSet raw = _animationSets[^1];
                XModelAnimation[] animations = raw.Animations.Select(animation => new XModelAnimation(
                    animation.FrameName ?? "",
                    animation.FrameName is { } frameName && byName.TryGetValue(frameName, out XModelFrame? frame)
                        ? frame : null,
                    animation.Scale ?? [], animation.Rotation ?? [], animation.Translation ?? [])).ToArray();
                set = new XModelAnimationSet(raw.Name, _ticksPerSecond ?? DefaultTicksPerSecond, animations);
            }
            return new XModel(root, set);
        }

        private static bool HasMesh(FrameNode frame)
            => frame.Meshes.Count > 0 || frame.Children.Any(HasMesh);

        private XModelFrame ModelFrame(FrameNode node)
        {
            var frame = new XModelFrame(node.Name, node.Matrix, node.Meshes.Select(ModelMesh).ToArray());
            foreach (FrameNode child in node.Children) frame.ChildList.Add(ModelFrame(child));
            return frame;
        }

        // A mesh as D3DX's hierarchy loader leaves it, in its frame's space (spec §3.1).
        private XModelMesh ModelMesh(RawMesh mesh)
        {
            Vector3[]? computed = mesh.Normals == null ? ComputeNormals(mesh) : null;
            var vertices = new List<XModelVertex>();
            var triangles = new List<(int A, int B, int C, int Material)>();
            var split = new Dictionary<(int Position, int Normal), int>();
            for (int face = 0; face < mesh.Faces.Length; face++)
            {
                int[] corners = mesh.Faces[face];
                int[]? normalCorners = mesh.NormalFaces is { } normalFaces && face < normalFaces.Length
                    ? normalFaces[face] : null;
                var indices = new int[corners.Length];
                for (int corner = 0; corner < corners.Length; corner++)
                {
                    int position = corners[corner];
                    if ((uint)position >= (uint)mesh.Positions.Length)
                        throw new XMeshFormatException(
                            $"{name}: face {face} names vertex {position} of {mesh.Positions.Length}");
                    int normal = normalCorners != null && corner < normalCorners.Length ? normalCorners[corner] : -1;
                    if (normal >= 0 && (mesh.Normals == null || normal >= mesh.Normals.Length))
                        throw new XMeshFormatException($"{name}: face {face} names a normal the file does not have");
                    if (!split.TryGetValue((position, normal), out int vertex))
                    {
                        Vector3 vertexNormal = normal >= 0 ? mesh.Normals![normal]
                            : computed != null ? computed[position] : Vector3.Zero;
                        Vector2 coordinate = mesh.TextureCoordinates is { } coordinates && position < coordinates.Length
                            ? coordinates[position] : Vector2.Zero;
                        vertex = vertices.Count;
                        vertices.Add(new XModelVertex(mesh.Positions[position], vertexNormal, coordinate));
                        split.Add((position, normal), vertex);
                    }
                    indices[corner] = vertex;
                }
                int material = MaterialOf(mesh, face);
                for (int corner = 1; corner + 1 < indices.Length; corner++)
                    triangles.Add((indices[0], indices[corner], indices[corner + 1], material));
            }
            var sorted = triangles.Where(triangle => triangle.Material >= 0)
                                  .OrderBy(triangle => triangle.Material).ToArray();   // OrderBy is stable
            var indexArray = new int[sorted.Length * 3];
            var materialArray = new int[sorted.Length];
            for (int index = 0; index < sorted.Length; index++)
            {
                indexArray[index * 3] = sorted[index].A;
                indexArray[index * 3 + 1] = sorted[index].B;
                indexArray[index * 3 + 2] = sorted[index].C;
                materialArray[index] = sorted[index].Material;
            }
            XModelMaterial[] materials = mesh.Materials.Select(raw => new XModelMaterial(
                raw.Material.Diffuse, raw.Material.Power, raw.Material.Specular, raw.Material.Emissive,
                raw.Texture)).ToArray();
            return new XModelMesh(mesh.Name, vertices.ToArray(), indexArray, materialArray, materials, mesh.Skinned);
        }

        // D3DXComputeNormals as a probe measured it (spec §2.3): each position's normal is the sum of its triangles'
        // (v1 - v0) x (v2 - v0), normalized, so a triangle counts by its area.
        private static Vector3[] ComputeNormals(RawMesh mesh)
        {
            var sums = new Vector3[mesh.Positions.Length];
            foreach (int[] corners in mesh.Faces)
            {
                for (int corner = 1; corner + 1 < corners.Length; corner++)
                {
                    int a = corners[0], b = corners[corner], c = corners[corner + 1];
                    if ((uint)a >= (uint)sums.Length || (uint)b >= (uint)sums.Length || (uint)c >= (uint)sums.Length)
                        continue;
                    Vector3 cross = Vector3.Cross(mesh.Positions[b] - mesh.Positions[a],
                                                  mesh.Positions[c] - mesh.Positions[a]);
                    sums[a] += cross;
                    sums[b] += cross;
                    sums[c] += cross;
                }
            }
            for (int index = 0; index < sums.Length; index++)
            {
                float length = sums[index].Length();
                sums[index] = length > 0 ? sums[index] / length : Vector3.Zero;
            }
            return sums;
        }

        private XMesh Build(List<(RawMesh Mesh, Matrix4x4 Matrix)> placed)
        {
            var vertices = new List<XMeshVertex>();
            var triangles = new List<(int A, int B, int C, int Material)>();
            var materials = new List<XMeshMaterial>();
            foreach ((RawMesh mesh, Matrix4x4 matrix) in placed)
            {
                Matrix4x4 normalMatrix = Matrix4x4.Invert(matrix, out Matrix4x4 inverse)
                    ? Matrix4x4.Transpose(inverse) : matrix;
                int materialBase = materials.Count;
                materials.AddRange(mesh.Materials.Select(raw => raw.Material));
                var split = new Dictionary<(int Position, int Normal), int>();
                for (int face = 0; face < mesh.Faces.Length; face++)
                {
                    int[] corners = mesh.Faces[face];
                    int[]? normalCorners = mesh.NormalFaces is { } normalFaces && face < normalFaces.Length
                        ? normalFaces[face] : null;
                    var indices = new int[corners.Length];
                    for (int corner = 0; corner < corners.Length; corner++)
                    {
                        int position = corners[corner];
                        if ((uint)position >= (uint)mesh.Positions.Length)
                            throw new XMeshFormatException(
                                $"{name}: face {face} names vertex {position} of {mesh.Positions.Length}");
                        int normal = normalCorners != null && corner < normalCorners.Length ? normalCorners[corner] : -1;
                        if (normal >= 0 && (mesh.Normals == null || normal >= mesh.Normals.Length))
                            throw new XMeshFormatException($"{name}: face {face} names a normal the file does not have");
                        if (!split.TryGetValue((position, normal), out int vertex))
                        {
                            Vector3 placedNormal = Vector3.Zero;
                            if (normal >= 0)
                            {
                                placedNormal = Vector3.TransformNormal(mesh.Normals![normal], normalMatrix);
                                float length = placedNormal.Length();
                                if (length > 0) placedNormal /= length;
                            }
                            vertex = vertices.Count;
                            vertices.Add(new XMeshVertex(Vector3.Transform(mesh.Positions[position], matrix),
                                                         placedNormal));
                            split.Add((position, normal), vertex);
                        }
                        indices[corner] = vertex;
                    }
                    int material = MaterialOf(mesh, face);
                    if (material >= 0) material += materialBase;
                    for (int corner = 1; corner + 1 < indices.Length; corner++)
                        triangles.Add((indices[0], indices[corner], indices[corner + 1], material));
                }
            }
            // A face with no material (a mesh with no MeshMaterialList) belongs to no subset, so no draw takes it.
            var sorted = triangles.Where(triangle => triangle.Material >= 0)
                                  .OrderBy(triangle => triangle.Material).ToArray();   // OrderBy is stable
            var indexArray = new int[sorted.Length * 3];
            var materialArray = new int[sorted.Length];
            for (int index = 0; index < sorted.Length; index++)
            {
                indexArray[index * 3] = sorted[index].A;
                indexArray[index * 3 + 1] = sorted[index].B;
                indexArray[index * 3 + 2] = sorted[index].C;
                materialArray[index] = sorted[index].Material;
            }
            return new XMesh(vertices.ToArray(), indexArray, materialArray, materials.ToArray());
        }

        // The .X format: fewer face indices than faces give the rest the last one.
        private static int MaterialOf(RawMesh mesh, int face)
        {
            if (mesh.FaceMaterials is not { Length: > 0 } faceMaterials || mesh.Materials.Count == 0) return -1;
            int material = faceMaterials[Math.Min(face, faceMaterials.Length - 1)];
            return (uint)material < (uint)mesh.Materials.Count ? material : -1;
        }

        private void ParseObject(string type, FrameNode parent, bool topLevel)
        {
            string? objectName = null;
            if (Peek().Kind == TokenKind.Name) objectName = Next().Text;
            Expect(TokenKind.OpenBrace);
            switch (type)
            {
                case "Frame":
                {
                    var frame = new FrameNode { Name = objectName ?? "" };
                    ParseFrameBody(frame);
                    parent.Children.Add(frame);
                    break;
                }
                case "Mesh":
                {
                    RawMesh mesh = ParseMeshBody(objectName ?? "");
                    parent.Meshes.Add(mesh);
                    // D3DX's hierarchy loader gives a top-level mesh an unnamed frame of its own (spec §2.3).
                    if (topLevel) parent.Children.Add(new FrameNode { MeshWrapper = true, Meshes = { mesh } });
                    break;
                }
                case "Material" when topLevel:
                {
                    RawMaterial material = ParseMaterialBody();
                    if (objectName != null) _namedMaterials[objectName] = material;
                    break;
                }
                case "AnimTicksPerSecond" when topLevel:
                    _ticksPerSecond = Count("ticks per second");
                    SkipBody();
                    break;
                case "AnimationSet" when topLevel:
                    _animationSets.Add(ParseAnimationSet(objectName ?? ""));
                    break;
                default:
                    SkipBody();
                    break;
            }
        }

        private void ParseFrameBody(FrameNode frame)
        {
            while (true)
            {
                Token token = NextSkippingSeparators();
                if (token.Kind == TokenKind.CloseBrace) return;
                if (token.Kind == TokenKind.OpenBrace) { SkipBody(); continue; }   // a reference to another frame
                if (token.Kind != TokenKind.Name) throw Error(token, "a data object in a Frame");
                if (token.Text == "FrameTransformMatrix")
                {
                    if (Peek().Kind == TokenKind.Name) Next();
                    Expect(TokenKind.OpenBrace);
                    var m = new float[16];
                    for (int index = 0; index < 16; index++) m[index] = Float();
                    frame.Matrix = new Matrix4x4(m[0], m[1], m[2], m[3], m[4], m[5], m[6], m[7],
                                                 m[8], m[9], m[10], m[11], m[12], m[13], m[14], m[15]);
                    SkipBody();
                }
                else ParseObject(token.Text, frame, topLevel: false);
            }
        }

        private RawMesh ParseMeshBody(string meshName)
        {
            var mesh = new RawMesh { Name = meshName };
            mesh.Positions = Vectors(Count("vertices"));
            mesh.Faces = Faces(Count("faces"));
            while (true)
            {
                Token token = NextSkippingSeparators();
                if (token.Kind == TokenKind.CloseBrace) return mesh;
                if (token.Kind == TokenKind.OpenBrace) { SkipBody(); continue; }
                if (token.Kind != TokenKind.Name) throw Error(token, "a data object in a Mesh");
                if (Peek().Kind == TokenKind.Name) Next();
                Expect(TokenKind.OpenBrace);
                switch (token.Text)
                {
                    case "MeshNormals":
                        mesh.Normals = Vectors(Count("normals"));
                        mesh.NormalFaces = Faces(Count("normal faces"));
                        SkipBody();
                        break;
                    case "MeshMaterialList":
                        ParseMaterialList(mesh);
                        break;
                    case "MeshTextureCoords":
                    {
                        var coordinates = new Vector2[Count("texture coordinates")];
                        for (int index = 0; index < coordinates.Length; index++)
                            coordinates[index] = new Vector2(Float(), Float());
                        mesh.TextureCoordinates = coordinates;
                        SkipBody();
                        break;
                    }
                    case "SkinWeights":
                        mesh.Skinned = true;
                        SkipBody();
                        break;
                    default:
                        SkipBody();
                        break;
                }
            }
        }

        private void ParseMaterialList(RawMesh mesh)
        {
            int materials = Count("materials");
            int faceIndexes = Count("face material indices");
            mesh.FaceMaterials = new int[faceIndexes];
            for (int index = 0; index < faceIndexes; index++) mesh.FaceMaterials[index] = Int();
            while (true)
            {
                Token token = NextSkippingSeparators();
                if (token.Kind == TokenKind.CloseBrace) break;
                if (token.Kind == TokenKind.OpenBrace)
                {
                    Token reference = Next();
                    if (reference.Kind != TokenKind.Name) throw Error(reference, "a material's name");
                    Expect(TokenKind.CloseBrace);
                    if (!_namedMaterials.TryGetValue(reference.Text, out RawMaterial? named))
                        throw new XMeshFormatException($"{name}: line {reference.Line}: no material '{reference.Text}'");
                    mesh.Materials.Add(named);
                    continue;
                }
                if (token.Kind != TokenKind.Name) throw Error(token, "a Material");
                if (Peek().Kind == TokenKind.Name) Next();
                Expect(TokenKind.OpenBrace);
                if (token.Text == "Material") mesh.Materials.Add(ParseMaterialBody());
                else SkipBody();
            }
            if (mesh.Materials.Count != materials)
                throw new XMeshFormatException(
                    $"{name}: a MeshMaterialList counts {materials} materials and holds {mesh.Materials.Count}");
        }

        private RawMaterial ParseMaterialBody()
        {
            var diffuse = new Vector4(Float(), Float(), Float(), Float());
            float power = Float();
            var specular = new Vector3(Float(), Float(), Float());
            var emissive = new Vector3(Float(), Float(), Float());
            string? texture = null;
            while (true)
            {
                Token token = NextSkippingSeparators();
                if (token.Kind == TokenKind.CloseBrace) break;
                if (token.Kind == TokenKind.OpenBrace) { SkipBody(); continue; }
                if (token.Kind != TokenKind.Name) throw Error(token, "a data object in a Material");
                if (Peek().Kind == TokenKind.Name) Next();
                Expect(TokenKind.OpenBrace);
                if (token.Text == "TextureFilename" && Peek().Kind == TokenKind.String) texture ??= Next().Text;
                SkipBody();
            }
            return new RawMaterial(new XMeshMaterial(diffuse, power, specular, emissive), texture);
        }

        private RawAnimationSet ParseAnimationSet(string setName)
        {
            var set = new RawAnimationSet(setName, new List<RawAnimation>());
            while (true)
            {
                Token token = NextSkippingSeparators();
                if (token.Kind == TokenKind.CloseBrace) return set;
                if (token.Kind == TokenKind.OpenBrace) { SkipBody(); continue; }
                if (token.Kind != TokenKind.Name) throw Error(token, "an Animation");
                if (Peek().Kind == TokenKind.Name) Next();
                Expect(TokenKind.OpenBrace);
                if (token.Text == "Animation") set.Animations.Add(ParseAnimation());
                else SkipBody();
            }
        }

        private RawAnimation ParseAnimation()
        {
            var animation = new RawAnimation();
            while (true)
            {
                Token token = NextSkippingSeparators();
                if (token.Kind == TokenKind.CloseBrace) break;
                if (token.Kind == TokenKind.OpenBrace)
                {
                    // A reference to the frame the animation drives: { Name }.
                    Token reference = Next();
                    if (reference.Kind == TokenKind.CloseBrace) continue;
                    if (reference.Kind != TokenKind.Name) throw Error(reference, "a frame's name");
                    animation.FrameName ??= reference.Text;
                    SkipBody();
                    continue;
                }
                if (token.Kind != TokenKind.Name) throw Error(token, "an AnimationKey");
                if (Peek().Kind == TokenKind.Name) Next();
                Expect(TokenKind.OpenBrace);
                if (token.Text == "AnimationKey") ParseAnimationKey(animation, token.Line);
                else SkipBody();   // AnimationOptions
            }
            if (animation.MatrixKeys && animation.ChannelKeys)
                throw new XMeshFormatException(
                    $"{name}: the animation of '{animation.FrameName}' mixes matrix keys with other keys");
            return animation;
        }

        // d3dx_xfile_read_animation_key@0x4b0d03 (spec §2.6): scale and translation keys as read, a rotation key's
        // (w, x, y, z) conjugated as GetSRT gives it, a matrix key decomposed into all three.
        private void ParseAnimationKey(RawAnimation animation, int line)
        {
            int type = Int();
            int count = Count("keys");
            var times = new float[count];
            var values = new float[count][];
            for (int key = 0; key < count; key++)
            {
                times[key] = (uint)Long();   // a DWORD: D3DX adds 2^32 to a negative one
                var floats = new float[Count("key values")];
                for (int index = 0; index < floats.Length; index++) floats[index] = Float();
                values[key] = floats;
            }
            SkipBody();
            int needed = type switch { 0 => 4, 1 or 2 => 3, 4 => 16, _ => 0 };
            if (needed == 0) return;
            for (int key = 0; key < count; key++)
                if (values[key].Length < needed)
                    throw new XMeshFormatException($"{name}: line {line}: a type {type} key with {values[key].Length} values");
            switch (type)
            {
                case 0:
                    animation.ChannelKeys = true;
                    animation.Rotation = Enumerable.Range(0, count).Select(key => new XRotationKey(times[key],
                        new Quaternion(-values[key][1], -values[key][2], -values[key][3], values[key][0]))).ToArray();
                    break;
                case 1:
                    animation.ChannelKeys = true;
                    animation.Scale = VectorKeys(times, values);
                    break;
                case 2:
                    animation.ChannelKeys = true;
                    animation.Translation = VectorKeys(times, values);
                    break;
                case 4:
                {
                    animation.MatrixKeys = true;
                    var scale = new XVectorKey[count];
                    var rotation = new XRotationKey[count];
                    var translation = new XVectorKey[count];
                    for (int key = 0; key < count; key++)
                    {
                        (Vector3 s, Quaternion q, Vector3 t) = D3DXMath.DecomposeKeyMatrix(values[key]);
                        // The hemisphere pass after the list: each turn on the side of the one before it.
                        if (key > 0 && Quaternion.Dot(q, rotation[key - 1].Value) < 0) q = Quaternion.Negate(q);
                        scale[key] = new XVectorKey(times[key], s);
                        rotation[key] = new XRotationKey(times[key], q);
                        translation[key] = new XVectorKey(times[key], t);
                    }
                    animation.Scale = scale;
                    animation.Rotation = rotation;
                    animation.Translation = translation;
                    break;
                }
            }
        }

        private static XVectorKey[] VectorKeys(float[] times, float[][] values)
            => Enumerable.Range(0, times.Length)
                         .Select(key => new XVectorKey(times[key], new Vector3(values[key][0], values[key][1], values[key][2])))
                         .ToArray();

        private Vector3[] Vectors(int count)
        {
            var vectors = new Vector3[count];
            for (int index = 0; index < count; index++) vectors[index] = new Vector3(Float(), Float(), Float());
            return vectors;
        }

        private int[][] Faces(int count)
        {
            var faces = new int[count][];
            for (int index = 0; index < count; index++)
            {
                var corners = new int[Count("face corners")];
                for (int corner = 0; corner < corners.Length; corner++) corners[corner] = Int();
                faces[index] = corners;
            }
            return faces;
        }

        private int Count(string what)
        {
            Token token = NumberToken();
            if (!int.TryParse(token.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int count)
                || count < 0 || count > 10_000_000)
                throw Error(token, $"a count of {what}");
            return count;
        }

        private int Int()
        {
            Token token = NumberToken();
            if (!int.TryParse(token.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value))
                throw Error(token, "an integer");
            return value;
        }

        private long Long()
        {
            Token token = NumberToken();
            if (!long.TryParse(token.Text, NumberStyles.Integer, CultureInfo.InvariantCulture, out long value))
                throw Error(token, "an integer");
            return value;
        }

        private float Float()
        {
            Token token = NumberToken();
            if (!double.TryParse(token.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out double value))
                throw Error(token, "a number");
            return (float)value;
        }

        private Token NumberToken()
        {
            Token token = NextSkippingSeparators();
            if (token.Kind != TokenKind.Number) throw Error(token, "a number");
            return token;
        }

        private void SkipTemplate()
        {
            if (Peek().Kind == TokenKind.Name) Next();
            Expect(TokenKind.OpenBrace);
            SkipBody();
        }

        // Past the matching close brace of a body whose open brace has been read.
        private void SkipBody()
        {
            int depth = 1;
            while (depth > 0)
            {
                Token token = Next();
                if (token.Kind == TokenKind.End) throw Error(token, "a closing brace");
                if (token.Kind == TokenKind.OpenBrace) depth++;
                else if (token.Kind == TokenKind.CloseBrace) depth--;
            }
        }

        private void Expect(TokenKind kind)
        {
            Token token = Next();
            if (token.Kind != kind) throw Error(token, kind == TokenKind.OpenBrace ? "'{'" : "'}'");
        }

        private Token NextSkippingSeparators()
        {
            Token token = Next();
            while (token.Kind is TokenKind.Semicolon or TokenKind.Comma) token = Next();
            return token;
        }

        private XMeshFormatException Error(Token token, string expected)
            => new($"{name}: line {token.Line}: expected {expected}, found "
                   + (token.Kind == TokenKind.End ? "the end of the file" : $"'{token.Text}'"));

        private Token Peek() => _peeked ??= Read();

        private Token Next()
        {
            if (_peeked is { } peeked)
            {
                _peeked = null;
                return peeked;
            }
            return Read();
        }

        private Token Read()
        {
            while (_at < text.Length)
            {
                char c = text[_at];
                if (c == '\n') { _line++; _at++; continue; }
                if (char.IsWhiteSpace(c) || c == '\0') { _at++; continue; }
                if (c == '#' || (c == '/' && _at + 1 < text.Length && text[_at + 1] == '/'))
                {
                    while (_at < text.Length && text[_at] != '\n') _at++;
                    continue;
                }
                break;
            }
            if (_at >= text.Length) return new Token(TokenKind.End, "", _line);
            char first = text[_at];
            int start = _at;
            switch (first)
            {
                case '{': _at++; return new Token(TokenKind.OpenBrace, "{", _line);
                case '}': _at++; return new Token(TokenKind.CloseBrace, "}", _line);
                case ';': _at++; return new Token(TokenKind.Semicolon, ";", _line);
                case ',': _at++; return new Token(TokenKind.Comma, ",", _line);
                // A template's array member: array DWORD vertexIndices[nWeights];
                case '[': _at++; return new Token(TokenKind.Bracket, "[", _line);
                case ']': _at++; return new Token(TokenKind.Bracket, "]", _line);
                case '<':
                {
                    int end = text.IndexOf('>', _at);
                    if (end < 0) throw new XMeshFormatException($"{name}: line {_line}: an unclosed GUID");
                    _at = end + 1;
                    return new Token(TokenKind.Guid, text[start.._at], _line);
                }
                case '"':
                {
                    int end = text.IndexOf('"', _at + 1);
                    if (end < 0) throw new XMeshFormatException($"{name}: line {_line}: an unclosed string");
                    _at = end + 1;
                    return new Token(TokenKind.String, text[(start + 1)..end], _line);
                }
            }
            if (char.IsDigit(first) || first is '-' or '+' or '.')
            {
                _at++;
                while (_at < text.Length && (char.IsDigit(text[_at]) || text[_at] is '.' or 'e' or 'E'
                                             || (text[_at] is '-' or '+' && text[_at - 1] is 'e' or 'E')))
                    _at++;
                return new Token(TokenKind.Number, text[start.._at], _line);
            }
            if (char.IsLetter(first) || first == '_')
            {
                _at++;
                while (_at < text.Length && (char.IsLetterOrDigit(text[_at]) || text[_at] is '_' or '-' or '.'))
                    _at++;
                return new Token(TokenKind.Name, text[start.._at], _line);
            }
            throw new XMeshFormatException($"{name}: line {_line}: unexpected '{first}'");
        }
    }
}
