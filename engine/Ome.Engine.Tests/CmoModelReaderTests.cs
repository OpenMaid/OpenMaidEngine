using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Text;
using Ome.Engine.Model;
using Ome.Engine.Sys4;
using Xunit;

/// <summary>
/// The readers for AGE 4.82J's meshes and their textures: Visual Studio's <c>.CMO</c> as DirectX Tool Kit's
/// <c>Model::CreateFromCMO</c> reads it, and the DDS textures its materials name (docs/engine-re.md, "4.82J's CMO meshes
/// and leaves"). Every file here is written for the test (<see cref="CmoTestFiles"/>).
/// </summary>
public class CmoModelReaderTests
{
    // HAPPA.CMO's UV transform: v becomes -v.
    private static readonly Matrix4x4 FlipV = new(1, 0, 0, 0, 0, -1, 0, 1, 0, 0, 0, 0, 0, 0, 0, 1);

    private static CmoTestFiles.Material Leaf(Matrix4x4 uv, params string[] textures)
        => new("Material #25", new Vector4(0.588f, 0.588f, 0.588f, 1f), uv, textures)
        {
            Ambient = new Vector4(0.1f, 0.2f, 0.3f, 1f), Specular = new Vector4(0.4f, 0.5f, 0.6f, 1f), Power = 2f,
            Emissive = new Vector4(0.7f, 0.8f, 0.9f, 1f),
        };

    [Fact]
    public void TheReaderReadsAMeshAsDirectXToolKitLaysItOutAndBakesItsUvTransform()
    {
        var mesh = new CmoTestFiles.Mesh(
            "Happa01", [Leaf(FlipV, "_FBX_leaf_happa01.png.dds")], [new(0, 0, 0, 0, 1)], [[0, 1, 2]],
            [[
                new(new Vector3(1, 2, 3), new Vector3(0, 0, -1), new Vector2(0.25f, 0.75f), 0x80ff4000),
                new(new Vector3(4, 5, 6), new Vector3(0, 1, 0), new Vector2(1, 0)),
                new(new Vector3(7, 8, 9), new Vector3(1, 0, 0), new Vector2(0, 1)),
                new(new Vector3(0, 0, 0), new Vector3(1, 0, 0), new Vector2(0.5f, 0.5f)),     // no index reaches it
            ]]);

        CmoModel model = CmoModelDecoder.Decode(CmoTestFiles.Write(mesh), "HAPPA.CMO");

        CmoMesh read = Assert.Single(model.Meshes);
        Assert.Equal("Happa01", read.Name);
        CmoMaterial material = Assert.Single(read.Materials);
        Assert.Equal("Material #25", material.Name);
        Assert.Equal((new Vector4(0.1f, 0.2f, 0.3f, 1f), new Vector4(0.588f, 0.588f, 0.588f, 1f),
                      new Vector4(0.4f, 0.5f, 0.6f, 1f), 2f, new Vector4(0.7f, 0.8f, 0.9f, 1f)),
                     (material.Ambient, material.Diffuse, material.Specular, material.SpecularPower, material.Emissive));
        Assert.Equal(FlipV, material.UvTransform);
        Assert.Equal("Phong.dgsl.cso", material.PixelShader);
        Assert.Equal(["_FBX_leaf_happa01.png.dds", "", "", "", "", "", "", ""], material.Textures);
        Assert.Equal("_FBX_leaf_happa01.png.dds", material.DiffuseTexture);
        Assert.False(material.IsAlpha);
        Assert.False(read.HasSkeleton);
        Assert.Equal(new CmoSubmesh(0, 0, 0, 0, 1), Assert.Single(read.Submeshes));
        Assert.Equal([0, 1, 2], Assert.Single(read.IndexBuffers).Select(index => (int)index));
        Assert.Equal(0, read.SkinningVertexBuffers);
        Assert.Equal(new CmoExtents(new Vector3(1, 2, 3), 4, new Vector3(-1, -2, -3), new Vector3(5, 6, 7)), read.Extents);

        CmoVertex[] vertices = Assert.Single(read.VertexBuffers);
        Assert.Equal((new Vector3(1, 2, 3), new Vector3(0, 0, -1), new Vector4(0.5f, 0.25f, 0.125f, 1f)),
                     (vertices[0].Position, vertices[0].Normal, vertices[0].Tangent));
        // R8G8B8A8: red in the low byte.
        Assert.Equal(new Vector4(0, 0x40 / 255f, 1, 0x80 / 255f), vertices[0].Color);
        Assert.Equal(Vector4.One, vertices[1].Color);
        // (u, v, 0, 1) times the transform: (u, -v); a vertex no index reaches keeps its own.
        Assert.Equal([new(0.25f, -0.75f), new(1, 0), new(0, -1), new(0.5f, 0.5f)],
                     vertices.Select(vertex => vertex.TexCoord));
    }

