using Ome.Engine.Devices;
using Ome.Engine.Diagnostics;
using Ome.Engine.Hosting;
using Ome.Engine.Model;

namespace Ome.Engine.Natives;

// The frame lowering (engine layering spec §6.3, part 1): the visible objects, sampled once, become one frame
// description that every renderer draws. This is the only traversal of the object model for drawing: effects are
// lowered here (a surface transition draws its target range at the sampled progress, a blur draws its samples), and
// a render-target publication lowers its range here too.
public sealed partial class Graphics
{
    // The engine thread's, in a frame turn. Two descriptions take turns, each with its screen transition, so the front
    // end draws one while the next is lowered into the other; the snapshot they are lowered from is reused.
    private readonly FrameDescription?[] _frames = new FrameDescription?[2];
    private readonly FrameScreenTransition[] _frameScreenTransitions = [new(), new()];
    private int _nextFrame;
    private readonly List<RenderObject> _frameObjects = new(1024);
    private readonly BlurRangeSources _blurSources = new();

    /// <summary>
    /// Lower the frame to present at <paramref name="nowMs"/>: the pending screen transition, or the backbuffer's
    /// published objects and whether they land over the current pixels. The description is valid until the call after
    /// next: the waits lower it in a frame turn, and the front end draws it while the next is lowered into the other.
    /// </summary>
    /// <param name="perf"><c>--perf-log</c>'s counters: snapshot, object visits, layers and resolve times. The caller
    /// starts the frame's record and ends it after drawing; this begins the recomposition.</param>
    /// <param name="decisions">When given, each object's outcome by handle, the text <c>--gfx-log</c> and the
    /// timeline's <c>objects</c> event report.</param>
    public FrameDescription LowerFrame(long nowMs, PerformanceFrameLog? perf = null,
                                       Dictionary<long, string>? decisions = null)
    {
        // The description used again here was the last reader of the pixel arrays that go back to the pool now, and
        // the images resolved from here on are this description's (OwnedPixels, NoteResolved).
        _pixels.BeginLowering();
        _loweringFrame = true;
        try
        {
            return LowerFrameDescription(nowMs, perf, decisions);
        }
        finally
        {
            _loweringFrame = false;
        }
    }

    private bool _loweringFrame;   // LowerFrame is resolving images into its description
    private int _rangeDraws;       // DrawObjectRange is drawing: what it resolves is read before it returns

    private FrameDescription LowerFrameDescription(long nowMs, PerformanceFrameLog? perf,
                                                   Dictionary<long, string>? decisions)
    {
        // The images this frame resolves stay in the decoded-image cache past its budget; it trims at the end.
        _images.BeginFrame();
        int buffer = _nextFrame;
        _nextFrame ^= 1;
        FrameDescription frame = _frames[buffer] ??= new FrameDescription { Width = _screenWidth, Height = _screenHeight };
        frame.Items.Clear();
        frame.ScreenTransition = null;

        long phase = perf != null ? PerformanceFrameLog.Timestamp() : 0;
        long allocated = perf != null ? PerformanceFrameLog.AllocatedBytes() : 0;
        bool hasScreenTransition = TrySnapshotScreenTransition(nowMs, out var transition);
        perf?.RecordSnapshotAllocation(PerformanceFrameLog.AllocatedBytes() - allocated);
        perf?.RecordSnapshot(PerformanceFrameLog.Timestamp() - phase);
        BackbufferPublicationPolicy policy = default;
        if (!hasScreenTransition)
        {
            phase = perf != null ? PerformanceFrameLog.Timestamp() : 0;
            allocated = perf != null ? PerformanceFrameLog.AllocatedBytes() : 0;
            policy = SnapshotBackbufferObjects(nowMs, _frameObjects);
            perf?.RecordSnapshotAllocation(PerformanceFrameLog.AllocatedBytes() - allocated);
            perf?.RecordSnapshot(PerformanceFrameLog.Timestamp() - phase);
        }
        perf?.BeginRecomposite(hasScreenTransition);

        frame.BackgroundRgb = State.DisplayBackgroundColor;
        frame.PreserveExistingPixels = policy.PreserveExistingPixels;
        allocated = perf != null ? PerformanceFrameLog.AllocatedBytes() : 0;
        if (hasScreenTransition)
        {
            // Native mode 4 keeps the captured source opaque and alpha-composites the complete target surface over
            // it. The target is one flattened surface: its objects drawn opaquely over the surface's clear (black, or
            // the overlay colour for the white fade). Fading each object on its own instead dims the whole frame
            // mid-transition and lets the target's layers show through each other.
            FrameScreenTransition screen = _frameScreenTransitions[buffer];
            screen.Source.Clear();
            screen.Target.Clear();
            screen.Reveal.Clear();
            screen.Bands.Clear();
            screen.Patterned = false;
            screen.MosaicDot = 0;
            screen.OverlayRgb = transition.OverlayRgb;
            if (transition.Mosaic)
            {
                // Op 0x36: one of the two surfaces alone, in blocks. Before the first period nothing has been drawn
                // yet, and the port shows the source as it is, as the first period's dot of 1 does.
                (bool showsTarget, int dot) = LegacyScreenTransitionTiming.MosaicAt(transition.Periods);
                LowerTransitionFrame(showsTarget ? transition.Target : transition.Source, screen.Source, perf,
                                     decisions, sceneEffects: showsTarget);
                screen.Alpha = 0;
                screen.MosaicDot = dot;
            }
            else if (transition is { Shake: { } shake, Periods: > 0 })
            {
                // Op 0x2a: the surface away from its place, over black.
                screen.Source.Add(FrameItem.Fill(_screenWidth, _screenHeight, new Affine2D(1, 0, 0, 1, 0, 0), 0, 1f));
                LowerTransitionFrame(transition.Target, screen.Target, perf, decisions, sceneEffects: true);
                screen.Bands.Add(LegacySurfaceShake.Band(
                    _screenWidth, _screenHeight, LegacySurfaceShake.At(shake.Count, shake.Kind, transition.Periods)));
                screen.Patterned = true;
                screen.Alpha = 256;
            }
            else
            {
                LowerTransitionFrame(transition.Source, screen.Source, perf, decisions);
                if (transition.Pattern is { } pattern)
                {
                    // Ops 0x26 to 0x28: the target shows inside the rectangles the tick has drawn so far.
                    LegacyPatternReveal.Rects(_screenWidth, _screenHeight, pattern.Divisions, pattern.Mode,
                                              transition.Periods, screen.Reveal);
                    screen.Patterned = true;
                    screen.Alpha = screen.Reveal.Count == 0 ? 0 : 256;
                }
                else if (transition.Tiles is { } tiles)
                {
                    // Ops 0x2b and 0x2f: the target shows in the tiles the tick has copied so far.
                    tiles.Rects(transition.TilesShown, screen.Reveal);
                    screen.Patterned = true;
                    screen.Alpha = screen.Reveal.Count == 0 ? 0 : 256;
                }
                else if (transition.Slides is { } slides)
                {
                    // Op 0x30: the target's bands show as far in as they have slid.
                    slides.Bands(transition.Periods, screen.Bands);
                    screen.Patterned = true;
                    screen.Alpha = screen.Bands.Count == 0 ? 0 : 256;
                }
                else if (transition.Shake != null) screen.Alpha = 0;   // before the first period
                else screen.Alpha = LegacyScreenTransitionComposite.Alpha(transition.Progress);
                if (screen.Alpha != 0)
                    LowerTransitionFrame(transition.Target, screen.Target, perf, decisions, sceneEffects: true);
            }
            frame.ScreenTransition = screen;
        }
        else
        {
            if (ScreenIsSurface) LowerScreenSurface(frame.Items);
            LowerObjects(_frameObjects, frame.Items, perf, decisions, sceneEffects: true,
                         walkEnd: WalkEnd(_scene.BackbufferRange.First, _scene.BackbufferRange.Count),
                         drawModels: true);
        }
        // Native draws the 3D effects in the walk, then steps them (display_scene_effects_step_60hz@0x44f6f0).
        StepSceneEffects(nowMs);
        perf?.RecordCompositeAllocation(PerformanceFrameLog.AllocatedBytes() - allocated);
        _images.Trim();
        return frame;
    }

