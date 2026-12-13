namespace Ome.Engine.Model;

/// <summary>The sampled native one-shot channels carried to the compositor: op 0x21e scale, op 0x21f
/// axis-angle rotation, and op 0x220 translation. Z is retained through full 4x4 composition.</summary>
public readonly record struct TransformState(double ScaleX, double ScaleY, double ScaleZ,
                                             double TranslateX, double TranslateY, double TranslateZ,
                                             double AnchorX, double AnchorY, double AnchorZ,
                                             double RotationAxisX = 0, double RotationAxisY = 0,
                                             double RotationAxisZ = 0, double RotationAngleDegrees = 0);

public readonly record struct RotationCycleState(bool Enabled, long PeriodMs,
                                                 double AxisX, double AxisY, double AxisZ,
                                                 double AngleDegrees = 0);

public readonly record struct ScaleCycleState(bool Enabled, long PeriodMs,
                                              double ScaleX, double ScaleY, double ScaleZ);

public readonly record struct TranslationCycleState(bool Enabled, long PeriodMs,
                                                    double TranslateX, double TranslateY,
                                                    double TranslateZ);

[System.Flags]
public enum GfxPresentationReason
{
    None = 0,
    RetainedMutation = 1,
    ContinuousChannel = 2,
    DiscreteSourceCell = 4,
}

/// <summary>Sampled op-0x223 type-0 surface transition. Range A is already present in normal z-order;
/// the compositor draws range B over it with <paramref name="Progress"/> to form the native crossfade.</summary>
public readonly record struct SurfaceTransitionState(long CommandKey, int TargetSlot,
    long RangeAStart, int RangeACount, long RangeBStart, int RangeBCount,
    long DelayMs, long DurationMs, long StartMs, double Progress, bool Forced);

/// <summary>Sampled op-0x24f type-2 transition. Native captures range A and B, then replaces A with B
/// inside the command object's rectangle using one of twelve quantized wipe/strip masks
/// (<see cref="PatternedRangeWipe"/>). <paramref name="ElapsedMs"/> is the sample's time less the command's start and
/// delay: minus the delay before the command's first frame, which is when native stamps its start.</summary>
public readonly record struct PatternedSurfaceTransitionState(long CommandKey, int TargetSlot,
    long RangeAStart, int RangeACount, long RangeBStart, int RangeBCount,
    SurfacePatternTransitionMode Mode, int PatternThickness,
    long DelayMs, long DurationMs, long StartMs, double Progress, bool Forced, long ElapsedMs = 0)
{
    /// <summary>Whether <paramref name="handle"/> is in range A or range B, whose objects the frame's walk leaves to
    /// the command.</summary>
    public bool HoldsInRanges(long handle)
        => handle >= RangeAStart && handle - RangeAStart < RangeACount
           || handle >= RangeBStart && handle - RangeBStart < RangeBCount;
}

/// <summary>Sampled SYS4433 op-0x251 radial-blur command. The selected retained-object range is
/// rendered through a center/length post-effect at the command handle's z position.</summary>
public readonly record struct RadialBlurRangeTransitionState(
    long CommandKey, int TargetSlot, long RangeStart, int RangeCount,
    double CenterX, double CenterY, double Length,
    long DelayMs, long DurationMs, long StartMs, double Progress, bool Forced)
{
    public bool Contains(long handle)
        => RangeCount > 0 && handle >= RangeStart &&
           (ulong)(handle - RangeStart) < (ulong)RangeCount;
}

/// <summary>Sampled SYS4433 op-0x250 directional-blur command. Angle is expressed in the
/// script/native shader's degree convention; length is the sample span in target-surface pixels.</summary>
public readonly record struct DirectionalBlurRangeTransitionState(
    long CommandKey, int TargetSlot, long RangeStart, int RangeCount,
    double Length, double AngleDegrees,
    long DelayMs, long DurationMs, long StartMs, double Progress, bool Forced)
{
    public bool Contains(long handle)
        => RangeCount > 0 && handle >= RangeStart &&
           (ulong)(handle - RangeStart) < (ulong)RangeCount;
}

public readonly record struct MovieMaskTransitionState(
    MovieMaskTransitionRequest Request, bool Completed);

/// <summary>One synchronized sample of op 0x202's native one-shot packed-color channel.</summary>
public readonly record struct ColorTransitionState(long Current, long Target,
    long DelayMs, long DurationMs, long StartMs, double Progress, bool Active);

/// <summary>One EngineCtx numeric-glyph style registered by opcode 0x13a or SYS4433 opcode 0x2da.</summary>
public readonly record struct NumericGlyphStyle(int SurfaceSlot, int AtlasX, int AtlasY,
                                                int DigitWidth, int DigitHeight,
                                                int SourceCellSpacing, int DestinationCellSpacing)
{
    public bool Registered => SurfaceSlot != 0;
}

