using System.Globalization;
using Ome.Engine.Devices;
using Ome.Engine.Sys4;

namespace Ome.Engine.Natives;

/// <summary>
/// The music of a game that plays its compact disc's tracks (<see cref="AudioRules.MusicFromDisc"/>; SYS3 design §5.5),
/// from what lies beside the game. A track is a file ripped from the disc, <c>CD/Track02.wav</c> or <c>.ogg</c> for track 2,
/// or else the track of the disc's image (<see cref="DiscImage"/>). No drive is read, real or virtual. The image's table of
/// contents is read once, here; a ripped file is looked for at each start, as a loose file is.
/// </summary>
public sealed class DiscMusic
{
    /// <summary>The folder of ripped tracks in the game's own.</summary>
    public const string FolderName = "CD";

    private const int LastTrack = 99;

    private readonly string _root;
    private readonly DiscImage? _image;

    private DiscMusic(string root, DiscImage? image, bool found, string summary)
    {
        _root = root;
        _image = image;
        Found = found;
        Summary = summary;
    }

    /// <summary>Whether a track was found when the game's folder was looked through.</summary>
    public bool Found { get; }

    /// <summary>Where the music comes from, or why there is none and what would give it, as a sentence's part.</summary>
    public string Summary { get; }

    /// <summary>Look through the game's folder. An image that cannot be used is passed over for the next one, and named in
    /// the summary when no music was found.</summary>
    public static DiscMusic Open(string gameRoot)
    {
        int ripped = Enumerable.Range(1, LastTrack).Count(track => RippedFile(gameRoot, track) != null);
        DiscImage? image = null;
        var problems = new List<string>();
        try
        {
            foreach (string sheet in DiscImage.SheetsIn(gameRoot))
            {
                try
                {
                    DiscImage read = DiscImage.Open(sheet);
                    if (read.AudioTracks.Count > 0)
                    {
                        image = read;
                        break;
                    }
                    problems.Add($"{Path.GetFileName(sheet)}: it has no audio track");
                }
                catch (InvalidDataException error)
                {
                    problems.Add(error.Message);
                }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException)
                {
                    problems.Add($"{Path.GetFileName(sheet)}: {error.Message}");
                }
            }
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            problems.Add(error.Message);   // the folder cannot be listed
        }

        var sources = new List<string>();
        if (ripped > 0) sources.Add($"{Count(ripped, "file")} in {FolderName}");
        if (image != null) sources.Add($"{Count(image.AudioTracks.Count, "track")} of {Path.GetFileName(image.SheetPath)}");
        string summary = sources.Count > 0
            ? $"the music is {string.Join(" and ", sources)}"
            : $"there is no music: the game plays its disc's tracks, and {gameRoot} holds neither an image of the disc (a "
              + $".ccd with its .img, or a .cue with its .bin) nor the tracks as files ({FolderName}/Track02.wav or .ogg, "
              + "and so on)" + (problems.Count > 0 ? $"; {string.Join("; ", problems)}" : "");
        return new DiscMusic(gameRoot, image, sources.Count > 0, summary);

        static string Count(int count, string what) => $"{count} {what}{(count == 1 ? "" : "s")}";
    }

    /// <summary>A track of the disc, or null where neither a file nor the image has it. One that cannot be read is
    /// reported through <paramref name="warn"/>.</summary>
    public AudioSource? Track(long number, Action<string>? warn = null)
    {
        if (number is < 1 or > LastTrack) return null;
        if (RippedFile(_root, (int)number) is { } file)
        {
            string name = $"{FolderName}/{Path.GetFileName(file)}";
            return new AudioSource(AssetFileVersion.Of(file), () => Read(name, () =>
            {
                byte[] bytes = File.ReadAllBytes(file);
                return new AudioClip(name, bytes, ResourceAudioAssets.EncodingOf(name, bytes));
            }));
        }
        if (_image is not { } image || image.AudioTrack(number) is not { } track) return null;
        string trackName = $"{Path.GetFileName(image.ImagePath)} track {track.Number}";
        return new AudioSource(AssetFileVersion.Of(image.ImagePath, track.Offset, track.Bytes),
            () => Read(trackName, () => new AudioClip(trackName, image.Read(track), AudioEncoding.DiscAudio)));

        AudioClip? Read(string what, Func<AudioClip> read)
        {
            try
            {
                return read();
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                warn?.Invoke($"audio read failed {what}: {error.Message}");
                return null;
            }
        }
    }

    // The file of a track in the game's CD folder, a wave before an Ogg file. The names match whatever their case, as the
    // game's own files do. A folder that cannot be listed has none.
    private static string? RippedFile(string root, int track)
    {
        try
        {
            string? folder = Directory.EnumerateDirectories(root, FolderName, InstallFileNames.AnyCase).FirstOrDefault();
            if (folder == null) return null;
            string name = string.Create(CultureInfo.InvariantCulture, $"Track{track:D2}");
            return InstallFileNames.Enumerate(folder, name + ".wav")
                .Concat(InstallFileNames.Enumerate(folder, name + ".ogg")).FirstOrDefault();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return null;
        }
    }
}
