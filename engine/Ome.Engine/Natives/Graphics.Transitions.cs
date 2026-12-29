using Ome.Engine.Devices;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Sys4;

namespace Ome.Engine.Natives;

/// <summary>A whole-screen transition the native started: when it started and how long it runs, and what the
/// timeline records about it. The input and waits native blocks the engine thread until it is drawn.</summary>
public readonly record struct ScreenTransitionStart(long StartMs, long DurationMs, Dictionary<string, object?> Detail);

/// <summary>How a backbuffer publication lands: over the current pixels or on a clean frame. Native preservation is a
/// pixel rule: the frame's items draw over what the screen shows, whichever renderer draws them.</summary>
public readonly record struct BackbufferPublicationPolicy(bool PreserveExistingPixels);

/// <summary>One of a whole-screen transition's two frames: objects to lower, or, when <see cref="Pixels"/> is set, a
/// surface's pixels as one texture item at the screen's origin.</summary>
public readonly record struct ScreenTransitionFrame(IReadOnlyList<RenderObject> Objects, FrameItem? Pixels = null)
{
    /// <summary>Nothing over the frame's clear: black, or the white fade's overlay.</summary>
    public static ScreenTransitionFrame Clear { get; } = new(System.Array.Empty<RenderObject>());
}

/// <summary>The pending whole-screen transition at one instant: the source and target frames, the progress (0..1) and
/// the overlay colour the target is flattened over. A running pattern reveal carries its <see cref="Pattern"/> and a
/// running mosaic transition sets <see cref="Mosaic"/>, each with the timer <see cref="Periods"/> that have passed; a
/// running tile transition carries its <see cref="Tiles"/> and how many of them show (<see cref="TilesShown"/>); running
/// slides and a running shake carry <see cref="Slides"/> and <see cref="Shake"/> with the periods. At
/// its end, and when it is forced there, each is the target alone (progress 1).</summary>
public readonly record struct LegacyScreenTransitionSnapshot(
    ScreenTransitionFrame Source, ScreenTransitionFrame Target, double Progress, long OverlayRgb,
    SurfacePatternTransitionRequest? Pattern = null, long Periods = 0, bool Mosaic = false,
    LegacyTileReveal? Tiles = null, int TilesShown = 0, LegacySlideReveal? Slides = null,
    SurfaceShakeRequest? Shake = null);

// Publication and the whole-screen transition: what op 0x222 and op 0x20c publish (a render target's captured objects
// and pixels, or the backbuffer's range and whether it keeps its pixels), and the 0x21/0x22/0x24/0x25 family's
// screen transition with its timing. The input and waits native's waits block on them.
public sealed partial class Graphics
{
    // surface slot -> what op 0x222/0x20c last published into it; a screen transition draws a surface from its captured
    // objects while they stand for its pixels (SurfaceFrame).
    private readonly Dictionary<int, RenderTargetCapture> _renderTargetSnapshots = new();

    /// <summary>What a publication left in a render target: the objects it drew, the surface's image it left (null when
    /// the surface has none), and whether it drew onto a blank surface. The objects stand for the surface's pixels while
    /// the surface still holds that image and they drew onto a blank one.</summary>
    private sealed record RenderTargetCapture(IReadOnlyList<RenderObject> Objects, RgbaImage? Pixels, bool OntoBlank);

    // Scene-lifetime state: op 0x9's reset rebuilds it (engine layering spec §5.1, rule 5).
    private sealed class Scene
    {
        public ScreenTransition? ScreenTransition;
        public PictureTransition? PictureTransition;
        public PictureEdges? PictureTransitionArea;   // op 0x31's; null for the whole screen
        public int LastTransitionLevel, LastTransitionStep;   // what the last picture transition left (AGE 3.37C)
        public GfxHandleRange BackbufferRange = GfxHandleRange.All;
        public bool BackbufferPublicationPreservesExistingPixels;
        public bool BackbufferClearPending;
    }

    private Scene _scene = new();

