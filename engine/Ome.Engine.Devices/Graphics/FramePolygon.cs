using Ome.Engine.Model;

namespace Ome.Engine.Devices;

/// <summary>How a polygon item lands on the frame (AGE 4.38D's four polygon blends, op 0x322's mode). The source
/// colour is the polygon's own after its textures; its alpha is scaled by the item's opacity.</summary>
public enum FramePolygonBlend
{
    /// <summary>Source alpha over the frame (Direct3D SRCALPHA, INVSRCALPHA).</summary>
    Alpha,
    /// <summary>The source, scaled by its alpha, added to the frame (SRCALPHA, ONE).</summary>
    Additive,
    /// <summary>The source replaces the frame's pixel, alpha included (ONE, ZERO).</summary>
    Replace,
    /// <summary>The source, scaled by its alpha, subtracted from the frame (reverse subtract, SRCALPHA, ONE).</summary>
    Subtractive,
}

/// <summary>How a polygon item samples its textures outside 0 to 1: clamped, as AGE 4.38D's polygons and 4.60B's Live2D
/// meshes do, or wrapped, as AGE 4.85Q's Live2D sampler does
/// (docs/superpowers/specs/2026-12-01-cubism3-design.md §3.7).</summary>
public enum FramePolygonAddressing
{
    Clamp,
    Wrap,
}

/// <summary>One corner of a polygon item's triangle: its place on the canvas in pixels, its colour (0xAARRGGBB) and its
/// texture coordinates, where 0 and 1 are a texture's edges.</summary>
public readonly record struct FramePolygonVertex(float X, float Y, uint Argb, float U, float V);

/// <summary>
/// The geometry of a <see cref="FrameItemKind.Polygon"/> item
/// (docs/superpowers/specs/2026-11-19-polygon-objects-design.md §3): a triangle list, three vertices to a triangle,
/// and the blend. It never changes once it is in a frame: its producer replaces it when the polygon changes, so a
/// renderer may keep what it built from one by its identity.
/// </summary>
/// <remarks>
/// <para>A pixel belongs to a triangle when its centre is inside it, with the top-left rule on a shared edge, so two
/// triangles that share an edge never draw a pixel twice. Colour and texture coordinates are interpolated linearly
/// across the triangle. Both windings are drawn.</para>
/// <para>The source colour at a pixel: with no texture, the interpolated colour. With one texture, the texture
/// (sampled with bilinear filtering and the geometry's <see cref="Addressing"/>, texels matching its colour key
/// transparent) times the interpolated colour, channel by channel, alpha included. With two, the second texture is
/// first blended over the first by the second's alpha, colour and alpha alike, and the result is multiplied by the
/// interpolated colour. With a <see cref="Mask"/>, the source alpha is then multiplied by the mask's coverage at the
/// pixel's centre.</para>
/// <para>The reference renderer (<c>Ome.Engine.Hosting.ReferenceRenderer</c>) defines the item.</para>
/// </remarks>
public sealed class FramePolygonGeometry(FramePolygonVertex[] vertices, FramePolygonBlend blend)
{
    /// <summary>The triangle list: its length is a multiple of three.</summary>
    public FramePolygonVertex[] Vertices { get; } = vertices;
    public FramePolygonBlend Blend { get; } = blend;
    /// <summary>How the textures are sampled outside 0 to 1: clamped unless the producer says otherwise.</summary>
    public FramePolygonAddressing Addressing { get; init; }
    /// <summary>The coverage the source alpha is multiplied by, or null for none.</summary>
    public FramePolygonMask? Mask { get; init; }
}

/// <summary>
/// A polygon item's mask (AGE 4.85Q's Live2D clipping; docs/superpowers/specs/2026-12-01-cubism3-design.md §3.7): an
/// image whose alpha is the coverage, and the map from a pixel of the frame to the image's texture coordinates, where 0
/// and 1 are its edges. A renderer samples the alpha at a pixel's centre, bilinearly with clamped coordinates, and
/// multiplies the fragment's alpha by it before the blend. The image is made for one frame; <see cref="Key"/> names it
/// apart from every asset, so a renderer may keep its upload under that key and upload again when the pixels are
/// another array.
/// </summary>
public sealed class FramePolygonMask(RgbaImage coverage, long key, Affine2D screenToMask)
{
    public RgbaImage Coverage { get; } = coverage;
    public long Key { get; } = key;
    public Affine2D ScreenToMask { get; } = screenToMask;
}

/// <summary>A polygon item's second texture, identified as a texture item's is (<see cref="FrameItem"/>).</summary>
public sealed class FramePolygonTexture(RgbaImage pixels, int assetId, bool dynamic, long dynamicKey, long colorKey)
{
    public RgbaImage Pixels { get; } = pixels;
    public int AssetId { get; } = assetId;
    public bool Dynamic { get; } = dynamic;
    public long DynamicKey { get; } = dynamicKey;
    public long ColorKey { get; } = colorKey;
}
