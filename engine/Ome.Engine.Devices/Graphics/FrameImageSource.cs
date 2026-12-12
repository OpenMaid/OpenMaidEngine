using Ome.Engine.Model;

namespace Ome.Engine.Devices;

/// <summary>
/// The image a renderer made something from (an uploaded texture, a prepared copy of the pixels), so that it can tell
/// whether a frame item still names that image or another.
/// </summary>
/// <remarks>
/// <para>The identity is the <see cref="RgbaImage"/> object, never its <see cref="RgbaImage.Pixels"/> array. An image a
/// frame, a capture or a transition holds does not change, and new contents are a new image; the array under it says
/// nothing, since the engine uses a large pixel array again for a later image once nothing can read the earlier one
/// (<see cref="PixelArrayPool"/>).</para>
/// <para>The image is held weakly, so a renderer's cache does not keep one the engine has let go. One that was
/// collected is no image a frame can name, so <see cref="Is"/> is false for every image then.</para>
/// </remarks>
public readonly struct FrameImageSource
{
    private readonly WeakReference<RgbaImage>? _image;

    public FrameImageSource(RgbaImage image)
    {
        ArgumentNullException.ThrowIfNull(image);
        _image = new WeakReference<RgbaImage>(image);
    }

    /// <summary>Whether <paramref name="image"/> is the very image this was made from. False for another image with
    /// the same size and the same array, and for the default value.</summary>
    public bool Is(RgbaImage image)
        => _image != null && _image.TryGetTarget(out RgbaImage? source) && ReferenceEquals(source, image);
}