    // A screen transition's frame: a surface's pixels as they are, or its objects lowered as a frame's are.
    private void LowerTransitionFrame(ScreenTransitionFrame frame, List<FrameItem> items, PerformanceFrameLog? perf,
                                      Dictionary<long, string>? decisions, bool sceneEffects = false)
    {
        if (frame.Pixels is { } pixels) items.Add(pixels);
        else LowerObjects(frame.Objects, items, perf, decisions, sceneEffects);
    }

    // The objects in z-order (ascending handle). Native scale and translation channels are already sampled; an
    // object's opacity comes only from its blend and colour. The decision strings exist only for --gfx-log and the
    // timeline: DEBUGMAP visits about a thousand objects per frame, so they are formatted only when asked for.
    // A walk with sceneEffects draws the 3D effects where native's walk does (SceneEffectWalk), ending with walkEnd: a
    // range present's first handle plus its count, or every object's. A screen transition's source walk draws none
    // (docs/backlog.md, "The 3D scene's other cases are not drawn"). A walk with drawModels draws AGE 4.43B's models
    // (MeshModelWalk): the frame walk does, and no screen transition's walk (models design §3.4).
    private void LowerObjects(IReadOnlyList<RenderObject> visible, List<FrameItem> items,
                              PerformanceFrameLog? perf, Dictionary<long, string>? decisions, bool sceneEffects = false,
                              long walkEnd = long.MaxValue, bool drawModels = false)
    {
        var effects = new SceneEffectWalk(this, sceneEffects, _screenWidth, _screenHeight);
        var models = new MeshModelWalk(this, drawModels, _screenWidth, _screenHeight);
        long started = perf != null ? PerformanceFrameLog.Timestamp() : 0;
        long allocated = perf != null ? PerformanceFrameLog.AllocatedBytes() : 0;
        _blurSources.Collect(visible);
        perf?.RecordGpuBlurScan(PerformanceFrameLog.Timestamp() - started,
            PerformanceFrameLog.AllocatedBytes() - allocated);
        // A range wipe's two ranges are the command's to draw: native's composite marks their objects (flag 0x10000)
        // and the frame's walk passes them by (docs/engine-re.md, "Patterned retained-range transition opcode 0x24f").
        List<PatternedSurfaceTransitionState>? wipes = null;
        for (int index = 0; index < visible.Count; index++)
            if (visible[index].PatternedSurfaceTransition is { } wipe) (wipes ??= new()).Add(wipe);
        int z = 0;
        for (int index = 0; index < visible.Count; index++)
        {
            RenderObject v = visible[index];
            effects.At(v.Handle, items);
            perf?.RecordObject(v.TimeVarying);
            if (wipes != null && InWipeRange(wipes, v.Handle))
            {
                perf?.RecordSkippedLayer();
                if (decisions != null) decisions[v.Handle] = "SKIP(range wipe source)";
                continue;
            }
            if (v.Mesh is { } meshModel)
            {
                started = perf != null ? PerformanceFrameLog.Timestamp() : 0;
                bool drew = models.Model(v.Handle, meshModel, items);
                if (perf != null && models.Draws) perf.RecordModel(drew, PerformanceFrameLog.Timestamp() - started);
                if (!drew) perf?.RecordSkippedLayer();
                if (decisions != null)
                    decisions[v.Handle] = $"z{z} MODEL slot={meshModel.Slot} blend={meshModel.Blend} " +
                                          $"argb=0x{meshModel.Argb:x8}" +
                                          (drew ? "" : models.Draws ? " SKIP(nothing drawn)" : " SKIP(no models here)");
                z++;
                continue;
            }
            if (v.Drawing is { } drawing)
            {
                // A drawing ignores its object's colour and visibility (gfx_object_draw_d2d@0x4ce940 reads only its
                // record and the slots); one in a blur's source range is drawn here, unblurred, as a polygon is.
                bool drew = LowerDrawing(v.Handle, drawing, 1f, items);
                if (!drew) perf?.RecordSkippedLayer();
                if (decisions != null)
                    decisions[v.Handle] = $"z{z} D2D {drawing.Content.Kind}{(drew ? "" : " SKIP(nothing drawn)")}";
                z++;
                continue;
            }
            if (v.Live2D is { } model)
            {
                // A model in a blur's source range is drawn here, unblurred, as a polygon is (docs/backlog.md).
                int drawn = LowerLive2D(model, 1f, items);
                if (drawn == 0) perf?.RecordSkippedLayer();
                if (decisions != null) decisions[v.Handle] = $"z{z} LIVE2D meshes={drawn}";
                z++;
                continue;
            }
            if (v.Polygon is { } polygon)
            {
                // A polygon in a blur's source range is drawn here, unblurred (docs/backlog.md).
                bool drew = LowerPolygon(polygon, 1f, items);
                if (drew) models.Polygon(polygon);
                else perf?.RecordSkippedLayer();
                if (decisions != null)
                    decisions[v.Handle] = $"z{z} POLYGON triangles={polygon.Geometry.Vertices.Length / 3} " +
                                          $"blend={polygon.Geometry.Blend} textures=({polygon.Texture0.Slot}," +
                                          $"{polygon.Texture1.Slot}){(drew ? "" : " SKIP(no triangles)")}";
                z++;
                continue;
            }
            started = perf != null ? PerformanceFrameLog.Timestamp() : 0;
            allocated = perf != null ? PerformanceFrameLog.AllocatedBytes() : 0;
            bool blurSource = v.RadialBlurTransition == null && v.DirectionalBlurTransition == null &&
                              _blurSources.Contains(v.Handle);
            perf?.RecordGpuBlurScan(PerformanceFrameLog.Timestamp() - started,
                PerformanceFrameLog.AllocatedBytes() - allocated);
            if (blurSource)
            {
                perf?.RecordSkippedLayer();
                if (decisions != null) decisions[v.Handle] = "SKIP(blur source range)";
                continue;
            }
            started = perf != null ? PerformanceFrameLog.Timestamp() : 0;
            allocated = perf != null ? PerformanceFrameLog.AllocatedBytes() : 0;
            Affine2D matrix = ObjectMatrix(v);
            perf?.RecordGpuTransform(PerformanceFrameLog.Timestamp() - started,
                PerformanceFrameLog.AllocatedBytes() - allocated);
            float opacity = v.Alpha / 255f;           // transform Z is never opacity
            float strength = v.TintStrength / 255f;   // tint-blend / fill strength
            // A range wipe's command object draws its surface as any object does, once the command has composed this
            // frame's pixels into the target surface.
            string? wipeOutcome = null;
            if (v.PatternedSurfaceTransition is { } patterned)
            {
                perf?.RecordTransitionLayer();
                int copies = ComposeRangeWipe(visible, v, patterned);
                if (decisions != null)
                    wipeOutcome = $" RANGE-WIPE slot={patterned.TargetSlot} mode={(int)patterned.Mode} " +
                                  $"thickness={patterned.PatternThickness} elapsed={patterned.ElapsedMs} " +
                                  $"progress={patterned.Progress:0.000} forced={patterned.Forced} copies={copies}";
            }
            started = perf != null ? PerformanceFrameLog.Timestamp() : 0;
            allocated = perf != null ? PerformanceFrameLog.AllocatedBytes() : 0;
            int? rawSlot = State.TryGetSourceSlot(v.Handle, out int slot) ? slot : null;
            perf?.RecordGpuObjectLookup(PerformanceFrameLog.Timestamp() - started,
                PerformanceFrameLog.AllocatedBytes() - allocated);
            long resolveStarted = perf != null ? PerformanceFrameLog.Timestamp() : 0;
            SurfaceTexture? surfaceTexture = rawSlot != null
                ? ResolveSurfaceTexture(rawSlot.Value, v.SurfaceResId)
                : null;
            perf?.RecordResolve(PerformanceFrameLog.Timestamp() - resolveStarted);
            bool movieSurfaceBound = rawSlot != null && _movies.IsBound(rawSlot.Value);
            string? outcome = null;
            if (v.DirectionalBlurTransition is { } directionalBlur)
            {
                perf?.RecordTransitionLayer();
                int layers = LowerBlurRange(visible, directionalBlur, null, items, perf);
                if (decisions != null)
                    outcome = $"DIRECTIONAL-BLUR key=0x{directionalBlur.CommandKey:x} " +
                              $"angle={directionalBlur.AngleDegrees:0.0} " +
                              $"length={directionalBlur.Length:0.0} " +
                              $"progress={directionalBlur.Progress:0.000} layers={layers}";
            }
            else if (v.RadialBlurTransition is { } radialBlur)
            {
                perf?.RecordTransitionLayer();
                int layers = LowerBlurRange(visible, null, radialBlur, items, perf);
                if (decisions != null)
                    outcome = $"RADIAL-BLUR key=0x{radialBlur.CommandKey:x} " +
                              $"center=({radialBlur.CenterX:0.0},{radialBlur.CenterY:0.0}) " +
                              $"length={radialBlur.Length:0.0} progress={radialBlur.Progress:0.000} layers={layers}";
            }
            else if (v.SurfaceTransition is { } transition)
            {
                perf?.RecordTransitionLayer();
                int layers = LowerTransitionRange(visible, transition, items, perf);
                if (decisions != null)
                    outcome = $"TRANSITION slot={transition.TargetSlot} key=0x{transition.CommandKey:x} " +
                              $"progress={transition.Progress:0.000} forced={transition.Forced} layers={layers}";
            }
            else if (v.SurfaceResId == 0 && surfaceTexture == null)
            {
                // A coloured object with no bound surface is a fade or flash fill (fade-to-black, say). Its presence
                // is the tint strength (0 = absent, 255 = solid), scaled by the object's opacity; a one-shot or
                // mode-1 packed colour gives the opacity directly. An uncoloured surfaceless object is a render
                // target, and draws nothing.
                if (v.Blend != BlendKind.Opaque)
                {
                    int width = v.W > 0 ? v.W : _screenWidth;
                    int height = v.H > 0 ? v.H : _screenHeight;
                    float fillOpacity = v.MultiplyTint ? opacity : opacity * strength;
                    perf?.RecordFillLayer();
                    items.Add(FrameItem.Fill(width, height, matrix, v.Tint, fillOpacity));
                    if (decisions != null)
                    {
                        var t = v.Transform;
                        var (dstX, dstY) = Projected(matrix);
                        outcome = $"FILL tint=0x{v.Tint:x6} a={fillOpacity:0.00} {width}x{height}@({dstX},{dstY}) " +
                                  $"base=({v.DstX},{v.DstY}) anchor=({t.AnchorX:0.0},{t.AnchorY:0.0}) " +
                                  $"scale=({t.ScaleX:0.00},{t.ScaleY:0.00}) " +
                                  $"trans=({t.TranslateX:0.0},{t.TranslateY:0.0}) rot={v.Rotation.AngleDegrees:0.0}" +
                                  ColorTimeline(v.ColorTransition);
                    }
                }
                else
                {
                    perf?.RecordSkippedLayer();
                    if (decisions != null) outcome = "SKIP(no-resId, opaque render-target)";
                }
            }
            else
            {
                SurfaceTexture? texture = surfaceTexture;
                if (texture == null && !movieSurfaceBound)
                {
                    resolveStarted = perf != null ? PerformanceFrameLog.Timestamp() : 0;
                    texture = ResolveResIdTexture(v.SurfaceResId);
                    perf?.RecordResolve(PerformanceFrameLog.Timestamp() - resolveStarted);
                }
                if (texture == null)
                {
                    perf?.RecordSkippedLayer();
                    if (decisions != null) outcome = $"SKIP(resId=0x{v.SurfaceResId:x} UNRESOLVED)";
                }
                else
                {
                    items.Add(TextureItem(v, texture.Value, rawSlot, matrix, opacity, v.Blend));
                    if (decisions != null)
                    {
                        var t = v.Transform;
                        var (dstX, dstY) = Projected(matrix);
                        outcome = $"slot={rawSlot} DRAWN resId=0x{v.SurfaceResId:x} {texture.Value.Name} " +
                                  $"src=({v.SrcX},{v.SrcY} {v.W}x{v.H}) base=({v.DstX},{v.DstY}) " +
                                  $"anchor=({t.AnchorX:0.0},{t.AnchorY:0.0}) dst=({dstX},{dstY}) " +
                                  $"scale=({t.ScaleX:0.00},{t.ScaleY:0.00}) trans=({t.TranslateX:0.0},{t.TranslateY:0.0}) " +
                                  $"rot=({t.RotationAngleDegrees:0.0}+{v.Rotation.AngleDegrees:0.0}) " +
                                  $"mode={State.TryGet(v.Handle)?.StaticColorMode} op={opacity:0.00} tintStr={strength:0.00}" +
                                  ColorTimeline(v.ColorTransition);
                    }
                }
            }
            if (decisions != null) decisions[v.Handle] = $"z{z} {outcome}{wipeOutcome}";
            z++;
        }
        effects.End(walkEnd, items);
        models.End();
    }