    // Op 0x252's flags (AGE 4.38D). Native's graphics manager sets the field to 0 when it is built and only the
    // opcode writes it, so the scene reset leaves it.
    private int _presentClear;
    private const int ClearBeforeFrameRender = 1, ClearBeforeRangePresent = 2;

    private readonly List<RenderObject> _terminalSample = new();   // engine thread only: CommitTerminalSample

    // ---- publication (ops 0x222 and 0x20c) ----

    /// <summary>Op 0x222. A selected render target draws the range into its surface at once; the backbuffer records
    /// the range, drawn over the current pixels, and returns true: native ends its scene and presents before the op
    /// returns, so the caller presents.</summary>
    public bool PresentObjectRange(long firstHandle, long count)
    {
        if ((_presentClear & ClearBeforeRangePresent) != 0) ClearRenderTarget();
        if (State.CurrentRenderTargetSlot >= 0)
        {
            PublishObjectRangeToSurface(firstHandle, count);
            return false;
        }
        _scene.BackbufferRange = new GfxHandleRange(firstHandle, count);
        _scene.BackbufferPublicationPreservesExistingPixels = true;
        _timeline?.Event("present-object-range", new() { ["first"] = firstHandle, ["count"] = count });
        return true;
    }

    /// <summary>Op 0x20c. A selected render target draws every visible object into its surface and keeps them as its
    /// captured objects. The backbuffer draws every visible object over the current pixels (gfx_render_frame does not
    /// clear; op 0x20e does), after the queued foreground effects start and complete, and returns true: the caller
    /// presents.</summary>
    public bool PresentFrame()
    {
        if ((_presentClear & ClearBeforeFrameRender) != 0) ClearRenderTarget();
        if (State.CurrentRenderTargetSlot >= 0)
        {
            int slot = State.CurrentRenderTargetSlot;
            var snapshot = State.SnapshotVisibleObjects(_clock.NowMs);
            // A surface the publication cannot draw into (one never created) keeps the objects alone.
            if (!PublishObjectRangeToSurface(0, long.MaxValue, snapshot, drawModels: true))
            {
                HandOutSurfacePixels(slot);   // the capture tells a later write by the image's identity
                _renderTargetSnapshots[slot] = new RenderTargetCapture(
                    snapshot, _surfaceImages.GetValueOrDefault(slot), !_surfaceImages.ContainsKey(slot));
            }
            _timeline?.Event("render-target-snapshot", new()
            {
                ["surface"] = slot, ["objects"] = snapshot.Count,
            });
            return false;
        }
        _scene.BackbufferRange = GfxHandleRange.All;
        _scene.BackbufferPublicationPreservesExistingPixels = true;
        long nowMs = _clock.NowMs;
        int started = State.StartForegroundTransitions(nowMs);
        State.SeedOneShotChannels(nowMs);   // gfx_render_frame samples, so seeds, every visible channel
        int completed = State.CompleteForegroundTransitions(nowMs);
        if (started > 0 || completed > 0)
            _timeline?.State("transition-skip-complete", new()
            {
                ["started"] = started, ["completed"] = completed,
            });
        return true;
    }

    /// <summary>Op 0x252 (AGE 4.38D): whether a present clears its render target to black before it draws, as op
    /// 0x20e does. Bit 0 is the frame render's (gfx_render_frame: op 0x20c, and every frame the engine draws by
    /// itself); bit 1 is a range present's (gfx_present_object_range: op 0x222).</summary>
    public void SetPresentClear(int flags) => _presentClear = flags;

    /// <summary>Native renders the terminal sample in the tick that ends an effect wait, and a render commits every
    /// channel it samples past its end: sample once on the engine thread, so the next burst starts from the committed
    /// endpoints.</summary>
    public void CommitTerminalSample()
    {
        State.SnapshotVisibleObjects(_clock.NowMs, _terminalSample);
        _terminalSample.Clear();
        RequestPresentation();
    }

