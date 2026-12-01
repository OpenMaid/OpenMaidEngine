namespace Ome.Engine.Sys4;

/// <summary>The containers AGE's movies come in. Himegari and Kamidori store MPEG program streams, under AGF and MPG
/// names; AGE 4.82J's 天冥のコンキスタ stores MP4 (H.264 with AAC) and ASF (LOGO.WMV, WMV2 with WMA v2)
/// (<c>docs/engine-re.md</c>, "The movies are H.264 and Windows Media").</summary>
public enum MovieContainer
{
    None,
    MpegProgramStream,
    Mp4,
    Asf,
}

/// <summary>Tells a movie's container by its first bytes, which still images under an AGF name never share.</summary>
public static class MovieContainers
{
    /// <summary>The bytes <see cref="Identify"/> needs: an ASF header object's GUID is 16.</summary>
    public const int SignatureLength = 16;

    private static ReadOnlySpan<byte> MpegPackStart => [0x00, 0x00, 0x01, 0xba];

    // An ISO base media file (MP4) starts with its file type box: a 4-byte size, then "ftyp".
    private static ReadOnlySpan<byte> FileTypeBox => "ftyp"u8;

    private static ReadOnlySpan<byte> AsfHeaderObject =>
        [0x30, 0x26, 0xb2, 0x75, 0x8e, 0x66, 0xcf, 0x11, 0xa6, 0xd9, 0x00, 0xaa, 0x00, 0x62, 0xce, 0x6c];

    /// <summary>The container whose signature <paramref name="head"/> starts with, or <see cref="MovieContainer.None"/>.
    /// </summary>
    public static MovieContainer Identify(ReadOnlySpan<byte> head)
    {
        if (head.StartsWith(MpegPackStart)) return MovieContainer.MpegProgramStream;
        if (head.Length >= 8 && head[4..8].SequenceEqual(FileTypeBox)) return MovieContainer.Mp4;
        if (head.StartsWith(AsfHeaderObject)) return MovieContainer.Asf;
        return MovieContainer.None;
    }
}
