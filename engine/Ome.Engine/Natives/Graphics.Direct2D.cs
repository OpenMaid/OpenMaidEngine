using System.Numerics;
using Ome.Engine.Devices;
using Ome.Engine.Model;
using Ome.Engine.Text;

namespace Ome.Engine.Natives;

/// <summary>
/// AGE 4.82J's Direct2D drawings in the frame lowering (docs/superpowers/specs/2026-11-30-direct2d-drawing-design.md
/// §2, "Snapshot and lowering"; native's draw is gfx_object_draw_d2d@0x4ce940, docs/engine-re.md, "4.82J's Direct2D
/// drawing"). A drawing's entry becomes one texture item: the graphics native rasterizes what the drawing draws into an
/// image of its bounds at scale 1, a text layout's glyphs or an ellipse filled with its brush, and the item's matrix
/// places it, the drawing's transform last. The image is kept per handle and made again only when what it draws changes,
/// so a scale animation changes only the matrix.
/// </summary>
public sealed partial class Graphics
{
    /// <summary>The asset id of every drawing's image, apart from the surfaces' (<c>int.MinValue</c> plus the slot) and
    /// the catalog's; the drawing's handle is its dynamic key.</summary>
    public const int DrawingAssetId = int.MinValue + 0x40000000;

    private const int DrawingGlyphCacheCapacity = 2048;
    private readonly Dictionary<long, DrawingImage> _drawingImages = new();
    private readonly HashSet<(long Handle, int Trace, int Slot)> _drawingWarnings = new();
    private IGlyphMaskRasterizer? _drawingGlyphSource;
    private CachedGlyphMaskRasterizer? _drawingGlyphs;
    private bool _drawingGlyphsResolved;
    private Func<string, IReadOnlyList<string>?>? _drawingFonts;

    /// <summary>The source of the Unicode glyph rasterizer (<see cref="GlyphRasterPolicy.PortableUnicode"/>) a text
    /// drawing is laid out and drawn with, asked once at the first text drawing. The Godot front end gives the one the
    /// text native draws presented text with, so a drawing uses the game's fonts and a language's. Without one a text
    /// drawing draws nothing, which is said once; an ellipse still draws.</summary>
    public Func<IGlyphMaskRasterizer>? DrawingGlyphs { get; init; }

    /// <summary>
    /// The language's fonts (localization spec §7.4) for the text drawings, as the text native's
    /// <see cref="TextManager.UsePresentedFonts"/> gives them to presented text: put in front of the drawing
    /// rasterizer's own substitutes while the language is active. Null (the source language, or a language without font
    /// tables) removes them. A switch drops the glyph masks made so far; a drawing already laid out keeps its glyphs, as
    /// text already drawn stays. The Godot front end gives the drawings the rasterizer the text native presents with,
    /// which then hears the same fonts from both.
    /// </summary>
    public void UseDrawingFonts(Ome.Engine.Localization.TextLanguage? language)
    {
        Func<string, IReadOnlyList<string>?>? fonts = language is { Fonts.Count: > 0 } ? language.FontsFor : null;
        if (fonts == null && _drawingFonts == null) return;
        _drawingFonts = fonts;
        if (_drawingGlyphSource is not ILanguageFontRasterizer rasterizer) return;
        rasterizer.UseLanguageFonts(fonts);
        _drawingGlyphs?.Clear();
    }

    // A drawing's image: what it draws, laid out, with its bounds in the drawing's own space, and the image of the part
    // of them the canvas showed when it was made (null when that drew nothing).
    private sealed class DrawingImage(D2DDrawingContent content, D2DLaidOutText? laid,
                                      (float Left, float Top, float Right, float Bottom) bounds)
    {
        public D2DDrawingContent Content { get; } = content;
        public D2DLaidOutText? Laid { get; } = laid;
        public (float Left, float Top, float Right, float Bottom) Bounds { get; } = bounds;
        public (int Left, int Top, int Right, int Bottom)? Rect { get; set; }
        public RgbaImage? Image { get; set; }
    }