    /// <summary>The visible objects the backbuffer publishes now, in <paramref name="snapshot"/>, and how they land:
    /// over the current pixels or a clean frame. Taking it consumes a pending op 0x20e clear.</summary>
    public BackbufferPublicationPolicy SnapshotBackbufferObjects(long nowMs, List<RenderObject> snapshot)
    {
        State.SnapshotVisibleObjects(nowMs, snapshot);
        GfxHandleRange range;
        bool preserveExistingPixels;
        range = _scene.BackbufferRange;
        preserveExistingPixels =
            _scene.BackbufferPublicationPreservesExistingPixels && !_scene.BackbufferClearPending
            && (_presentClear & ClearBeforeFrameRender) == 0;
        _scene.BackbufferClearPending = false;
        int write = 0;
        for (int read = 0; read < snapshot.Count; read++)
            if (range.Contains(snapshot[read].Handle)) snapshot[write++] = snapshot[read];
        if (write < snapshot.Count) snapshot.RemoveRange(write, snapshot.Count - write);
        return new BackbufferPublicationPolicy(preserveExistingPixels);
    }

    /// <summary>Draw the visible objects of a handle range into a fresh image of surface
    /// <paramref name="targetSlot"/>'s size (the screen's when it has none): a movie mask transition's capture.</summary>
    public RgbaImage CaptureObjectRange(int targetSlot, long firstHandle, int count)
    {
        var dimensions = _slotDims.GetValueOrDefault(targetSlot, (W: _screenWidth, H: _screenHeight));
        int width = System.Math.Max(0, dimensions.W);
        int height = System.Math.Max(0, dimensions.H);
        // The caller's from here on: its array comes from the pool and is the collector's after.
        var captured = new RgbaImage(width, height, _pixels.Pool.Rent(checked(width * height * 4)));
        DrawObjectRange(captured, State.SnapshotVisibleObjects(_clock.NowMs), firstHandle, System.Math.Max(0, count));
        return captured;
    }

    // Draws the range into the selected render target and keeps what it drew; false when there is none to draw into.
    // With drawModels (op 0x20c's frame render) AGE 4.43B's models are drawn into it too, and its objects then stand for
    // its pixels only while they hold no model, since a screen transition's walk draws none (models design §3.4).
    private bool PublishObjectRangeToSurface(long firstHandle, long count, IReadOnlyList<RenderObject>? sampled = null,
                                             bool drawModels = false)
    {
        int targetSlot = State.CurrentRenderTargetSlot;
        if (targetSlot < 0 || !_slotDims.TryGetValue(targetSlot, out var dimensions)
            || dimensions.W <= 0 || dimensions.H <= 0)
            return false;

        // Always a copy, never the writable pixels (WritableSurfacePixels): the objects drawn may show this surface itself,
        // and the capture below tells a later write by the result's identity. The surface owns the copy (OwnedPixels).
        RgbaImage destination;
        destination = _surfaceImages.TryGetValue(targetSlot, out var current)
            ? _pixels.CopyOf(current)
            : _pixels.New(dimensions.W, dimensions.H);

        IReadOnlyList<RenderObject> visible = sampled ?? State.SnapshotVisibleObjects(_clock.NowMs);
        // Native's frame render and range present draw the 3D effects into the render target too, then step them
        // (display_scene_effects_step_60hz@0x44f6f0), as a frame on the screen does.
        int rendered = DrawObjectRange(destination, visible, firstHandle, count, sceneEffects: true,
                                       copyTarget: _alphaRenderTargets.Contains(targetSlot), drawModels: drawModels);
        StepSceneEffects(_clock.NowMs);

        SetSurfaceImage(targetSlot, KeepOpaque(targetSlot, destination));
        HandOutSurfacePixels(targetSlot);   // the capture tells a later write by the image's identity
        IReadOnlyList<RenderObject> retained = visible
            .Where(item => item.Handle >= firstHandle && item.Handle - firstHandle < count)
            .ToArray();
        bool ontoBlank = (current == null || IsBlank(current))
                         && !(drawModels && retained.Any(item => item.Mesh != null));
        _renderTargetSnapshots[targetSlot] = new RenderTargetCapture(retained, _surfaceImages[targetSlot], ontoBlank);
        _timeline?.Event("render-target-publish", new()
        {
            ["surface"] = targetSlot,
            ["first"] = firstHandle,
            ["count"] = count,
            ["objects"] = retained.Count,
            ["rendered"] = rendered,
            ["onto_blank"] = ontoBlank,
        });
        return true;
    }

