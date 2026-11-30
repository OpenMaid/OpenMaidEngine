using System.Buffers.Binary;
using System.Numerics;
using System.Text;

namespace Ome.Engine.Sys4;

/// <summary>A material of a <c>.CMO</c> mesh: its name, Visual Studio's material record (each colour 0 to 1, its
/// specular power and its UV transform), the name of its pixel shader and its eight texture names, empty where unset.
/// The first texture is the diffuse one, the only one a BasicEffect draws.</summary>
public sealed record CmoMaterial(string Name, Vector4 Ambient, Vector4 Diffuse, Vector4 Specular, float SpecularPower,
                                 Vector4 Emissive, Matrix4x4 UvTransform, string PixelShader,
                                 IReadOnlyList<string> Textures)
{
    /// <summary>The material record's eight textures (VSD3DStarter's <c>MAX_TEXTURE</c>).</summary>
    public const int TextureCount = 8;

    /// <summary>The texture a BasicEffect draws, empty for none.</summary>
    public string DiffuseTexture => Textures[0];

    /// <summary>Whether DirectX Tool Kit draws the material's parts in its alpha pass: a diffuse alpha below 1.</summary>
    public bool IsAlpha => Diffuse.W < 1f;
}

/// <summary>A vertex of a <c>.CMO</c> vertex buffer (DirectX Tool Kit's <c>VertexPositionNormalTangentColorTexture</c>,
/// 52 bytes): its colour each channel 0 to 1 (DXGI's R8G8B8A8_UNORM), its texture coordinate after its material's UV
/// transform, as <c>Model::CreateFromCMO</c> bakes it.</summary>
public readonly record struct CmoVertex(Vector3 Position, Vector3 Normal, Vector4 Tangent, Vector4 Color,
                                        Vector2 TexCoord);

/// <summary>A submesh: a material, an index buffer and a vertex buffer of its mesh, and the triangle list it draws
/// (<see cref="PrimitiveCount"/> triangles from <see cref="StartIndex"/>).</summary>
public readonly record struct CmoSubmesh(int Material, int IndexBuffer, int VertexBuffer, int StartIndex,
                                         int PrimitiveCount);

/// <summary>A mesh's bounding sphere and box, as the file writes them.</summary>
public readonly record struct CmoExtents(Vector3 Center, float Radius, Vector3 Min, Vector3 Max);

/// <summary>One mesh of a <c>.CMO</c> file.</summary>
public sealed class CmoMesh(string name, IReadOnlyList<CmoMaterial> materials, bool hasSkeleton,
                            IReadOnlyList<CmoSubmesh> submeshes, IReadOnlyList<ushort[]> indexBuffers,
                            IReadOnlyList<CmoVertex[]> vertexBuffers, int skinningVertexBuffers, CmoExtents extents)
{
    public string Name { get; } = name;
    /// <summary>Its materials; a mesh the file gives none has DirectX Tool Kit's default one, named "Default".</summary>
    public IReadOnlyList<CmoMaterial> Materials { get; } = materials;
    /// <summary>The file's skeleton flag. Native reads neither bones nor clips, whatever it says.</summary>
    public bool HasSkeleton { get; } = hasSkeleton;
    /// <summary>Its submeshes, in file order: the order a draw takes its parts in.</summary>
    public IReadOnlyList<CmoSubmesh> Submeshes { get; } = submeshes;
    public IReadOnlyList<ushort[]> IndexBuffers { get; } = indexBuffers;
    public IReadOnlyList<CmoVertex[]> VertexBuffers { get; } = vertexBuffers;
    /// <summary>The skinning vertex buffers the file has (0, or one for each vertex buffer); the port keeps none.</summary>
    public int SkinningVertexBuffers { get; } = skinningVertexBuffers;
    public CmoExtents Extents { get; } = extents;
}

/// <summary>A <c>.CMO</c> file as DirectX Tool Kit's <c>Model::CreateFromCMO</c> reads it: its meshes in file
/// order.</summary>
public sealed class CmoModel(IReadOnlyList<CmoMesh> meshes)
{
    public IReadOnlyList<CmoMesh> Meshes { get; } = meshes;

