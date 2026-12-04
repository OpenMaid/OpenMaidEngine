using System.Numerics;

namespace Ome.Engine.Sys4;

/// <summary>A material of an <see cref="XModel"/> mesh as AGE 4.43B's <c>CreateMeshContainer</c> keeps it: the file's
/// diffuse (alpha included), power, specular and emissive, its ambient set to the diffuse, and the file name its
/// <c>TextureFilename</c> gives, if any (docs/superpowers/specs/2026-12-03-koukaku-models-design.md §2.3).</summary>
public sealed record XModelMaterial(Vector4 Diffuse, float Power, Vector3 Specular, Vector3 Emissive, string? TextureName)
{
    /// <summary><c>mesh_alloc_create_mesh_container@0x4760f0</c> copies each material with its ambient set to its
    /// diffuse.</summary>
    public Vector4 Ambient => Diffuse;
}

/// <summary>A vertex of an <see cref="XModelMesh"/>, in its frame's space: a position, a normal and a texture
/// coordinate.</summary>
public readonly record struct XModelVertex(Vector3 Position, Vector3 Normal, Vector2 TextureCoordinate);

/// <summary>One <c>Mesh</c> of an <see cref="XModel"/>, as D3DX's hierarchy loader leaves it: a vertex is a position
/// with one of its normals (D3DX splits them), and the triangles are grouped by material, the file's order kept within
/// one (D3DX's attribute sort), which is the order <c>DrawSubset</c> draws them in. A triangle with no material is
/// dropped, as no subset draws it.</summary>
public sealed class XModelMesh
{
    internal XModelMesh(string name, XModelVertex[] vertices, int[] indices, int[] triangleMaterials,
                        XModelMaterial[] materials, bool skinned)
    {
        Name = name;
        VertexArray = vertices;
        IndexArray = indices;
        TriangleMaterialArray = triangleMaterials;
        MaterialArray = materials;
        Skinned = skinned;
    }

    internal XModelVertex[] VertexArray { get; }
    internal int[] IndexArray { get; }
    internal int[] TriangleMaterialArray { get; }
    internal XModelMaterial[] MaterialArray { get; }

    /// <summary>The <c>Mesh</c> object's name, or the empty string.</summary>
    public string Name { get; }
    public IReadOnlyList<XModelVertex> Vertices => VertexArray;
    /// <summary>Three vertex indices a triangle.</summary>
    public IReadOnlyList<int> Indices => IndexArray;
    /// <summary>Each triangle's material: ascending, as the triangles are grouped by it.</summary>
    public IReadOnlyList<int> TriangleMaterials => TriangleMaterialArray;
    public IReadOnlyList<XModelMaterial> Materials => MaterialArray;
    public int TriangleCount => TriangleMaterialArray.Length;
    /// <summary>Whether the file gives the mesh <c>SkinWeights</c>, which the port does not apply (spec §3.7).</summary>
    public bool Skinned { get; }
}

/// <summary>A frame of an <see cref="XModel"/>: its name (the empty string for an unnamed one), its
/// <c>FrameTransformMatrix</c>, its meshes and its children, in the file's order.</summary>
public sealed class XModelFrame
{
    internal XModelFrame(string name, Matrix4x4 transform, XModelMesh[] meshes)
    {
        Name = name;
        Transform = transform;
        MeshArray = meshes;
    }

    internal XModelMesh[] MeshArray { get; }
    internal List<XModelFrame> ChildList { get; } = new();

    public string Name { get; }
    public Matrix4x4 Transform { get; }
    public IReadOnlyList<XModelMesh> Meshes => MeshArray;
    public IReadOnlyList<XModelFrame> Children => ChildList;
    /// <summary>The frame's place in <see cref="XModel.Frames"/>.</summary>
    public int Index { get; internal set; }
}

/// <summary>A key of an animation channel: its time in ticks.</summary>
public interface IXAnimationKey
{
    float Time { get; }
}

/// <summary>A scale or translation key: a time in ticks and a value.</summary>
public readonly record struct XVectorKey(float Time, Vector3 Value) : IXAnimationKey;

/// <summary>A rotation key: a time in ticks and the rotation <c>GetSRT</c> gives for it (the conjugate of what D3DX
/// stores), which <see cref="Matrix4x4.CreateFromQuaternion"/> turns into the frame's rotation.</summary>
public readonly record struct XRotationKey(float Time, Quaternion Value) : IXAnimationKey;

/// <summary>One <c>Animation</c> of an <see cref="XModelAnimationSet"/>: the frame it drives and its keys, as D3DX
/// stores them (spec §2.6). An empty channel is the identity.</summary>
public sealed class XModelAnimation
{
    internal XModelAnimation(string frameName, XModelFrame? frame, XVectorKey[] scale, XRotationKey[] rotation,
                             XVectorKey[] translation)
    {
        FrameName = frameName;
        Frame = frame;
        ScaleKeys = scale;
        RotationKeys = rotation;
        TranslationKeys = translation;
    }

    internal XVectorKey[] ScaleKeys { get; }
    internal XRotationKey[] RotationKeys { get; }
    internal XVectorKey[] TranslationKeys { get; }