    // Pixels whose colour is black throughout add nothing to a transition's frame, which is drawn over a black clear.
    private static bool IsBlank(RgbaImage image)
    {
        System.ReadOnlySpan<uint> pixels = System.Runtime.InteropServices.MemoryMarshal.Cast<byte, uint>(image.Pixels);
        uint colour = System.BitConverter.IsLittleEndian ? 0x00ffffffu : 0xffffff00u;
        foreach (uint pixel in pixels)
            if ((pixel & colour) != 0) return false;
        return true;
    }

    /// <summary>
    /// What a screen transition draws for surface <paramref name="slot"/>. Native draws the surface's pixels
    /// (docs/engine-re.md, "Legacy transitions and scratch surface 0x20" and "The mosaic transition"). The port draws
    /// the objects a publication captured there while they alone made those pixels: the publication drew onto a blank
    /// surface and nothing has written to it since. Otherwise it draws the pixels as they are now (a fill, a copy, text,
    /// a loaded picture, a publication over earlier pixels), and the captured objects when it has none. Null when the
    /// surface has neither.
    /// </summary>
    private ScreenTransitionFrame? SurfaceFrame(int slot)
    {
        _surfaceImages.TryGetValue(slot, out RgbaImage? current);
        _renderTargetSnapshots.TryGetValue(slot, out RenderTargetCapture? capture);
        if (capture is { OntoBlank: true } && ReferenceEquals(capture.Pixels, current))
            return new ScreenTransitionFrame(capture.Objects);
        // A movie's frame or the surface's own pixels; else its picture, with its colour key applied.
        SurfaceTexture? texture = ResolveSurfaceTexture(slot, 0);
        RgbaImage? image = texture?.Image ?? ReadSurfacePixels(slot);
        HandOutSurfacePixels(slot);   // the transition keeps the image, for as long as it runs
        if (image != null) _pixels.Keep(image);
        if (image is { Width: > 0, Height: > 0 })
            return new ScreenTransitionFrame(System.Array.Empty<RenderObject>(), new FrameItem(
                FrameItemKind.Texture, image, texture?.AssetId ?? int.MinValue + slot, true, slot, -1, 0, 0,
                image.Width, image.Height, new Affine2D(1, 0, 0, 1, 0, 0), 1f, 0xffffff, 0, true, BlendKind.Alpha));
        return capture != null ? new ScreenTransitionFrame(capture.Objects) : null;
    }

    // The live objects as they are now: what a reveal draws over, and a transition's target that has no surface frame.
    private ScreenTransitionFrame LiveFrame(long nowMs) => new(State.SnapshotVisibleObjects(nowMs));

    // ---- the whole-screen transition (ops 0x21, 0x22, 0x24, 0x25) ----

    /// <summary>Ops 0x21/0x22: fade surface <paramref name="surface"/> (<see cref="SurfaceFrame"/>) from or to
    /// black.</summary>
    public ScreenTransitionStart StartSurfaceBlackFade(
        int surface, long intervalArgument, SurfaceBlackFadeDirection direction, bool forceEndpoint)
    {
        long start = _clock.NowMs;
        ScreenTransitionFrame shown = SurfaceFrame(surface) ?? ScreenTransitionFrame.Clear;
        ScreenTransitionFrame black = ScreenTransitionFrame.Clear;
        ScreenTransitionFrame source = direction == SurfaceBlackFadeDirection.FromBlack ? black : shown;
        ScreenTransitionFrame target = direction == SurfaceBlackFadeDirection.FromBlack ? shown : black;
        return StartScreenTransition(source, target, start, intervalArgument, forceEndpoint, new()
        {
            ["kind"] = "surface-black-fade",
            ["surface"] = surface,
            ["direction"] = direction == SurfaceBlackFadeDirection.FromBlack ? "from-black" : "to-black",
        });
    }