    /// <summary>Every material's non-empty texture names, all eight slots, ordinal-sorted and without repeats, as
    /// AGE 4.82J's loader lists them before it opens one (<c>cmo_collect_texture_names@0x50bbb0</c>).</summary>
    public IReadOnlyList<string> TextureNames()
        => Meshes.SelectMany(mesh => mesh.Materials).SelectMany(material => material.Textures)
                 .Where(name => name.Length > 0).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)
                 .ToArray();
}

/// <summary>A file the <c>.CMO</c> reader refuses, where <c>Model::CreateFromCMO</c> throws.</summary>
public sealed class CmoFormatException(string message) : FormatException(message);

/// <summary>
/// The reader for Visual Studio's compiled meshes (<c>.CMO</c>), which AGE 4.82J's op 0x329 loads through DirectX Tool
/// Kit's <c>Model::CreateFromCMO</c> (天冥のコンキスタ's <c>HAPPA.CMO</c> and <c>FIRE.CMO</c>).
/// </summary>
/// <remarks>
/// <para>The layout is DirectX Tool Kit's: <c>Src/ModelLoadCMO.cpp</c> and the VSD3DStarter structures in
/// <c>Src/CMO.h</c> (the <c>Material</c>, <c>SubMesh</c> and <c>MeshExtents</c> records), which follow the format Visual
/// Studio's DGSL starter kit reads. AGE 4.82J's copy (<c>dxtk_model_create_from_cmo@0x509cb0</c> in
/// <c>/tenmei/4.82J</c>) was read against it line by line: a count of meshes, and for each a name (a count of UTF-16
/// units, then the units), the materials (a name, the 132-byte material record, a pixel shader name and eight texture
/// names), a skeleton byte, the submeshes (20 bytes each), the index buffers (16-bit indices), the vertex buffers
/// (52-byte vertices), the skinning vertex buffers (32-byte records) and the 40-byte extents. It reads no bones and no
/// clips, even with the skeleton byte set; the port reads none either.</para>
/// <para>As <c>CreateFromCMO</c> does when its effect factory is not a DGSL one (AGE's is DirectX Tool Kit's
/// <c>EffectFactory</c>), each vertex buffer's texture coordinates are multiplied by the UV transform of the first
/// submesh whose index buffer reaches the vertex (<c>XMVector4Transform</c> of (u, v, 0, 1)), each vertex once; a
/// vertex no index reaches keeps its own. A mesh with no material gets the default one, which 4.82J keeps at
/// <c>0x666120</c>: ambient 0.2, diffuse 0.8, specular 0, specular power 1, emissive 0, alpha 1, the identity UV
/// transform.</para>
/// <para>It refuses what <c>CreateFromCMO</c> throws for: a file that ends early, no mesh, a mesh with no submesh, no
/// index buffer or no vertex buffer, an empty buffer, a submesh naming a material or buffer the mesh lacks, an index
/// past its vertex buffer, and skinning buffers that do not match the vertex buffers.</para>
/// </remarks>
public static class CmoModelDecoder
{
    private const int MaterialRecordBytes = 132;
    private const int VertexBytes = 52;
    private const int SkinningVertexBytes = 32;
    private const int SubmeshBytes = 20;
    private const int ExtentsBytes = 40;

    /// <summary>DirectX Tool Kit's default material (VSD3DStarter's <c>s_defMaterial</c>; 4.82J's at 0x666120).</summary>
    public static CmoMaterial DefaultMaterial { get; } = new(
        "Default", new Vector4(0.2f, 0.2f, 0.2f, 1f), new Vector4(0.8f, 0.8f, 0.8f, 1f), new Vector4(0f, 0f, 0f, 1f), 1f,
        new Vector4(0f, 0f, 0f, 1f), Matrix4x4.Identity, "", Enumerable.Repeat("", CmoMaterial.TextureCount).ToArray());

    public static CmoModel Decode(byte[] bytes, string name)
    {
        ArgumentNullException.ThrowIfNull(bytes);
        var reader = new Reader(bytes, name);
        uint meshCount = reader.UInt();
        if (meshCount == 0) throw reader.Refused("no meshes found");
        var meshes = new List<CmoMesh>();
        for (uint index = 0; index < meshCount; index++) meshes.Add(ReadMesh(reader));
        return new CmoModel(meshes);
    }

