using System.Buffers.Binary;
using System.Text;

namespace Ome.Engine.Moc3;

/// <summary>A <c>.MOC3</c> the port refuses: one native's revive refuses, one whose arrays point outside themselves, or
/// one that uses what was not read (docs/superpowers/specs/2026-12-01-cubism3-design.md §2.2).</summary>
public sealed class Moc3FormatException(string message) : FormatException(message);

/// <summary>
/// Reads a <c>.MOC3</c> (docs/engine-re.md, "4.85Q's Live2D", "The models"). The file starts with <c>MOC3</c>, a version
/// byte and an endian byte; at <c>0x40</c> a table of 160 offsets places the sections, and section 0 holds the counts
/// the arrays are sized by. <c>csmReviveMocInPlace@0x580900</c> wants the buffer's address and size to be multiples of
/// 64, and <c>cubism_core_revive_moc@0x5819b0</c> a version up to 3; the revive then swaps each triangle's first and
/// third index, mesh by mesh, and turns each UV's v into <c>1 - v</c>, which the renderer's vertex shader turns back, so
/// the model keeps the file's UVs. The Core checks nothing more; the reader also checks that every range and index lies
/// within what it points into, and refuses what native's code was not read for.
/// </summary>
public static class Moc3Reader
{
    private const int OffsetTable = 0x40;
    private const int SectionCount = 160;
    private const int IdSize = 64;