    /// <summary>Op 0x25: crossfade one surface into another (<see cref="SurfaceFrame"/>; a source with neither objects
    /// nor pixels is black, a target with neither the live objects). A negative target, which the op passes only when it
    /// finishes at once, is black: native's <c>screen_transition_finalize</c> fills scratch surface 0x20 with black for
    /// it.</summary>
    public ScreenTransitionStart StartSurfaceCrossfade(
        int sourceSurface, int targetSurface, long intervalArgument, bool forceEndpoint)
    {
        long start = _clock.NowMs;
        ScreenTransitionFrame source = SurfaceFrame(sourceSurface) ?? ScreenTransitionFrame.Clear;
        ScreenTransitionFrame target = targetSurface < 0 ? ScreenTransitionFrame.Clear
            : SurfaceFrame(targetSurface) ?? LiveFrame(start);
        return StartScreenTransition(source, target, start, intervalArgument, forceEndpoint, new()
        {
            ["kind"] = "surface-crossfade",
            ["source"] = sourceSurface,
            ["target"] = targetSurface,
        });
    }

    /// <summary>The white fade: surface <paramref name="surface"/> (<see cref="SurfaceFrame"/>) fades to
    /// white.</summary>
    public ScreenTransitionStart StartSurfaceWhiteFade(int surface, long intervalArgument, bool forceEndpoint)
    {
        long start = _clock.NowMs;
        return StartScreenTransition(
            SurfaceFrame(surface) ?? ScreenTransitionFrame.Clear, ScreenTransitionFrame.Clear, start,
            intervalArgument, forceEndpoint,
            new()
            {
                ["kind"] = "surface-white-fade",
                ["surface"] = surface,
                ["direction"] = "to-white",
            }, overlayRgb: 0xffffff);
    }

    /// <summary>Ops 0x26, 0x27 and 0x28: reveal a surface (<see cref="SurfaceFrame"/>; the live objects when it has
    /// neither objects nor pixels) over the live objects in the pattern's rectangles (<see cref="LegacyPatternReveal"/>).
    /// A negative surface, which the ops pass only when they finish at once, is black: native's
    /// <c>screen_transition_finalize</c> fills scratch surface 0x20 with black for it.</summary>
    public ScreenTransitionStart StartSurfacePatternReveal(SurfacePatternTransitionRequest request, bool forceEndpoint)
    {
        long start = _clock.NowMs;
        ScreenTransitionFrame target = request.Surface < 0 ? ScreenTransitionFrame.Clear
            : SurfaceFrame(request.Surface) ?? LiveFrame(start);
        ScreenTransitionFrame source = LiveFrame(start);
        long duration = LegacyScreenTransitionTiming.PatternDurationMilliseconds(
            _screenWidth, _screenHeight, request.IntervalMilliseconds, request.Divisions, request.Mode);
        return StartScreenTransition(source, target, start, request.IntervalMilliseconds,
            forceEndpoint || duration == 0, new()
            {
                ["kind"] = "surface-pattern-reveal",
                ["surface"] = request.Surface,
                ["divisions"] = request.Divisions,
                ["mode"] = (int)request.Mode,
            }, durationOverride: duration, pattern: request,
            periodMs: LegacyScreenTransitionTiming.PatternPeriodMilliseconds(request.IntervalMilliseconds));
    }

