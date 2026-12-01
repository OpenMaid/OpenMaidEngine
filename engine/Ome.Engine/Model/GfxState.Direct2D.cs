using System.Numerics;

namespace Ome.Engine.Model;

// AGE 4.82J's Direct2D drawing (ops 0x384 to 0x39b; docs/engine-re.md, "4.82J's Direct2D drawing" and "天冥のコンキスタ
// against 天結いラビリンスマイスター, triaged"; docs/superpowers/specs/2026-11-30-direct2d-drawing-design.md): the
// graphics manager's brush, text-format and text-layout slots, kept as engine values, and a map of drawings beside the
// retained objects', the polygons' and the models', keyed by the same handles (native gfx+0x428, records of 240 bytes).
public sealed partial class GfxState
{
    /// <summary>The most brush slots a build's graphics manager has (<c>gfx+0x7d0</c>): AGE 4.85Q's. A build's own
    /// count is its <see cref="GfxRules.D2DBrushSlots"/>, which the ops check.</summary>
    public const int D2DBrushCount = 100;

    /// <summary>The most text-format slots a build has (<see cref="GfxRules.D2DTextFormatSlots"/>).</summary>
    public const int D2DTextFormatCount = 100;

    /// <summary>The most text-layout slots a build has (<see cref="GfxRules.D2DTextLayoutSlots"/>).</summary>
    public const int D2DTextLayoutCount = 1000;

    /// <summary>A brush slot's brush. Its colours are straight ARGB, not premultiplied.</summary>
    public abstract record D2DBrush;

    /// <summary>Op 0x384's solid colour brush (d2d_create_solid_brush@0x4bc8c0).</summary>
    public sealed record D2DSolidBrush(uint Argb) : D2DBrush;

    /// <summary>One stop of a gradient: its position and its colour.</summary>
    public readonly record struct D2DGradientStop(float Position, uint Argb);

    /// <summary>Op 0x386's radial gradient brush (d2d_create_radial_gradient_brush@0x4bcf90): its stops, made with gamma
    /// 2.2 and clamped at the ends; the centre, the gradient origin's offset from it, and the radii.</summary>
    public sealed record D2DRadialGradientBrush(D2DGradientStop[] Stops, float CenterX, float CenterY, float OffsetX,
                                                float OffsetY, float RadiusX, float RadiusY) : D2DBrush
    {
        public bool Equals(D2DRadialGradientBrush? other)
            => other is not null && Stops.AsSpan().SequenceEqual(other.Stops) && CenterX == other.CenterX
               && CenterY == other.CenterY && OffsetX == other.OffsetX && OffsetY == other.OffsetY
               && RadiusX == other.RadiusX && RadiusY == other.RadiusY;

        public override int GetHashCode()
        {
            var hash = new HashCode();
            foreach (D2DGradientStop stop in Stops) hash.Add(stop);
            hash.Add(CenterX);
            hash.Add(CenterY);
            hash.Add(OffsetX);
            hash.Add(OffsetY);
            hash.Add(RadiusX);
            hash.Add(RadiusY);
            return hash.ToHashCode();
        }
    }

    /// <summary>Op 0x391's bitmap brush (d2d_create_bitmap_brush_from_surface@0x4d0850 in 4.85Q): the surface slot's
    /// texture shared as a bitmap, at the drawing's origin, one texel a unit, its edge texels extended (Direct2D's clamp)
    /// and sampled linearly. It shows what the slot holds at the draw.</summary>
    public sealed record D2DBitmapBrush(int SurfaceSlot) : D2DBrush;

    /// <summary>Op 0x393's figure (gfx_object_attach_polyline_geometry@0x4eebb0 in 4.85Q): its points in order, one open
    /// figure, filled by the winding rule (Direct2D closes a figure to fill it).</summary>
    public sealed record D2DPolyline(Vector2[] Points)
    {
        public bool Equals(D2DPolyline? other) => other is not null && Points.AsSpan().SequenceEqual(other.Points);

