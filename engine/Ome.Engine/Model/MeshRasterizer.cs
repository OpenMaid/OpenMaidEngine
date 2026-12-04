using System.Numerics;
using System.Runtime.CompilerServices;
using Ome.Engine.Devices;

namespace Ome.Engine.Model;

/// <summary>One corner of a triangle <see cref="MeshRasterizer"/> draws: its position in clip space (after the world,
/// the view and the projection), its lit colour (0 to 1, alpha in W) and its texture coordinate.</summary>
public readonly record struct MeshCorner(Vector4 Clip, Vector4 Color, Vector2 TextureCoordinate);

/// <summary>
/// AGE 4.43B's models drawn as Direct3D 9 draws them (docs/superpowers/specs/2026-12-03-koukaku-models-design.md §3.4),
/// on the engine thread, into an image a model: one walk's depth buffer, which every model of the walk tests and writes
/// and the polygons drawn before a model write first, and each model's fragments gathered by its blend into an image of
/// the box it draws in. The frame carries the image as a texture item, which the renderers draw with the blend.
/// </summary>
/// <remarks>
/// <para>Direct3D 9's rules: a triangle is clipped to the near and far planes (0 ≤ z ≤ w) in clip space; its corners land
/// at (1 + x/w)·W/2, (1 − y/w)·H/2, snapped to 1/256 of a pixel; a pixel is drawn when its centre, at integer
/// coordinates, lies inside by the top-left rule; its depth is z/w, linear on the screen, as 16 bits, tested
/// LESSEQUAL and written when it passes; its colour and texture coordinate are interpolated perspective-correctly; a
/// texture is sampled bilinearly and wrapped, its texel centres at half-integers.</para>
/// <para>The image (§3.4's table): additive and subtractive keep the sum of colour × alpha, clamped to 1 once, with alpha
/// 1 where drawn; the copy keeps the last fragment's colour, alpha 1; the alpha blend composites the fragments over each
/// other. Drawn over the frame with the blend, each equals native's fragments blended into the frame one by one.</para>
/// </remarks>
public sealed class MeshRasterizer
{
    // The per-triangle and per-pixel methods, and the lowering's per-model and per-vertex ones, are compiled
    // optimized at once (AggressiveOptimization): under tiered compilation their first, unoptimized code made FIELD's
    // first model frames cost 5 to 13 ms each for about 0.2 s
    // (docs/superpowers/specs/2026-12-03-koukaku-models-design.md §10.2).

    /// <summary>A cleared depth texel: D16's farthest.</summary>
    public const ushort FarDepth = 0xffff;

    /// <summary>The fraction of a pixel a corner snaps to.</summary>
    private const int SubPixel = 256;

    private const int CullNone = 1, CullClockwise = 2;

    private ushort[] _depth = [];
    private float[] _image = [];
    private byte[] _drawn = [];
    private int _left, _top, _right, _bottom;
    private FramePolygonBlend _blend;
    private readonly List<MeshCorner> _clipped = new(9), _scratch = new(9);

    /// <summary>The walk's target: the width and height its depth buffer and images cover.</summary>
    public int Width { get; private set; }
    public int Height { get; private set; }

    /// <summary>Start a walk's depth buffer at <paramref name="width"/> × <paramref name="height"/>, every texel
    /// <see cref="FarDepth"/>.</summary>
    public void BeginWalk(int width, int height)
    {
        if (width != Width || height != Height)
        {
            Width = width;
            Height = height;
            int pixels = checked(width * height);
            _depth = new ushort[pixels];
            _image = new float[checked(pixels * 4)];
            _drawn = new byte[pixels];
        }
        Array.Fill(_depth, FarDepth);
        _right = _bottom = 0;
        _left = _top = int.MaxValue;
    }

    /// <summary>The depth texel at (<paramref name="x"/>, <paramref name="y"/>).</summary>
    public ushort DepthAt(int x, int y) => _depth[y * Width + x];