    /// <summary>
    /// Ops 0x2b, 0x2f and 0x30: show a surface (<see cref="SurfaceFrame"/>; the live objects when it has neither objects
    /// nor pixels) over the live objects, a tile at a time (<see cref="LegacyTileReveal"/>) or in bands that slide in
    /// (<see cref="LegacySlideReveal"/>). The order comes from the game's generator and is drawn here, unless the op
    /// finishes at once. A negative surface, which
    /// the op passes only when it finishes at once, is black. The surfaces the transition leaves are left so here, as
    /// it starts (<see cref="LeaveTileTransitionSurfaces"/>).
    /// </summary>
    public ScreenTransitionStart StartSurfaceTileReveal(SurfaceTileTransitionRequest request, bool forceEndpoint)
    {
        long start = _clock.NowMs;
        ScreenTransitionFrame target = request.Surface < 0 ? ScreenTransitionFrame.Clear
            : SurfaceFrame(request.Surface) ?? LiveFrame(start);
        ScreenTransitionFrame source = LiveFrame(start);
        LegacyTileReveal? tiles = null;
        LegacySlideReveal? slides = null;
        long period = LegacyScreenTransitionTiming.PatternPeriodMilliseconds(request.IntervalMilliseconds);
        long duration = 0;
        if (!forceEndpoint)
        {
            if (request.Style >= 7)
                slides = LegacySlideReveal.Plan(_screenWidth, _screenHeight, request.Tile, request.Step, request.Style,
                                                GameRandom);
            else
                tiles = LegacyTileReveal.Plan(_screenWidth, _screenHeight, request.Tile, request.Step, request.Style,
                                              GameRandom);
            duration = System.Math.Clamp((slides?.FinishPeriods ?? tiles!.FinishPeriods(0)) * period, 1, 60_000);
            LeaveTileTransitionSurfaces(request.Surface);
        }
        return StartScreenTransition(source, target, start, request.IntervalMilliseconds, forceEndpoint, new()
        {
            ["kind"] = "surface-tile-reveal",
            ["surface"] = request.Surface,
            ["tile"] = request.Tile,
            ["step"] = request.Step,
            ["style"] = request.Style,
            ["tiles"] = tiles?.Tiles.Count ?? 0,
        }, durationOverride: duration, periodMs: period, tiles: tiles, slides: slides);
    }

    /// <summary>Op 0x2a: shake a surface (<see cref="SurfaceFrame"/>; black when it has neither objects nor pixels) over
    /// black (<see cref="LegacySurfaceShake"/>). The live objects stay until the first period. Begin leaves scratch
    /// surface 32 black at the surface's size. A negative surface, which the op passes only when it finishes at once, is
    /// black.</summary>
    public ScreenTransitionStart StartSurfaceShake(SurfaceShakeRequest request, bool forceEndpoint)
    {
        long start = _clock.NowMs;
        ScreenTransitionFrame target = request.Surface < 0 ? ScreenTransitionFrame.Clear
            : SurfaceFrame(request.Surface) ?? ScreenTransitionFrame.Clear;
        long period = LegacyScreenTransitionTiming.PatternPeriodMilliseconds(request.IntervalMilliseconds);
        if (!forceEndpoint) FillShakeScratch(request.Surface);
        return StartScreenTransition(LiveFrame(start), target, start, request.IntervalMilliseconds, forceEndpoint, new()
        {
            ["kind"] = "surface-shake",
            ["surface"] = request.Surface,
            ["count"] = request.Count,
            ["direction"] = request.Kind,
        }, durationOverride: System.Math.Clamp(LegacySurfaceShake.Periods(request.Count) * period, 1, 60_000),
            periodMs: period, shake: request);
    }

    /// <summary>Op 0x36: the source surface (<see cref="SurfaceFrame"/>; black when it has neither objects nor
    /// pixels) breaks up into growing blocks, then the target (the live objects when it has neither) comes back out of
    /// shrinking ones (<see cref="LegacyScreenTransitionTiming.MosaicAt"/>). A negative target, which the op passes only
    /// when it finishes at once, is black.</summary>
    public ScreenTransitionStart StartSurfaceMosaic(
        int sourceSurface, int targetSurface, long intervalMilliseconds, bool forceEndpoint)
    {
        long start = _clock.NowMs;
        ScreenTransitionFrame source = SurfaceFrame(sourceSurface) ?? ScreenTransitionFrame.Clear;
        ScreenTransitionFrame target = targetSurface < 0 ? ScreenTransitionFrame.Clear
            : SurfaceFrame(targetSurface) ?? LiveFrame(start);
        return StartScreenTransition(source, target, start, intervalMilliseconds, forceEndpoint, new()
        {
            ["kind"] = "surface-mosaic",
            ["source"] = sourceSurface,
            ["target"] = targetSurface,
        }, durationOverride: LegacyScreenTransitionTiming.MosaicDurationMilliseconds(intervalMilliseconds),
            periodMs: LegacyScreenTransitionTiming.PatternPeriodMilliseconds(intervalMilliseconds), mosaic: true);
    }