    private static bool InWipeRange(List<PatternedSurfaceTransitionState> wipes, long handle)
    {
        foreach (PatternedSurfaceTransitionState wipe in wipes)
            if (wipe.HoldsInRanges(handle)) return true;
        return false;
    }

    // Op 0x24f's range wipe for this frame, as native's composite makes it (gfx_present_retained_effect_commands@0x486d50
    // in 4.33G; docs/engine-re.md, "Patterned retained-range transition opcode 0x24f"): range A and range B are each
    // drawn alone into an image of the screen's size, the composite surfaces 36 and 37 in native, and the target
    // surface, cleared, takes the frame's rectangles of each (PatternedRangeWipe), placed from the effect rectangle's
    // corner: the sprite draw's centre is that corner and its position the rectangle's own. A rectangle is cut to the
    // capture first, as the draw cuts it. The command object then shows the target surface as it shows any surface.
    // Native copies with ONE/ZERO into a kind-1 target, the kind ops 0x223 and 0x24f give it. Returns the copies that
    // drew.
    private int ComposeRangeWipe(IReadOnlyList<RenderObject> visible, RenderObject commandObject,
                                 PatternedSurfaceTransitionState wipe)
    {
        int slot = wipe.TargetSlot;
        if (!_slotDims.TryGetValue(slot, out var dimensions) || dimensions.W <= 0 || dimensions.H <= 0
            || _screenWidth <= 0 || _screenHeight <= 0)
            return 0;
        int left = (int)commandObject.DstX, top = (int)commandObject.DstY;
        var effect = new FrameRect(left, top, left + commandObject.W, top + commandObject.H);
        var copies = new List<PatternedRangeWipeCopy>();
        PatternedRangeWipe.Copies(wipe.Mode, wipe.PatternThickness, wipe.DurationMs, wipe.ElapsedMs, wipe.Forced,
                                  effect, copies);
        RgbaImage target = _pixels.New(dimensions.W, dimensions.H);
        RgbaImage? rangeA = null, rangeB = null;
        bool copyTarget = _alphaRenderTargets.Contains(CompositeSurface);
        int drawn = 0;
        foreach (PatternedRangeWipeCopy copy in copies)
        {
            // In the capture's pixels: inside the capture, and landing inside the target.
            int x0 = System.Math.Max(copy.Rect.Left, System.Math.Max(0, left));
            int y0 = System.Math.Max(copy.Rect.Top, System.Math.Max(0, top));
            int x1 = System.Math.Min(copy.Rect.Right, System.Math.Min(_screenWidth, left + dimensions.W));
            int y1 = System.Math.Min(copy.Rect.Bottom, System.Math.Min(_screenHeight, top + dimensions.H));
            if (x1 <= x0 || y1 <= y0) continue;
            RgbaImage capture = copy.FromRangeB
                ? rangeB ??= Capture(wipe.RangeBStart, wipe.RangeBCount)
                : rangeA ??= Capture(wipe.RangeAStart, wipe.RangeACount);
            int bytes = (x1 - x0) * 4;
            for (int y = y0; y < y1; y++)
                System.Buffer.BlockCopy(capture.Pixels, (y * _screenWidth + x0) * 4,
                                        target.Pixels, ((y - top) * dimensions.W + x0 - left) * 4, bytes);
            drawn++;
        }
        if (rangeA != null) _pixels.LetGo(rangeA);
        if (rangeB != null) _pixels.LetGo(rangeB);
        SetSurfaceImage(slot, target);
        HandOutSurfacePixels(slot);
        return drawn;

        RgbaImage Capture(long firstHandle, int count)
        {
            RgbaImage image = _pixels.New(_screenWidth, _screenHeight);
            DrawObjectRange(image, visible, firstHandle, count, copyTarget: copyTarget);
            return image;
        }
    }