    [Fact]
    public void AMeshWithNoMaterialHasDirectXToolKitsDefaultOne()
    {
        var mesh = new CmoTestFiles.Mesh("オブジェクト002", [], [new(0, 0, 0, 0, 1)], [[0, 1, 2]],
                                         [CmoTestFiles.Triangle(new Vector2(0.25f, 0.5f))]);

        CmoMesh read = Assert.Single(CmoModelDecoder.Decode(CmoTestFiles.Write(mesh), "FIRE.CMO").Meshes);

        Assert.Equal("オブジェクト002", read.Name);
        Assert.Same(CmoModelDecoder.DefaultMaterial, Assert.Single(read.Materials));
        Assert.Equal((new Vector4(0.2f, 0.2f, 0.2f, 1f), new Vector4(0.8f, 0.8f, 0.8f, 1f), Vector4.UnitW, 1f,
                      Vector4.UnitW, Matrix4x4.Identity),
                     (CmoModelDecoder.DefaultMaterial.Ambient, CmoModelDecoder.DefaultMaterial.Diffuse,
                      CmoModelDecoder.DefaultMaterial.Specular, CmoModelDecoder.DefaultMaterial.SpecularPower,
                      CmoModelDecoder.DefaultMaterial.Emissive, CmoModelDecoder.DefaultMaterial.UvTransform));
        Assert.Equal("", CmoModelDecoder.DefaultMaterial.DiffuseTexture);
        Assert.All(read.VertexBuffers[0], vertex => Assert.Equal(new Vector2(0.25f, 0.5f), vertex.TexCoord));
    }

    [Fact]
    public void TheFirstSubmeshWhoseIndicesReachAVertexBakesIt()
    {
        // Two submeshes on one vertex buffer share vertex 2: the first's transform (u + 1) bakes it, once.
        var mesh = new CmoTestFiles.Mesh(
            "Shared", [Leaf(Matrix4x4.CreateTranslation(1, 0, 0)), Leaf(Matrix4x4.CreateTranslation(10, 0, 0))],
            [new(0, 0, 0, 0, 1), new(1, 1, 0, 0, 1)], [[0, 1, 2], [2, 3, 4]],
            [CmoTestFiles.Triangle(Vector2.Zero).Concat(CmoTestFiles.Triangle(Vector2.Zero)).ToArray()]);

        CmoMesh read = Assert.Single(CmoModelDecoder.Decode(CmoTestFiles.Write(mesh), "SHARED.CMO").Meshes);

        Assert.Equal([1f, 1f, 1f, 10f, 10f, 0f], read.VertexBuffers[0].Select(vertex => vertex.TexCoord.X));
    }

    [Fact]
    public void TheTextureNamesAreEveryMaterialsEightSortedOnce()
    {
        CmoTestFiles.Mesh Mesh(params CmoTestFiles.Material[] materials)
            => new("M", materials, [new(0, 0, 0, 0, 1)], [[0, 1, 2]], [CmoTestFiles.Triangle(Vector2.Zero)]);

        CmoModel model = CmoModelDecoder.Decode(CmoTestFiles.Write(
            Mesh(Leaf(Matrix4x4.Identity, "b.dds", "", "", "n.dds")),
            Mesh(Leaf(Matrix4x4.Identity, "A.dds"), Leaf(Matrix4x4.Identity, "b.dds"))), "NAMES.CMO");

        Assert.Equal(["A.dds", "b.dds", "n.dds"], model.TextureNames());
    }

    [Fact]
    public void TheReaderRefusesWhatCreateFromCmoThrowsFor()
    {
        CmoTestFiles.Mesh Good() => new("M", [], [new(0, 0, 0, 0, 1)], [[0, 1, 2]], [CmoTestFiles.Triangle(Vector2.Zero)]);
        void Refused(byte[] bytes, string message)
        {
            var error = Assert.Throws<CmoFormatException>(() => CmoModelDecoder.Decode(bytes, "BAD.CMO"));
            Assert.StartsWith("BAD.CMO: ", error.Message);
            Assert.Contains(message, error.Message);
        }

        Refused(BitConverter.GetBytes(0u), "no meshes found");
        Refused(CmoTestFiles.Write(Good() with { Submeshes = [] }), "has no submeshes");
        Refused(CmoTestFiles.Write(Good() with { IndexBuffers = [] }), "has no index buffers");
        Refused(CmoTestFiles.Write(Good() with { IndexBuffers = [[]] }), "an empty index buffer");
        Refused(CmoTestFiles.Write(Good() with { VertexBuffers = [] }), "has no vertex buffers");
        Refused(CmoTestFiles.Write(Good() with { Submeshes = [new(1, 0, 0, 0, 1)] }), "an invalid submesh");
        Refused(CmoTestFiles.Write(Good() with { Submeshes = [new(0, 0, 1, 0, 1)] }), "an invalid submesh");
        Refused(CmoTestFiles.Write(Good() with { IndexBuffers = [[0, 1, 3]] }), "an invalid index");
        Refused(CmoTestFiles.Write(Good() with { Skinning = [3, 3] }), "2 skinning vertex buffers for 1");
        Refused(CmoTestFiles.Write(Good() with { Skinning = [2] }), "has 2 vertices for 3");
        byte[] good = CmoTestFiles.Write(Good());
        Refused(good[..^1], "the file ends");
        Assert.Single(CmoModelDecoder.Decode(good, "GOOD.CMO").Meshes);
        Assert.Equal(3, CmoModelDecoder.Decode(CmoTestFiles.Write(Good() with { Skinning = [3] }), "SKIN.CMO")
                                       .Meshes[0].VertexBuffers[0].Length);
    }

