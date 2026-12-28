using Ome.Engine.Model;

namespace Ome.Engine.Text;

/// <summary>
/// What stood behind a glyph, put back before the glyph is drawn: the third text version of the SYS3 builds
/// (<c>set:AntiFontVersion</c> 3; 3.09H's drawers 0x4402e0, 0x441260 and 0x43cb60). The cell that comes back is as wide as
/// the text's bytes and as high as two of them, in the half width the font was asked for, so it also takes the shadow the
/// glyph before it cast into the cell.
/// </summary>
/// <param name="Restore">Copies a rectangle (x, y, width, height) of what stands behind the text into the pixels that are
/// drawn into.</param>
public sealed record GlyphBackdrop(Action<RgbaImage, int, int, int, int> Restore)
{
    /// <summary>Restores the cell of text that is <paramref name="halfCells"/> bytes long, from (<paramref name="x"/>,
    /// <paramref name="y"/>), in a font asked for at <paramref name="fontSize"/>.</summary>
    /// <param name="widthPercent">The width an entry of a language package narrows the glyph to. A narrowed cell is rounded
    /// up, as <see cref="GlyphMaskNarrowing.Resize"/> rounds its mask: a cell one pixel short would leave the glyph's last
    /// column with nothing behind it.</param>
    public void Under(RgbaImage destination, int x, int y, int halfCells, int fontSize, int widthPercent = 100)
    {
        int half = -FontSizes.Width(fontSize);
        int width = checked(halfCells * half);
        if (widthPercent < 100) width = (int)System.Math.Ceiling(width * (widthPercent / 100.0));
        if (width > 0) Restore(destination, x, y, width, half * 2);
    }
}