        public override int GetHashCode()
        {
            var hash = new HashCode();
            foreach (Vector2 point in Points) hash.Add(point);
            return hash.ToHashCode();
        }
    }

    /// <summary>A text format (op 0x387, d2d_create_text_format@0x4bda70): the family, at most 31 characters, the size
    /// in DIPs, DirectWrite's weight, stretch and style, and, when op 0x387's spacing operand is above 0, a uniform line
    /// height and baseline. Op 0x388 sets the alignments, DirectWrite's numbering: text leading 0, trailing 1, centre 2,
    /// justified 3; paragraph near 0, far 1, centre 2.</summary>
    public sealed record D2DTextFormat(string Family, float Size, int Weight, int Stretch, int Style,
                                       float? LineHeight, float? Baseline)
    {
        public int TextAlignment { get; init; }
        public int ParagraphAlignment { get; init; }
    }

    /// <summary>A text layout (op 0x389, d2d_create_text_layout@0x4bdc70): its text, each <c>\n</c> made a line feed; the
    /// format as it was when the layout was made, which DirectWrite's layout copies; the maximum width and height; and
    /// the typography feature, 0 for none.</summary>
    public sealed record D2DTextLayout(string Text, D2DTextFormat Format, float MaxWidth, float MaxHeight, long Feature);

    /// <summary>What a drawing draws (native record <c>+4</c>).</summary>
    public enum D2DDrawingKind
    {
        TextLayout = 0,
        Ellipse = 1,
        /// <summary>Op 0x393's polyline: its figure filled, or stroked when the stroke is above 0.</summary>
        Geometry = 2,
    }

    /// <summary>A handle's drawing record. Every Direct2D op on a handle makes one when it has none, and op 0x242 too
    /// (gfx_drawing_get_or_create@0x4c3ea0, defaults 0x4c9ca0: all 0, its matrices the identity); only the attach ops
    /// make it draw.</summary>
    public sealed class GfxDrawing
    {
        /// <summary>Flag bit 0: an attach op has made it, so the walk draws it.</summary>
        public bool Made;
        public D2DDrawingKind Kind;
        public int BrushSlot, LayoutSlot;
        /// <summary>A text layout's origin, or an ellipse's centre (<c>+0x10</c>, <c>+0x14</c>).</summary>
        public float X, Y;
        /// <summary>An ellipse's radii (<c>+0x18</c>, <c>+0x1c</c>).</summary>
        public float RadiusX, RadiusY;
        /// <summary>A text layout's draw options (<c>+0x20</c>): bit 2 clips to the layout's box.</summary>
        public long Options;
        /// <summary>An ellipse's or a polyline's stroke width (<c>+0x24</c>): 0 or less fills it.</summary>
        public float Stroke;
        /// <summary>A polyline's figure (native's path geometry <c>+0x28</c>).</summary>
        public D2DPolyline? Polyline;
        /// <summary>Op 0x242's word (dword <c>0x3b</c>): bit 0 exempts the transform from the complete-all request and
        /// keeps it from the effect wait.</summary>
        public long AnimationControl;
        /// <summary><c>+0x58</c>: the draw uses the transform, which ops 0x396, 0x398, 0x399 and 0x39b turn on.
        /// </summary>
        public bool TransformOn;
        /// <summary>The scale channel's values (dwords <c>0x29</c>, <c>0x2a</c>, <c>0x2d</c>, <c>0x2e</c>) and the
        /// matrix made from them (<c>+0x5c</c>).</summary>
        public float ScaleX, ScaleY, CenterX, CenterY;
        public Matrix3x2 ScaleMatrix = Matrix3x2.Identity;
        /// <summary>The scale channel's targets (dwords <c>0x2b</c>, <c>0x2c</c>, <c>0x2f</c>, <c>0x30</c>).</summary>
        public float TargetScaleX, TargetScaleY, TargetCenterX, TargetCenterY;
        /// <summary>The translation channel's values (dwords <c>0x37</c>, <c>0x38</c>), whose matrix (<c>+0x8c</c>) is
        /// the identity moved by them, and its targets (dwords <c>0x39</c>, <c>0x3a</c>).</summary>
        public float TranslateX, TranslateY, TargetTranslateX, TargetTranslateY;
        /// <summary>Flag bit 1: an animation is armed (ops 0x399 and 0x39b).</summary>
        public bool Animating;
        /// <summary>The frame clock at the animation's first evaluation (dword <c>0xb</c>), 0 before it. The channels
        /// share it.</summary>
        public long StartMs;
        /// <summary>The scale channel's delay and duration (dwords <c>0xd</c>, <c>0x12</c>).</summary>
        public long ScaleDelayMs, ScaleDurationMs;
        /// <summary>The translation channel's delay and duration (dwords <c>0xf</c>, <c>0x14</c>).</summary>
        public long TranslationDelayMs, TranslationDurationMs;