    public static Moc3Model Read(byte[] data, string name)
    {
        if (data.Length < OffsetTable + SectionCount * 4 || !data.AsSpan(0, 4).SequenceEqual("MOC3"u8))
            throw new Moc3FormatException($"{name}: not a .MOC3");
        if (data.Length % 64 != 0)
            throw new Moc3FormatException($"{name}: its size is not a multiple of 64, which the Core refuses");
        int version = data[4];
        if (version is < 1 or > 3)
            throw new Moc3FormatException($"{name}: version {version}, which the Core does not read");
        if (version == 3)
            throw new Moc3FormatException($"{name}: version 3, whose sections were not read");
        if (data[5] != 0)
            throw new Moc3FormatException($"{name}: a big-endian file, which was not read");
        var r = new Sections(data, name);
        int[] counts = r.Ints(0, 23, "counts");
        for (int i = 0; i < counts.Length; i++)
            if (counts[i] < 0) throw new Moc3FormatException($"{name}: count {i} is negative");
        int parts = counts[0], deformers = counts[1], warps = counts[2], rotations = counts[3], meshes = counts[4],
            parameters = counts[5], partKeyforms = counts[6], warpKeyforms = counts[7], rotationKeyforms = counts[8],
            meshKeyforms = counts[9], points = counts[10], bindingIndices = counts[11], keyformBindings = counts[12],
            parameterBindings = counts[13], keys = counts[14], uvs = counts[15], indices = counts[16],
            masks = counts[17], groups = counts[18], groupObjects = counts[19], glues = counts[20];
        if (glues != 0) throw new Moc3FormatException($"{name}: it has glue, which was not read");
        float[] canvas = r.Floats(1, 5, "canvas");
        byte canvasFlags = r.Bytes(1, 21, "canvas")[20];
        if ((canvasFlags & 1) != 0)
            throw new Moc3FormatException($"{name}: its canvas flag has bit 0, which the revive's flip skips; not read");

        var model = new Moc3Model
        {
            Version = version,
            PixelsPerUnit = canvas[0], OriginX = canvas[1], OriginY = canvas[2], CanvasWidth = canvas[3],
            CanvasHeight = canvas[4],
            PartIds = r.Ids(3, parts, "part ids"),
            PartKeyformBindings = r.Ints(4, parts, "part keyform bindings"),
            PartKeyformBegins = r.Ints(5, parts, "part keyforms"),
            PartKeyformCounts = r.Ints(6, parts, "part keyform counts"),
            PartVisible = r.Flags(7, parts, "part visible flags"),
            PartEnabled = r.Flags(8, parts, "part enabled flags"),
            PartParents = r.Ints(9, parts, "part parents"),
            DeformerIds = r.Ids(11, deformers, "deformer ids"),
            DeformerKeyformBindings = r.Ints(12, deformers, "deformer keyform bindings"),
            DeformerVisible = r.Flags(13, deformers, "deformer visible flags"),
            DeformerEnabled = r.Flags(14, deformers, "deformer enabled flags"),
            DeformerParentParts = r.Ints(15, deformers, "deformer parts"),
            DeformerParents = r.Ints(16, deformers, "deformer parents"),
            DeformerKinds = Array.ConvertAll(r.Ints(17, deformers, "deformer kinds"), k => (Moc3DeformerKind)k),
            DeformerSpecifics = r.Ints(18, deformers, "deformer numbers"),
            WarpKeyformBindings = r.Ints(19, warps, "warp keyform bindings"),
            WarpKeyformBegins = r.Ints(20, warps, "warp keyforms"),
            WarpKeyformCounts = r.Ints(21, warps, "warp keyform counts"),
            WarpPointCounts = r.Ints(22, warps, "warp point counts"),
            WarpRows = r.Ints(23, warps, "warp rows"),
            WarpColumns = r.Ints(24, warps, "warp columns"),
            WarpCorners = version >= 2 ? r.Flags(101, warps, "warp corner flags") : new bool[warps],
            RotationKeyformBindings = r.Ints(25, rotations, "rotation keyform bindings"),
            RotationKeyformBegins = r.Ints(26, rotations, "rotation keyforms"),
            RotationKeyformCounts = r.Ints(27, rotations, "rotation keyform counts"),
            RotationBaseAngles = r.Floats(28, rotations, "rotation base angles"),
            MeshIds = r.Ids(33, meshes, "mesh ids"),
            MeshKeyformBindings = r.Ints(34, meshes, "mesh keyform bindings"),
            MeshKeyformBegins = r.Ints(35, meshes, "mesh keyforms"),
            MeshKeyformCounts = r.Ints(36, meshes, "mesh keyform counts"),
            MeshVisible = r.Flags(37, meshes, "mesh visible flags"),
            MeshEnabled = r.Flags(38, meshes, "mesh enabled flags"),
            MeshParentParts = r.Ints(39, meshes, "mesh parts"),
            MeshParents = r.Ints(40, meshes, "mesh deformers"),
            MeshTextures = r.Ints(41, meshes, "mesh textures"),
            MeshFlags = Array.ConvertAll(r.Bytes(42, meshes, "mesh flags"), b => (Moc3MeshFlags)b),
            MeshVertexCounts = r.Ints(43, meshes, "mesh vertex counts"),
            MeshUvBegins = r.Ints(44, meshes, "mesh UVs"),
            MeshIndexBegins = r.Ints(45, meshes, "mesh indices"),
            MeshIndexCounts = r.Ints(46, meshes, "mesh index counts"),
            MeshMaskBegins = r.Ints(47, meshes, "mesh masks"),
            MeshMaskCounts = r.Ints(48, meshes, "mesh mask counts"),
            ParameterIds = r.Ids(50, parameters, "parameter ids"),
            ParameterMaximums = r.Floats(51, parameters, "parameter maximums"),
            ParameterMinimums = r.Floats(52, parameters, "parameter minimums"),
            ParameterDefaults = r.Floats(53, parameters, "parameter defaults"),
            ParameterDecimals = r.Ints(55, parameters, "parameter decimals"),
            ParameterBindingBegins = r.Ints(56, parameters, "parameter bindings"),
            ParameterBindingCounts = r.Ints(57, parameters, "parameter binding counts"),
            PartKeyformDrawOrders = r.Floats(58, partKeyforms, "part keyform draw orders"),
            WarpKeyformOpacities = r.Floats(59, warpKeyforms, "warp keyform opacities"),
            WarpKeyformPointBegins = r.Ints(60, warpKeyforms, "warp keyform points"),
            RotationKeyformOpacities = r.Floats(61, rotationKeyforms, "rotation keyform opacities"),
            RotationKeyformAngles = r.Floats(62, rotationKeyforms, "rotation keyform angles"),
            RotationKeyformOriginXs = r.Floats(63, rotationKeyforms, "rotation keyform origins"),
            RotationKeyformOriginYs = r.Floats(64, rotationKeyforms, "rotation keyform origins"),
            RotationKeyformScales = r.Floats(65, rotationKeyforms, "rotation keyform scales"),
            RotationKeyformReflectXs = r.Flags(66, rotationKeyforms, "rotation keyform reflections"),
            RotationKeyformReflectYs = r.Flags(67, rotationKeyforms, "rotation keyform reflections"),
            MeshKeyformOpacities = r.Floats(68, meshKeyforms, "mesh keyform opacities"),
            MeshKeyformDrawOrders = r.Floats(69, meshKeyforms, "mesh keyform draw orders"),
            MeshKeyformPointBegins = r.Ints(70, meshKeyforms, "mesh keyform points"),
            Points = r.Floats(71, points, "points"),
            BindingIndices = r.Ints(72, bindingIndices, "binding indices"),
            KeyformBindingBegins = r.Ints(73, keyformBindings, "keyform bindings"),
            KeyformBindingCounts = r.Ints(74, keyformBindings, "keyform binding counts"),
            ParameterBindingKeyBegins = r.Ints(75, parameterBindings, "parameter binding keys"),
            ParameterBindingKeyCounts = r.Ints(76, parameterBindings, "parameter binding key counts"),
            Keys = r.Floats(77, keys, "keys"),
            Uvs = r.Floats(78, uvs, "UVs"),
            Indices = r.UShorts(79, indices, "indices"),
            Masks = r.Ints(80, masks, "masks"),
            DrawOrderMaximum = groups > 0 ? r.Ints(84, groups, "draw order group maximums")[0] : 0,
            DrawOrderMinimum = groups > 0 ? r.Ints(85, groups, "draw order group minimums")[0] : 0,
            DrawOrderMeshes = DrawOrderMeshes(r, groups, groupObjects, name),
        };
        int[] repeats = r.Ints(54, parameters, "parameter repeat flags");
        int repeating = Array.FindIndex(repeats, flag => flag != 0);
        if (repeating >= 0)
            throw new Moc3FormatException($"{name}: parameter {model.ParameterIds[repeating]} repeats, which was not read");
        Check(model, name);
        SwapTriangles(model);
        return model;
    }