    // Native type-0 surface commands first leave range A in normal z-order, then alpha-composite range B into the
    // target surface. SC0000 binds that target to handle+2, above both source handles, so drawing range B here with
    // progress produces old*(1-progress)+new*progress without disturbing ambient channels.
    private int LowerTransitionRange(IReadOnlyList<RenderObject> visible, SurfaceTransitionState transition,
                                     List<FrameItem> items, PerformanceFrameLog? perf)
    {
        int lowered = 0;
        long end = transition.RangeBStart + transition.RangeBCount;
        for (int index = 0; index < visible.Count; index++)
        {
            RenderObject source = visible[index];
            if (source.Handle < transition.RangeBStart || source.Handle >= end ||
                source.SurfaceTransition != null || source.PatternedSurfaceTransition != null)
                continue;
            perf?.RecordObject(source.TimeVarying);
            // Native's pre-pass (FUN_0049e7a0 in 4.43B) walks no models (models design §2.4).
            if (source.Mesh != null) continue;
            if (source.Polygon is { } polygon)
            {
                // Native's pre-pass draws a range's polygons into the transition's surface with its objects.
                if (LowerPolygon(polygon, (float)transition.Progress, items)) lowered++;
                continue;
            }
            if (source.Live2D is { } model)
            {
                // And its Live2D models, which the same walk draws (live2d design §2.1).
                if (LowerLive2D(model, (float)transition.Progress, items) > 0) lowered++;
                continue;
            }
            if (source.Drawing is { } drawing)
            {
                // And its Direct2D drawings, merged into the same walk (gfx_render_frame_objects@0x4ceae0).
                if (LowerDrawing(source.Handle, drawing, (float)transition.Progress, items)) lowered++;
                continue;
            }
            Affine2D matrix = ObjectMatrix(source);
            float opacity = source.Alpha / 255f * (float)transition.Progress;
            int? rawSlot = State.TryGetSourceSlot(source.Handle, out int slot) ? slot : null;
            long resolveStarted = perf != null ? PerformanceFrameLog.Timestamp() : 0;
            SurfaceTexture? texture = rawSlot != null
                ? ResolveSurfaceTexture(rawSlot.Value, source.SurfaceResId)
                : null;
            perf?.RecordResolve(PerformanceFrameLog.Timestamp() - resolveStarted);
            bool movieSurfaceBound = rawSlot != null && _movies.IsBound(rawSlot.Value);
            if (source.SurfaceResId == 0 && texture == null)
            {
                if (source.Blend == BlendKind.Opaque)
                {
                    perf?.RecordSkippedLayer();
                    continue;
                }
                int width = source.W > 0 ? source.W : _screenWidth;
                int height = source.H > 0 ? source.H : _screenHeight;
                perf?.RecordFillLayer();
                items.Add(FrameItem.Fill(width, height, matrix, source.Tint, opacity * source.TintStrength / 255f));
            }
            else
            {
                if (!movieSurfaceBound && texture == null)
                {
                    resolveStarted = perf != null ? PerformanceFrameLog.Timestamp() : 0;
                    texture = ResolveResIdTexture(source.SurfaceResId);
                    perf?.RecordResolve(PerformanceFrameLog.Timestamp() - resolveStarted);
                }
                if (texture == null)
                {
                    perf?.RecordSkippedLayer();
                    continue;
                }
                items.Add(TextureItem(source, texture.Value, rawSlot, matrix, opacity, source.Blend));
            }
            lowered++;
        }
        return lowered;
    }

