using System.Globalization;
using Ome.Engine.Model;

namespace Ome.Engine.Persistence;

/// <summary>
/// AGE's screenshot BMPs (engine_save_screenshot_bmp@0x407ce0; docs/engine-re.md, "Native menu bar"). F1 and the menu
/// bar's 表示画面を保存 (0x9c46) both save the presented frame as <c>CG%6.6d.BMP</c>:
/// <list type="bullet">
/// <item>in <c>system:SaveBMPPath</c> when it is set, otherwise in the Desktop (CSIDL_DESKTOPDIRECTORY, created when
/// missing);</item>
/// <item>under the first name that does not exist yet, probed from a counter that starts at 0 with the process and
/// advances on every probe; once it reaches 1,000,000 nothing more is written;</item>
/// <item>with op 0x1ae's writer: a bottom-up BMP of the build's format (<see cref="SaveRules.BmpFormat"/>;
/// AGE 4.82J's <c>0x42c670</c> writes the back buffer through gfx_texture_write_bmp_by_format@0x4c2a00) as op 0x1ae
/// writes a thumbnail (<see cref="NumberedThumbnailCodec"/>).</item>
/// </list>
/// Native shows nothing on success or failure, so a failed write only returns null.
/// </summary>
public sealed class ScreenshotBmpStore
{
    public const string SaveBmpPathSection = "system";
    public const string SaveBmpPathKey = "SaveBMPPath";
    /// <summary>The counter's bound: native gives up when the incremented counter reaches it.</summary>
    public const int NameLimit = 1_000_000;

    private readonly Func<string?> _desktopDirectory;
    private readonly object _lock = new();
    private int _counter;   // DAT_005c4544
    private readonly SaveBmpFormat _format;

    /// <param name="desktopDirectory">The Desktop folder, created on demand (SHGetFolderPathA with
    /// CSIDL_FLAG_CREATE); null when there is none.</param>
    /// <param name="initialCounter">The first name probed; a new process starts at 0.</param>
    /// <param name="format">The build's <see cref="SaveRules.BmpFormat"/>.</param>
    public ScreenshotBmpStore(Func<string?> desktopDirectory, int initialCounter = 0,
                              SaveBmpFormat format = SaveBmpFormat.Bgr24)
    {
        ArgumentNullException.ThrowIfNull(desktopDirectory);
        ArgumentOutOfRangeException.ThrowIfNegative(initialCounter);
        _desktopDirectory = desktopDirectory;
        _counter = initialCounter;
        _format = format;
    }

    /// <summary>The next counter value probed (native's DAT_005c4544).</summary>
    public int Counter
    {
        get { lock (_lock) return _counter; }
    }

    /// <summary>The folder a screenshot goes to: <paramref name="saveBmpPath"/>, or the Desktop when it is empty. Null
    /// when it is empty and there is no Desktop, where native's bare name lands in the working directory.</summary>
    public string? TargetDirectory(string saveBmpPath)
        => saveBmpPath.Length != 0 ? saveBmpPath : _desktopDirectory();

    public static string FileName(int counter)
        => "CG" + counter.ToString("000000", CultureInfo.InvariantCulture) + ".BMP";

    /// <summary>AGE 4.14A saves the back buffer, whose X8R8G8B8 fourth byte is 0.</summary>
    private RgbaImage FourthByteCleared(RgbaImage frame)
    {
        if (_format != SaveBmpFormat.D3dx32) return frame;
        byte[] pixels = (byte[])frame.Pixels.Clone();
        for (int alpha = 3; alpha < pixels.Length; alpha += 4) pixels[alpha] = 0;
        return new RgbaImage(frame.Width, frame.Height, pixels);
    }

    /// <summary>Save <paramref name="frame"/> under the first free name. The path written, or null when the counter
    /// ran out or the write failed.</summary>
    public string? Save(RgbaImage frame, string saveBmpPath)
    {
        ArgumentNullException.ThrowIfNull(frame);
        ArgumentNullException.ThrowIfNull(saveBmpPath);
        string? directory = TargetDirectory(saveBmpPath);
        lock (_lock)
        {
            while (true)
            {
                string name = FileName(_counter);
                string path = directory == null ? name : Path.Join(directory, name);
                bool exists = File.Exists(path);
                _counter++;
                if (_counter >= NameLimit) return null;
                if (exists) continue;
                try
                {
                    File.WriteAllBytes(path, NumberedThumbnailCodec.Encode(FourthByteCleared(frame), _format));
                    return path;
                }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException)
                {
                    return null;
                }
            }
        }
    }
}