        /// <summary>The translation channel's matrix.</summary>
        public Matrix3x2 TranslationMatrix => Matrix3x2.CreateTranslation(TranslateX, TranslateY);

        internal GfxDrawing Clone() => (GfxDrawing)MemberwiseClone();

        /// <summary>The scale matrix of a scale and centre: <c>[sx, 0, 0, sy, cx − cx·sx, cy − cy·sy]</c>, in floats.
        /// </summary>
        internal static Matrix3x2 ScaleAbout(float scaleX, float scaleY, float centerX, float centerY)
            => new(scaleX, 0f, 0f, scaleY, centerX - centerX * scaleX, centerY - centerY * scaleY);

        /// <summary>
        /// gfx_object_d2d_transform@0x4c0900 (4.85Q's @0x4d4b30), at a draw with the frame clock at
        /// <paramref name="nowMs"/>: the matrix the draw uses, the scale channel's matrix times the translation
        /// channel's (native's rotation channel between them, which no op of the port's games sets, stays the
        /// identity). Each is the stored one but while its channel blends. The start takes the clock at the first
        /// evaluation after op 0x399 or 0x39b. A channel of a duration above 0 runs until start + delay + duration: it
        /// holds the stored matrix until start + delay is past, then blends its values, each
        /// <c>(from × remaining + to × elapsed) / duration</c> in single precision with integer milliseconds made
        /// floats, and makes the matrix of the blend; at or past its end the targets become the values and the matrix,
        /// and the targets, the delay and the duration go to 0. When no channel runs, the animating flag, the control
        /// word's bit 0 and the start clear. <paramref name="running"/> is whether a channel still runs.
        /// </summary>
        internal Matrix3x2 Evaluate(long nowMs, out bool running)
        {
            running = false;
            if (!Animating) return ScaleMatrix * TranslationMatrix;
            uint now = unchecked((uint)nowMs);
            if (StartMs == 0) StartMs = now;
            Matrix3x2 scale = ScaleMatrix, translation = TranslationMatrix;
            if (Blend(now, ScaleDelayMs, ScaleDurationMs, out float remaining, out float elapsed, out float span,
                      out bool blending))
            {
                if (blending)
                    scale = ScaleAbout((ScaleX * remaining + TargetScaleX * elapsed) / span,
                                       (ScaleY * remaining + TargetScaleY * elapsed) / span,
                                       (CenterX * remaining + TargetCenterX * elapsed) / span,
                                       (CenterY * remaining + TargetCenterY * elapsed) / span);
                running = true;
            }
            else if (unchecked((int)ScaleDurationMs) > 0)
            {
                CompleteScale();
                scale = ScaleMatrix;
            }
            if (Blend(now, TranslationDelayMs, TranslationDurationMs, out remaining, out elapsed, out span,
                      out blending))
            {
                if (blending)
                    translation = Matrix3x2.CreateTranslation(
                        (TranslateX * remaining + TargetTranslateX * elapsed) / span,
                        (TranslateY * remaining + TargetTranslateY * elapsed) / span);
                running = true;
            }
            else if (unchecked((int)TranslationDurationMs) > 0)
            {
                CompleteTranslation();
                translation = TranslationMatrix;
            }
            if (!running) StopAnimating();
            return scale * translation;
        }

