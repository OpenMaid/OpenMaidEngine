using Ome.Engine.Model;
using Ome.Engine.Sys4;

namespace Ome.Engine.Natives;

// The blends and the other pixel work between picture surfaces (Graphics.PictureSurfaces.cs), by the build's
// PictureSurfaceRules. AGE 0.87D refuses a rectangle that crosses its surface's edge and blends by a table; 3.37C cuts
// the rectangles to the surfaces' clip rectangles and blends with its MMX workers, which round otherwise. 3.09H has those
// workers, and refuses a colour blend as 0.87D does. Levels are of 256; one outside 0 to 256 draws nothing.
public sealed partial class Graphics
{
    /// <summary>Op 0x1e (0.87D's 0x417130, 3.37C's 0x435370): <paramref name="level"/> of a colour over the source's
    /// rectangle, into the destination at the same place.</summary>
    public string? BlendPictureColour(int source, int destination, int x, int y, int width, int height, int level, int rgb)
        => BlendPictureColour(source, destination, x, y, width, height, x, y, level, rgb);

    /// <summary>The same worker with a place of its own in the destination, as a highlighted choice has (0.87D's
    /// 0x41c6a0) and a fade of a surface smaller than the screen.</summary>
    public string? BlendPictureColour(int source, int destination, int x, int y, int width, int height,
                                      int destinationX, int destinationY, int level, int rgb)
    {
        if (level is < 0 or > PictureSurfaceOps.FullLevel) return null;
        if (BlendSlotRefusal("GrtoX", destination, source) is { } empty) return empty;
        if (!_pictures!.KeepsToClips)
        {
            if ((BlendRectRefusal("転送元", source, x, y, width, height)
                 ?? BlendRectRefusal("転送先", destination, destinationX, destinationY, width, height)) is { } refusal)
                return refusal;
            if (width <= 0 || height <= 0) return null;
            WritePictureSurface(source, destination, (from, to) =>
            {
                if (_pictures.MmxBlends)
                    PictureSurfaceOps.BlendColourMmx(from, to, x, y, width, height, destinationX, destinationY, level, rgb);
                else
                    PictureSurfaceOps.BlendColour(from, to, x, y, width, height, destinationX, destinationY, level, rgb);
            }, sameIsStable: false);
            return null;
        }
        // Native cuts the two rectangles without moving one by what it takes off the other, and then walks the
        // destination's extent from the source's corner.
        PictureEdges to = Intersect(PictureEdges.Of(destinationX, destinationY, width, height), BlendClip(destination));
        PictureEdges clip = BlendClip(source);
        int left = Math.Max(x, clip.Left), top = Math.Max(y, clip.Top);
        if (to.IsEmpty) return null;
        if (ReadsOutside(source, left, top, to.Width, to.Height) is { } outside) return outside;
        WritePictureSurface(source, destination, (from, target) =>
            PictureSurfaceOps.BlendColourMmx(from, target, left, top, to.Width, to.Height, to.Left, to.Top, level, rgb),
            sameIsStable: false);
        return null;
    }

    /// <summary>
    /// Op 0x1f (0.87D's 0x417880, 3.37C's 0x451470): <paramref name="level"/> of the second source over the rest of the
    /// first, into the destination. The second is read at the destination's place. In 3.37C a first picture that brought
    /// an alpha is blended by it over the second, the rest of the level as its strength. In 0.87D, where the second is
    /// the destination too, native reads that surface's first byte for every pixel, a flat grey; the port reads it in
    /// place, and no script names one surface twice.
    /// </summary>
    public string? BlendPictures(int first, int second, int destination, int firstX, int firstY, int width, int height,
                                 int x, int y, int destinationWidth, int destinationHeight, int level)
    {
        if (level is < 0 or > PictureSurfaceOps.FullLevel) return null;
        if (_pictures!.MmxBlends && _pictureAlphas.TryGetValue(first, out RgbaImage? alpha))
            return BlendByPictureAlpha(alpha, first, second, destination, PictureEdges.Of(firstX, firstY, width, height),
                                       PictureEdges.Of(x, y, destinationWidth, destinationHeight),
                                       PictureSurfaceOps.FullLevel - level);
        return BlendPlainPictures(first, second, destination, firstX, firstY, width, height, x, y, destinationWidth,
                                  destinationHeight, level);
    }