    /// <summary>
    /// A polygon item's triangles as native's polygon draw writes their depth: each corner at its canvas position less
    /// half a pixel (native's vertex is x − 0.5, y − 0.5, rhw 1), its depth <paramref name="depths"/>' entry, linear on the
    /// screen; a covered pixel takes it where it passes the LESSEQUAL test. The triangles are those the polygon draws,
    /// already culled and clipped to 0 ≤ z ≤ 1, so either winding is drawn.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public void WriteDepth(ReadOnlySpan<FramePolygonVertex> vertices, ReadOnlySpan<float> depths)
    {
        Span<Corner> corners = stackalloc Corner[3];
        for (int at = 0; at + 2 < vertices.Length && at + 2 < depths.Length; at += 3)
        {
            for (int corner = 0; corner < 3; corner++)
            {
                FramePolygonVertex vertex = vertices[at + corner];
                corners[corner] = new Corner(Snap(vertex.X - 0.5f), Snap(vertex.Y - 0.5f), depths[at + corner], 1f,
                                             default, default);
            }
            Fill(corners, CullNone, texture: null, colour: false);
        }
    }

    /// <summary>Start a model's image, gathered by <paramref name="blend"/>.</summary>
    public void BeginImage(FramePolygonBlend blend)
    {
        _blend = blend;
        _left = _top = int.MaxValue;
        _right = _bottom = 0;
    }

    /// <summary>
    /// Draw one triangle of the model into its image: clipped to 0 ≤ z ≤ w, culled by <paramref name="cullMode"/>
    /// (Direct3D's D3DCULL: 1 none, 2 clockwise, any other counter-clockwise, as <c>GfxState.CullMode</c> holds it), then
    /// rasterized. With <paramref name="texture"/> a fragment's colour is the texel's times the corner colour's, its
    /// alpha the texel's times theirs; without, the corner colour's.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public void Draw(in MeshCorner a, in MeshCorner b, in MeshCorner c, RgbaImage? texture, int cullMode)
    {
        _clipped.Clear();
        _clipped.Add(a);
        _clipped.Add(b);
        _clipped.Add(c);
        bool inside = true;
        foreach (MeshCorner corner in _clipped)
            inside &= corner.Clip.Z >= 0 && corner.Clip.Z <= corner.Clip.W && corner.Clip.W > MinimumW;
        if (!inside)
        {
            ClipAgainst(corner => corner.Clip.Z);
            ClipAgainst(corner => corner.Clip.W - corner.Clip.Z);
            ClipAgainst(corner => corner.Clip.W - MinimumW);
            if (_clipped.Count < 3) return;
        }
        Span<Corner> fan = stackalloc Corner[_clipped.Count];
        for (int index = 0; index < _clipped.Count; index++)
        {
            MeshCorner corner = _clipped[index];
            float w = corner.Clip.W, inverse = 1f / w;
            fan[index] = new Corner(Snap((1f + corner.Clip.X * inverse) * Width / 2f),
                                    Snap((1f - corner.Clip.Y * inverse) * Height / 2f),
                                    corner.Clip.Z * inverse, inverse, corner.Color, corner.TextureCoordinate);
        }
        Span<Corner> triangle = stackalloc Corner[3];
        for (int index = 1; index + 1 < fan.Length; index++)
        {
            triangle[0] = fan[0];
            triangle[1] = fan[index];
            triangle[2] = fan[index + 1];
            Fill(triangle, cullMode, texture, colour: true);
        }
    }