    // The draw order group's objects, which must be meshes in one group (a part's object or a second group was not
    // read), in object order.
    private static int[] DrawOrderMeshes(Sections r, int groups, int objects, string name)
    {
        if (groups == 0) return [];
        if (groups != 1) throw new Moc3FormatException($"{name}: {groups} draw order groups; a second was not read");
        int[] begins = r.Ints(81, groups, "draw order group objects");
        int[] counts = r.Ints(82, groups, "draw order group object counts");
        int[] kinds = r.Ints(86, objects, "draw order object kinds");
        int[] numbers = r.Ints(87, objects, "draw order object numbers");
        if (begins[0] != 0 || counts[0] != objects)
            throw new Moc3FormatException($"{name}: the draw order group does not hold its objects in order");
        if (Array.FindIndex(kinds, kind => kind != 0) is var part and >= 0)
            throw new Moc3FormatException($"{name}: draw order object {part} is a part, which was not read");
        return numbers;
    }

    private static void Check(Moc3Model m, string name)
    {
        void Fail(string what) => throw new Moc3FormatException($"{name}: {what}");
        void Index(int value, int count, string what, bool orNone = false)
        {
            if (value >= count || value < (orNone ? -1 : 0)) Fail($"{what} {value} is outside 0 to {count - 1}");
        }
        // An empty range may begin anywhere: the files give -1.
        void Range(int begin, int count, int total, string what)
        {
            if (count != 0 && (begin < 0 || count < 0 || (long)begin + count > total))
                Fail($"{what} {begin}+{count} is outside {total}");
        }
        int keyformBindings = m.KeyformBindingBegins.Length;
        for (int k = 0; k < keyformBindings; k++)
        {
            Range(m.KeyformBindingBegins[k], m.KeyformBindingCounts[k], m.BindingIndices.Length, "a keyform binding");
            for (int j = 0; j < m.KeyformBindingCounts[k]; j++)
                Index(m.BindingIndices[m.KeyformBindingBegins[k] + j], m.ParameterBindingKeyBegins.Length,
                      "a parameter binding");
        }
        for (int b = 0; b < m.ParameterBindingKeyBegins.Length; b++)
        {
            Range(m.ParameterBindingKeyBegins[b], m.ParameterBindingKeyCounts[b], m.Keys.Length, "a binding's keys");
            if (m.ParameterBindingKeyCounts[b] < 1) Fail($"parameter binding {b} has no key");
        }
        var owner = new int[m.ParameterBindingKeyBegins.Length];
        Array.Fill(owner, -1);
        for (int p = 0; p < m.ParameterCount; p++)
        {
            Range(m.ParameterBindingBegins[p], m.ParameterBindingCounts[p], owner.Length, "a parameter's bindings");
            for (int j = 0; j < m.ParameterBindingCounts[p]; j++) owner[m.ParameterBindingBegins[p] + j] = p;
        }
        if (Array.IndexOf(owner, -1) is var orphan and >= 0) Fail($"parameter binding {orphan} has no parameter");
        // A keyed object has a keyform for each combination of its binding's keys.
        void Keyed(int binding, int begin, int count, int total, string what)
        {
            Index(binding, keyformBindings, $"{what}'s keyform binding");
            Range(begin, count, total, $"{what}'s keyforms");
            long combinations = 1;
            for (int j = 0; j < m.KeyformBindingCounts[binding]; j++)
                combinations *= m.ParameterBindingKeyCounts[m.BindingIndices[m.KeyformBindingBegins[binding] + j]];
            if (combinations != count) Fail($"{what} has {count} keyforms for {combinations} key combinations");
        }
        for (int i = 0; i < m.PartCount; i++)
        {
            Keyed(m.PartKeyformBindings[i], m.PartKeyformBegins[i], m.PartKeyformCounts[i],
                  m.PartKeyformDrawOrders.Length, $"part {i}");
            Index(m.PartParents[i], m.PartCount, "a part's parent", orNone: true);
        }
        for (int d = 0; d < m.DeformerCount; d++)
        {
            Index(m.DeformerKeyformBindings[d], keyformBindings, "a deformer's keyform binding");
            Index(m.DeformerParentParts[d], m.PartCount, "a deformer's part", orNone: true);
            Index(m.DeformerParents[d], m.DeformerCount, "a deformer's parent", orNone: true);
            if (m.DeformerKinds[d] == Moc3DeformerKind.Warp) Index(m.DeformerSpecifics[d], m.WarpCount, "a warp");
            else if (m.DeformerKinds[d] == Moc3DeformerKind.Rotation)
                Index(m.DeformerSpecifics[d], m.RotationCount, "a rotation");
            else Fail($"deformer {d} is of kind {(int)m.DeformerKinds[d]}");
        }
        for (int w = 0; w < m.WarpCount; w++)
        {
            Keyed(m.WarpKeyformBindings[w], m.WarpKeyformBegins[w], m.WarpKeyformCounts[w],
                  m.WarpKeyformOpacities.Length, $"warp {w}");
            if (m.WarpRows[w] < 1 || m.WarpColumns[w] < 1 ||
                (long)(m.WarpRows[w] + 1) * (m.WarpColumns[w] + 1) != m.WarpPointCounts[w])
                Fail($"warp {w}'s grid of {m.WarpRows[w]} by {m.WarpColumns[w]} has {m.WarpPointCounts[w]} points");
            for (int k = 0; k < m.WarpKeyformCounts[w]; k++)
                Range(m.WarpKeyformPointBegins[m.WarpKeyformBegins[w] + k], 2 * m.WarpPointCounts[w], m.Points.Length,
                      $"warp {w}'s points");
        }
        for (int r = 0; r < m.RotationCount; r++)
            Keyed(m.RotationKeyformBindings[r], m.RotationKeyformBegins[r], m.RotationKeyformCounts[r],
                  m.RotationKeyformOpacities.Length, $"rotation {r}");
        for (int i = 0; i < m.MeshCount; i++)
        {
            Keyed(m.MeshKeyformBindings[i], m.MeshKeyformBegins[i], m.MeshKeyformCounts[i],
                  m.MeshKeyformOpacities.Length, $"mesh {i}");
            Index(m.MeshParentParts[i], m.PartCount, "a mesh's part", orNone: true);
            Index(m.MeshParents[i], m.DeformerCount, "a mesh's deformer", orNone: true);
            if (m.MeshTextures[i] < 0) Fail($"mesh {i}'s texture is {m.MeshTextures[i]}");
            int vertices = m.MeshVertexCounts[i];
            for (int k = 0; k < m.MeshKeyformCounts[i]; k++)
                Range(m.MeshKeyformPointBegins[m.MeshKeyformBegins[i] + k], 2 * vertices, m.Points.Length,
                      $"mesh {i}'s points");
            Range(m.MeshUvBegins[i], 2 * vertices, m.Uvs.Length, $"mesh {i}'s UVs");
            Range(m.MeshIndexBegins[i], m.MeshIndexCounts[i], m.Indices.Length, $"mesh {i}'s indices");
            if (m.MeshIndexCounts[i] % 3 != 0) Fail($"mesh {i} has {m.MeshIndexCounts[i]} indices, not triangles");
            for (int j = 0; j < m.MeshIndexCounts[i]; j++)
                if (m.Indices[m.MeshIndexBegins[i] + j] >= vertices) Fail($"mesh {i} has an index past its vertices");
            Range(m.MeshMaskBegins[i], m.MeshMaskCounts[i], m.Masks.Length, $"mesh {i}'s masks");
            for (int j = 0; j < m.MeshMaskCounts[i]; j++) Index(m.Masks[m.MeshMaskBegins[i] + j], m.MeshCount, "a mask");
        }
        foreach (int mesh in m.DrawOrderMeshes) Index(mesh, m.MeshCount, "a draw order object's mesh");
    }

