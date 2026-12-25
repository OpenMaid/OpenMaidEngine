using System.Globalization;
using System.Text;

namespace Ome.Engine.Sys4;

/// <summary>
/// The audio tracks of a compact disc's image: a <c>.ccd</c> control file with its <c>.img</c>, or a <c>.cue</c> sheet
/// with one <c>.bin</c> (SYS3 design §5.5). Only the sheet is read when the image is opened, and a track's sectors when
/// it is asked for. An audio sector is 2,352 bytes of 44.1 kHz stereo samples, 16-bit and little-endian.
/// <para>A track runs from its start (index 1) to the start of the next one, with the pause between them, and the last
/// one to the disc's end. That is what a player hears that plays "from track n to track n + 1", as AGE 0.87D asks
/// Windows to (<c>cd_play_track@0x41d960</c>).</para>
/// </summary>
public sealed class DiscImage
{
    /// <summary>The bytes of a raw sector, and of a second's seventy-fifth of samples.</summary>
    public const int SectorBytes = 2352;

    private const int SectorsPerSecond = 75;

    /// <summary>An audio track: its number on the disc, its bytes in the image, and the silence a sheet puts after them
    /// without storing it (a <c>.cue</c>'s <c>POSTGAP</c>, and the next track's <c>PREGAP</c>).</summary>
    public sealed record Track(int Number, long Offset, int Bytes, int SilentBytes = 0);

    private readonly Track[] _tracks;

    private DiscImage(string sheetPath, string imagePath, Track[] tracks)
    {
        SheetPath = sheetPath;
        ImagePath = imagePath;
        _tracks = tracks;
    }

    public string SheetPath { get; }
    public string ImagePath { get; }

    /// <summary>The audio tracks, by number. A data track is not among them.</summary>
    public IReadOnlyList<Track> AudioTracks => _tracks;

    public Track? AudioTrack(long number) => Array.Find(_tracks, track => track.Number == number);

    /// <summary>The disc images whose sheet lies in <paramref name="directory"/>: the <c>.ccd</c> files, then the
    /// <c>.cue</c> files, each by name.</summary>
    public static IEnumerable<string> SheetsIn(string directory)
        => InstallFileNames.Enumerate(directory, "*.ccd").Concat(InstallFileNames.Enumerate(directory, "*.cue"));

    /// <summary>Read a sheet. One this cannot use is refused with an <see cref="InvalidDataException"/> that says why.</summary>
    public static DiscImage Open(string sheetPath)
    {
        string directory = Path.GetDirectoryName(Path.GetFullPath(sheetPath))!;
        string[] lines = SheetLines(sheetPath);
        return sheetPath.EndsWith(".cue", StringComparison.OrdinalIgnoreCase)
            ? OpenCue(sheetPath, directory, lines)
            : OpenCcd(sheetPath, directory, lines);
    }

    /// <summary>A track's samples, the silence after them too.</summary>
    public byte[] Read(Track track)
    {
        var samples = new byte[track.Bytes + track.SilentBytes];
        // Shared for writing too: a program that has the image mounted may hold it that way.
        using var image = new FileStream(ImagePath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite, bufferSize: 0);
        image.Position = track.Offset;
        image.ReadExactly(samples, 0, track.Bytes);
        return samples;
    }

    // ---- CloneCD's control file ----

    // An INI file with a section per entry of the disc's table of contents. Point 1 to 99 is a track, whose PLBA is its
    // index 1, and 0xa2 the session's lead-out. Bit 2 of a track's control says data. The image holds every sector from
    // address 0 on. Of a disc with several sessions, the first is read: it is the one an audio player plays.
    private static DiscImage OpenCcd(string sheetPath, string directory, string[] lines)
    {
        string name = Path.GetFileName(sheetPath);
        string imageName = Path.GetFileNameWithoutExtension(sheetPath) + ".img";
        string imagePath = InstallFileNames.Find(directory, imageName)
                           ?? throw new InvalidDataException($"{name}: {imageName} is not beside it");
        var starts = new List<TrackStart>();
        long? leadOut = null;
        foreach (Dictionary<string, string> entry in EntrySections(lines))
        {
            if (Number(name, entry, "Session") != 1) continue;
            long point = Number(name, entry, "Point");
            if (point == 0xa2) leadOut = Number(name, entry, "PLBA") * SectorBytes;
            if (point is < 1 or > 99) continue;
            starts.Add(new TrackStart((int)point, Audio: (Number(name, entry, "Control") & 4) == 0,
                                      Number(name, entry, "PLBA") * SectorBytes));
        }
        return Build(sheetPath, imagePath, starts,
                     leadOut ?? throw new InvalidDataException($"{name}: its table of contents has no lead-out"));
    }

