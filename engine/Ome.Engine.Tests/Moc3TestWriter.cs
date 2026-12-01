using System.Buffers.Binary;
using System.Text;

namespace Ome.Engine.Tests;

/// <summary>Builds Live2D Cubism 3 <c>.MOC3</c> files for the tests (cubism3 design §5): the game's models cannot enter
/// the repository, so each test describes its own model and the writer lays it out as native's Core reads it
/// (docs/engine-re.md, "4.85Q's Live2D", "The models"): the header, the offset table at <c>0x40</c>, the counts and
/// each section at a multiple of 64. A mesh's triangles are given as the Core draws them, and written swapped, as the
/// file has them.</summary>
internal sealed class Moc3TestWriter
{
    public int Version = 2;
    public byte Endian;
    public float PixelsPerUnit = 100f, OriginX = 100f, OriginY = 100f, Width = 200f, Height = 200f;
    public byte CanvasFlags;
    public int GlueCount;
    /// <summary>The draw order groups' count and a part object to add, for the refusals; the writer otherwise writes
    /// one group whose objects are the meshes.</summary>
    public int Groups = 1;
    public bool PartObject;
    /// <summary>The group's range of draw orders.</summary>
    public int DrawOrderMaximum = 500, DrawOrderMinimum = 500;
    public readonly List<Parameter> Parameters = new();
    public readonly List<Binding> Bindings = new();
    public readonly List<Part> Parts = new();
    public readonly List<Deformer> Deformers = new();
    public readonly List<Mesh> Meshes = new();

    public sealed record Parameter(string Id, float Minimum, float Maximum, float Default, int Decimals = 3,
                                   bool Repeat = false);

    /// <summary>A keyform binding: for each parameter it follows, in order, that parameter's keys.</summary>
    public sealed record Binding(params (int Parameter, float[] Keys)[] Parameters)
    {
        public int KeyformCount => Parameters.Aggregate(1, (n, p) => n * p.Keys.Length);
    }

    public sealed record Part(string Id, int Binding, float[] DrawOrders, int Parent = -1, bool Enabled = true);

    public sealed record RotationKeyform(float Opacity, float Angle, float OriginX, float OriginY, float Scale,
                                         bool ReflectX = false, bool ReflectY = false);

    public sealed record WarpKeyform(float Opacity, float[] Points);

    public sealed record Deformer(string Id, int Binding, int ParentPart, int Parent, int Rows = 0, int Columns = 0,
                                  bool Corners = true, WarpKeyform[]? Warp = null, float BaseAngle = 0f,
                                  RotationKeyform[]? Rotation = null, bool Enabled = true)
    {
        public bool IsWarp => Warp != null;
    }

    public sealed record MeshKeyform(float Opacity, float DrawOrder, float[] Points);

    public sealed record Mesh(string Id, int Binding, int ParentPart, int Parent, float[] Uvs, ushort[] Triangles,
                              MeshKeyform[] Keyforms, int Texture = 0, byte Flags = 4, int[]? Masks = null,
                              bool Enabled = true);

