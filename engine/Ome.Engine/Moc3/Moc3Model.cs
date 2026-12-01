namespace Ome.Engine.Moc3;

// A Live2D Cubism 3 model file (.MOC3) as AGE 4.85Q's linked Core reads it (docs/engine-re.md, "4.85Q's Live2D";
// docs/superpowers/specs/2026-12-01-cubism3-design.md §3.2). The model keeps the file's arrays as the Core lays them
// out after its revive (cubism_core_revive_moc@0x5819b0): one array for each section, each element of an object kind
// at the same index across that kind's arrays. Nothing here is evaluated: Moc3Pose evaluates a model at its
// parameters.

/// <summary>A model read from a <c>.MOC3</c>: immutable, shared by every pose of it.</summary>
public sealed class Moc3Model
{
    /// <summary>The file's version byte: 1 or 2 (the reader refuses 3, which was not read).</summary>
    public int Version { get; init; }

    /// <summary>The canvas (section 1): the pixels per unit, the origin and the size in pixels.</summary>
    public float PixelsPerUnit { get; init; }
    public float OriginX { get; init; }
    public float OriginY { get; init; }
    public float CanvasWidth { get; init; }
    public float CanvasHeight { get; init; }

    /// <summary>The parts (sections 3 to 9): id, keyform binding, keyforms, flags and parent part (-1 for none).
    /// </summary>
    public required string[] PartIds { get; init; }
    public required int[] PartKeyformBindings { get; init; }
    public required int[] PartKeyformBegins { get; init; }
    public required int[] PartKeyformCounts { get; init; }
    public required bool[] PartVisible { get; init; }
    public required bool[] PartEnabled { get; init; }
    public required int[] PartParents { get; init; }

    /// <summary>The deformers (sections 11 to 18): id, keyform binding, flags, parent part and deformer (-1 for none),
    /// kind and number among that kind.</summary>
    public required string[] DeformerIds { get; init; }
    public required int[] DeformerKeyformBindings { get; init; }
    public required bool[] DeformerVisible { get; init; }
    public required bool[] DeformerEnabled { get; init; }
    public required int[] DeformerParentParts { get; init; }
    public required int[] DeformerParents { get; init; }
    public required Moc3DeformerKind[] DeformerKinds { get; init; }
    public required int[] DeformerSpecifics { get; init; }

    /// <summary>The warps (sections 19 to 24 and 101): keyform binding, keyforms, grid point count, rows, columns and
    /// the corner flag (a version 1 file has none: false).</summary>
    public required int[] WarpKeyformBindings { get; init; }
    public required int[] WarpKeyformBegins { get; init; }
    public required int[] WarpKeyformCounts { get; init; }
    public required int[] WarpPointCounts { get; init; }
    public required int[] WarpRows { get; init; }
    public required int[] WarpColumns { get; init; }
    public required bool[] WarpCorners { get; init; }

    /// <summary>The rotations (sections 25 to 28): keyform binding, keyforms and base angle in degrees.</summary>
    public required int[] RotationKeyformBindings { get; init; }
    public required int[] RotationKeyformBegins { get; init; }
    public required int[] RotationKeyformCounts { get; init; }
    public required float[] RotationBaseAngles { get; init; }

    /// <summary>The meshes (sections 33 to 48): id, keyform binding, keyforms, flags, parent part and deformer, texture
    /// number, constant flags (<see cref="Moc3MeshFlags"/>), vertex count, UVs and indices (first float and first
    /// index), index count, masks (first and count).</summary>
    public required string[] MeshIds { get; init; }
    public required int[] MeshKeyformBindings { get; init; }
    public required int[] MeshKeyformBegins { get; init; }
    public required int[] MeshKeyformCounts { get; init; }
    public required bool[] MeshVisible { get; init; }
    public required bool[] MeshEnabled { get; init; }
    public required int[] MeshParentParts { get; init; }
    public required int[] MeshParents { get; init; }
    public required int[] MeshTextures { get; init; }
    public required Moc3MeshFlags[] MeshFlags { get; init; }
    public required int[] MeshVertexCounts { get; init; }
    public required int[] MeshUvBegins { get; init; }
    public required int[] MeshIndexBegins { get; init; }
    public required int[] MeshIndexCounts { get; init; }
    public required int[] MeshMaskBegins { get; init; }
    public required int[] MeshMaskCounts { get; init; }