public sealed record BlockingGfxObjectDiagnostic(
    long Handle, int SourceSlot, long StartMs, long ControlFlags,
    bool ColorEnabled, long ColorDelayMs, long ColorDurationMs,
    bool ScaleEnabled, long ScaleDelayMs, long ScaleDurationMs,
    bool RotationEnabled, long RotationDelayMs, long RotationDurationMs,
    bool TranslationEnabled, long TranslationDelayMs, long TranslationDurationMs);

public sealed record GfxDiagnosticSnapshot(
    long NowMs, bool HasActiveTimedPresentation, int ObjectCount, int VisibleObjectCount,
    int ActiveSurfaceTransitionCount, long AnimationServiceFlags,
    long AnimClockDurationTicks, long AnimClockGeneration,
    uint PreviousFrameTimeMilliseconds, uint CurrentFrameTimeMilliseconds,
    long RangeTransformFirst, long RangeTransformCount,
    BlockingGfxObjectDiagnostic? BlockingRangeTransform,
    IReadOnlyList<BlockingGfxObjectDiagnostic> BlockingObjects);

public readonly record struct GfxSurfacePersistenceState(
    int Slot, long ResourceId, long ColorKey, bool Created, bool ReloadOnRestore);

public sealed record GfxPersistenceSnapshot(
    IReadOnlyList<GfxSurfacePersistenceState> Surfaces,
    IReadOnlyList<(long Handle, GfxState.GfxObject Object)> Objects,
    long RangeFirst,
    long RangeCount,
    GfxState.GfxObject RangeTransform);

/// <summary>A polygon's texture stage in a snapshot: the surface slot, with its resource id and colour key resolved as
/// an object's source slot is. A negative slot is no texture.</summary>
public readonly record struct PolygonTextureState(int Slot, long ResourceId, long ColorKey)
{
    public static PolygonTextureState None => new(-1, 0, -1);
}

/// <summary>A polygon object in a snapshot (AGE 4.38D): its triangles, with the polygon's colour already in each
/// vertex, and its two texture stages. <paramref name="Depths"/> holds each vertex's z, which the renderers never read:
/// AGE 4.43B's models test against the depth the polygons before them write
/// (docs/superpowers/specs/2026-12-03-koukaku-models-design.md §3.3).</summary>
public readonly record struct PolygonRenderState(
    Ome.Engine.Devices.FramePolygonGeometry Geometry, PolygonTextureState Texture0, PolygonTextureState Texture1,
    float[]? Depths = null);

/// <summary>An AGE 4.43B model in a snapshot (docs/superpowers/specs/2026-12-03-koukaku-models-design.md §3.3): the
/// mesh slot it draws, its world matrix (the identity until a transform op has run), its blend and its colour
/// (0xAARRGGBB, op 0x332's). The frame lowering poses and draws the slot's model.</summary>
public readonly record struct MeshModelRenderState(int Slot, System.Numerics.Matrix4x4 World,
                                                   Ome.Engine.Devices.FramePolygonBlend Blend, uint Argb);

/// <summary>One mesh of a Live2D model in a snapshot: its triangles in screen pixels and the picture op 0x345 loaded
/// for the mesh's texture number (its packed resource id; -1 for none). AGE 4.60B's vertices carry the mesh's opacity
/// in alpha and the model's texture colour in RGB, and <paramref name="Opacity"/> is 1; AGE 4.85Q's carry the model
/// colour, opaque, and the mesh's opacity is <paramref name="Opacity"/>, a float, as native's shader constant is
/// (docs/superpowers/specs/2026-12-01-cubism3-design.md §3.5). A masked mesh's <paramref name="Mask"/> names its
/// channel's masks and how it looks them up (§3.7).</summary>
public readonly record struct Live2DMeshRenderState(Ome.Engine.Devices.FramePolygonGeometry Geometry,
                                                    long TextureResourceId, float Opacity = 1f,
                                                    Live2DMeshMask? Mask = null);

/// <summary>A masked mesh's mask (AGE 4.85Q): the channel its group's masks are drawn in, the map from a pixel of the
/// frame to that channel's texture coordinates as native's masked shader looks them up, and whether the mask is
/// inverted.</summary>
public readonly record struct Live2DMeshMask(Live2DMaskChannel Channel, Affine2D ScreenToMask, bool Inverted);

/// <summary>One channel of AGE 4.85Q's mask texture (<c>cubism_CubismClippingManager_D3D11_setup_clipping_context
/// @0x5601a0</c>; docs/engine-re.md, "4.85Q's Live2D"): <see cref="Size"/> texels square, cleared to 1, and each of its
/// groups' mask meshes drawn into the group's rectangle, a texel keeping 1 less the masks' coverage. The frame lowering
/// draws it once for a frame, and <see cref="Key"/> names the image apart from every asset.</summary>
public sealed class Live2DMaskChannel(long key, Live2DMaskGroupDraw[] groups)
{
    public const int Size = 256;
    public long Key { get; } = key;
    public IReadOnlyList<Live2DMaskGroupDraw> Groups { get; } = groups;
}