    // The blend of two pictures without the first's alpha, as the crossfade runs it.
    private string? BlendPlainPictures(int first, int second, int destination, int firstX, int firstY, int width,
                                       int height, int x, int y, int destinationWidth, int destinationHeight, int level)
    {
        if (BlendSlotRefusal("GrtoT", destination, first, second) is { } empty) return empty;
        if (_pictures!.MmxBlends)
            return BlendThree(first, second, destination, PictureEdges.Of(firstX, firstY, width, height),
                              PictureEdges.Of(x, y, destinationWidth, destinationHeight), (from, two, to, cut) =>
                PictureSurfaceOps.BlendTwoMmx(from, two, to, cut.FirstX, cut.FirstY, cut.SecondX, cut.SecondY, cut.Width,
                                              cut.Height, cut.X, cut.Y, level));
        if ((BlendRectRefusal("転送元", first, firstX, firstY, width, height)
             ?? BlendRectRefusal("転送先", destination, x, y, destinationWidth, destinationHeight)) is { } refusal)
            return refusal;
        if (destinationWidth <= 0 || destinationHeight <= 0) return null;
        // Native walks the destination's extent in the two sources, whatever theirs is, and tests neither end.
        if ((ReadsOutside(first, firstX, firstY, destinationWidth, destinationHeight)
             ?? ReadsOutside(second, x, y, destinationWidth, destinationHeight)) is { } outside) return outside;
        RgbaImage other = ReadSurfacePixels(second)!;
        WritePictureSurface(first, destination, (from, to) =>
            PictureSurfaceOps.BlendTwo(from, other, to, firstX, firstY, destinationWidth, destinationHeight, x, y, level),
            sameIsStable: false);
        return null;
    }

    // The crossfade's: both sources from their corners, into the destination at a place of its own.
    private string? CrossfadePictures(int first, int second, int destination, int width, int height, int x, int y, int level)
    {
        if (!_pictures!.MmxBlends)
            return BlendPlainPictures(first, second, destination, 0, 0, width, height, x, y, width, height, level);
        return BlendSlotRefusal("GrtoT", destination, first, second)
               ?? BlendThree(first, second, destination, PictureEdges.Of(0, 0, width, height),
                             PictureEdges.Of(x, y, width, height), (from, two, to, cut) =>
                   PictureSurfaceOps.BlendTwoMmx(from, two, to, cut.FirstX, cut.FirstY, cut.SecondX, cut.SecondY, cut.Width,
                                                 cut.Height, cut.X, cut.Y, level), PictureEdges.Of(0, 0, width, height));
    }

    /// <summary>Op 0x34 (3.37C's 0x434040): <paramref name="level"/> of the first source added to the second, read at the
    /// destination's place.</summary>
    public string? AddPictures(int first, int second, int destination, int firstX, int firstY, int width, int height, int x,
                               int y, int destinationWidth, int destinationHeight, int level)
    {
        if (level is < 0 or > PictureSurfaceOps.FullLevel) return null;
        return BlendSlotRefusal("GrtoP", destination, first, second)
               ?? BlendThree(first, second, destination, PictureEdges.Of(firstX, firstY, width, height),
                             PictureEdges.Of(x, y, destinationWidth, destinationHeight), (from, two, to, cut) =>
                   PictureSurfaceOps.AddMmx(from, two, to, cut.FirstX, cut.FirstY, cut.SecondX, cut.SecondY, cut.Width,
                                            cut.Height, cut.X, cut.Y, level));
    }