    private static CmoMesh ReadMesh(Reader reader)
    {
        string meshName = reader.Name();
        uint materialCount = reader.UInt();
        var materials = new List<CmoMaterial>();
        for (uint index = 0; index < materialCount; index++) materials.Add(ReadMaterial(reader));
        if (materials.Count == 0) materials.Add(DefaultMaterial);

        bool skeleton = reader.Byte() != 0;
        uint submeshCount = reader.UInt();
        if (submeshCount == 0) throw reader.Refused($"mesh '{meshName}' has no submeshes");
        var submeshes = new List<CmoSubmesh>();
        for (uint index = 0; index < submeshCount; index++)
        {
            ReadOnlySpan<byte> record = reader.Take(SubmeshBytes);
            submeshes.Add(new CmoSubmesh(Int(record, 0), Int(record, 4), Int(record, 8), Int(record, 12),
                                         Int(record, 16)));
        }

        uint indexBufferCount = reader.UInt();
        if (indexBufferCount == 0) throw reader.Refused($"mesh '{meshName}' has no index buffers");
        var indexBuffers = new List<ushort[]>();
        for (uint index = 0; index < indexBufferCount; index++)
        {
            uint count = reader.UInt();
            if (count == 0) throw reader.Refused($"mesh '{meshName}' has an empty index buffer");
            ReadOnlySpan<byte> data = reader.Take(checked((long)count * 2));
            var indices = new ushort[count];
            for (int i = 0; i < indices.Length; i++) indices[i] = BinaryPrimitives.ReadUInt16LittleEndian(data[(i * 2)..]);
            indexBuffers.Add(indices);
        }

        uint vertexBufferCount = reader.UInt();
        if (vertexBufferCount == 0) throw reader.Refused($"mesh '{meshName}' has no vertex buffers");
        var vertexBuffers = new List<CmoVertex[]>();
        for (uint index = 0; index < vertexBufferCount; index++)
        {
            uint count = reader.UInt();
            if (count == 0) throw reader.Refused($"mesh '{meshName}' has an empty vertex buffer");
            ReadOnlySpan<byte> data = reader.Take(checked((long)count * VertexBytes));
            var vertices = new CmoVertex[count];
            for (int i = 0; i < vertices.Length; i++) vertices[i] = Vertex(data.Slice(i * VertexBytes, VertexBytes));
            vertexBuffers.Add(vertices);
        }

        uint skinningCount = reader.UInt();
        if (skinningCount != 0)
        {
            if (skinningCount != vertexBufferCount)
                throw reader.Refused($"mesh '{meshName}' has {skinningCount} skinning vertex buffers for "
                                     + $"{vertexBufferCount} vertex buffers");
            for (int index = 0; index < skinningCount; index++)
            {
                uint count = reader.UInt();
                if (count == 0) throw reader.Refused($"mesh '{meshName}' has an empty skinning vertex buffer");
                if (count != vertexBuffers[index].Length)
                    throw reader.Refused($"mesh '{meshName}': skinning vertex buffer {index} has {count} vertices "
                                         + $"for {vertexBuffers[index].Length}");
                reader.Take(checked((long)count * SkinningVertexBytes));
            }
        }

        ReadOnlySpan<byte> extents = reader.Take(ExtentsBytes);
        var bounds = new CmoExtents(Vector3At(extents, 0), Float(extents, 12), Vector3At(extents, 16),
                                    Vector3At(extents, 28));

        foreach (CmoSubmesh submesh in submeshes)
            if ((uint)submesh.Material >= materials.Count || (uint)submesh.IndexBuffer >= indexBuffers.Count
                || (uint)submesh.VertexBuffer >= vertexBuffers.Count)
                throw reader.Refused($"mesh '{meshName}' has an invalid submesh");
        BakeTextureCoordinates(reader, meshName, materials, submeshes, indexBuffers, vertexBuffers);
        return new CmoMesh(meshName, materials, skeleton, submeshes, indexBuffers, vertexBuffers, (int)skinningCount,
                           bounds);
    }