        // Whether a channel of that delay and duration runs at now (a duration above 0 and short of its end), and, when
        // it does, whether its delay is past, with the blend's remaining and elapsed milliseconds and its duration.
        private bool Blend(uint now, long delayMs, long durationMs, out float remaining, out float elapsed,
                           out float span, out bool blending)
        {
            remaining = elapsed = span = 0f;
            blending = false;
            int duration = unchecked((int)durationMs);
            if (duration <= 0) return false;
            uint start = unchecked((uint)StartMs), delay = unchecked((uint)delayMs);
            if (now >= unchecked(start + delay + (uint)duration)) return false;
            if (unchecked(start + delay) < now)
            {
                elapsed = unchecked((int)(now - start - delay));
                remaining = unchecked((int)(start + delay + (uint)duration - now));
                span = duration;
                blending = true;
            }
            return true;
        }

        /// <summary>Whether a channel runs at <paramref name="nowMs"/>, as the effect wait asks: armed with a duration
        /// above 0, and short of its end or with its start not taken yet.</summary>
        internal bool TransformRunning(long nowMs)
            => Animating && (ChannelRuns(nowMs, ScaleDelayMs, ScaleDurationMs)
                             || ChannelRuns(nowMs, TranslationDelayMs, TranslationDurationMs));

        private bool ChannelRuns(long nowMs, long delayMs, long durationMs)
        {
            int duration = unchecked((int)durationMs);
            if (duration <= 0) return false;
            if (StartMs == 0) return true;
            uint end = unchecked((uint)StartMs + (uint)delayMs + (uint)duration);
            return unchecked((uint)nowMs) < end;
        }

        /// <summary>The complete-all request's end of the channels: each of a duration above 0 ends at its targets,
        /// and the animation stops. False when none was armed.</summary>
        internal bool Complete()
        {
            if (!Animating) return false;
            if (unchecked((int)ScaleDurationMs) > 0) CompleteScale();
            if (unchecked((int)TranslationDurationMs) > 0) CompleteTranslation();
            StopAnimating();
            return true;
        }

        private void CompleteScale()
        {
            ScaleX = TargetScaleX;
            ScaleY = TargetScaleY;
            CenterX = TargetCenterX;
            CenterY = TargetCenterY;
            ScaleDelayMs = ScaleDurationMs = 0;
            TargetScaleX = TargetScaleY = TargetCenterX = TargetCenterY = 0f;
            ScaleMatrix = ScaleAbout(ScaleX, ScaleY, CenterX, CenterY);
        }

        private void CompleteTranslation()
        {
            TranslateX = TargetTranslateX;
            TranslateY = TargetTranslateY;
            TranslationDelayMs = TranslationDurationMs = 0;
            TargetTranslateX = TargetTranslateY = 0f;
        }

        private void StopAnimating()
        {
            Animating = false;
            AnimationControl &= ~1L;
            StartMs = 0;
        }
    }

    private readonly D2DBrush?[] _d2dBrushes = new D2DBrush?[D2DBrushCount];
    private readonly D2DTextFormat?[] _d2dTextFormats = new D2DTextFormat?[D2DTextFormatCount];
    private readonly D2DTextLayout?[] _d2dTextLayouts = new D2DTextLayout?[D2DTextLayoutCount];

    /// <summary>A brush slot's brush, or null. The slots live outside the scene, as the Live2D slots do.</summary>
    public D2DBrush? TryGetD2DBrush(int slot) => (uint)slot < D2DBrushCount ? _d2dBrushes[slot] : null;

    /// <summary>A text-format slot's format, or null.</summary>
    public D2DTextFormat? TryGetD2DTextFormat(int slot)
        => (uint)slot < D2DTextFormatCount ? _d2dTextFormats[slot] : null;

    /// <summary>A text-layout slot's layout, or null.</summary>
    public D2DTextLayout? TryGetD2DTextLayout(int slot)
        => (uint)slot < D2DTextLayoutCount ? _d2dTextLayouts[slot] : null;