    /// <summary>
    /// Op 0x2d (3.37C's 0x414050): the first source by an alpha mask in a file of its own over the second, read at the
    /// destination's place, into the destination, as a picture's own alpha is drawn (0x435f80). The mask is of the first
    /// surface's size. Native reads it before it asks the drawing object, so a mask it refuses leaves the destination
    /// unmarked, as here. <paramref name="box"/> is what AGE shows for a file that does not open.
    /// </summary>
    public string? BlendPicturesByMask(long maskResource, int first, int second, int destination, int firstX, int firstY,
                                       int width, int height, int x, int y, int destinationWidth, int destinationHeight,
                                       out AgeBoxMessage? box)
    {
        box = _res?.OpenFailure(maskResource);
        if (box != null) return null;
        if (_res?.ResolvePictureMask(maskResource) is not { } asset || Decode(asset, mask: true) is not { } mask)
            return "関数：ComEfCA エラー：不正なファイルです";
        (int W, int H) size = _slotDims.GetValueOrDefault(first);
        if ((mask.Width, mask.Height) != size)
            return $"関数：ComEfCA エラー：ファイルの縦または横のサイズが不正です X = {mask.Width} X2 = {size.W} "
                   + $"Y = {mask.Height} Y2 = {size.H}";
        State.MarkSurfaceContentWritten(destination);
        return BlendByPictureAlpha(mask, first, second, destination, PictureEdges.Of(firstX, firstY, width, height),
                                   PictureEdges.Of(x, y, destinationWidth, destinationHeight), PictureSurfaceOps.FullLevel,
                                   "GrtoA");
    }

    // A picture by its own alpha over the second one (3.37C's 0x435f80 and 0x433c00).
    private string? BlendByPictureAlpha(RgbaImage alpha, int first, int second, int destination, PictureEdges firstAt,
                                        PictureEdges at, int share, string worker = "GrtoAT")
        => BlendSlotRefusal(worker, destination, first, second)
           ?? BlendThree(first, second, destination, firstAt, at, (from, two, to, cut) =>
               PictureSurfaceOps.BlendByAlpha(alpha, from, two, to, cut.FirstX, cut.FirstY, cut.SecondX, cut.SecondY,
                                              cut.Width, cut.Height, cut.X, cut.Y, share));

    private readonly record struct BlendCut(int X, int Y, int Width, int Height, int FirstX, int FirstY, int SecondX,
                                            int SecondY);

    // 3.37C's blends of three surfaces: their rectangles are cut together (0x42d130), the destination's first, then the
    // first source's and the second's, and what is cut off one comes off the other two. The second is read at the
    // destination's place unless it has its own. Then the workers walk the destination's extent.
    private string? BlendThree(int first, int second, int destination, PictureEdges firstAt, PictureEdges at,
                               Action<RgbaImage, RgbaImage, RgbaImage, BlendCut> blend, PictureEdges? secondAt = null)
    {
        PictureEdges to = at, one = firstAt, two = secondAt ?? at, clip = BlendClip(destination);
        int left = Math.Max(0, clip.Left - to.Left), top = Math.Max(0, clip.Top - to.Top);
        (to, one, two) = (Cut(to, left, top, 0, 0), Cut(one, left, top, 0, 0), Cut(two, left, top, 0, 0));
        // The destination's right and lower edges are taken from the first source's extent.
        int right = Math.Max(0, to.Left + one.Width - clip.Right), bottom = Math.Max(0, to.Top + one.Height - clip.Bottom);
        (to, one, two) = (Cut(to, 0, 0, right, bottom), Cut(one, 0, 0, right, bottom), Cut(two, 0, 0, right, bottom));
        CutToSource(ref one, ref to, ref two, BlendClip(first));
        CutToSource(ref two, ref to, ref one, BlendClip(second));
        if (one.IsEmpty || to.IsEmpty) return null;
        if (!InsidePictureSurface(destination, to.Left, to.Top, to.Width, to.Height))
            return $"SURFACE = {destination}: ({to.Left},{to.Top})-({to.Right},{to.Bottom}) draws past its end, which AGE "
                   + "does not test and the port does not model";
        if ((ReadsOutside(first, one.Left, one.Top, to.Width, to.Height)
             ?? ReadsOutside(second, two.Left, two.Top, to.Width, to.Height)) is { } outside) return outside;
        var cut = new BlendCut(to.Left, to.Top, to.Width, to.Height, one.Left, one.Top, two.Left, two.Top);
        RgbaImage other = ReadSurfacePixels(second)!;
        WritePictureSurface(first, destination, (from, target) => blend(from, other, target, cut), sameIsStable: false);
        return null;

        static PictureEdges Cut(PictureEdges edges, int left, int top, int right, int bottom)
            => new(edges.Left + left, edges.Top + top, edges.Right - right, edges.Bottom - bottom);

        static void CutToSource(ref PictureEdges source, ref PictureEdges a, ref PictureEdges b, PictureEdges clip)
        {
            int left = Math.Max(0, clip.Left - source.Left), top = Math.Max(0, clip.Top - source.Top),
                right = Math.Max(0, source.Right - clip.Right), bottom = Math.Max(0, source.Bottom - clip.Bottom);
            source = Cut(source, left, top, right, bottom);
            a = Cut(a, left, top, right, bottom);
            b = Cut(b, left, top, right, bottom);
        }
    }