    /// <summary>The parameters (sections 50 to 57): id, maximum, minimum, default, decimals and parameter bindings
    /// (first and count). No parameter repeats: the reader refuses one that does.</summary>
    public required string[] ParameterIds { get; init; }
    public required float[] ParameterMaximums { get; init; }
    public required float[] ParameterMinimums { get; init; }
    public required float[] ParameterDefaults { get; init; }
    public required int[] ParameterDecimals { get; init; }
    public required int[] ParameterBindingBegins { get; init; }
    public required int[] ParameterBindingCounts { get; init; }

    /// <summary>The keyforms (sections 58 to 70): a part's draw order; a warp's opacity and first point; a rotation's
    /// opacity, angle, origin, scale and reflect flags; a mesh's opacity, draw order and first point. A first point is a
    /// float index into <see cref="Points"/>.</summary>
    public required float[] PartKeyformDrawOrders { get; init; }
    public required float[] WarpKeyformOpacities { get; init; }
    public required int[] WarpKeyformPointBegins { get; init; }
    public required float[] RotationKeyformOpacities { get; init; }
    public required float[] RotationKeyformAngles { get; init; }
    public required float[] RotationKeyformOriginXs { get; init; }
    public required float[] RotationKeyformOriginYs { get; init; }
    public required float[] RotationKeyformScales { get; init; }
    public required bool[] RotationKeyformReflectXs { get; init; }
    public required bool[] RotationKeyformReflectYs { get; init; }
    public required float[] MeshKeyformOpacities { get; init; }
    public required float[] MeshKeyformDrawOrders { get; init; }
    public required int[] MeshKeyformPointBegins { get; init; }

    /// <summary>The shared arrays (sections 71 to 80): the points (x, y pairs), the binding indices (a keyform binding's
    /// parameter bindings), each keyform binding's binding indices (first and count), each parameter binding's keys
    /// (first and count), the keys, the UVs (u, v pairs as the file has them), the triangle indices (after the revive's
    /// swap) and the masks (mesh numbers).</summary>
    public required float[] Points { get; init; }
    public required int[] BindingIndices { get; init; }
    public required int[] KeyformBindingBegins { get; init; }
    public required int[] KeyformBindingCounts { get; init; }
    public required int[] ParameterBindingKeyBegins { get; init; }
    public required int[] ParameterBindingKeyCounts { get; init; }
    public required float[] Keys { get; init; }
    public required float[] Uvs { get; init; }
    public required ushort[] Indices { get; init; }
    public required int[] Masks { get; init; }

    /// <summary>The one draw order group (sections 81 to 88): its range of draw orders and its objects' meshes, in object
    /// order. The reader refuses a part object or a second group.</summary>
    public int DrawOrderMaximum { get; init; }
    public int DrawOrderMinimum { get; init; }
    public required int[] DrawOrderMeshes { get; init; }

    public int PartCount => PartIds.Length;
    public int DeformerCount => DeformerIds.Length;
    public int MeshCount => MeshIds.Length;
    public int ParameterCount => ParameterIds.Length;
    public int WarpCount => WarpRows.Length;
    public int RotationCount => RotationBaseAngles.Length;

    /// <summary>The canvas's height and width in units (pixels over pixels per unit), as the Framework's model matrix
    /// and <c>age_live2d_manager_draw_slot@0x4a7d00</c> take them.</summary>
    public float CanvasHeightUnits => CanvasHeight / PixelsPerUnit;
    public float CanvasWidthUnits => CanvasWidth / PixelsPerUnit;

    /// <summary>A parameter's number by its id, or -1.</summary>
    public int ParameterIndex(string id) => Array.IndexOf(ParameterIds, id);

    /// <summary>A part's number by its id, or -1.</summary>
    public int PartIndex(string id) => Array.IndexOf(PartIds, id);
}

/// <summary>A deformer's kind (section 17).</summary>
public enum Moc3DeformerKind
{
    Warp = 0,
    Rotation = 1,
}

/// <summary>A mesh's constant flags (section 42), as the renderer reads them
/// (<c>cubism_CubismRenderer_D3D11_do_draw_model@0x55d6c0</c>).</summary>
[Flags]
public enum Moc3MeshFlags : byte
{
    None = 0,
    Additive = 1,
    Multiply = 2,
    DoubleSided = 4,
    InvertedMask = 8,
}