    // Native's traces at the draw (vm_trace_script_error), each said once per drawing and slot.
    private static readonly string[] DrawingTraces =
    [
        "関数：DrawD2DText エラー：ブラシが作成されていません． BrushNo={0}",
        "関数：DrawD2DText エラー：テキストレイアウトが作成されていません． LayoutNo={0}",
        "関数：DrawD2DEllipse エラー：ブラシが作成されていません． BrushNo={0}",
    ];

    // A drawing as one texture item, drawn at opacity. Returns false when it draws nothing.
    private bool LowerDrawing(long handle, D2DDrawingRenderState drawing, float opacity, List<FrameItem> items)
    {
        D2DDrawingContent content = drawing.Content;
        bool text = content.Kind == GfxState.D2DDrawingKind.TextLayout;
        if (content.Brush == null)
        {
            WarnDrawing(handle, text ? 0 : 2, drawing.BrushSlot);
            return false;
        }
        if (text && content.Layout == null)
        {
            WarnDrawing(handle, 1, drawing.LayoutSlot);
            return false;
        }
        IGlyphMaskRasterizer? glyphs = null;
        if (text && (glyphs = DrawingGlyphRasterizer()) == null) return false;
        if (!Matrix3x2.Invert(drawing.Transform, out Matrix3x2 inverse)) return false;

        if (!_drawingImages.TryGetValue(handle, out DrawingImage? image) || image.Content != content)
        {
            if (_drawingImages.Count > 64 + State.DrawingCount)
                foreach (long stale in _drawingImages.Keys.Where(key => State.TryGetDrawing(key) == null).ToList())
                    _drawingImages.Remove(stale);
            var bounds = DrawingBounds(content, glyphs, out D2DLaidOutText? laid);
            _drawingImages[handle] = image = new DrawingImage(content, laid, bounds);
        }
        (float left, float top, float right, float bottom) = image.Bounds;
        // The part the canvas can show, in the drawing's own space, with a pixel's margin for the sampling at its edge.
        if (_screenWidth > 0 && _screenHeight > 0)
        {
            (float vl, float vt, float vr, float vb) = TransformedBounds(inverse, 0, 0, _screenWidth, _screenHeight);
            (left, top, right, bottom) = (System.Math.Max(left, vl - 1), System.Math.Max(top, vt - 1),
                                          System.Math.Min(right, vr + 1), System.Math.Min(bottom, vb + 1));
        }
        if (!(right > left && bottom > top)) return false;
        int il = (int)MathF.Floor(left), it = (int)MathF.Floor(top);
        int ir = (int)MathF.Ceiling(right), ib = (int)MathF.Ceiling(bottom);
        if (ir <= il || ib <= it) return false;

        if (image.Rect != (il, it, ir, ib))
        {
            image.Rect = (il, it, ir, ib);
            image.Image = RasterizeDrawing(content, image.Laid, il, it, ir, ib);
        }
        if (image.Image == null) return false;
        Matrix3x2 m = Matrix3x2.CreateTranslation(il, it) * drawing.Transform;
        items.Add(new FrameItem(FrameItemKind.Texture, image.Image, DrawingAssetId, true, handle, -1, 0, 0,
                                image.Image.Width, image.Image.Height,
                                new Affine2D(m.M11, m.M12, m.M21, m.M22, m.M31, m.M32), opacity, 0xffffff, 0, true,
                                BlendKind.Alpha));
        return true;
    }

