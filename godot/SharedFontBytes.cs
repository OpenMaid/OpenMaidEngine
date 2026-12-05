using System;
using Godot;

/// <summary>
/// A font file's bytes held once in Godot, for every <see cref="FontFile"/> made from them (memory check notes §2.3).
/// A FontFile keeps the array it is given and draws from it in place. A <c>byte[]</c> set from C# is copied into a new
/// array each time, so a file given to several fonts that way is held once for each of them. These bytes are passed
/// as a Variant instead, which Godot shares. No managed copy is kept.
/// </summary>
internal sealed class SharedFontBytes : IDisposable
{
    private Variant _bytes;

    private SharedFontBytes(Variant bytes) => _bytes = bytes;

    /// <summary>The bytes of <paramref name="data"/>, copied into Godot once.</summary>
    public static SharedFontBytes From(byte[] data)
    {
        using var holder = new FontFile { Data = data };
        return new SharedFontBytes(holder.Get(FontFile.PropertyName.Data));
    }

    /// <summary>The faces the file holds: a collection (.ttc) holds several, a font file one, anything else none.
    /// </summary>
    public long FaceCount()
    {
        using var probe = new FontFile();
        SetOn(probe);
        return probe.GetFaceCount();
    }

    /// <summary>Gives <paramref name="font"/> these bytes as its data, as setting <see cref="FontFile.Data"/> does.
    /// </summary>
    public void SetOn(FontFile font) => font.Set(FontFile.PropertyName.Data, _bytes);

    /// <summary>A managed copy of the bytes, for a reader that parses them; the caller drops it.</summary>
    public byte[] ToArray() => _bytes.AsByteArray();

    public void Dispose() => _bytes.Dispose();
}