    // SYS4433's mode-0/1 shaders consume Angle/Length or CenterU/CenterV/Length. We have no copy of those D3D9
    // effects, so a blur is six alpha-weighted translated or centre-zoomed samples of its range; length zero takes
    // the exact one-sample path native draws at the terminal frame.
    private int LowerBlurRange(IReadOnlyList<RenderObject> visible,
                               DirectionalBlurRangeTransitionState? directional,
                               RadialBlurRangeTransitionState? radial,
                               List<FrameItem> items, PerformanceFrameLog? perf)
    {
        double length = directional?.Length ?? radial!.Value.Length;
        int samples = System.Math.Abs(length) < 0.5 ? 1 : 6;
        int lowered = 0;
        for (int index = 0; index < visible.Count; index++)
        {
            RenderObject source = visible[index];
            bool contains = directional?.Contains(source.Handle) ?? radial!.Value.Contains(source.Handle);
            if (!contains || source.DirectionalBlurTransition != null || source.RadialBlurTransition != null
                || source.Polygon != null || source.Live2D != null || source.Drawing != null || source.Mesh != null)
                continue;
            perf?.RecordObject(source.TimeVarying);
            Affine2D baseMatrix = ObjectMatrix(source);
            int? rawSlot = State.TryGetSourceSlot(source.Handle, out int slot) ? slot : null;
            long resolveStarted = perf != null ? PerformanceFrameLog.Timestamp() : 0;
            SurfaceTexture? texture = rawSlot != null
                ? ResolveSurfaceTexture(rawSlot.Value, source.SurfaceResId)
                : null;
            perf?.RecordResolve(PerformanceFrameLog.Timestamp() - resolveStarted);
            bool movieSurfaceBound = rawSlot != null && _movies.IsBound(rawSlot.Value);
            if (source.SurfaceResId == 0 && texture == null)
            {
                if (source.Blend == BlendKind.Opaque) { perf?.RecordSkippedLayer(); continue; }
                int width = source.W > 0 ? source.W : _screenWidth;
                int height = source.H > 0 ? source.H : _screenHeight;
                for (int sample = 0; sample < samples; sample++)
                {
                    perf?.RecordFillLayer();
                    items.Add(FrameItem.Fill(
                        width, height, BlurSampleMatrix(baseMatrix, directional, radial, sample, samples),
                        source.Tint, source.Alpha / 255f * source.TintStrength / 255f / samples));
                    lowered++;
                }
                continue;
            }
            if (!movieSurfaceBound && texture == null)
                texture = ResolveResIdTexture(source.SurfaceResId);
            if (texture == null) { perf?.RecordSkippedLayer(); continue; }

            for (int sample = 0; sample < samples; sample++)
            {
                items.Add(TextureItem(source, texture.Value, rawSlot,
                    BlurSampleMatrix(baseMatrix, directional, radial, sample, samples),
                    source.Alpha / 255f / samples, BlendKind.Alpha));
                lowered++;
            }
        }
        return lowered;
    }