    private IGlyphMaskRasterizer? DrawingGlyphRasterizer()
    {
        if (_drawingGlyphsResolved) return _drawingGlyphs;
        _drawingGlyphsResolved = true;
        IGlyphMaskRasterizer? source = DrawingGlyphs?.Invoke();
        _drawingGlyphSource = source;
        if (_drawingFonts != null) (source as ILanguageFontRasterizer)?.UseLanguageFonts(_drawingFonts);
        _drawingGlyphs = source != null ? new CachedGlyphMaskRasterizer(source, DrawingGlyphCacheCapacity) : null;
        if (_drawingGlyphs == null)
            _print("[d2d] no glyph rasterizer is given: Direct2D text drawings draw nothing");
        return _drawingGlyphs;
    }

    private void WarnDrawing(long handle, int trace, int slot)
    {
        if (_drawingWarnings.Add((handle, trace, slot)))
            _print($"[d2d] drawing {handle} draws nothing, as AGE traces 「{string.Format(DrawingTraces[trace], slot)}」");
    }

    private static (float Left, float Top, float Right, float Bottom) TransformedBounds(
        Matrix3x2 matrix, float left, float top, float right, float bottom)
    {
        Vector2 a = Vector2.Transform(new Vector2(left, top), matrix), b = Vector2.Transform(new Vector2(right, top), matrix);
        Vector2 c = Vector2.Transform(new Vector2(left, bottom), matrix);
        Vector2 d = Vector2.Transform(new Vector2(right, bottom), matrix);
        return (MathF.Min(MathF.Min(a.X, b.X), MathF.Min(c.X, d.X)), MathF.Min(MathF.Min(a.Y, b.Y), MathF.Min(c.Y, d.Y)),
                MathF.Max(MathF.Max(a.X, b.X), MathF.Max(c.X, d.X)), MathF.Max(MathF.Max(a.Y, b.Y), MathF.Max(c.Y, d.Y)));
    }

    // What a drawing covers in its own space: a text layout's glyphs (within its box when the options clip), or an
    // ellipse with half its stroke and a pixel for its edge.
    private static (float Left, float Top, float Right, float Bottom) DrawingBounds(
        D2DDrawingContent content, IGlyphMaskRasterizer? glyphs, out D2DLaidOutText? laid)
    {
        laid = null;
        if (content.Kind == GfxState.D2DDrawingKind.Ellipse)
        {
            float reach = System.Math.Max(content.Stroke, 0) / 2 + 1;
            return (content.X - content.RadiusX - reach, content.Y - content.RadiusY - reach,
                    content.X + content.RadiusX + reach, content.Y + content.RadiusY + reach);
        }
        GfxState.D2DTextLayout layout = content.Layout!;
        laid = DirectWriteLayout.Lay(layout, glyphs!);
        float left = float.MaxValue, top = float.MaxValue, right = float.MinValue, bottom = float.MinValue;
        foreach (D2DPlacedGlyph glyph in laid.Glyphs)
        {
            if (glyph.Mask.Width == 0 || glyph.Mask.Height == 0) continue;
            (int x, int y) = GlyphTopLeft(content, glyph);
            left = MathF.Min(left, x);
            top = MathF.Min(top, y);
            right = MathF.Max(right, x + glyph.Mask.Width);
            bottom = MathF.Max(bottom, y + glyph.Mask.Height);
        }
        if ((content.Options & ClipTextOption) != 0)
            (left, top, right, bottom) = (MathF.Max(left, content.X), MathF.Max(top, content.Y),
                                          MathF.Min(right, content.X + layout.MaxWidth),
                                          MathF.Min(bottom, content.Y + layout.MaxHeight));
        return (left, top, right, bottom);
    }

    /// <summary>D2D1_DRAW_TEXT_OPTIONS_CLIP: the text is clipped to its layout's box.</summary>
    private const long ClipTextOption = 2;

    // A glyph's mask's top left in the drawing's space: its pen and baseline from the origin, rounded to the pixel.
    private static (int X, int Y) GlyphTopLeft(D2DDrawingContent content, D2DPlacedGlyph glyph)
        => ((int)MathF.Round(content.X + glyph.X) + glyph.Mask.OriginX,
            (int)MathF.Round(content.Y + glyph.Baseline) - glyph.Mask.OriginY);