/// <summary>A mask group's draw: its rectangle in texels (left and top inclusive, right and bottom exclusive), the
/// texel centres native's setup shader keeps, and each enabled mask mesh in texels with black vertices and its
/// texture's resource id.</summary>
public sealed record Live2DMaskGroupDraw(int Left, int Top, int Right, int Bottom,
                                         (Ome.Engine.Devices.FramePolygonGeometry Geometry, long Texture)[] Meshes);

/// <summary>A Live2D model in a snapshot (AGE 4.60B, docs/superpowers/specs/2026-11-29-live2d-design.md §3.4; AGE
/// 4.85Q, docs/superpowers/specs/2026-12-01-cubism3-design.md §3.5): its drawn meshes in draw order (4.85Q's render
/// order).</summary>
public sealed class Live2DRenderState(Live2DMeshRenderState[] meshes)
{
    public IReadOnlyList<Live2DMeshRenderState> Meshes { get; } = meshes;
}

/// <summary>What a Direct2D drawing draws (AGE 4.82J; docs/superpowers/specs/2026-11-30-direct2d-drawing-design.md §2,
/// "Snapshot and lowering"), copied from its record and from the slots it names when the snapshot is taken: its kind,
/// its brush (null when the slot is empty), its text layout for a text drawing (null when the slot is empty), its origin
/// or its ellipse, its stroke, its draw-text options and a polyline's figure (AGE 4.85Q's op 0x393). Two equal contents
/// draw the same pixels, but for a bitmap brush, whose surface's pixels the lowering reads.</summary>
public readonly record struct D2DDrawingContent(GfxState.D2DDrawingKind Kind, GfxState.D2DBrush? Brush,
                                                GfxState.D2DTextLayout? Layout, float X, float Y, float RadiusX,
                                                float RadiusY, float Stroke, long Options,
                                                GfxState.D2DPolyline? Polyline = null);

/// <summary>A Direct2D drawing in a snapshot: what it draws, its transform's matrix (identity until a scale op turns the
/// transform on), and the slots it names, for the warning an empty one gives.</summary>
public sealed record D2DDrawingRenderState(D2DDrawingContent Content, System.Numerics.Matrix3x2 Transform,
                                           int BrushSlot, int LayoutSlot);

/// <summary>A renderable view of one visible gfx object — the host composites these in ascending-handle order
/// (= the engine's z-order) each frame. Built by <see cref="GfxState.SnapshotVisibleObjects"/>; the surface
/// resId/colorkey are resolved from the object's live source slot at snapshot time (see docs/engine-re.md,
/// "The full gfx render model").</summary>
/// <summary>The packed-color channel is mode-dependent. Textured mode 0 ignores packed alpha and
/// multiplicatively modulates by <paramref name="Tint"/>; surfaceless mode 0 uses <paramref name="TintStrength"/>.
/// A mode-0 color which has passed through op 0x202, and mode 1, use <paramref name="Alpha"/> as opacity.
/// <paramref name="MultiplyTint"/> selects the latter compositor path.</summary>
/// <remarks>An entry with <paramref name="Polygon"/> set is a polygon object in its place of the walk, not a quad: only
/// its handle, its time-varying flag and the polygon mean anything, and the rest reads as an object that draws
/// nothing. So is one with <paramref name="Live2D"/> set, a Live2D record and its model, one with
/// <paramref name="Drawing"/> set, a Direct2D drawing (AGE 4.82J), and one with <paramref name="Mesh"/> set, a model
/// (AGE 4.43B). <paramref name="CopiesIntoAlphaTarget"/> marks an object in colour mode 2, which native draws ONE/ZERO
/// while a kind-1 surface is the render target and with its blend elsewhere.</remarks>
public readonly record struct RenderObject(long Handle, long SurfaceResId, long ColorKey,
                                           int SrcX, int SrcY, int W, int H, double DstX, double DstY,
                                           TransformState Transform, RotationCycleState Rotation,
                                           int Alpha, long Tint, int TintStrength, BlendKind Blend,
                                           bool MultiplyTint,
                                           SurfaceTransitionState? SurfaceTransition = null,
                                           ColorTransitionState? ColorTransition = null,
                                           Affine2D? RangeTransform = null,
                                           bool TimeVarying = false,
                                           ScaleCycleState ScaleCycle = default,
                                           RadialBlurRangeTransitionState? RadialBlurTransition = null,
                                           DirectionalBlurRangeTransitionState? DirectionalBlurTransition = null,
                                           TranslationCycleState TranslationCycle = default,
                                           PatternedSurfaceTransitionState? PatternedSurfaceTransition = null,
                                           PolygonRenderState? Polygon = null,
                                           bool CopiesIntoAlphaTarget = false,
                                           Live2DRenderState? Live2D = null,
                                           D2DDrawingRenderState? Drawing = null,
                                           MeshModelRenderState? Mesh = null);

/// <summary>The retained handle interval selected by an op-0x222 backbuffer publication.</summary>
public readonly record struct GfxHandleRange(long First, long Count)
{
    public static GfxHandleRange All => new(0, long.MaxValue);

    public bool Contains(long handle)
        => Count > 0 && handle >= First && (ulong)(handle - First) < (ulong)Count;
}