    // The revive's swap (cubism_core_revive_moc@0x5819b0's loop over the meshes): in each mesh, each triangle's first and
    // third index trade places.
    private static void SwapTriangles(Moc3Model m)
    {
        for (int i = 0; i < m.MeshCount; i++)
            for (int j = m.MeshIndexBegins[i], end = j + m.MeshIndexCounts[i]; j < end; j += 3)
                (m.Indices[j], m.Indices[j + 2]) = (m.Indices[j + 2], m.Indices[j]);
    }

    // The sections, read through the offset table with each array's bounds checked.
    private sealed class Sections(byte[] data, string name)
    {
        private int Offset(int section, int bytes, string what)
        {
            uint offset = BinaryPrimitives.ReadUInt32LittleEndian(data.AsSpan(OffsetTable + section * 4));
            if (bytes > 0 && (offset > data.Length || data.Length - offset < bytes))
                throw new Moc3FormatException($"{name}: the {what} (section {section}) lie outside the file");
            return (int)offset;
        }

        public int[] Ints(int section, int count, string what)
        {
            int at = Offset(section, count * 4, what);
            var values = new int[count];
            for (int i = 0; i < count; i++) values[i] = BinaryPrimitives.ReadInt32LittleEndian(data.AsSpan(at + 4 * i));
            return values;
        }

        public float[] Floats(int section, int count, string what)
        {
            int at = Offset(section, count * 4, what);
            var values = new float[count];
            for (int i = 0; i < count; i++) values[i] = BinaryPrimitives.ReadSingleLittleEndian(data.AsSpan(at + 4 * i));
            return values;
        }

        public bool[] Flags(int section, int count, string what) => Array.ConvertAll(Ints(section, count, what), v => v != 0);

        public byte[] Bytes(int section, int count, string what) => data.AsSpan(Offset(section, count, what), count).ToArray();

        public ushort[] UShorts(int section, int count, string what)
        {
            int at = Offset(section, count * 2, what);
            var values = new ushort[count];
            for (int i = 0; i < count; i++) values[i] = BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(at + 2 * i));
            return values;
        }

        public string[] Ids(int section, int count, string what)
        {
            int at = Offset(section, count * IdSize, what);
            var ids = new string[count];
            for (int i = 0; i < count; i++)
            {
                ReadOnlySpan<byte> id = data.AsSpan(at + IdSize * i, IdSize);
                int end = id.IndexOf((byte)0);
                ids[i] = Encoding.UTF8.GetString(end >= 0 ? id[..end] : id);
            }
            return ids;
        }
    }
}