    // The native 0x21/0x22/0x25 family advances an 8-bit alpha accumulator. Values <=64 use the operand as the timer
    // interval and step alpha by sixteen; larger values divide the interval by sixteen and step alpha by one. This
    // reproduces its blocking wall-clock duration.
    private ScreenTransitionStart StartScreenTransition(
        ScreenTransitionFrame source, ScreenTransitionFrame target,
        long start, long intervalArgument, bool forceEndpoint,
        Dictionary<string, object?> detail, long overlayRgb = 0, long? durationOverride = null,
        SurfacePatternTransitionRequest? pattern = null, long periodMs = 1, bool mosaic = false,
        LegacyTileReveal? tiles = null, LegacySlideReveal? slides = null, SurfaceShakeRequest? shake = null)
    {
        long duration = durationOverride ?? LegacyScreenTransitionTiming.DurationMilliseconds(intervalArgument);
        _scene.ScreenTransition = new ScreenTransition(source, target, start, duration, overlayRgb)
        {
            Forced = forceEndpoint,
            Pattern = pattern,
            PeriodMs = System.Math.Max(1, periodMs),
            Mosaic = mosaic,
            Tiles = tiles,
            Slides = slides,
            Shake = shake,
        };
        RequestPresentation();
        detail["interval_argument"] = intervalArgument;
        detail["duration_ms"] = duration;
        detail["source_objects"] = source.Objects.Count;
        detail["source_pixels"] = source.Pixels != null;
        detail["target_objects"] = target.Objects.Count;
        detail["target_pixels"] = target.Pixels != null;
        detail["forced"] = forceEndpoint;
        return new ScreenTransitionStart(start, duration, detail);
    }

    /// <summary>A screen transition is pending: running, or forced and not yet drawn.</summary>
    public bool ScreenTransitionPending
    {
        get { return _scene.ScreenTransition != null; }
    }

    /// <summary>The screen transition has nothing left to run at <paramref name="nowMs"/> (none, forced, or past its
    /// end).</summary>
    public bool ScreenTransitionDue(long nowMs)
    {
        return _scene.ScreenTransition == null || _scene.ScreenTransition.Forced
            || nowMs - _scene.ScreenTransition.StartMs >= _scene.ScreenTransition.DurationMs;
    }

    /// <summary>When the screen transition has nothing left to run, on the engine clock; null when there is
    /// none.</summary>
    public long? ScreenTransitionDueAtMs
        => _scene.ScreenTransition is { } transition ? transition.StartMs + transition.DurationMs : null;

    /// <summary>Force the pending screen transition to its endpoint; false when there is none.</summary>
    public bool ForceScreenTransition()
    {
        if (_scene.ScreenTransition == null) return false;
        _scene.ScreenTransition.Forced = true;
        return true;
    }

    /// <summary>
    /// An effect skip (action 4 while the transition polls input): native's service runs its tick with
    /// <see cref="LegacyTileReveal.SkipPeriods"/>, which takes every transition but op 0x2b's to its endpoint. That one's tick copies <see cref="LegacyTileReveal.SkipTiles"/> more tiles and finishes
    /// only when they reach past the last one. False when there is no transition or the skip copies nothing.
    /// </summary>
    public bool SkipScreenTransition()
    {
        if (_scene.ScreenTransition is not { Tiles: { Spiral: false } tiles } transition || transition.Forced)
            return ForceScreenTransition();
        int count = tiles.SkipTiles;
        if (count <= 0) return false;
        long periods = System.Math.Max(0, _clock.NowMs - transition.StartMs) / transition.PeriodMs;
        int shown = tiles.Shown(periods, transition.SkippedTiles);
        if (count > tiles.Tiles.Count - shown) return ForceScreenTransition();
        transition.SkippedTiles += count;
        transition.DurationMs = System.Math.Clamp(
            tiles.FinishPeriods(transition.SkippedTiles) * transition.PeriodMs, 1, 60_000);
        RequestPresentation();
        return true;
    }