    // One of a blur's samples: a translated copy along the angle (directional) or a zoom about the centre (radial).
    private Affine2D BlurSampleMatrix(Affine2D source, DirectionalBlurRangeTransitionState? directional,
                                      RadialBlurRangeTransitionState? radial, int sample, int sampleCount)
    {
        double fraction = sampleCount == 1 ? 0 : sample / (double)(sampleCount - 1);
        if (directional is { } directionalEffect)
        {
            double radians = directionalEffect.AngleDegrees * System.Math.PI / 180.0;
            double distance = directionalEffect.Length * fraction;
            return source.Then(new Affine2D(
                1, 0, 0, 1,
                System.Math.Cos(radians) * distance,
                System.Math.Sin(radians) * distance));
        }
        RadialBlurRangeTransitionState effect = radial!.Value;
        double scale = 1.0 + effect.Length / System.Math.Max(1, _screenWidth) * fraction;
        var zoom = new Affine2D(scale, 0, 0, scale,
            effect.CenterX * (1 - scale), effect.CenterY * (1 - scale));
        return source.Then(zoom);
    }

    // ---- a published range (ops 0x222 and 0x20c into a render target, and a movie mask's capture) ----

    // A published range draws its objects plainly: each object in the range as its texture or its fill, with no
    // effects (a transition or blur on an object in the range is the backbuffer's) and fills sized to the
    // destination. A source rectangle is clipped to its texture as native clips it (FrameItem.ClipSourceToImage), and
    // one that misses it draws nothing. With
    // sceneEffects the 3D effects are drawn in the walk, as native's frame render and range present draw them into the
    // render target, at its size (SceneEffectWalk). With copyTarget the destination is a kind-1 render target, into
    // which a colour mode 2 object is copied (BlendKind.Copy, or CopyAll where the build has no alpha test). With
    // drawModels AGE 4.43B's models are drawn too, at the destination's size: op 0x20c's frame render draws them, and op
    // 0x222's range present does not (models design §2.4). Returns how many objects drew.
    private int LowerPublishedRange(IReadOnlyList<RenderObject> visible, long firstHandle, long count,
                                    int width, int height, List<FrameItem> items, bool sceneEffects,
                                    bool copyTarget = false, bool drawModels = false)
    {
        if (count <= 0) return 0;
        var effects = new SceneEffectWalk(this, sceneEffects, width, height);
        var models = new MeshModelWalk(this, drawModels, width, height);
        int lowered = 0;
        for (int index = 0; index < visible.Count; index++)
        {
            RenderObject item = visible[index];
            if (item.Handle < firstHandle || item.Handle - firstHandle >= count) continue;
            effects.At(item.Handle, items);
            if (item.Mesh is { } meshModel)
            {
                if (models.Model(item.Handle, meshModel, items)) lowered++;
                continue;
            }
            if (item.Polygon is { } polygon)
            {
                if (!LowerPolygon(polygon, 1f, items)) continue;
                models.Polygon(polygon);
                lowered++;
                continue;
            }
            if (item.Live2D is { } model)
            {
                // gfx_present_object_range@0x4b4460 walks the Live2D map with the objects (live2d design §2.1).
                if (LowerLive2D(model, 1f, items) > 0) lowered++;
                continue;
            }
            if (item.Drawing is { } drawing)
            {
                // AGE 4.82J's range walks draw the drawings with the objects (docs/engine-re.md, "4.82J's Direct2D
                // drawing").
                if (LowerDrawing(item.Handle, drawing, 1f, items)) lowered++;
                continue;
            }
            Affine2D matrix = ObjectMatrix(item);
            int? rawSlot = State.TryGetSourceSlot(item.Handle, out int slot) ? slot : null;
            SurfaceTexture? texture = rawSlot != null
                ? ResolveSurfaceTexture(rawSlot.Value, item.SurfaceResId)
                : ResolveResIdTexture(item.SurfaceResId);
            float opacity = item.Alpha / 255f;
            if (texture == null)
            {
                if (item.SurfaceResId != 0 || item.Blend == BlendKind.Opaque) continue;
                int fillWidth = item.W > 0 ? item.W : width;
                int fillHeight = item.H > 0 ? item.H : height;
                float fillOpacity = item.MultiplyTint ? opacity : opacity * (item.TintStrength / 255f);
                items.Add(FrameItem.Fill(fillWidth, fillHeight, matrix, item.Tint, fillOpacity));
                lowered++;
                continue;
            }
            // Only what is left of the rectangle inside the image draws (FrameItem.ClipSourceToImage).
            RgbaImage image = texture.Value.Image;
            int srcX = item.SrcX, srcY = item.SrcY, srcW = item.W, srcH = item.H;
            Affine2D clipMatrix = matrix;
            if (!FrameItem.ClipSourceToImage(image.Width, image.Height, ref srcX, ref srcY, ref srcW, ref srcH,
                                             ref clipMatrix))
                continue;
            BlendKind blend = copyTarget && item.CopiesIntoAlphaTarget
                ? SpriteAlphaTest ? BlendKind.Copy : BlendKind.CopyAll
                : item.Blend;
            items.Add(TextureItem(item, texture.Value, rawSlot, matrix, opacity, blend));
            lowered++;
        }
        effects.End(WalkEnd(firstHandle, count), items);
        models.End();
        return lowered;
    }