    // A DDS of the given pixel format and caps, width × height texels of the given bytes.
    private static byte[] Dds(int width, int height, uint flags, uint fourCc, uint bits, uint red, uint green,
                              uint blue, uint alpha, byte[] texels, uint caps2 = 0)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write(Encoding.ASCII.GetBytes("DDS "));
        foreach (uint value in new uint[] { 124, 0x100f, (uint)height, (uint)width, (uint)width * 4, 0, 1 })
            writer.Write(value);
        for (int index = 0; index < 11; index++) writer.Write(0u);
        foreach (uint value in new[] { 32u, flags, fourCc, bits, red, green, blue, alpha, 0x1000u, caps2, 0u, 0u, 0u })
            writer.Write(value);
        writer.Write(texels);
        return stream.ToArray();
    }

    private static readonly byte[] TwoTexels = [0x10, 0x20, 0x30, 0x40, 0x50, 0x60, 0x70, 0x80];

    [Fact]
    public void TheDdsReaderReadsThirtyTwoBitRgbInEitherOrder()
    {
        // The catalog's file: R8G8B8A8 (DDPF_RGB | DDPF_ALPHAPIXELS), red in the low byte.
        RgbaImage straight = DdsDecoder.Decode(
            Dds(2, 1, 0x41, 0, 32, 0xff, 0xff00, 0xff0000, 0xff000000, TwoTexels), "LEAF.DDS");
        Assert.Equal((2, 1), (straight.Width, straight.Height));
        Assert.Equal(TwoTexels, straight.Pixels);

        RgbaImage swapped = DdsDecoder.Decode(
            Dds(1, 2, 0x41, 0, 32, 0xff0000, 0xff00, 0xff, 0xff000000, TwoTexels), "BGRA.DDS");
        Assert.Equal((1, 2), (swapped.Width, swapped.Height));
        Assert.Equal([0x30, 0x20, 0x10, 0x40, 0x70, 0x60, 0x50, 0x80], swapped.Pixels);

        RgbaImage opaque = DdsDecoder.Decode(Dds(2, 1, 0x40, 0, 32, 0xff0000, 0xff00, 0xff, 0, TwoTexels), "BGRX.DDS");
        Assert.Equal([0x30, 0x20, 0x10, 0xff, 0x70, 0x60, 0x50, 0xff], opaque.Pixels);
    }

    [Fact]
    public void TheDdsReaderRefusesWhatTheCatalogHasNot()
    {
        void Refused(byte[] bytes, string message)
            => Assert.Contains(message, Assert.Throws<InvalidDataException>(() => DdsDecoder.Decode(bytes, "BAD.DDS")).Message);

        Refused(Encoding.ASCII.GetBytes("PNG not a texture"), "not a DDS file");
        Refused(Dds(2, 1, 0x4, 0x31545844, 0, 0, 0, 0, 0, TwoTexels), "a FourCC DDS format");          // DXT1
        Refused(Dds(2, 1, 0x40, 0, 24, 0xff0000, 0xff00, 0xff, 0, TwoTexels), "pixels of 24 bits");
        Refused(Dds(2, 1, 0x41, 0, 32, 0xff00, 0xff, 0xff0000, 0xff000000, TwoTexels), "with masks");
        Refused(Dds(2, 1, 0x41, 0, 32, 0xff, 0xff00, 0xff0000, 0xff000000, TwoTexels, caps2: 0x200), "cube map");
        Refused(Dds(2, 1, 0x41, 0, 32, 0xff, 0xff00, 0xff0000, 0xff000000, TwoTexels[..7]), "ends inside");
    }
}