    /// <summary>Ops 0x384 and 0x386: the slot releases its brush and holds <paramref name="brush"/>. A slot write marks a
    /// retained mutation: every drawing that names the slot draws again.</summary>
    public void SetD2DBrush(int slot, D2DBrush? brush)
    {
        _d2dBrushes[slot] = brush;
        MarkRetainedMutation();
    }

    /// <summary>Op 0x387: the slot releases its format and holds <paramref name="format"/>.</summary>
    public void SetD2DTextFormat(int slot, D2DTextFormat format)
    {
        _d2dTextFormats[slot] = format;
        MarkRetainedMutation();
    }

    /// <summary>Op 0x388 (d2d_set_text_format_alignment@0x4db310): each alignment that is not negative. False when the
    /// slot holds no format, which native traces.</summary>
    public bool SetD2DTextFormatAlignment(int slot, long textAlignment, long paragraphAlignment)
    {
        if (_d2dTextFormats[slot] is not { } format) return false;
        if (textAlignment >= 0) format = format with { TextAlignment = unchecked((int)textAlignment) };
        if (paragraphAlignment >= 0) format = format with { ParagraphAlignment = unchecked((int)paragraphAlignment) };
        _d2dTextFormats[slot] = format;
        MarkRetainedMutation();
        return true;
    }

    /// <summary>Op 0x389: the slot releases its layout and holds <paramref name="layout"/>, or none.</summary>
    public void SetD2DTextLayout(int slot, D2DTextLayout? layout)
    {
        _d2dTextLayouts[slot] = layout;
        MarkRetainedMutation();
    }

    /// <summary>The drawing of a handle, or null.</summary>
    public GfxDrawing? TryGetDrawing(long handle) => _scene.Drawings.GetValueOrDefault(handle);

    /// <summary>How many drawing records the scene holds.</summary>
    public int DrawingCount => _scene.Drawings.Count;

    // gfx_drawing_get_or_create@0x4c3ea0.
    private GfxDrawing GetOrCreateDrawing(long handle)
    {
        if (_scene.Drawings.TryGetValue(handle, out GfxDrawing? drawing)) return drawing;
        drawing = new GfxDrawing();
        _scene.Drawings[handle] = drawing;
        int index = _scene.OrderedDrawingHandles.BinarySearch(handle);
        _scene.OrderedDrawingHandles.Insert(index < 0 ? ~index : index, handle);
        return drawing;
    }

    private bool RemoveDrawing(long handle)
    {
        if (!_scene.Drawings.Remove(handle)) return false;
        int index = _scene.OrderedDrawingHandles.BinarySearch(handle);
        if (index >= 0) _scene.OrderedDrawingHandles.RemoveAt(index);
        return true;
    }

    /// <summary>Every drawing goes: the clear of every retained record (retained_gfx_objects_clear@0x4c4200), which a
    /// numbered load runs when set:CreateObject has bit 1. A save holds none.</summary>
    public void ClearDrawings()
    {
        if (_scene.Drawings.Count == 0) return;
        _scene.Drawings.Clear();
        _scene.OrderedDrawingHandles.Clear();
        MarkRetainedMutation();
    }

    /// <summary>Op 0x38f (gfx_object_attach_text_layout@0x4d8600): the handle's drawing draws the layout slot with the
    /// brush slot at the origin, with the draw options.</summary>
    public void AttachD2DTextLayout(long handle, int brushSlot, int layoutSlot, float x, float y, long options)
    {
        GfxDrawing drawing = GetOrCreateDrawing(handle);
        drawing.Made = true;
        drawing.Kind = D2DDrawingKind.TextLayout;
        drawing.BrushSlot = brushSlot;
        drawing.LayoutSlot = layoutSlot;
        drawing.X = x;
        drawing.Y = y;
        drawing.Options = options;
        MarkRetainedMutation();
    }