    public byte[] Build()
    {
        var sections = new Dictionary<int, byte[]>();
        // The parameter bindings, grouped by parameter as the file keeps them: each binding's (keyform binding, place).
        var parameterBindings = new List<(int Parameter, float[] Keys)>();
        var bindingIndex = new Dictionary<(int Binding, int Place), int>();
        for (int p = 0; p < Parameters.Count; p++)
            for (int b = 0; b < Bindings.Count; b++)
                for (int j = 0; j < Bindings[b].Parameters.Length; j++)
                    if (Bindings[b].Parameters[j].Parameter == p)
                    {
                        bindingIndex[(b, j)] = parameterBindings.Count;
                        parameterBindings.Add(Bindings[b].Parameters[j]);
                    }
        var points = new List<float>();
        int AddPoints(float[] values)
        {
            int at = points.Count;
            points.AddRange(values);
            return at;
        }
        var warps = Deformers.Where(d => d.IsWarp).ToList();
        var rotations = Deformers.Where(d => !d.IsWarp).ToList();
        var warpKeyforms = warps.SelectMany(w => w.Warp!).ToList();
        var rotationKeyforms = rotations.SelectMany(r => r.Rotation!).ToList();
        var meshKeyforms = Meshes.SelectMany(m => m.Keyforms).ToList();
        int[] warpPointBegins = warpKeyforms.Select(k => AddPoints(k.Points)).ToArray();
        int[] meshPointBegins = meshKeyforms.Select(k => AddPoints(k.Points)).ToArray();
        var keys = parameterBindings.SelectMany(b => b.Keys).ToList();
        var uvs = Meshes.SelectMany(m => m.Uvs).ToList();
        var indices = Meshes.SelectMany(m => Swapped(m.Triangles)).ToList();
        var masks = Meshes.SelectMany(m => m.Masks ?? []).ToList();
        int partKeyformCount = Parts.Sum(p => p.DrawOrders.Length);
        int groupObjects = Meshes.Count + (PartObject ? 1 : 0);
        int[] counts =
        [
            Parts.Count, Deformers.Count, warps.Count, rotations.Count, Meshes.Count, Parameters.Count,
            partKeyformCount, warpKeyforms.Count, rotationKeyforms.Count, meshKeyforms.Count, points.Count,
            Bindings.Sum(b => b.Parameters.Length), Bindings.Count, parameterBindings.Count, keys.Count, uvs.Count,
            indices.Count, masks.Count, Groups, groupObjects, GlueCount, 0, 0,
        ];
        sections[0] = Ints(counts.Concat(new int[9]));
        var canvas = new List<byte>(Floats([PixelsPerUnit, OriginX, OriginY, Width, Height])) { CanvasFlags };
        sections[1] = canvas.ToArray();
        sections[3] = Ids(Parts.Select(p => p.Id));
        sections[4] = Ints(Parts.Select(p => p.Binding));
        sections[5] = Ints(Begins(Parts.Select(p => p.DrawOrders.Length)));
        sections[6] = Ints(Parts.Select(p => p.DrawOrders.Length));
        sections[7] = Ints(Parts.Select(_ => 1));
        sections[8] = Ints(Parts.Select(p => p.Enabled ? 1 : 0));
        sections[9] = Ints(Parts.Select(p => p.Parent));
        sections[11] = Ids(Deformers.Select(d => d.Id));
        sections[12] = Ints(Deformers.Select(d => d.Binding));
        sections[13] = Ints(Deformers.Select(_ => 1));
        sections[14] = Ints(Deformers.Select(d => d.Enabled ? 1 : 0));
        sections[15] = Ints(Deformers.Select(d => d.ParentPart));
        sections[16] = Ints(Deformers.Select(d => d.Parent));
        sections[17] = Ints(Deformers.Select(d => d.IsWarp ? 0 : 1));
        sections[18] = Ints(Deformers.Select(d => d.IsWarp ? warps.IndexOf(d) : rotations.IndexOf(d)));
        sections[19] = Ints(warps.Select(w => w.Binding));
        sections[20] = Ints(Begins(warps.Select(w => w.Warp!.Length)));
        sections[21] = Ints(warps.Select(w => w.Warp!.Length));
        sections[22] = Ints(warps.Select(w => (w.Rows + 1) * (w.Columns + 1)));
        sections[23] = Ints(warps.Select(w => w.Rows));
        sections[24] = Ints(warps.Select(w => w.Columns));
        if (Version >= 2) sections[101] = Ints(warps.Select(w => w.Corners ? 1 : 0));
        sections[25] = Ints(rotations.Select(r => r.Binding));
        sections[26] = Ints(Begins(rotations.Select(r => r.Rotation!.Length)));
        sections[27] = Ints(rotations.Select(r => r.Rotation!.Length));
        sections[28] = Floats(rotations.Select(r => r.BaseAngle));
        sections[33] = Ids(Meshes.Select(m => m.Id));
        sections[34] = Ints(Meshes.Select(m => m.Binding));
        sections[35] = Ints(Begins(Meshes.Select(m => m.Keyforms.Length)));
        sections[36] = Ints(Meshes.Select(m => m.Keyforms.Length));
        sections[37] = Ints(Meshes.Select(_ => 1));
        sections[38] = Ints(Meshes.Select(m => m.Enabled ? 1 : 0));
        sections[39] = Ints(Meshes.Select(m => m.ParentPart));
        sections[40] = Ints(Meshes.Select(m => m.Parent));
        sections[41] = Ints(Meshes.Select(m => m.Texture));
        sections[42] = Meshes.Select(m => m.Flags).ToArray();
        sections[43] = Ints(Meshes.Select(m => m.Uvs.Length / 2));
        sections[44] = Ints(Begins(Meshes.Select(m => m.Uvs.Length)));
        sections[45] = Ints(Begins(Meshes.Select(m => m.Triangles.Length)));
        sections[46] = Ints(Meshes.Select(m => m.Triangles.Length));
        sections[47] = Ints(Begins(Meshes.Select(m => m.Masks?.Length ?? 0)));
        sections[48] = Ints(Meshes.Select(m => m.Masks?.Length ?? 0));
        sections[50] = Ids(Parameters.Select(p => p.Id));
        sections[51] = Floats(Parameters.Select(p => p.Maximum));
        sections[52] = Floats(Parameters.Select(p => p.Minimum));
        sections[53] = Floats(Parameters.Select(p => p.Default));
        sections[54] = Ints(Parameters.Select(p => p.Repeat ? 1 : 0));
        sections[55] = Ints(Parameters.Select(p => p.Decimals));
        int[] perParameter = Enumerable.Range(0, Parameters.Count)
            .Select(p => parameterBindings.Count(b => b.Parameter == p)).ToArray();
        sections[56] = Ints(Begins(perParameter));
        sections[57] = Ints(perParameter);
        sections[58] = Floats(Parts.SelectMany(p => p.DrawOrders));
        sections[59] = Floats(warpKeyforms.Select(k => k.Opacity));
        sections[60] = Ints(warpPointBegins);
        sections[61] = Floats(rotationKeyforms.Select(k => k.Opacity));
        sections[62] = Floats(rotationKeyforms.Select(k => k.Angle));
        sections[63] = Floats(rotationKeyforms.Select(k => k.OriginX));
        sections[64] = Floats(rotationKeyforms.Select(k => k.OriginY));
        sections[65] = Floats(rotationKeyforms.Select(k => k.Scale));
        sections[66] = Ints(rotationKeyforms.Select(k => k.ReflectX ? 1 : 0));
        sections[67] = Ints(rotationKeyforms.Select(k => k.ReflectY ? 1 : 0));
        sections[68] = Floats(meshKeyforms.Select(k => k.Opacity));
        sections[69] = Floats(meshKeyforms.Select(k => k.DrawOrder));
        sections[70] = Ints(meshPointBegins);
        sections[71] = Floats(points);
        sections[72] = Ints(Enumerable.Range(0, Bindings.Count)
            .SelectMany(b => Enumerable.Range(0, Bindings[b].Parameters.Length).Select(j => bindingIndex[(b, j)])));
        sections[73] = Ints(Begins(Bindings.Select(b => b.Parameters.Length)));
        sections[74] = Ints(Bindings.Select(b => b.Parameters.Length));
        sections[75] = Ints(Begins(parameterBindings.Select(b => b.Keys.Length)));
        sections[76] = Ints(parameterBindings.Select(b => b.Keys.Length));
        sections[77] = Floats(keys);
        sections[78] = Floats(uvs);
        sections[79] = indices.SelectMany(i => BitConverter.GetBytes(i)).ToArray();
        sections[80] = Ints(masks);
        sections[81] = Ints(Enumerable.Repeat(0, Groups));
        sections[82] = Ints(Enumerable.Repeat(groupObjects, Groups));
        sections[83] = Ints(Enumerable.Repeat(groupObjects, Groups));
        sections[84] = Ints(Enumerable.Repeat(DrawOrderMaximum, Groups));
        sections[85] = Ints(Enumerable.Repeat(DrawOrderMinimum, Groups));
        sections[86] = Ints(Enumerable.Repeat(0, Meshes.Count).Concat(PartObject ? [1] : []));
        sections[87] = Ints(Enumerable.Range(0, Meshes.Count).Concat(PartObject ? [0] : []));
        sections[88] = Ints(Enumerable.Repeat(-1, groupObjects));

        var file = new List<byte>(new byte[0x40 + 160 * 4]);
        file[0] = (byte)'M';
        file[1] = (byte)'O';
        file[2] = (byte)'C';
        file[3] = (byte)'3';
        file[4] = (byte)Version;
        file[5] = Endian;
        foreach ((int index, byte[] bytes) in sections.OrderBy(pair => pair.Key))
        {
            while (file.Count % 64 != 0) file.Add(0);
            byte[] offset = BitConverter.GetBytes(file.Count);
            for (int i = 0; i < 4; i++) file[0x40 + index * 4 + i] = offset[i];
            file.AddRange(bytes);
        }
        while (file.Count % 64 != 0) file.Add(0);
        return file.ToArray();
    }

