using System.Buffers.Binary;
using Ome.Engine.Model;

namespace Ome.Engine.Sys4;

/// <summary>
/// Typed facade over the runtime SYS4 catalog. Graphics, voice, movie, SFX, and cursor operands use
/// universal packed ids; BGM uses direct names.
/// See docs/asset-resolution-re.md.
/// </summary>
public sealed class ResourceMap
{
    private readonly Sys4AssetCatalog _catalog;
    private readonly IAssetStore _store;
    private readonly bool _allowBmpAsAgf;
    private readonly Action<string>? _diagnostic;
    private readonly HashSet<string> _reportedDiagnostics = new(StringComparer.Ordinal);
    private readonly object _diagnosticLock = new();

    public ResourceMap(Sys4AssetCatalog catalog, IAssetStore? store = null,
                       Action<string>? diagnostic = null, bool allowBmpAsAgf = false)
    {
        _catalog = catalog;
        _store = store ?? new Sys4AssetStore(catalog, Paths.GameDir, Paths.GameDir);
        _diagnostic = diagnostic;
        _allowBmpAsAgf = allowBmpAsAgf;
    }

    public static ResourceMap Load(Action<string>? diagnostic = null)
        => new(Sys4AssetCatalog.Load(Paths.Sys4Ini, NewFiles.AppendCatalogs), diagnostic: diagnostic);

    /// <summary>Resolve a universal packed SYS4INI/AAI id to an AGF texture record.</summary>
    public AssetEntry? ResolveTexture(long resourceId)
        => ResolveTypedPacked(resourceId, "texture", "an AGF record",
            entry => entry.Name.EndsWith(".AGF", StringComparison.OrdinalIgnoreCase));

    /// <summary>Resolve a universal packed SYS4INI/AAI id to a voice audio record.</summary>
    public AssetEntry? ResolveVoice(long resourceId)
        => ResolveTypedPacked(resourceId, "voice", "an OGG/WAV record", IsAudio);

    /// <summary>Resolve a universal packed SYS4INI/AAI id to an AGF-, MPG-, MP4- or WMV-named movie record.
    /// ReadMovie validates the container's signature because still images also use AGF.</summary>
    public AssetEntry? ResolveMovie(long resourceId)
        => ResolveTypedPacked(resourceId, "movie", "an AGF/MPG/MP4/WMV record", IsMovie);

    /// <summary>Resolve a universal packed SYS4INI/AAI id to a Direct3D .X mesh record (AGE 4.38D, op 0x329).
    /// </summary>
    public AssetEntry? ResolveMesh(long resourceId)
        => ResolveTypedPacked(resourceId, "mesh", "an X record",
            entry => entry.Name.EndsWith(".X", StringComparison.OrdinalIgnoreCase));

    /// <summary>Resolve a universal packed SYS4INI/AAI id to a Visual Studio <c>.CMO</c> model record (AGE 4.82J, op
    /// 0x329: <c>gfx_mesh_load_cmo@0x4cdc80</c> loads only a name whose extension is <c>.CMO</c>, without case).
    /// </summary>
    public AssetEntry? ResolveModel(long resourceId)
        => ResolveTypedPacked(resourceId, "mesh", "a CMO record",
            entry => entry.Name.EndsWith(".CMO", StringComparison.OrdinalIgnoreCase));

    /// <summary>Read a <c>.CMO</c> record (<see cref="CmoModelDecoder"/>). Throws <see cref="CmoFormatException"/>
    /// where DirectX Tool Kit's <c>Model::CreateFromCMO</c> throws.</summary>
    public CmoModel DecodeModel(AssetEntry entry) => CmoModelDecoder.Decode(_store.ReadAll(entry), entry.Name);

    /// <summary>The catalog record a <c>.CMO</c> material's texture name opens, as <c>gfx_mesh_load_cmo@0x4cdc80</c>
    /// finds it: the name upper-cased, looked up without case over the base catalog and then the mounted appends
    /// (<c>asset_catalog_find_name@0x472f10</c>), a record whose id is above 0. Null for none, where native's model load
    /// fails (its effect factory then looks for a loose file of that name and throws).</summary>
    public AssetEntry? ResolveModelTexture(string textureName)
        => _catalog.ResolveMountedName(textureName.ToUpperInvariant()) is { IsPlaceholder: false, PackedId: > 0 } entry
            ? entry : null;

