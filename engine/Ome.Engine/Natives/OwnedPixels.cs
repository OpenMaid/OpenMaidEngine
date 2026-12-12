using System.Runtime.CompilerServices;
using Ome.Engine.Model;

namespace Ome.Engine.Natives;

/// <summary>
/// The images whose pixel arrays the graphics native gives back to the pool (<see cref="PixelArrayPool"/>; memory check
/// notes §2.9), and when. An image is owned while its array can be reached only through its one holder in the engine
/// (a surface's slot, a movie playback's newest frame) and through the frame descriptions it was lowered into. When
/// that holder lets it go, nothing can read the array once those descriptions are no longer drawn, and it goes back to
/// the pool for a later image.
/// </summary>
/// <remarks>
/// <para>The rule each owner follows: an image becomes owned where it is made (<see cref="New"/>,
/// <see cref="CopyOf"/>) or handed over by a maker that keeps no hold on it (<see cref="Own"/>). Whoever gives the
/// image to anything that may keep it, other than the frame being lowered, says so (<see cref="Keep"/>), and the image
/// is the collector's from then on. The holder that drops it says <see cref="LetGo"/>. A missing <see cref="Keep"/>
/// would be a read of an array already used again; a missing <see cref="LetGo"/> only costs the reuse.</para>
/// <para>No array goes back inside an op. One let go waits for the start of the next lowering, so the op that dropped
/// the image may still read it; one that a frame description holds waits for the lowering after next, which is when
/// the description is used again (<see cref="Graphics.LowerFrame"/>: a description is valid until the call after
/// next, and the front end has drawn it by then; InputAndWaits.Turns.cs).</para>
/// <para>An owned image is never written once it has been handed to a frame, so the image is its contents' identity
/// for a renderer (<c>FrameImageSource</c>): only the array is used again, under a new image.</para>
/// <para>Engine thread only. Images are held weakly: one that is dropped without a word is the collector's.</para>
/// </remarks>
internal sealed class OwnedPixels(PixelArrayPool pool)
{
    private sealed class Hold
    {
        public long LastLowering;   // the last lowering whose description holds the image; 0 when none does
    }

    private readonly ConditionalWeakTable<RgbaImage, Hold> _owned = new();
    private readonly List<(byte[] Pixels, long Due)> _letGo = new();   // oldest first
    private long _letGoBytes;
    private long _lowering;   // the lowerings begun

    public PixelArrayPool Pool { get; } = pool ?? throw new ArgumentNullException(nameof(pool));

    /// <summary>A blank image, owned.</summary>
    public RgbaImage New(int width, int height)
    {
        var image = new RgbaImage(width, height, Pool.Rent(checked(width * height * 4)));
        Own(image);
        return image;
    }

    /// <summary>A copy of <paramref name="image"/>, owned.</summary>
    public RgbaImage CopyOf(RgbaImage image)
    {
        byte[] pixels = Pool.Rent(image.Pixels.Length, cleared: false);
        image.Pixels.CopyTo(pixels.AsSpan());
        var copy = new RgbaImage(image.Width, image.Height, pixels);
        Own(copy);
        return copy;
    }

    /// <summary>An image for the frame being lowered alone, with every byte still to be written: its array goes back
    /// when that frame's description is used again.</summary>
    public RgbaImage NewForFrame(int width, int height)
    {
        byte[] pixels = Pool.Rent(checked(width * height * 4), cleared: false);
        Wait(pixels, _lowering + 2);
        return new RgbaImage(width, height, pixels);
    }

    /// <summary><paramref name="image"/> was made for its new holder, and its maker keeps no hold on it. Nothing
    /// changes for one already owned. An image too small for the pool is not followed.</summary>
    public void Own(RgbaImage image)
    {
        if (image.Pixels.Length >= PixelArrayPool.MinimumLength) _owned.TryAdd(image, new Hold());
    }

    public bool Owns(RgbaImage image) => _owned.TryGetValue(image, out _);

    /// <summary>Something that may keep <paramref name="image"/> has it (a transition, a caller outside the graphics
    /// native): its array is never given back.</summary>
    public void Keep(RgbaImage image) => _owned.Remove(image);

    /// <summary>The frame description being lowered holds <paramref name="image"/>.</summary>
    public void InFrame(RgbaImage image)
    {
        if (_owned.TryGetValue(image, out Hold? hold)) hold.LastLowering = _lowering;
    }

    /// <summary>The image's holder dropped it. When it is owned, its array goes back at the start of the next lowering,
    /// or of the lowering after the next one that follows the last frame it was in.</summary>
    public void LetGo(RgbaImage image)
    {
        if (!_owned.TryGetValue(image, out Hold? hold)) return;
        _owned.Remove(image);
        // One no description holds has no reader but the op that dropped it.
        long due = hold.LastLowering == 0 ? _lowering + 1 : Math.Max(hold.LastLowering + 2, _lowering + 1);
        Wait(image.Pixels, due);
    }

    // An array waits for its lowering. A run that lowers no frame (a VM run without a front end) would keep every
    // array it let go, so past the pool's capacity the oldest go to the collector instead.
    private void Wait(byte[] pixels, long due)
    {
        if (pixels.Length < PixelArrayPool.MinimumLength) return;
        _letGo.Add((pixels, due));
        _letGoBytes += pixels.Length;
        int drop = 0;
        while (_letGoBytes > Pool.CapacityBytes && drop < _letGo.Count) _letGoBytes -= _letGo[drop++].Pixels.Length;
        if (drop > 0) _letGo.RemoveRange(0, drop);
    }

    /// <summary>A lowering begins: the arrays whose last readers are done go back to the pool.</summary>
    public void BeginLowering()
    {
        _lowering++;
        int kept = 0;
        for (int index = 0; index < _letGo.Count; index++)
        {
            (byte[] pixels, long due) = _letGo[index];
            if (due <= _lowering)
            {
                _letGoBytes -= pixels.Length;
                Pool.Return(pixels);
            }
            else _letGo[kept++] = _letGo[index];
        }
        _letGo.RemoveRange(kept, _letGo.Count - kept);
    }

    /// <summary>The arrays let go that wait for a lowering.</summary>
    public int Waiting => _letGo.Count;
}