    /// <summary>Op 0x390 (gfx_object_attach_ellipse@0x4d7c40): the handle's drawing is an ellipse of that centre and
    /// radii, filled with the brush slot when the stroke is 0 or less, else outlined that wide. The layout slot it held
    /// stays.</summary>
    public void AttachD2DEllipse(long handle, int brushSlot, float centerX, float centerY, float radiusX, float radiusY,
                                 float stroke)
    {
        GfxDrawing drawing = GetOrCreateDrawing(handle);
        drawing.Made = true;
        drawing.Kind = D2DDrawingKind.Ellipse;
        drawing.BrushSlot = brushSlot;
        drawing.X = centerX;
        drawing.Y = centerY;
        drawing.RadiusX = radiusX;
        drawing.RadiusY = radiusY;
        drawing.Stroke = stroke;
        MarkRetainedMutation();
    }

    /// <summary>Op 0x393 (gfx_object_attach_polyline_geometry@0x4eebb0 in 4.85Q): the handle's drawing is the figure of
    /// the points, filled with the brush slot when the stroke is 0 or less, else stroked that wide. The layout slot and
    /// the ellipse it held stay.</summary>
    public void AttachD2DPolyline(long handle, int brushSlot, Vector2[] points, float stroke)
    {
        GfxDrawing drawing = GetOrCreateDrawing(handle);
        drawing.Made = true;
        drawing.Kind = D2DDrawingKind.Geometry;
        drawing.BrushSlot = brushSlot;
        drawing.Stroke = stroke;
        drawing.Polyline = new D2DPolyline(points);
        MarkRetainedMutation();
    }

    /// <summary>Op 0x398 (gfx_object_set_draw_translation@0x4ef0c0 in 4.85Q): the translation, at once, and the transform
    /// on. The drawing need not be made.</summary>
    public void SetDrawingTranslation(long handle, float x, float y)
    {
        GfxDrawing drawing = GetOrCreateDrawing(handle);
        drawing.TransformOn = true;
        drawing.TranslateX = x;
        drawing.TranslateY = y;
        MarkRetainedMutation();
    }

    /// <summary>Op 0x39b (gfx_object_animate_draw_translation@0x4ef390 in 4.85Q): a made drawing animates its translation
    /// to the target after the delay, over the duration, and the transform turns on; the start, which the scale channel
    /// shares, is taken again at its next draw. An unmade one is only made.</summary>
    public void AnimateDrawingTranslation(long handle, long delayMs, long durationMs, float x, float y)
    {
        GfxDrawing drawing = GetOrCreateDrawing(handle);
        if (!drawing.Made) return;
        drawing.Animating = true;
        drawing.StartMs = 0;
        drawing.TranslationDelayMs = delayMs;
        drawing.TranslationDurationMs = durationMs;
        drawing.TransformOn = true;
        drawing.TargetTranslateX = x;
        drawing.TargetTranslateY = y;
        MarkRetainedMutation();
    }

    /// <summary>Op 0x396 (gfx_object_set_draw_scale@0x4d8110): the scale (fractions, the handler having divided the
    /// percentages by 100) about the centre, at once, and the transform on.</summary>
    public void SetDrawingScale(long handle, float centerX, float centerY, float scaleX, float scaleY)
    {
        GfxDrawing drawing = GetOrCreateDrawing(handle);
        drawing.TransformOn = true;
        drawing.ScaleX = scaleX;
        drawing.ScaleY = scaleY;
        drawing.CenterX = centerX;
        drawing.CenterY = centerY;
        drawing.ScaleMatrix = GfxDrawing.ScaleAbout(scaleX, scaleY, centerX, centerY);
        MarkRetainedMutation();
    }