    /// <summary>Draw the objects of <paramref name="visible"/> whose handles fall in the range into
    /// <paramref name="destination"/>, as a render-target publication does: lowered plainly (no object effects, fills
    /// sized to the destination) and drawn by the reference renderer's rules. With <paramref name="sceneEffects"/> the 3D
    /// effects are drawn where the walk reaches their handles. With <paramref name="copyTarget"/> the destination is a
    /// kind-1 render target, which a colour mode 2 object is copied into. With <paramref name="drawModels"/> AGE 4.43B's
    /// models are drawn, as op 0x20c's frame render draws them. Returns how many objects drew.</summary>
    public int DrawObjectRange(RgbaImage destination, IReadOnlyList<RenderObject> visible, long firstHandle, long count,
                               bool sceneEffects = false, bool copyTarget = false, bool drawModels = false)
    {
        if (destination.Width <= 0 || destination.Height <= 0
            || destination.Pixels.Length != checked(destination.Width * destination.Height * 4))
            return 0;
        // The items live for this draw alone, so an image resolved for them is read before it returns.
        _rangeDraws++;
        try
        {
            var items = new List<FrameItem>();
            int lowered = LowerPublishedRange(visible, firstHandle, count, destination.Width, destination.Height,
                                              items, sceneEffects, copyTarget, drawModels);
            ReferenceRenderer.DrawItems(destination, items);
            return lowered;
        }
        finally
        {
            _rangeDraws--;
        }
    }

    // ---- shared ----

    // A polygon object as one item: its triangles, with the textures of the stages that name a surface. Native binds
    // what it finds in order, so a second stage's texture alone is the first. Returns false when it has no triangle.
    private bool LowerPolygon(PolygonRenderState polygon, float opacity, List<FrameItem> items)
    {
        if (polygon.Geometry.Vertices.Length == 0) return false;
        SurfaceTexture? first = PolygonTexture(polygon.Texture0), second = PolygonTexture(polygon.Texture1);
        PolygonTextureState firstState = polygon.Texture0, secondState = polygon.Texture1;
        if (first == null)
        {
            (first, firstState) = (second, secondState);
            second = null;
        }
        if (first is not { } texture)
        {
            items.Add(FrameItem.PolygonItem(polygon.Geometry, opacity));
            return true;
        }
        FramePolygonTexture? secondTexture = second is { } other
            ? new FramePolygonTexture(other.Image, other.AssetId, other.IsDynamic, secondState.Slot,
                                      secondState.ColorKey)
            : null;
        items.Add(FrameItem.PolygonItem(polygon.Geometry, opacity, texture.Image, texture.AssetId, texture.IsDynamic,
                                        firstState.Slot, firstState.ColorKey, secondTexture));
        return true;

        SurfaceTexture? PolygonTexture(PolygonTextureState state)
            => state.Slot < 0 ? null : ResolveSurfaceTexture(state.Slot, state.ResourceId);
    }