    // The drawing's pixels in [left, right) × [top, bottom) of its own space, straight RGBA; null when none is drawn.
    private static RgbaImage? RasterizeDrawing(D2DDrawingContent content, D2DLaidOutText? laid,
                                               int left, int top, int right, int bottom)
    {
        int width = right - left, height = bottom - top;
        var pixels = new byte[checked(width * height * 4)];
        var brush = new D2DBrushSampler(content.Brush!);
        bool drew = false;
        if (laid != null)
        {
            foreach (D2DPlacedGlyph glyph in laid.Glyphs)
            {
                GlyphMask mask = glyph.Mask;
                ReadOnlySpan<byte> coverage = mask.Coverage.Span;
                (int gx, int gy) = GlyphTopLeft(content, glyph);
                for (int my = 0; my < mask.Height; my++)
                {
                    int y = gy + my - top;
                    if ((uint)y >= (uint)height) continue;
                    for (int mx = 0; mx < mask.Width; mx++)
                    {
                        int x = gx + mx - left;
                        byte value = coverage[my * mask.Stride + mx];
                        if (value == 0 || (uint)x >= (uint)width) continue;
                        Blend(pixels, (y * width + x) * 4, brush.At(x + left + 0.5f, y + top + 0.5f), value / 16f);
                        drew = true;
                    }
                }
            }
        }
        else
        {
            float rx = content.RadiusX, ry = content.RadiusY, stroke = content.Stroke;
            if (rx > 0 && ry > 0)
                for (int y = 0; y < height; y++)
                    for (int x = 0; x < width; x++)
                    {
                        float px = x + left + 0.5f, py = y + top + 0.5f;
                        float cover = EllipseCoverage(px - content.X, py - content.Y, rx, ry, stroke);
                        if (cover <= 0) continue;
                        Blend(pixels, (y * width + x) * 4, brush.At(px, py), cover);
                        drew = true;
                    }
        }
        return drew ? new RgbaImage(width, height, pixels) : null;
    }

    // How much of the pixel at (dx, dy) from the centre an ellipse covers: filled when the stroke is 0 or less, else the
    // band of the stroke's width about its edge. The distance to the edge is the implicit function over its gradient,
    // which is exact on the edge, where the coverage is decided.
    private static float EllipseCoverage(float dx, float dy, float rx, float ry, float stroke)
    {
        float nx = dx / rx, ny = dy / ry;
        float f = nx * nx + ny * ny - 1;
        float gx = 2 * nx / rx, gy = 2 * ny / ry;
        float gradient = MathF.Sqrt(gx * gx + gy * gy);
        float distance = gradient > 0 ? f / gradient : -MathF.Min(rx, ry);
        if (stroke <= 0) return System.Math.Clamp(0.5f - distance, 0, 1);
        return System.Math.Clamp(stroke / 2 + 0.5f - MathF.Abs(distance), 0, MathF.Min(stroke, 1));
    }

    // Source-over of a straight colour at coverage onto a straight RGBA pixel.
    private static void Blend(byte[] pixels, int at, (float R, float G, float B, float A) color, float coverage)
    {
        float source = color.A * coverage;
        if (source <= 0) return;
        if (pixels[at + 3] == 0)
        {
            pixels[at] = (byte)MathF.Round(color.R);
            pixels[at + 1] = (byte)MathF.Round(color.G);
            pixels[at + 2] = (byte)MathF.Round(color.B);
            pixels[at + 3] = (byte)MathF.Round(source * 255);
            return;
        }
        float destination = pixels[at + 3] / 255f;
        float alpha = source + destination * (1 - source);
        float keep = destination * (1 - source);
        pixels[at] = (byte)MathF.Round((color.R * source + pixels[at] * keep) / alpha);
        pixels[at + 1] = (byte)MathF.Round((color.G * source + pixels[at + 1] * keep) / alpha);
        pixels[at + 2] = (byte)MathF.Round((color.B * source + pixels[at + 2] * keep) / alpha);
        pixels[at + 3] = (byte)MathF.Round(alpha * 255);
    }