    /// <summary>Decode a texture a <c>.CMO</c> material names: a DDS (<see cref="DdsDecoder"/>), as the catalog's is.
    /// AGE 4.82J hands any other extension to WIC, which the port does not read. Throws
    /// <see cref="InvalidDataException"/> for a texture it cannot read.</summary>
    public RgbaImage DecodeModelTexture(AssetEntry entry)
    {
        if (!entry.Name.EndsWith(".DDS", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"{entry.Name}: a model texture the port reads is a DDS");
        return DdsDecoder.Decode(_store.ReadAll(entry), entry.Name);
    }

    /// <summary>AGE 4.60B's Live2D files: op 0x341's <c>.MOC</c>, op 0x345's <c>.PNG</c> and op 0x34e's <c>.MTN</c>, by
    /// <paramref name="extension"/>.</summary>
    public AssetEntry? ResolveLive2DFile(long resourceId, string extension)
        => ResolveTypedPacked(resourceId, "Live2D", $"a {extension} record",
            entry => entry.Name.EndsWith(extension, StringComparison.OrdinalIgnoreCase));

    /// <summary>Read a Live2D model record (<see cref="Moc.MocReader"/>). Throws <see cref="Moc.MocFormatException"/>
    /// for bytes that do not read to their end, where native's load fails.</summary>
    public Moc.MocModel DecodeLive2DModel(AssetEntry entry) => Moc.MocReader.Read(_store.ReadAll(entry), entry.Name);

    /// <summary>Decode a Live2D texture record: a PNG, which age_live2d_model_load_texture@0x478370 hands to D3DX (a
    /// picture load's AGF reader never sees it). Throws <see cref="InvalidDataException"/> for bytes that are no
    /// PNG.</summary>
    public RgbaImage DecodeLive2DTexture(AssetEntry entry)
    {
        byte[] bytes = _store.ReadAll(entry);
        if (!bytes.AsSpan().StartsWith(PngSignature))
            throw new InvalidDataException($"{entry.Name}: a Live2D texture the port reads is a PNG");
        return PngDecoder.Decode(bytes, entry.Name);
    }

    /// <summary>Read a Live2D motion record (<see cref="Moc.MtnReader"/>), which always reads.</summary>
    public Moc.MtnMotion DecodeLive2DMotion(AssetEntry entry) => Moc.MtnReader.Read(_store.ReadAll(entry));

    /// <summary>Read AGE 4.85Q's Live2D model record, a <c>.MOC3</c> (<see cref="Moc3.Moc3Reader"/>). Throws
    /// <see cref="Moc3.Moc3FormatException"/> for a file the reader refuses, where native's load fails.</summary>
    public Moc3.Moc3Model DecodeLive2DCubism3Model(AssetEntry entry)
        => Moc3.Moc3Reader.Read(_store.ReadAll(entry), entry.Name);

    /// <summary>Read AGE 4.85Q's Live2D motion record, a motion3 JSON (<see cref="Moc3.Motion3Reader"/>). Throws
    /// <see cref="Moc3.Motion3FormatException"/> for one that does not parse.</summary>
    public Moc3.Motion3 DecodeLive2DCubism3Motion(AssetEntry entry)
        => Moc3.Motion3Reader.Read(_store.ReadAll(entry), entry.Name);

    /// <summary>Decode a Direct3D .X record (<see cref="XMeshDecoder"/>). Throws <see cref="XMeshFormatException"/> for
    /// bytes that are no text .X file, as D3DX's load fails for a file it cannot read.</summary>
    public XMesh DecodeMesh(AssetEntry entry) => XMeshDecoder.Decode(_store.ReadAll(entry), entry.Name);

    /// <summary>A Direct3D .X record's bytes, for <see cref="XMeshDecoder"/>.</summary>
    public byte[] ReadMesh(AssetEntry entry) => _store.ReadAll(entry);

    /// <summary>The catalog record an <c>.X</c> material's <c>TextureFilename</c> opens in AGE 4.43B: the name with
    /// <c>.AGF</c> for a <c>.BMP</c> extension, looked up without case over the base catalog and the mounted appends
    /// (docs/superpowers/specs/2026-12-03-koukaku-models-design.md §2.3). A name with a folder finds no record, as the
    /// catalog's names have none. Null for none.</summary>
    public AssetEntry? ResolveMeshTexture(string textureName)
    {
        string name = textureName;
        if (name.EndsWith(".BMP", StringComparison.OrdinalIgnoreCase)) name = name[..^4] + ".AGF";
        return _catalog.ResolveMountedName(name.ToUpperInvariant()) is { IsPlaceholder: false, PackedId: > 0 } entry
            ? entry : null;
    }

    /// <summary>Decode a texture <see cref="ResolveMeshTexture"/> found, as <c>mesh_texture_load_agf@0x475540</c> reads
    /// it: a BMP, or an AGF of type 1 or 2 whose alpha part is not read. Direct3D makes it <c>X8R8G8B8</c>, so every
    /// texel's alpha is 1. Throws <see cref="InvalidDataException"/> for one it cannot read.</summary>
    public RgbaImage DecodeMeshTexture(AssetEntry entry)
    {
        byte[] bytes = _store.ReadAll(entry);
        RgbaImage image = bytes.AsSpan().StartsWith("BM"u8)
            ? BmpDecoder.Decode(bytes, entry.Name)
            : AgfDecoder.Decode(bytes, entry.Name);
        byte[] pixels = image.Pixels.ToArray();
        for (int at = 3; at < pixels.Length; at += 4) pixels[at] = 255;
        return new RgbaImage(image.Width, image.Height, pixels);
    }

    /// <summary>The name of the record a packed id selects, for an error that names the file; null when it selects
    /// none.</summary>
    public string? RecordName(long resourceId) => _catalog.ResolvePacked(resourceId)?.Name;

    /// <summary>
    /// Why AGE's picture load (ops 0x1f9 and 0x249) fails for a packed id, in AGE's words; null when it reads the
    /// record. First the opener's box (<see cref="Sys4AssetCatalog.OpenFailure"/>), thrown before the slot is touched.
    /// Then gfx_surface_decode_and_create@0x474e90's header test, on any record whatever its name: one starting
    /// 「BM」 goes to the BMP reader, which refuses a depth other than 1, 4, 8, 24 or 32 bits; any other must hold the
    /// AGF type 1 or 2 at +4 and 0 at +8 (the 「ACGF」 tag is not read). Refused, the load releases the slot's texture,
    /// writes resource id -1 into its record, and throws 「画像ファイル name の読み込みに失敗しました」 with flags
    /// 0x10007. A file shorter than the header AGE reads is refused here: AGE would test stale heap bytes. A record that
    /// passes and the port cannot decode (a BMP without the BMP option, a damaged section) is no failure here, as AGE
    /// would draw it. Nor is a PNG: the store serves one only for a language package's picture (localization spec §12),
    /// which stands for a record AGE reads as it ships.
    /// </summary>
    public PictureLoadFailure? CheckPictureLoad(long resourceId)
    {
        if (_catalog.OpenFailure(resourceId) is { } refused) return new PictureLoadFailure(refused, Opened: false);
        if (_catalog.ResolvePacked(resourceId) is not { IsPlaceholder: false } entry) return null;
        Span<byte> header = stackalloc byte[BmpHeaderBytes];
        int read;
        try
        {
            using Stream stream = _store.Open(entry);
            read = stream.ReadAtLeast(header, header.Length, throwOnEndOfStream: false);
        }
        catch (IOException)
        {
            return null;   // a file the store cannot read: the port cannot say what AGE's open would report
        }
        header = header[..read];
        if (header.StartsWith(PngSignature)) return null;
        bool accepted = header.Length >= 2 && header[0] == (byte)'B' && header[1] == (byte)'M'
            ? header.Length >= BmpHeaderBytes
              && BinaryPrimitives.ReadUInt16LittleEndian(header[BmpBitCountOffset..]) is 1 or 4 or 8 or 24 or 32
            : header.Length >= AgfHeaderBytes
              && BinaryPrimitives.ReadInt32LittleEndian(header[4..]) is 1 or 2
              && BinaryPrimitives.ReadInt32LittleEndian(header[8..]) == 0;
        return accepted ? null
            : new PictureLoadFailure(AgeBoxMessage.Keyed(AgeBoxText.PictureLoadFailed, entry.Name), Opened: true);
    }

    // The bytes the header test reads: a BMP's file and information headers (14 + 40), whose bit count is at 28, and
    // the AGF fields it tests, its type at 4 and the zero at 8.
    private const int BmpHeaderBytes = 54;
    private const int BmpBitCountOffset = 28;
    private const int AgfHeaderBytes = 12;
    private static ReadOnlySpan<byte> PngSignature => [0x89, (byte)'P', (byte)'N', (byte)'G', 0x0d, 0x0a, 0x1a, 0x0a];

    /// <summary>Decode an AGF directly from loose-first VFS bytes, or the PNG a language package supplied for it
    /// (localization spec §12).</summary>
    public RgbaImage DecodeTexture(AssetEntry entry)
    {
        (byte[] bytes, bool png) = _store.ReadImage(entry);
        return png ? PngDecoder.Decode(bytes, entry.Name) : AgfDecoder.Decode(bytes, entry.Name, _allowBmpAsAgf);
    }

    /// <summary>The box AGE shows when the record a packed id selects does not open
    /// (<see cref="Sys4AssetCatalog.OpenFailure"/>), null when it opens.</summary>
    public AgeBoxMessage? OpenFailure(long resourceId) => _catalog.OpenFailure(resourceId);

    /// <summary>The record of an alpha mask (op 0x2d). Native reads any record whatever its name.</summary>
    public AssetEntry? ResolvePictureMask(long resourceId)
        => ResolveTypedPacked(resourceId, "picture mask", "an ACIF mask", _ => true);

    public RgbaImage DecodePictureMask(AssetEntry entry) => AgfDecoder.DecodeMask(_store.ReadAll(entry), entry.Name);

    /// <summary>Resolve a native packed raw id to one of AGE's Windows cursor resources.</summary>
    public AssetEntry? ResolveCursor(long resourceId)
        => ResolveTypedPacked(resourceId, "cursor", "a CUR record",
            entry => entry.Name.EndsWith(".CUR", StringComparison.OrdinalIgnoreCase));

    public CursorImage DecodeCursor(AssetEntry entry)
    {
        if (!entry.Name.EndsWith(".CUR", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"not a CUR asset: {entry.Name}");
        return CurDecoder.Decode(_store.ReadAll(entry), entry.Name);
    }

    public AssetEntry? ResolveName(string name) => _catalog.ResolveName(name);

    /// <summary>
    /// Resolve a BGM id to its catalog entry. BGM is addressed by DIRECT LITERAL NAME (BGM{id:D3}.OGG), NOT the
    /// universal packed resource table used by voices/textures. Confirmed by ear (play-bgm 5->BGM005, 8->BGM008)
    /// and by the play-bgm 0x23->BGM035 case: BGM035 is a real standalone track (the BGM set skips 030-034),
    /// which the manifest mis-resolved to a graphics entry. See docs/asset-resolution-re.md.
    /// </summary>
    public AssetEntry? ResolveBgm(long id)
    {
        var name = $"BGM{id:D3}.OGG";
        var entry = _catalog.ResolveName(name);
        return entry is { IsPlaceholder: false } && IsAudio(entry) ? entry : null;
    }

    /// <summary>Resolve opcode 0xb4's universal packed SYS4INI/AAI id to an audio entry.</summary>
    public AssetEntry? ResolveSoundEffect(long packedRawId)
        => ResolveTypedPacked(packedRawId, "sound effect", "an OGG/WAV/XWM record", IsAudio);

    /// <summary>A BGM file by its packed resource id: an entry of the catalog's BGM track list or of a sound list (AGE
    /// 4.72's music route, xa2_bgm_route_play@0x4eabb0).</summary>
    public AssetEntry? ResolveBgmFile(long packedRawId)
        => ResolveTypedPacked(packedRawId, "BGM", "an OGG/WAV/XWM record", IsAudio);

    /// <summary>The catalog's BGM files by track (<see cref="Sys4AssetCatalog.BgmTrackFiles"/>).</summary>
    public IReadOnlyList<int> BgmTrackFiles => _catalog.BgmTrackFiles;

    /// <summary>Read a catalog-resolved OGG/WAV/XWM payload through the loose-first ALF/AAI byte store.</summary>
    public AudioPayload ReadAudio(AssetEntry entry)
    {
        if (entry.IsPlaceholder || !IsAudio(entry))
            throw new InvalidDataException($"not an OGG/WAV/XWM asset: {entry.Name}");
        return new AudioPayload(entry.Name, _store.ReadAll(entry));
    }

    /// <summary>What tells the payload <see cref="ReadAudio"/> would return now from every other read's, read or not:
    /// the record's name, which the payload carries, with the version of its bytes
    /// (<see cref="IAssetStore.Version"/>). Null where the store cannot tell, and for a record
    /// <see cref="ReadAudio"/> refuses.</summary>
    public string? AudioVersion(AssetEntry entry)
        => entry.IsPlaceholder || !IsAudio(entry) || _store.Version(entry) is not { } version
            ? null
            : $"{entry.Name}|{version}";

    /// <summary>Read a catalog-resolved movie through the same loose-first VFS as scripts, graphics, and audio.
    /// AGE games store MPEG program streams under .AGF and .MPG basenames, and AGE 4.82J MP4 and ASF under .MP4 and
    /// .WMV; the container's signature (<see cref="MovieContainers"/>) remains the authoritative payload check.
    /// </summary>
    /// <param name="byName">See <see cref="IAssetStore.ReadByName"/>.</param>
    public MoviePayload ReadMovie(AssetEntry entry, bool byName = false)
    {
        if (entry.IsPlaceholder)
            throw new InvalidDataException($"placeholder movie asset: {entry.Name}");
        byte[] bytes = byName ? _store.ReadByName(entry) : _store.ReadAll(entry);
        if (MovieContainers.Identify(bytes) == MovieContainer.None)
            throw new InvalidDataException($"not an MPEG program stream, MP4 or ASF movie: {entry.Name}");
        return new MoviePayload(entry.Name, bytes);
    }

    // AGE 4.72's .XWM files are xWMA (its voices and some BGM tracks).
    private static bool IsAudio(AssetEntry entry)
        => entry.Name.EndsWith(".OGG", StringComparison.OrdinalIgnoreCase)
        || entry.Name.EndsWith(".WAV", StringComparison.OrdinalIgnoreCase)
        || entry.Name.EndsWith(".XWM", StringComparison.OrdinalIgnoreCase);

    // AGE 4.82J's movies are .MP4 and .WMV (docs/engine-re.md, "The movies are H.264 and Windows Media").
    private static bool IsMovie(AssetEntry entry)
        => entry.Name.EndsWith(".AGF", StringComparison.OrdinalIgnoreCase)
        || entry.Name.EndsWith(".MPG", StringComparison.OrdinalIgnoreCase)
        || entry.Name.EndsWith(".MP4", StringComparison.OrdinalIgnoreCase)
        || entry.Name.EndsWith(".WMV", StringComparison.OrdinalIgnoreCase);

    private AssetEntry? ResolveTypedPacked(long resourceId, string kind, string expected,
                                            Func<AssetEntry, bool> matches)
    {
        AssetEntry? entry = _catalog.ResolvePacked(resourceId);
        if (entry == null)
        {
            ReportOnce($"[asset-resolution] {kind} resource {FormatResourceId(resourceId)} " +
                       "does not select a mounted SYS4INI/AAI record");
            return null;
        }
        if (entry.IsPlaceholder)
        {
            ReportOnce($"[asset-resolution] {kind} resource {FormatResourceId(resourceId)} " +
                       "selects a placeholder catalog record");
            return null;
        }
        if (!matches(entry))
        {
            ReportOnce($"[asset-resolution] {kind} resource {FormatResourceId(resourceId)} " +
                       $"selects {entry.Name}, expected {expected}");
            return null;
        }
        return entry;
    }

    private void ReportOnce(string message)
    {
        if (_diagnostic == null) return;
        bool report;
        lock (_diagnosticLock)
            report = _reportedDiagnostics.Add(message);
        if (report) _diagnostic(message);
    }

    private static string FormatResourceId(long resourceId)
        => resourceId < 0 ? resourceId.ToString() : $"0x{resourceId:x}";
}

public sealed record AudioPayload(string Name, byte[] Bytes);
public sealed record MoviePayload(string Name, byte[] Bytes);

/// <summary>A picture load AGE refuses (<see cref="ResourceMap.CheckPictureLoad"/>): the box it throws, and whether it
/// had opened the record, so that the load released the slot's texture and wrote resource id -1 into its record.
/// </summary>
public sealed record PictureLoadFailure(AgeBoxMessage Box, bool Opened);