    // The file's triangles: each one's first and third index swapped, which the revive swaps back.
    private static IEnumerable<ushort> Swapped(ushort[] triangles)
    {
        for (int i = 0; i + 2 < triangles.Length; i += 3)
        {
            yield return triangles[i + 2];
            yield return triangles[i + 1];
            yield return triangles[i];
        }
        for (int i = triangles.Length - triangles.Length % 3; i < triangles.Length; i++) yield return triangles[i];
    }

    private static IEnumerable<int> Begins(IEnumerable<int> counts)
    {
        int at = 0;
        foreach (int count in counts)
        {
            yield return at;
            at += count;
        }
    }

    private static byte[] Ints(IEnumerable<int> values)
    {
        var bytes = new List<byte>();
        Span<byte> b = stackalloc byte[4];
        foreach (int value in values)
        {
            BinaryPrimitives.WriteInt32LittleEndian(b, value);
            bytes.AddRange(b.ToArray());
        }
        return bytes.ToArray();
    }

    private static byte[] Floats(IEnumerable<float> values)
        => values.SelectMany(BitConverter.GetBytes).ToArray();

    private static byte[] Ids(IEnumerable<string> ids)
        => ids.SelectMany(id =>
        {
            var bytes = new byte[64];
            Encoding.UTF8.GetBytes(id).CopyTo(bytes, 0);
            return bytes;
        }).ToArray();
}