    /// <summary>Op 0x399 (gfx_object_animate_draw_scale@0x4d8400): a made drawing animates its scale to the target
    /// (fractions) about the target centre after the delay, over the duration, and the transform turns on; the start
    /// is taken at its next draw. An unmade one is only made.</summary>
    public void AnimateDrawingScale(long handle, long delayMs, long durationMs, float centerX, float centerY,
                                    float scaleX, float scaleY)
    {
        GfxDrawing drawing = GetOrCreateDrawing(handle);
        if (!drawing.Made) return;
        drawing.Animating = true;
        drawing.StartMs = 0;
        drawing.ScaleDelayMs = delayMs;
        drawing.ScaleDurationMs = durationMs;
        drawing.TransformOn = true;
        drawing.TargetCenterX = centerX;
        drawing.TargetCenterY = centerY;
        drawing.TargetScaleX = scaleX;
        drawing.TargetScaleY = scaleY;
        MarkRetainedMutation();
    }

    // Op 0x242's word on the handle's drawing (gfx_set_handle_animation_detached@0x4da4b0), which makes the record.
    private void SetDrawingAnimationControl(long handle, long flags)
        => GetOrCreateDrawing(handle).AnimationControl = flags;

    // The control word's bit 0 exempts a drawing from the complete-all request and the effect wait unless the service
    // flags have bit 2 (gfx_object_d2d_transform's test of gfx+0xc7bc).
    private bool DrawingExempt(GfxDrawing drawing)
        => (drawing.AnimationControl & 1) != 0 && (AnimationServiceFlags & 4) == 0;

    // A running channel of a made drawing whose control word lacks bit 0 holds the effect wait (gfx+0xc7b0).
    private bool DrawingTransformRunning(long nowMs)
    {
        foreach (GfxDrawing drawing in _scene.Drawings.Values)
            if (drawing.Made && (drawing.AnimationControl & 1) == 0 && drawing.TransformRunning(nowMs)) return true;
        return false;
    }

    // Whether a made drawing's animation is armed: each frame then differs.
    private bool DrawingsAnimating()
    {
        foreach (GfxDrawing drawing in _scene.Drawings.Values)
            if (drawing.Made && drawing.Animating) return true;
        return false;
    }

    // The complete-all request ends the channels of each made drawing it does not exempt, as the next draw would.
    private void ForceCompleteDrawingTransforms()
    {
        foreach (GfxDrawing drawing in _scene.Drawings.Values)
            if (drawing.Made && !DrawingExempt(drawing)) drawing.Complete();
    }

    // How many drawings the complete-all request would end.
    private int CompletableDrawingTransforms()
        => _scene.Drawings.Values.Count(drawing => drawing.Made && drawing.Animating && !DrawingExempt(drawing));

    // A handle's drawing in a snapshot, in its turn of the walk (gfx_object_draw_d2d@0x4ce940): a made drawing evaluates
    // its transform, which steps its animation, and its entry copies what it draws from the slots, as native's draw reads
    // them, with the matrix, which the transform's flag (+0x58) leaves the identity until a scale or translation op sets
    // it.
    private void SnapshotDrawing(long handle, long nowMs, List<RenderObject> list)
    {
        GfxDrawing drawing = _scene.Drawings[handle];
        if (!drawing.Made) return;
        Matrix3x2 matrix = drawing.Evaluate(nowMs, out bool running);
        if (!drawing.TransformOn) matrix = Matrix3x2.Identity;
        D2DTextLayout? layout = drawing.Kind == D2DDrawingKind.TextLayout ? TryGetD2DTextLayout(drawing.LayoutSlot) : null;
        D2DPolyline? polyline = drawing.Kind == D2DDrawingKind.Geometry ? drawing.Polyline : null;
        var content = new D2DDrawingContent(drawing.Kind, TryGetD2DBrush(drawing.BrushSlot), layout, drawing.X,
                                            drawing.Y, drawing.RadiusX, drawing.RadiusY, drawing.Stroke,
                                            drawing.Options, polyline);
        // To code that knows no drawings this is an object that draws nothing, as a polygon is.
        list.Add(new RenderObject(handle, 0, -1, 0, 0, 0, 0, 0, 0, default, default, 255, 0xffffff, 0,
                                  BlendKind.Opaque, false, TimeVarying: running,
                                  Drawing: new D2DDrawingRenderState(content, matrix, drawing.BrushSlot,
                                                                     drawing.LayoutSlot)));
    }
}