    // A Live2D model as one textured polygon item for each mesh, in draw order (live2d design §3.4), at an opacity the
    // caller gives (a transition's progress, else 1). A mesh whose picture is missing is drawn untextured, as Direct3D
    // draws a mesh with no texture bound: its vertex colour alone.
    private int LowerLive2D(Live2DRenderState model, float opacity, List<FrameItem> items)
    {
        int drawn = 0;
        Dictionary<(Live2DMaskChannel, bool), RgbaImage>? coverages = null;
        Live2DMaskChannel? channelDrawn = null;
        foreach (Live2DMeshRenderState mesh in model.Meshes)
        {
            if (mesh.Geometry.Vertices.Length == 0) continue;
            SurfaceTexture? texture = mesh.TextureResourceId >= 0 ? ResolveLive2DTexture(mesh.TextureResourceId) : null;
            // AGE 4.85Q's mesh opacity is the item's, times the caller's (cubism3 design §3.5); 4.60B's is 1.
            float itemOpacity = opacity * mesh.Opacity;
            FramePolygonGeometry geometry = mesh.Geometry;
            if (mesh.Mask is { } mask)
            {
                // A channel is drawn once a lowering for each of its coverages, which a renderer may keep: a new image
                // each frame, since a held frame may be drawn again. Its array is this frame's alone and goes back to
                // the pool when the frame's description is used again.
                coverages ??= new();
                if (!coverages.TryGetValue((mask.Channel, mask.Inverted), out RgbaImage? coverage))
                {
                    if (!ReferenceEquals(channelDrawn, mask.Channel)) DrawLive2DMaskChannel(mask.Channel);
                    channelDrawn = mask.Channel;
                    coverages[(mask.Channel, mask.Inverted)] = coverage = Live2DMaskCoverage(mask.Inverted);
                }
                geometry = new FramePolygonGeometry(geometry.Vertices, geometry.Blend)
                {
                    Addressing = geometry.Addressing,
                    Mask = new FramePolygonMask(coverage, mask.Channel.Key * 2 + (mask.Inverted ? 1 : 0),
                                                mask.ScreenToMask),
                };
            }
            items.Add(texture is { } picture
                ? FrameItem.PolygonItem(geometry, itemOpacity, picture.Image, picture.AssetId, picture.IsDynamic,
                                        picture.AssetId, -1)
                : FrameItem.PolygonItem(geometry, itemOpacity));
            drawn++;
        }
        return drawn;
    }

    // The mask channel last drawn, and a group's drawing while a channel holds more than one: kept between lowerings,
    // on the engine thread, since no frame holds them.
    private readonly byte[] _live2DMaskTexels = new byte[Live2DMaskChannel.Size * Live2DMaskChannel.Size * 4];
    private byte[]? _live2DMaskGroupTexels;

    // One channel of AGE 4.85Q's mask texture (cubism3 design §3.7): cleared to white, each group's enabled mask meshes
    // drawn black by their textures' alpha with the alpha blend, which leaves each texel at the product of 1 - alpha
    // over the masks as native's mask blend does, and kept only inside the group's rectangle, as native's setup shader
    // draws. The red channel holds it.
    private void DrawLive2DMaskChannel(Live2DMaskChannel channel)
    {
        const int size = Live2DMaskChannel.Size;
        byte[] texels = _live2DMaskTexels;
        Array.Fill(texels, (byte)255);
        byte[]? scratch = channel.Groups.Count > 1 ? _live2DMaskGroupTexels ??= new byte[texels.Length] : null;
        foreach (Live2DMaskGroupDraw group in channel.Groups)
        {
            byte[] target = scratch ?? texels;
            if (scratch != null) Array.Fill(scratch, (byte)255);
            foreach ((FramePolygonGeometry geometry, long resourceId) in group.Meshes)
            {
                SurfaceTexture? texture = resourceId >= 0 ? ResolveLive2DTexture(resourceId) : null;
                RgbaImage? image = texture?.Image;
                SoftwareAffineRasterizer.DrawPolygonRgba(target, size, size, geometry.Vertices, geometry.Blend, 1f,
                    image?.Pixels, image?.Width ?? 0, image?.Height ?? 0, null, 0, 0, geometry.Addressing);
            }
            // One group alone fills its rectangle; outside it the channel stays white either way.
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    bool inside = x >= group.Left && x < group.Right && y >= group.Top && y < group.Bottom;
                    if (scratch != null ? inside : !inside)
                        texels[(y * size + x) * 4] = scratch != null ? scratch[(y * size + x) * 4] : (byte)255;
                }
        }
    }

    // The coverage a masked mesh multiplies its alpha by, from the channel last drawn: 1 less the channel, or the
    // channel itself for an inverted mask, in alpha, over white.
    private RgbaImage Live2DMaskCoverage(bool inverted)
    {
        const int size = Live2DMaskChannel.Size;
        byte[] texels = _live2DMaskTexels;
        RgbaImage coverage = _pixels.NewForFrame(size, size);
        byte[] pixels = coverage.Pixels;   // every byte is written below
        for (int i = 0; i < pixels.Length; i += 4)
        {
            pixels[i] = pixels[i + 1] = pixels[i + 2] = 255;
            pixels[i + 3] = inverted ? texels[i] : (byte)(255 - texels[i]);
        }
        return coverage;
    }

    private static Affine2D ObjectMatrix(in RenderObject item)
    {
        Affine2D matrix = Transform2DMath.Build(item.Transform, item.Rotation, item.ScaleCycle, item.TranslationCycle)
            .FromLocalOrigin(item.DstX, item.DstY);
        return item.RangeTransform is { } rangeTransform ? matrix.Then(rangeTransform) : matrix;
    }

    // A dynamic surface is cached by its slot (its pixels change by replacement); an object with no slot by its handle.
    private static FrameItem TextureItem(in RenderObject item, SurfaceTexture texture, int? rawSlot, Affine2D matrix,
                                         float opacity, BlendKind blend)
        => new(FrameItemKind.Texture, texture.Image, texture.AssetId, texture.IsDynamic, rawSlot ?? item.Handle,
               item.ColorKey, item.SrcX, item.SrcY, item.W, item.H, matrix, opacity, item.Tint, item.TintStrength,
               item.MultiplyTint, blend);

    private static (int X, int Y) Projected(Affine2D matrix)
    {
        var projected = matrix.Apply(0, 0);
        return ((int)System.Math.Round(projected.X), (int)System.Math.Round(projected.Y));
    }

    private static string ColorTimeline(ColorTransitionState? state)
        => state is { } c
            ? $" color=0x{c.Current:x8}->0x{c.Target:x8} colorProgress={c.Progress:0.000}"
            : "";
}