    /// <summary>A brush's straight colour at a point of the drawing's space: channels 0 to 255, alpha 0 to 1.</summary>
    private readonly struct D2DBrushSampler
    {
        private readonly (float R, float G, float B, float A) _solid;
        private readonly GfxState.D2DRadialGradientBrush? _radial;
        private readonly GfxState.D2DGradientStop[] _stops;

        public D2DBrushSampler(GfxState.D2DBrush brush)
        {
            _stops = [];
            _radial = brush as GfxState.D2DRadialGradientBrush;
            if (brush is GfxState.D2DSolidBrush solid) _solid = Straight(solid.Argb);
            // Direct2D sorts a collection's stops by position.
            if (_radial != null) _stops = _radial.Stops.OrderBy(stop => stop.Position).ToArray();
        }

        public (float R, float G, float B, float A) At(float x, float y)
        {
            if (_radial == null) return _solid;
            if (_stops.Length == 0) return default;
            float t = RadialPosition(_radial, x, y);
            if (t <= _stops[0].Position) return Straight(_stops[0].Argb);
            for (int i = 1; i < _stops.Length; i++)
            {
                if (t > _stops[i].Position) continue;
                GfxState.D2DGradientStop a = _stops[i - 1], b = _stops[i];
                float span = b.Position - a.Position;
                return Mix(Straight(a.Argb), Straight(b.Argb), span > 0 ? (t - a.Position) / span : 1);
            }
            return Straight(_stops[^1].Argb);
        }

        // Where a point lies on the gradient: 0 at the origin (the centre plus the offset), 1 on the ellipse of the radii
        // about the centre, along the ray from the origin through the point.
        private static float RadialPosition(GfxState.D2DRadialGradientBrush brush, float x, float y)
        {
            if (brush.RadiusX <= 0 || brush.RadiusY <= 0) return 1;
            float px = (x - brush.CenterX) / brush.RadiusX, py = (y - brush.CenterY) / brush.RadiusY;
            if (brush.OffsetX == 0 && brush.OffsetY == 0) return MathF.Sqrt(px * px + py * py);
            float ox = brush.OffsetX / brush.RadiusX, oy = brush.OffsetY / brush.RadiusY;
            float dx = px - ox, dy = py - oy;
            float a = dx * dx + dy * dy;
            if (a <= 0) return 0;
            // The s > 0 with |origin + s·(point − origin)| = 1; the point lies at 1/s of the way to the edge.
            float b = 2 * (ox * dx + oy * dy), c = ox * ox + oy * oy - 1;
            float root = MathF.Sqrt(MathF.Max(b * b - 4 * a * c, 0));
            float s = (-b + root) / (2 * a);
            return s > 0 ? 1 / s : 1;
        }

        // The stops' colours mix with their alpha premultiplied, and the result is straight again; whether native's
        // stop collection mixes so is not compared.
        private static (float R, float G, float B, float A) Mix((float R, float G, float B, float A) a,
                                                                (float R, float G, float B, float A) b, float t)
        {
            float alpha = a.A + (b.A - a.A) * t;
            if (alpha <= 0) return default;
            return ((a.R * a.A + (b.R * b.A - a.R * a.A) * t) / alpha, (a.G * a.A + (b.G * b.A - a.G * a.A) * t) / alpha,
                    (a.B * a.A + (b.B * b.A - a.B * a.A) * t) / alpha, alpha);
        }

        private static (float R, float G, float B, float A) Straight(uint argb)
            => ((argb >> 16) & 0xff, (argb >> 8) & 0xff, argb & 0xff, (argb >> 24) / 255f);
    }
}