    /// <summary>The model's image: the box of the pixels it drew, from (<paramref name="left"/>,
    /// <paramref name="top"/>), straight RGBA; null when it drew none. The rasterizer's own pixels are cleared for the
    /// next.</summary>
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    public RgbaImage? EndImage(out int left, out int top)
    {
        left = _left;
        top = _top;
        if (_right <= _left || _bottom <= _top) return null;
        int width = _right - _left, height = _bottom - _top;
        var pixels = new byte[checked(width * height * 4)];
        for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int pixel = (_top + y) * Width + _left + x, at = pixel * 4, to = (y * width + x) * 4;
                if (_drawn[pixel] != 0)
                {
                    float r = _image[at], g = _image[at + 1], b = _image[at + 2], alpha = _image[at + 3];
                    if (_blend == FramePolygonBlend.Alpha)
                    {
                        // Premultiplied while gathered; straight in the image.
                        if (alpha > 0) (r, g, b) = (r / alpha, g / alpha, b / alpha);
                    }
                    else alpha = 1f;
                    pixels[to] = Byte(r);
                    pixels[to + 1] = Byte(g);
                    pixels[to + 2] = Byte(b);
                    pixels[to + 3] = Byte(alpha);
                }
                _drawn[pixel] = 0;
                _image[at] = _image[at + 1] = _image[at + 2] = _image[at + 3] = 0;
            }
        _left = _top = int.MaxValue;
        _right = _bottom = 0;
        return new RgbaImage(width, height, pixels);
    }

    private static byte Byte(float unit) => (byte)(Math.Clamp(unit, 0f, 1f) * 255f + 0.5f);

    // A w below this is behind the eye; with a near plane above 0 no corner inside 0 ≤ z ≤ w comes near it.
    private const float MinimumW = 1e-6f;

    // A corner on the screen: its snapped position in 1/256 pixels, its depth z/w, 1/w, and what it carries.
    private readonly record struct Corner(long X, long Y, float Z, float InverseW, Vector4 Color, Vector2 Uv);

    private static long Snap(float value) => (long)MathF.Round(value * SubPixel);

    // The part of the polygon in _clipped where inside(corner) ≥ 0 (Sutherland and Hodgman), each new corner's
    // attributes in proportion, as clip space interpolates linearly.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    private void ClipAgainst(Func<MeshCorner, float> inside)
    {
        _scratch.Clear();
        for (int index = 0; index < _clipped.Count; index++)
        {
            MeshCorner from = _clipped[index], to = _clipped[(index + 1) % _clipped.Count];
            float d0 = inside(from), d1 = inside(to);
            if (d0 >= 0) _scratch.Add(from);
            if ((d0 >= 0) != (d1 >= 0))
            {
                float t = d0 / (d0 - d1);
                _scratch.Add(new MeshCorner(Vector4.Lerp(from.Clip, to.Clip, t), Vector4.Lerp(from.Color, to.Color, t),
                                            Vector2.Lerp(from.TextureCoordinate, to.TextureCoordinate, t)));
            }
        }
        _clipped.Clear();
        _clipped.AddRange(_scratch);
    }

    // One triangle's pixels. On a screen whose y runs down, a positive area is a clockwise winding; the cull mode keeps
    // or drops each winding, and a kept counter-clockwise triangle is turned round so its edge functions are positive
    // inside.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    private void Fill(Span<Corner> corners, int cullMode, RgbaImage? texture, bool colour)
    {
        long area = Area(corners[0], corners[1], corners[2]);
        bool culled = cullMode switch
        {
            CullNone => area == 0,
            CullClockwise => area >= 0,
            _ => area <= 0,
        };
        if (culled) return;
        if (area < 0)
        {
            (corners[1], corners[2]) = (corners[2], corners[1]);
            area = -area;
        }
        Corner v0 = corners[0], v1 = corners[1], v2 = corners[2];
        long minX = Math.Min(v0.X, Math.Min(v1.X, v2.X)), maxX = Math.Max(v0.X, Math.Max(v1.X, v2.X));
        long minY = Math.Min(v0.Y, Math.Min(v1.Y, v2.Y)), maxY = Math.Max(v0.Y, Math.Max(v1.Y, v2.Y));
        int left = (int)Math.Max(0, CeilDiv(minX, SubPixel)), right = (int)Math.Min(Width - 1, FloorDiv(maxX, SubPixel));
        int top = (int)Math.Max(0, CeilDiv(minY, SubPixel)), bottom = (int)Math.Min(Height - 1, FloorDiv(maxY, SubPixel));
        if (right < left || bottom < top) return;
        // An edge holds the pixels on it when it is a top edge (level, the triangle below it) or a left edge.
        bool topLeft12 = TopLeft(v1, v2), topLeft20 = TopLeft(v2, v0), topLeft01 = TopLeft(v0, v1);
        double inverseArea = 1.0 / area;
        for (int y = top; y <= bottom; y++)
        {
            long py = (long)y * SubPixel;
            for (int x = left; x <= right; x++)
            {
                long px = (long)x * SubPixel;
                long e12 = Edge(v1, v2, px, py), e20 = Edge(v2, v0, px, py), e01 = Edge(v0, v1, px, py);
                if (!Covers(e12, topLeft12) || !Covers(e20, topLeft20) || !Covers(e01, topLeft01)) continue;
                float l0 = (float)(e12 * inverseArea), l1 = (float)(e20 * inverseArea), l2 = (float)(e01 * inverseArea);
                float z = l0 * v0.Z + l1 * v1.Z + l2 * v2.Z;
                ushort depth = (ushort)MathF.Round(Math.Clamp(z, 0f, 1f) * 65535f);
                int pixel = y * Width + x;
                if (depth > _depth[pixel]) continue;
                _depth[pixel] = depth;
                if (!colour) continue;
                // Perspective-correct: each attribute over w, then divided by 1/w, both linear on the screen.
                float q0 = l0 * v0.InverseW, q1 = l1 * v1.InverseW, q2 = l2 * v2.InverseW;
                float q = 1f / (q0 + q1 + q2);
                Vector4 shade = (v0.Color * q0 + v1.Color * q1 + v2.Color * q2) * q;
                if (texture != null)
                {
                    Vector2 uv = (v0.Uv * q0 + v1.Uv * q1 + v2.Uv * q2) * q;
                    shade *= Sample(texture, uv);
                }
                Gather(pixel, shade);
                if (x < _left) _left = x;
                if (x >= _right) _right = x + 1;
                if (y < _top) _top = y;
                if (y >= _bottom) _bottom = y + 1;
            }
        }
    }

    // One fragment into the image by the blend.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    private void Gather(int pixel, Vector4 shade)
    {
        int at = pixel * 4;
        float alpha = Math.Clamp(shade.W, 0f, 1f);
        switch (_blend)
        {
            case FramePolygonBlend.Additive:
            case FramePolygonBlend.Subtractive:
                _image[at] += shade.X * alpha;
                _image[at + 1] += shade.Y * alpha;
                _image[at + 2] += shade.Z * alpha;
                break;
            case FramePolygonBlend.Replace:
                _image[at] = shade.X;
                _image[at + 1] = shade.Y;
                _image[at + 2] = shade.Z;
                break;
            default:
                float keep = 1f - alpha;
                _image[at] = shade.X * alpha + _image[at] * keep;
                _image[at + 1] = shade.Y * alpha + _image[at + 1] * keep;
                _image[at + 2] = shade.Z * alpha + _image[at + 2] * keep;
                _image[at + 3] = alpha + _image[at + 3] * keep;
                break;
        }
        _drawn[pixel] = 1;
    }

    // The texel colour at a texture coordinate: bilinear, wrapped, texel centres at half-integers, 0 to 1.
    [MethodImpl(MethodImplOptions.AggressiveOptimization)]
    private static Vector4 Sample(RgbaImage texture, Vector2 uv)
    {
        int width = texture.Width, height = texture.Height;
        if (width <= 0 || height <= 0) return Vector4.Zero;
        float u = uv.X * width - 0.5f, v = uv.Y * height - 0.5f;
        float fu = MathF.Floor(u), fv = MathF.Floor(v);
        float tu = u - fu, tv = v - fv;
        int x0 = Wrap((long)fu, width), y0 = Wrap((long)fv, height);
        int x1 = x0 + 1 == width ? 0 : x0 + 1, y1 = y0 + 1 == height ? 0 : y0 + 1;
        byte[] pixels = texture.Pixels;
        Vector4 top = Vector4.Lerp(Texel(pixels, (y0 * width + x0) * 4), Texel(pixels, (y0 * width + x1) * 4), tu);
        Vector4 bottom = Vector4.Lerp(Texel(pixels, (y1 * width + x0) * 4), Texel(pixels, (y1 * width + x1) * 4), tu);
        return Vector4.Lerp(top, bottom, tv);

        static Vector4 Texel(byte[] pixels, int at)
            => new Vector4(pixels[at], pixels[at + 1], pixels[at + 2], pixels[at + 3]) / 255f;
        static int Wrap(long value, int size) => (int)(((value % size) + size) % size);
    }

    private static long Area(in Corner a, in Corner b, in Corner c)
        => (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);

    // Positive inside a positive-area triangle, for the edge from a to b, at (x, y) in 1/256 pixels.
    private static long Edge(in Corner a, in Corner b, long x, long y) => (b.X - a.X) * (y - a.Y) - (b.Y - a.Y) * (x - a.X);

    // On a clockwise (positive) triangle with y down, a top edge runs level to the right and a left edge runs up.
    private static bool TopLeft(in Corner a, in Corner b) => (a.Y == b.Y && b.X > a.X) || b.Y < a.Y;

    private static bool Covers(long edge, bool topLeft) => edge > 0 || (edge == 0 && topLeft);

    private static long FloorDiv(long value, long divisor)
        => value >= 0 ? value / divisor : -((-value + divisor - 1) / divisor);

    private static long CeilDiv(long value, long divisor) => -FloorDiv(-value, divisor);
}