    private static IEnumerable<Dictionary<string, string>> EntrySections(string[] lines)
    {
        Dictionary<string, string>? entry = null;
        foreach (string line in lines)
        {
            if (line.StartsWith('['))
            {
                if (entry != null) yield return entry;
                entry = line.StartsWith("[Entry ", StringComparison.OrdinalIgnoreCase)
                    ? new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase) : null;
            }
            else if (entry != null && line.IndexOf('=') is var equals and > 0)
                entry[line[..equals].Trim()] = line[(equals + 1)..].Trim();
        }
        if (entry != null) yield return entry;
    }

    private static long Number(string sheet, Dictionary<string, string> entry, string key)
    {
        string text = entry.GetValueOrDefault(key, "");
        bool read = text.StartsWith("0x", StringComparison.OrdinalIgnoreCase)
            ? int.TryParse(text.AsSpan(2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture, out int value)
            : int.TryParse(text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out value);
        return read ? value : throw new InvalidDataException($"{sheet}: an entry's {key} is not a number (\"{text}\")");
    }

    // ---- a cue sheet ----

    // Times count sectors from the file's start. A data track may keep fewer bytes of each sector than an audio track,
    // from its first index on, so a position in the file adds up over the tracks before it.
    private static DiscImage OpenCue(string sheetPath, string directory, string[] lines)
    {
        string name = Path.GetFileName(sheetPath);
        string? imagePath = null;
        var starts = new List<TrackStart>();
        int number = 0, sectorBytes = 0, lastSectorBytes = 0;
        bool audio = false, placed = true;
        long lastFrame = 0, position = 0, silence = 0;
        foreach (string line in lines)
        {
            string[] words = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length < 2) continue;
            switch (words[0].ToUpperInvariant())
            {
                case "FILE":
                    if (imagePath != null)
                        throw new InvalidDataException($"{name}: it names more than one file; a sheet with one .bin is read");
                    if (!words[^1].Equals("BINARY", StringComparison.OrdinalIgnoreCase))
                        throw new InvalidDataException($"{name}: its file is of type {words[^1]}, not BINARY");
                    string imageName = FileName(line);
                    imagePath = InstallFileNames.Find(directory, imageName)
                                ?? throw new InvalidDataException($"{name}: {imageName} is not beside it");
                    break;
                case "TRACK":
                    if (!placed) throw new InvalidDataException($"{name}: track {number} has no INDEX 01");
                    if (imagePath == null || words.Length < 3
                        || !int.TryParse(words[1], NumberStyles.None, CultureInfo.InvariantCulture, out number))
                        throw new InvalidDataException($"{name}: a line cannot be read: {line}");
                    sectorBytes = CueSectorBytes(name, words[2]);
                    audio = words[2].Equals("AUDIO", StringComparison.OrdinalIgnoreCase);
                    placed = false;
                    break;
                case "PREGAP" or "POSTGAP":
                    silence += Frames(name, line, words[1]) * SectorBytes;
                    break;
                case "INDEX" when words.Length >= 3 && words[1] is "00" or "01":
                    if (sectorBytes == 0) throw new InvalidDataException($"{name}: a line cannot be read: {line}");
                    long frame = Frames(name, line, words[2]);
                    // The sectors up to a track's first index are the track before's.
                    position += (frame - lastFrame) * (lastSectorBytes == 0 ? sectorBytes : lastSectorBytes);
                    lastFrame = frame;
                    lastSectorBytes = sectorBytes;
                    if (words[1] == "00") break;
                    starts.Add(new TrackStart(number, audio, position, silence));
                    silence = 0;
                    placed = true;
                    break;
            }
        }
        if (imagePath == null) throw new InvalidDataException($"{name}: it names no file");
        if (!placed) throw new InvalidDataException($"{name}: track {number} has no INDEX 01");
        long length = new FileInfo(imagePath).Length;
        return Build(sheetPath, imagePath, starts, length - length % 4, silence);
    }

    // The name between the quotes, or the words between FILE and the type; of a path, the file's own name.
    private static string FileName(string line)
    {
        int open = line.IndexOf('"'), close = line.LastIndexOf('"');
        string path = close > open ? line[(open + 1)..close] : line[4..line.TrimEnd().LastIndexOfAny([' ', '\t'])].Trim();
        return path[(path.LastIndexOfAny(['/', '\\']) + 1)..];
    }

    private static int CueSectorBytes(string sheet, string mode) => mode.ToUpperInvariant() switch
    {
        "AUDIO" or "MODE1/2352" or "MODE2/2352" or "CDI/2352" => SectorBytes,
        "MODE1/2048" or "MODE2/2048" => 2048,
        "MODE2/2324" => 2324,
        "MODE2/2336" or "CDI/2336" => 2336,
        _ => throw new InvalidDataException($"{sheet}: a track of mode {mode} is not read"),
    };

    // mm:ss:ff, a sector being a seventy-fifth of a second.
    private static long Frames(string sheet, string line, string time)
    {
        string[] parts = time.Split(':');
        var values = new int[3];
        if (parts.Length != 3 || !parts.Select((part, k) => int.TryParse(part, NumberStyles.None,
                                                                         CultureInfo.InvariantCulture, out values[k])).All(read => read))
            throw new InvalidDataException($"{sheet}: a line cannot be read: {line}");
        return ((long)values[0] * 60 + values[1]) * SectorsPerSecond + values[2];
    }

    // ---- both ----

    /// <summary>Where a track starts in the image, and the silence before it that the image leaves out.</summary>
    private readonly record struct TrackStart(int Number, bool Audio, long Offset, long SilenceBefore = 0);

    private static DiscImage Build(string sheetPath, string imagePath, List<TrackStart> starts, long end,
                                   long silenceAtEnd = 0)
    {
        string name = Path.GetFileName(sheetPath);
        long image = new FileInfo(imagePath).Length;
        if (end > image)
            throw new InvalidDataException($"{name}: {Path.GetFileName(imagePath)} is cut short: it holds {image} bytes of {end}");
        starts.Sort((one, other) => one.Number.CompareTo(other.Number));
        var tracks = new List<Track>();
        for (int k = 0; k < starts.Count; k++)
        {
            bool last = k + 1 == starts.Count;
            long bytes = (last ? end : starts[k + 1].Offset) - starts[k].Offset;
            long silent = last ? silenceAtEnd : starts[k + 1].SilenceBefore;
            if (starts[k].Offset < 0 || bytes <= 0 || bytes + silent > Array.MaxLength)
                throw new InvalidDataException($"{name}: track {starts[k].Number} has no valid place in the image");
            if (starts[k].Audio) tracks.Add(new Track(starts[k].Number, starts[k].Offset, (int)bytes, (int)silent));
        }
        return new DiscImage(sheetPath, imagePath, [.. tracks]);
    }

    // Both sheets are text, and a cue sheet names a file: UTF-8, or cp932 where the bytes are not UTF-8.
    private static string[] SheetLines(string path)
    {
        const int LargestSheet = 1 << 20;
        if (new FileInfo(path).Length > LargestSheet)
            throw new InvalidDataException($"{Path.GetFileName(path)}: too large for a sheet");
        byte[] bytes = File.ReadAllBytes(path);
        string text;
        try
        {
            text = new UTF8Encoding(false, throwOnInvalidBytes: true).GetString(bytes);
        }
        catch (DecoderFallbackException)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            text = Encoding.GetEncoding(932).GetString(bytes);
        }
        return text.TrimStart('\ufeff').Split('\n').Select(line => line.Trim()).ToArray();
    }
}