    /// <summary>The pending screen transition at <paramref name="nowMs"/>. A forced (completed) one is handed out
    /// once: its terminal frame is drawn by this caller, so only the path that draws calls this.</summary>
    public bool TrySnapshotScreenTransition(long nowMs, out LegacyScreenTransitionSnapshot snapshot)
    {
        if (_scene.ScreenTransition == null)
        {
            snapshot = default;
            return false;
        }
        ScreenTransition transition = _scene.ScreenTransition;
        long elapsed = System.Math.Max(0, nowMs - transition.StartMs);
        double progress = transition.Forced ? 1.0
            : System.Math.Clamp(elapsed / (double)transition.DurationMs, 0.0, 1.0);
        // A pattern, a mosaic, the tiles, the slides and a shake count the timer's periods while they run. At the end, natural or forced,
        // native's last tick and screen_transition_finalize show the target alone.
        bool counting = !transition.Forced && elapsed < transition.DurationMs;
        long periods = counting ? elapsed / transition.PeriodMs : 0;
        snapshot = new LegacyScreenTransitionSnapshot(
            transition.Source, transition.Target, progress, transition.OverlayRgb,
            counting ? transition.Pattern : null, periods, counting && transition.Mosaic,
            counting ? transition.Tiles : null,
            counting && transition.Tiles is { } tiles ? tiles.Shown(periods, transition.SkippedTiles) : 0,
            counting ? transition.Slides : null, counting ? transition.Shake : null);
        if (transition.Forced) _scene.ScreenTransition = null;
        return true;
    }

    /// <summary>scene_context_init_reset: the backbuffer publishes everything again over a clean frame, and a pending
    /// screen transition or picture transition goes. A render target's capture stays with its surface. In a build whose
    /// screen is a surface the three surfaces of the screen's size take a whole surface's clip rectangle again (3.37C's
    /// 0x40b630); a scene's own surfaces keep theirs.</summary>
    public void ResetScene()
    {
        _scene = new();
        if (ScreenIsSurface) ResetScreenSizedClips();
        RequestPresentation();
    }

    private void ResetScreenSizedClips()
    {
        for (int slot = ScreenSurface; slot <= WorkSurface; slot++) ResetPictureClip(slot);
    }

    private sealed class ScreenTransition
    {
        public ScreenTransitionFrame Source { get; }
        public ScreenTransitionFrame Target { get; }
        public long StartMs { get; }
        public long DurationMs { get; set; }                             // a tile skip brings the end nearer
        public long OverlayRgb { get; }
        public bool Forced { get; set; }
        public SurfacePatternTransitionRequest? Pattern { get; init; }   // ops 0x26 to 0x28
        public bool Mosaic { get; init; }                                // op 0x36
        public LegacyTileReveal? Tiles { get; init; }                    // ops 0x2b and 0x2f
        public LegacySlideReveal? Slides { get; init; }                  // op 0x30
        public SurfaceShakeRequest? Shake { get; init; }                 // op 0x2a
        public long SkippedTiles { get; set; }                           // the tiles effect skips added
        public long PeriodMs { get; init; } = 1;                         // the interval timer's period for all of those

        public ScreenTransition(ScreenTransitionFrame source, ScreenTransitionFrame target,
                                long startMs, long durationMs, long overlayRgb)
        {
            Source = source;
            Target = target;
            StartMs = startMs;
            DurationMs = durationMs;
            OverlayRgb = overlayRgb;
        }
    }
}