    public string FrameName { get; }
    /// <summary>The frame the animation drives: the last of its name in <see cref="XModel.DrawOrder"/>, where D3DX
    /// registers the names; null when no frame has it, and the animation is ignored.</summary>
    public XModelFrame? Frame { get; }
    /// <summary>The frame's index in <see cref="XModel.Frames"/>, or -1.</summary>
    public int FrameIndex => Frame?.Index ?? -1;
    public IReadOnlyList<XVectorKey> Scale => ScaleKeys;
    public IReadOnlyList<XRotationKey> Rotation => RotationKeys;
    public IReadOnlyList<XVectorKey> Translation => TranslationKeys;

    /// <summary>The frame's matrix at <paramref name="ticks"/>: Scaling · Rotation · Translation (row vectors), each
    /// channel interpolated between its keys (lerp, and nlerp with no shortest-path flip), held at its first key
    /// before it and at its last after it.</summary>
    public Matrix4x4 MatrixAt(float ticks)
    {
        Vector3 scale = ScaleKeys.Length > 0 ? Sample(ScaleKeys, ticks) : Vector3.One;
        Quaternion rotation = RotationKeys.Length > 0 ? Sample(RotationKeys, ticks) : Quaternion.Identity;
        Vector3 translation = TranslationKeys.Length > 0 ? Sample(TranslationKeys, ticks) : Vector3.Zero;
        Matrix4x4 matrix = Matrix4x4.CreateScale(scale) * Matrix4x4.CreateFromQuaternion(rotation);
        matrix.M41 = translation.X;
        matrix.M42 = translation.Y;
        matrix.M43 = translation.Z;
        return matrix;
    }

    private static Vector3 Sample(XVectorKey[] keys, float ticks)
    {
        int at = Bracket(keys, ticks, out float fraction);
        return fraction <= 0 ? keys[at].Value : Vector3.Lerp(keys[at].Value, keys[at + 1].Value, fraction);
    }

    private static Quaternion Sample(XRotationKey[] keys, float ticks)
    {
        int at = Bracket(keys, ticks, out float fraction);
        if (fraction <= 0) return keys[at].Value;
        Quaternion a = keys[at].Value, b = keys[at + 1].Value;
        var mixed = new Quaternion(a.X + (b.X - a.X) * fraction, a.Y + (b.Y - a.Y) * fraction,
                                   a.Z + (b.Z - a.Z) * fraction, a.W + (b.W - a.W) * fraction);
        return mixed.LengthSquared() > 0 ? Quaternion.Normalize(mixed) : mixed;
    }

    // The key at or before the time, and how far the time is towards the next (0 holds the key).
    private static int Bracket<TKey>(TKey[] keys, float ticks, out float fraction) where TKey : struct, IXAnimationKey
    {
        fraction = 0;
        if (keys.Length == 1 || ticks <= keys[0].Time) return 0;
        if (ticks >= keys[^1].Time) return keys.Length - 1;
        int low = 0, high = keys.Length - 1;
        while (high - low > 1)
        {
            int middle = (low + high) / 2;
            if (keys[middle].Time <= ticks) low = middle;
            else high = middle;
        }
        float span = keys[low + 1].Time - keys[low].Time;
        fraction = span > 0 ? (ticks - keys[low].Time) / span : 0;
        return low;
    }
}

/// <summary>The animation set track 0 plays (the file's last <c>AnimationSet</c>): its animations, its ticks per
/// second and its period.</summary>
public sealed class XModelAnimationSet
{
    internal XModelAnimationSet(string name, int ticksPerSecond, XModelAnimation[] animations)
    {
        Name = name;
        TicksPerSecond = ticksPerSecond;
        AnimationArray = animations;
        float last = 0;
        foreach (XModelAnimation animation in animations)
        {
            if (animation.ScaleKeys.Length > 0) last = Math.Max(last, animation.ScaleKeys[^1].Time);
            if (animation.RotationKeys.Length > 0) last = Math.Max(last, animation.RotationKeys[^1].Time);
            if (animation.TranslationKeys.Length > 0) last = Math.Max(last, animation.TranslationKeys[^1].Time);
        }
        // D3DX's period is a float: EF999's 2560 / 4800 is 0.53333336 s.
        Period = ticksPerSecond > 0 ? last / (float)ticksPerSecond : 0;
    }

    internal XModelAnimation[] AnimationArray { get; }

    public string Name { get; }
    public int TicksPerSecond { get; }
    /// <summary>The largest key time over every channel, over the ticks per second, in seconds.</summary>
    public double Period { get; }
    public IReadOnlyList<XModelAnimation> Animations => AnimationArray;

    /// <summary>The time in ticks that track 0 poses at <paramref name="seconds"/>: <c>D3DXPLAY_LOOP</c>'s
    /// fmod(position, period). A period of 0 holds the first keys.</summary>
    public float TicksAt(double seconds)
    {
        if (!(Period > 0) || !double.IsFinite(seconds)) return 0;
        double local = seconds % Period;
        if (local < 0) local += Period;
        return (float)(local * TicksPerSecond);
    }
}