    /// <summary>Op 0x33 (3.37C's 0x42e5e0): a rectangle in grey, at the same place in both surfaces. Nothing is
    /// cut.</summary>
    public string? GreyPictureRect(int source, int destination, int x, int y, int width, int height)
    {
        if (BlendSlotRefusal("GrtoM", destination, source) is { } empty) return empty;
        if ((PlaceRefusal("GrtoM", "転送元", source, x, y, width, height)
             ?? PlaceRefusal("GrtoM", "転送先", destination, x, y, width, height)) is { } refusal) return refusal;
        if (width <= 0 || height <= 0) return null;
        WritePictureSurface(source, destination, (from, to) => PictureSurfaceOps.Grey(from, to, x, y, width, height),
                            sameIsStable: false);
        return null;
    }

    /// <summary>Op 0x32 (3.37C's 0x4344a0): a copy into a rectangle of another size whose pixels are averages. Nothing is
    /// cut, and the key colour is copied like any other.</summary>
    public string? ScalePictureRect(PictureCopy copy)
        => ReworkPictureRect("GrtoAL", copy, (from, to) =>
            PictureSurfaceOps.ScaleAveraged(from, to, copy.SourceX, copy.SourceY, copy.Width, copy.Height,
                                            copy.DestinationX, copy.DestinationY, copy.DestinationWidth,
                                            copy.DestinationHeight));

    /// <summary>Op 0x35 (3.37C's 0x434760): a copy in squares of <paramref name="dot"/> pixels, each of its first pixel's
    /// colour, over the destination's extent.</summary>
    public string? MosaicPictureRect(PictureCopy copy, int dot)
    {
        if (dot <= 0 && HoldsPictureSurface(copy.Source) && HoldsPictureSurface(copy.Destination)
            && copy.Source != copy.Destination)
            return $"関数：GrtoMZ エラー：dotの指定が不正ですdot = {dot}";   // native refuses 0 alone, and never ends below it
        return ReworkPictureRect("GrtoMZ", copy, (from, to) =>
            PictureSurfaceOps.Mosaic(from, to, copy.SourceX, copy.SourceY, copy.DestinationX, copy.DestinationY,
                                     copy.DestinationWidth, copy.DestinationHeight, dot),
            walksDestination: true);
    }

    /// <summary>Op 0x37 (3.09H's 0x437f10): a copy blurred along its rows, over the destination's extent, whose pixels are
    /// means of 2^<paramref name="shift"/> (<see cref="PictureSurfaceOps.BlurAcross"/>). Native refuses a shift of 0 alone.
    /// With one of 1 it never ends, and past 8 its sums do not fit: both draw nothing here.</summary>
    public string? BlurPictureRect(PictureCopy copy, int shift)
    {
        if (shift is < 2 or > 8 && HoldsPictureSurface(copy.Source) && HoldsPictureSurface(copy.Destination)
            && copy.Source != copy.Destination)
            return shift == 0
                ? "関数：GrtoMG エラー：dotの指定が不正ですdot = 0"
                : $"関数：GrtoMG dot = {shift}, which AGE does not test: with 1 it never ends, and the port draws nothing";
        return ReworkPictureRect("GrtoMG", copy, (from, to) =>
            PictureSurfaceOps.BlurAcross(from, to, copy.SourceX, copy.SourceY, copy.DestinationX, copy.DestinationY,
                                         copy.DestinationWidth, copy.DestinationHeight, shift),
            walksDestination: true);
    }