/// <summary>Writes <c>.CMO</c> files in DirectX Tool Kit's layout (Src/ModelLoadCMO.cpp, Src/CMO.h) for the tests.</summary>
internal static class CmoTestFiles
{
    internal sealed record Material(string Name, Vector4 Diffuse, Matrix4x4 Uv, params string[] Textures)
    {
        public Vector4 Ambient { get; init; } = new(0.2f, 0.2f, 0.2f, 1f);
        public Vector4 Specular { get; init; } = Vector4.UnitW;
        public float Power { get; init; } = 1f;
        public Vector4 Emissive { get; init; } = Vector4.UnitW;
        public string Shader { get; init; } = "Phong.dgsl.cso";
    }

    internal readonly record struct Vertex(Vector3 Position, Vector3 Normal, Vector2 Uv, uint Rgba = 0xffffffff);

    internal readonly record struct Submesh(int Material, int IndexBuffer, int VertexBuffer, int StartIndex,
                                            int Primitives);

    internal sealed record Mesh(string Name, Material[] Materials, Submesh[] Submeshes, ushort[][] IndexBuffers,
                                Vertex[][] VertexBuffers)
    {
        public int[] Skinning { get; init; } = [];
    }

    /// <summary>A small triangle in the z = 0 plane facing -z, wound clockwise as a camera on -z sees it, every
    /// corner's texture coordinate <paramref name="uv"/>.</summary>
    public static Vertex[] Triangle(Vector2 uv, uint rgba = 0xffffffff) =>
    [
        new(new Vector3(-0.1f, -0.1f, 0), -Vector3.UnitZ, uv, rgba),
        new(new Vector3(0, 0.1f, 0), -Vector3.UnitZ, uv, rgba),
        new(new Vector3(0.1f, -0.1f, 0), -Vector3.UnitZ, uv, rgba),
    ];

    public static byte[] Write(params Mesh[] meshes)
    {
        using var stream = new MemoryStream();
        using var writer = new BinaryWriter(stream);
        writer.Write((uint)meshes.Length);
        foreach (Mesh mesh in meshes)
        {
            Name(writer, mesh.Name);
            writer.Write((uint)mesh.Materials.Length);
            foreach (Material material in mesh.Materials)
            {
                Name(writer, material.Name);
                foreach (Vector4 colour in new[] { material.Ambient, material.Diffuse, material.Specular })
                    Floats(writer, colour.X, colour.Y, colour.Z, colour.W);
                writer.Write(material.Power);
                Floats(writer, material.Emissive.X, material.Emissive.Y, material.Emissive.Z, material.Emissive.W);
                Matrix4x4 uv = material.Uv;
                Floats(writer, uv.M11, uv.M12, uv.M13, uv.M14, uv.M21, uv.M22, uv.M23, uv.M24, uv.M31, uv.M32, uv.M33,
                       uv.M34, uv.M41, uv.M42, uv.M43, uv.M44);
                Name(writer, material.Shader);
                for (int slot = 0; slot < 8; slot++) Name(writer, slot < material.Textures.Length ? material.Textures[slot] : "");
            }
            writer.Write((byte)0);
            writer.Write((uint)mesh.Submeshes.Length);
            foreach (Submesh part in mesh.Submeshes)
                foreach (int value in new[] { part.Material, part.IndexBuffer, part.VertexBuffer, part.StartIndex, part.Primitives })
                    writer.Write(value);
            writer.Write((uint)mesh.IndexBuffers.Length);
            foreach (ushort[] indices in mesh.IndexBuffers)
            {
                writer.Write((uint)indices.Length);
                foreach (ushort index in indices) writer.Write(index);
            }
            writer.Write((uint)mesh.VertexBuffers.Length);
            foreach (Vertex[] vertices in mesh.VertexBuffers)
            {
                writer.Write((uint)vertices.Length);
                foreach (Vertex vertex in vertices)
                {
                    Floats(writer, vertex.Position.X, vertex.Position.Y, vertex.Position.Z, vertex.Normal.X,
                           vertex.Normal.Y, vertex.Normal.Z, 0.5f, 0.25f, 0.125f, 1f);
                    writer.Write(vertex.Rgba);
                    Floats(writer, vertex.Uv.X, vertex.Uv.Y);
                }
            }
            writer.Write((uint)mesh.Skinning.Length);
            foreach (int count in mesh.Skinning)
            {
                writer.Write((uint)count);
                writer.Write(new byte[count * 32]);
            }
            Floats(writer, 1, 2, 3, 4, -1, -2, -3, 5, 6, 7);
        }
        return stream.ToArray();
    }

    // A count of UTF-16 units, the terminating NUL included, then the units.
    private static void Name(BinaryWriter writer, string name)
    {
        writer.Write((uint)name.Length + 1);
        writer.Write(Encoding.Unicode.GetBytes(name + "\0"));
    }

    private static void Floats(BinaryWriter writer, params float[] values)
    {
        foreach (float value in values) writer.Write(value);
    }
}