/// <summary>
/// A Direct3D <c>.X</c> file as AGE 4.43B's <c>D3DXLoadMeshHierarchyFromXInMemory</c> gives it: D3DX's frame tree, each
/// frame's meshes, and the animation set its controller plays (docs/superpowers/specs/2026-12-03-koukaku-models-design.md
/// §2.3 and §2.6). <see cref="XMeshDecoder.DecodeModel"/> reads one.
/// </summary>
/// <remarks>The tree is the file's nesting with children in file order. A file with one top-level frame has it as the
/// root; one with more gets an unnamed root over them, a top-level <c>Mesh</c> outside any frame in an unnamed frame of
/// its own among them.</remarks>
public sealed class XModel
{
    internal XModel(XModelFrame root, XModelAnimationSet? animation)
    {
        Root = root;
        var frames = new List<XModelFrame>();
        Number(root, frames);
        FrameArray = frames.ToArray();
        Animation = animation;
        var order = new List<XModelFrame>();
        WalkLinks(root, [root], 0, order);
        DrawOrderArray = order.ToArray();
    }

    internal XModelFrame[] FrameArray { get; }
    internal XModelFrame[] DrawOrderArray { get; }

    public XModelFrame Root { get; }
    /// <summary>Every frame, parents before their children, in the file's order.</summary>
    public IReadOnlyList<XModelFrame> Frames => FrameArray;
    /// <summary>The set track 0 plays, or null for a file with none.</summary>
    public XModelAnimationSet? Animation { get; }
    /// <summary>Whether the model moves: a set with an animation and a period above 0.</summary>
    public bool IsAnimated => Animation is { AnimationArray.Length: > 0, Period: > 0 };

    /// <summary>
    /// The frames in the order <c>mesh_frames_draw_containers@0x475f40</c> visits them over D3DX's links (a frame, then
    /// its next sibling's walk, then its first child's): for siblings f1, f2, f3, their own meshes in that order, then
    /// f3's children, f2's and f1's. D3DX registers the frames' names for the animation in the same order.
    /// </summary>
    public IReadOnlyList<XModelFrame> DrawOrder => DrawOrderArray;

    /// <summary>The texture file names the materials give, each once.</summary>
    public IEnumerable<string> TextureNames()
        => FrameArray.SelectMany(frame => frame.MeshArray).SelectMany(mesh => mesh.MaterialArray)
                     .Select(material => material.TextureName).OfType<string>().Distinct(StringComparer.Ordinal);

    /// <summary>Each frame's local matrix at <paramref name="seconds"/> of track 0, into <paramref name="local"/>
    /// (one a frame, by <see cref="XModelFrame.Index"/>): a frame an animation drives takes the animation's matrix,
    /// every other its <c>FrameTransformMatrix</c>.</summary>
    public void Pose(double seconds, Span<Matrix4x4> local)
    {
        if (local.Length < FrameArray.Length) throw new ArgumentException("one matrix a frame", nameof(local));
        for (int index = 0; index < FrameArray.Length; index++) local[index] = FrameArray[index].Transform;
        if (Animation is not { } set) return;
        float ticks = set.TicksAt(seconds);
        foreach (XModelAnimation animation in set.AnimationArray)
            if (animation.FrameIndex >= 0) local[animation.FrameIndex] = animation.MatrixAt(ticks);
    }

    /// <summary>Each frame's combined matrix from its local one (<see cref="Pose"/>): local times its parent's
    /// combined, the root's parent being <paramref name="world"/> (row vectors, as
    /// <c>mesh_frames_update_combined@0x475930</c>).</summary>
    public void Combine(ReadOnlySpan<Matrix4x4> local, Matrix4x4 world, Span<Matrix4x4> combined)
    {
        if (local.Length < FrameArray.Length || combined.Length < FrameArray.Length)
            throw new ArgumentException("one matrix a frame");
        Combine(Root, world, local, combined);
    }

    private static void Combine(XModelFrame frame, Matrix4x4 parent, ReadOnlySpan<Matrix4x4> local,
                                Span<Matrix4x4> combined)
    {
        Matrix4x4 matrix = local[frame.Index] * parent;
        combined[frame.Index] = matrix;
        foreach (XModelFrame child in frame.ChildList) Combine(child, matrix, local, combined);
    }

    private static void Number(XModelFrame frame, List<XModelFrame> frames)
    {
        frame.Index = frames.Count;
        frames.Add(frame);
        foreach (XModelFrame child in frame.ChildList) Number(child, frames);
    }

    // D3DX's links: +0x54 is a frame's next sibling, +0x58 its first child. The walk visits a frame, recurses into its
    // next sibling, then moves on to its first child.
    internal static void WalkLinks(XModelFrame frame, IReadOnlyList<XModelFrame> siblings, int index,
                                   List<XModelFrame> order)
    {
        while (true)
        {
            order.Add(frame);
            if (index + 1 < siblings.Count) WalkLinks(siblings[index + 1], siblings, index + 1, order);
            if (frame.ChildList.Count == 0) return;
            siblings = frame.ChildList;
            index = 0;
            frame = frame.ChildList[0];
        }
    }
}