    /// <summary>
    /// Op 0x38 (3.21F's 0x43c050): a rectangle of the source turned anticlockwise by whole degrees about a pivot, which
    /// comes to lie at (<paramref name="x"/>, <paramref name="y"/>), cut to the destination's clip rectangle. Pixels of
    /// the default key colour stay out unless <paramref name="opaque"/>. Native does not test the source's rectangle.
    /// </summary>
    public string? RotatePictureRect(int source, int destination, int sourceX, int sourceY, int width, int height,
                                     int pivotX, int pivotY, int x, int y, int degrees, bool opaque)
    {
        if (BlendSlotRefusal("GrtoR", destination, source) is { } empty) return empty;
        if (width <= 0 || height <= 0) return null;
        if (ReadsOutside(source, sourceX, sourceY, width, height) is { } outside) return outside;
        var turn = new PictureTurn(degrees, pivotX, pivotY, x, y);
        (int Left, int Top, int Right, int Bottom) turned = turn.Bounds(sourceX, sourceY, width, height);
        (int W, int H) size = _slotDims[destination];
        PictureEdges to = Intersect(Intersect(new PictureEdges(turned.Left, turned.Top, turned.Right, turned.Bottom),
                                              BlendClip(destination)), new PictureEdges(0, 0, size.W, size.H));
        if (to.IsEmpty) return null;
        WritePictureSurface(source, destination, (from, target) =>
            PictureSurfaceOps.Rotate(from, target, turn, sourceX, sourceY, width, height, to.Left, to.Top, to.Width,
                                     to.Height, opaque), sameIsStable: false);
        return null;
    }

    private string? ReworkPictureRect(string worker, PictureCopy copy, Action<RgbaImage, RgbaImage> write,
                                      bool walksDestination = false)
    {
        if (BlendSlotRefusal(worker, copy.Destination, copy.Source) is { } empty) return empty;
        if (copy.Source == copy.Destination)
            return $"関数：{worker} エラー：転送先と転送元が同じですSURFACE = {copy.Source}";
        if ((PlaceRefusal(worker, "転送元", copy.Source, copy.SourceX, copy.SourceY, copy.Width, copy.Height)
             ?? PlaceRefusal(worker, "転送先", copy.Destination, copy.DestinationX, copy.DestinationY,
                             copy.DestinationWidth, copy.DestinationHeight)) is { } refusal) return refusal;
        if (copy.Width <= 0 || copy.Height <= 0 || copy.DestinationWidth <= 0 || copy.DestinationHeight <= 0) return null;
        if (walksDestination && ReadsOutside(copy.Source, copy.SourceX, copy.SourceY, copy.DestinationWidth,
                                             copy.DestinationHeight) is { } outside) return outside;
        WritePictureSurface(copy.Source, copy.Destination, write);
        return null;
    }

    // ---- refusals ----

    private string? BlendSlotRefusal(string worker, int destination, int first, int? second = null)
    {
        if (!HoldsPictureSurface(first)) return Empty("転送元", first);
        if (second is { } slot && !HoldsPictureSurface(slot)) return Empty("転送元", slot);
        return HoldsPictureSurface(destination) ? null : Empty("転送先", destination);

        string Empty(string role, int at) => $"関数：{worker} エラー：{role}の画像が読み込まれていませんSURFACE = {at}";
    }

    // 0.87D's rectangle test: left | top | size - right | size - bottom below 0.
    private string? BlendRectRefusal(string role, int slot, int x, int y, int width, int height)
        => PlaceRefusal("GrtoX", role, slot, x, y, width, height);

    private string? PlaceRefusal(string worker, string role, int slot, int x, int y, int width, int height)
    {
        (int W, int H) size = _slotDims[slot];
        int right = unchecked(x + width), bottom = unchecked(y + height);
        return (x | y | size.W - right | size.H - bottom) >= 0
            ? null
            : $"関数：{worker} エラー：{role}の座標が不正です({x},{y})-({right},{bottom})";
    }

    // Native tests no source for the extent it walks there.
    private string? ReadsOutside(int slot, int x, int y, int width, int height)
        => InsidePictureSurface(slot, x, y, width, height)
            ? null
            : $"SURFACE = {slot}: ({x},{y}) {width} x {height} reads past its end, which AGE does not test and the port "
              + "does not model";

    private static PictureEdges Intersect(PictureEdges edges, PictureEdges clip)
        => new(Math.Max(edges.Left, clip.Left), Math.Max(edges.Top, clip.Top), Math.Min(edges.Right, clip.Right),
               Math.Min(edges.Bottom, clip.Bottom));
}