    private static CmoMaterial ReadMaterial(Reader reader)
    {
        string name = reader.Name();
        ReadOnlySpan<byte> record = reader.Take(MaterialRecordBytes);
        var uv = new Matrix4x4(Float(record, 68), Float(record, 72), Float(record, 76), Float(record, 80),
                               Float(record, 84), Float(record, 88), Float(record, 92), Float(record, 96),
                               Float(record, 100), Float(record, 104), Float(record, 108), Float(record, 112),
                               Float(record, 116), Float(record, 120), Float(record, 124), Float(record, 128));
        var material = (Ambient: Vector4At(record, 0), Diffuse: Vector4At(record, 16), Specular: Vector4At(record, 32),
                        Power: Float(record, 48), Emissive: Vector4At(record, 52));
        string pixelShader = reader.Name();
        var textures = new string[CmoMaterial.TextureCount];
        for (int index = 0; index < textures.Length; index++) textures[index] = reader.Name();
        return new CmoMaterial(name, material.Ambient, material.Diffuse, material.Specular, material.Power,
                               material.Emissive, uv, pixelShader, textures);
    }

    // CreateFromCMO's fix-up for effects with no UV transform: for each vertex buffer, every submesh on it in order, every
    // index of its index buffer; a vertex is transformed the first time an index reaches it.
    private static void BakeTextureCoordinates(Reader reader, string meshName, List<CmoMaterial> materials,
                                               List<CmoSubmesh> submeshes, List<ushort[]> indexBuffers,
                                               List<CmoVertex[]> vertexBuffers)
    {
        for (int buffer = 0; buffer < vertexBuffers.Count; buffer++)
        {
            CmoVertex[] vertices = vertexBuffers[buffer];
            var visited = new bool[vertices.Length];
            foreach (CmoSubmesh submesh in submeshes)
            {
                if (submesh.VertexBuffer != buffer) continue;
                Matrix4x4 transform = materials[submesh.Material].UvTransform;
                foreach (ushort index in indexBuffers[submesh.IndexBuffer])
                {
                    if (index >= vertices.Length) throw reader.Refused($"mesh '{meshName}' has an invalid index");
                    if (visited[index]) continue;
                    visited[index] = true;
                    Vector2 uv = vertices[index].TexCoord;
                    Vector4 baked = Vector4.Transform(new Vector4(uv.X, uv.Y, 0f, 1f), transform);
                    vertices[index] = vertices[index] with { TexCoord = new Vector2(baked.X, baked.Y) };
                }
            }
        }
    }

    private static CmoVertex Vertex(ReadOnlySpan<byte> data)
    {
        uint rgba = BinaryPrimitives.ReadUInt32LittleEndian(data[40..]);
        var color = new Vector4((rgba & 0xff) / 255f, (rgba >> 8 & 0xff) / 255f, (rgba >> 16 & 0xff) / 255f,
                                (rgba >> 24) / 255f);
        return new CmoVertex(Vector3At(data, 0), Vector3At(data, 12), Vector4At(data, 24), color,
                             new Vector2(Float(data, 44), Float(data, 48)));
    }

    private static int Int(ReadOnlySpan<byte> data, int at) => BinaryPrimitives.ReadInt32LittleEndian(data[at..]);

    private static float Float(ReadOnlySpan<byte> data, int at) => BinaryPrimitives.ReadSingleLittleEndian(data[at..]);

    private static Vector3 Vector3At(ReadOnlySpan<byte> data, int at)
        => new(Float(data, at), Float(data, at + 4), Float(data, at + 8));

    private static Vector4 Vector4At(ReadOnlySpan<byte> data, int at)
        => new(Float(data, at), Float(data, at + 4), Float(data, at + 8), Float(data, at + 12));

    private sealed class Reader(byte[] bytes, string name)
    {
        private int _at;

        public CmoFormatException Refused(string why) => new($"{name}: {why}");

        public ReadOnlySpan<byte> Take(long count)
        {
            if (count > bytes.Length - _at) throw Refused($"the file ends at byte {bytes.Length}, inside a record");
            ReadOnlySpan<byte> taken = bytes.AsSpan(_at, (int)count);
            _at += (int)count;
            return taken;
        }

        public uint UInt() => BinaryPrimitives.ReadUInt32LittleEndian(Take(4));

        public byte Byte() => Take(1)[0];

        // A count of UTF-16 units, then the units; the units may end in a NUL, which the name does not keep.
        public string Name()
        {
            uint units = UInt();
            string text = Encoding.Unicode.GetString(Take(checked((long)units * 2)));
            int nul = text.IndexOf('\0');
            return nul < 0 ? text : text[..nul];
        }
    }
}
