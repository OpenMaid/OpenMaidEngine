using Ome.Engine.Devices;

namespace Ome.Engine.Natives;

/// <summary>
/// AGE's screen mode (display_toggle_screen_mode_and_menu_bar@0x412df0; docs/engine-re.md, "Screen mode"): in a window
/// or fullscreen. Every switch comes here, whoever asks (menu 0x9c5a ﾌﾙｽｸﾘｰﾝ and 0x9c5b ｳｲﾝﾄﾞｳ, Alt+Enter, the maximize
/// box, the strip's restore button, op 0x2cf). A switch to the current mode does nothing, and display:ForceScreen 1
/// keeps a window. A switch stores display:ScreenMode (native writes it at exit; the port writes the same value at
/// once), tells the window, and queues CALLBACK_WINDOW.BIN through the script launch queue, which the interpreter runs
/// as it runs CALLBACK_SETTING.BIN.
/// </summary>
/// <remarks>Front end's thread, apart from op 0x2cf's <see cref="RequestScreenMode"/>, which the engine thread records
/// for the front end's next <see cref="ServiceFrame"/>.</remarks>
public sealed partial class ShellServices
{
    private readonly IWindowDevice? _window;
    private volatile bool _windowed = true;   // display_windowed (ctx+0x9a298)
    private bool _forceScreen;                // display:ForceScreen 1: a window stays a window
    private int _requestedScreenMode = -1;    // op 0x2cf's target (1 window, 0 fullscreen), from the engine thread
    private long _requestedGameArea = -1;     // op 0x353's width << 32 | height, from the engine thread

    /// <summary>IAGEService +0x08: the game runs in a window.</summary>
    public bool Windowed => _windowed;

    /// <summary>display:ForceScreen 1: the maximize box, Alt+Enter and every switch keep the window.</summary>
    public bool ForceScreen => _forceScreen;

    /// <summary>display:WindowFlexible 1, which only AGE 4.72 binds: the window has a sizing frame
    /// (age_create_main_window@0x533230 adds WS_THICKFRAME). False where the build binds no such key.</summary>
    public bool WindowFlexible => _settings is { } settings && settings.Binds("display", "WindowFlexible")
                                  && settings.LoadInt("display", "WindowFlexible", 0) == 1;

    /// <summary>engine_initialize_graphics_from_settings: display_windowed = (display:ScreenMode != 0), and
    /// display:ForceScreen. <paramref name="windowedArgument"/> (<c>--windowed</c>) starts a window without changing
    /// the setting; so does a run without SYS4REG.INI (self-test, read-only persistence). Fullscreen is shown at once;
    /// nothing is stored and no callback runs.</summary>
    public void StartScreenMode(bool windowedArgument)
    {
        // A build that binds no display:ForceScreen (AGE 4.15D) never keeps the window for it.
        _forceScreen = _settings is { } settings && settings.Binds("display", "ForceScreen")
                       && settings.LoadInt("display", "ForceScreen", 0) == 1;
        bool windowed = _settings == null || _settings.LoadInt("display", "ScreenMode", 0) != 0 || windowedArgument;
        // A build that binds display:WindowFlexible (AGE 4.72) gives the window a sizing frame only while it is 1.
        if (_settings is { } bound && bound.Binds("display", "WindowFlexible"))
            _window?.ShowWindowSizeable(WindowFlexible);
        _print($"[display] starting {(windowed ? "in a window" : "fullscreen")} " +
               $"(display:ScreenMode={_settings?.LoadInt("display", "ScreenMode", 0).ToString() ?? "none"}" +
               $"{(windowedArgument ? ", --windowed" : "")}, " +
               $"ForceScreen={(_forceScreen ? 1 : 0)})");
        if (windowed) return;
        _windowed = false;
        _window?.ShowScreenMode(windowed: false);
    }

    /// <summary>IAGEService +0x1c (display_toggle_screen_mode_and_menu_bar): switch to <paramref name="windowed"/>, or
    /// do nothing when the game is already there or display:ForceScreen keeps the window. True when the mode changed.
    /// </summary>
    /// <param name="source">What asked, for the log.</param>
    public bool SwitchScreenMode(bool windowed, string source)
    {
        if (windowed == _windowed) return false;
        if (_windowed && _forceScreen)
        {
            _print($"[display] {source}: display:ForceScreen=1 keeps the window");
            return false;
        }
        _windowed = windowed;
        _window?.ShowScreenMode(windowed);
        _settings?.SaveInt("display", "ScreenMode", windowed ? 1 : 0);
        Queue(new Queued(QueuedKind.ScreenModeSwitched));   // script_launch_by_name("CALLBACK_WINDOW.BIN")
        _print($"[display] {source}: {(windowed ? "window" : "fullscreen")}; CALLBACK_WINDOW.BIN queued");
        return true;
    }

    /// <summary>IAGEService +0xf4 (display_toggle_window_flexible@0x4470c0), AGE 4.72's ウインドウサイズ固定: flip
    /// display:WindowFlexible and give the window a sizing frame or take it away. Native changes the frame only in a
    /// window and the switch to one reads the key; the port's window takes it in either mode. Native then stores the
    /// client's size in display:WinWidth and WinHeight, which the port does not: its window's size is its own option.
    /// </summary>
    public void ToggleWindowFlexible()
    {
        bool flexible = !WindowFlexible;
        _settings?.SaveInt("display", "WindowFlexible", flexible ? 1 : 0);
        _window?.ShowWindowSizeable(flexible);
        _print($"[display] ウインドウサイズ固定: display:WindowFlexible={(flexible ? 1 : 0)}");
    }

    /// <summary>Op 0x2cf (op_0x2cf_handler@0x425370), from the engine thread: the front end switches at its next
    /// frame.</summary>
    public void RequestScreenMode(bool windowed) => Volatile.Write(ref _requestedScreenMode, windowed ? 1 : 0);

    /// <summary>Op 0x353 (AGE 4.72 0x4676a0), from the engine thread: the front end gives the window this game area
    /// at its next frame (<see cref="SizeGameArea"/>). Sizes that are not positive do nothing.</summary>
    public void RequestGameAreaSize(int width, int height)
    {
        if (width > 0 && height > 0) Interlocked.Exchange(ref _requestedGameArea, (long)width << 32 | (uint)height);
    }

    /// <summary>Per frame, on the front end's thread: op 0x2cf's and op 0x353's requests.</summary>
    public void ServiceFrame()
    {
        int requested = Interlocked.Exchange(ref _requestedScreenMode, -1);
        if (requested >= 0) SwitchScreenMode(requested == 1, "op 0x2cf");
        long area = Interlocked.Exchange(ref _requestedGameArea, -1);
        if (area >= 0) SizeGameArea((int)(area >> 32), (int)(area & 0xffffffff));
    }

    /// <summary>Op 0x353's window: only when both the width and the height differ from the game area's (the client's
    /// at 96 dpi), it leaves fullscreen (display_toggle_screen_mode@0x436a40, which display:ForceScreen does not stop
    /// on the way to a window) and sizes the window's client to the area at the monitor's dpi, within the work area
    /// (0x448160). Native then stores the client's size in display:WinWidth and display:WinHeight, which the port does
    /// not read: its window's size is its own option, which this leaves as it is.</summary>
    private void SizeGameArea(int width, int height)
    {
        if (_window?.GameAreaSize is not { } current || current.Width == width || current.Height == height)
        {
            _print($"[display] op 0x353: {width}x{height} kept the window ({DescribeArea(_window)})");
            return;
        }
        _window.SizeWindowGameArea(width, height);
        SwitchScreenMode(windowed: true, "op 0x353");
        _print($"[display] op 0x353: the window's game area is {width}x{height}");

        static string DescribeArea(IWindowDevice? window)
            => window?.GameAreaSize is { } size ? $"the game area is {size.Width}x{size.Height}" : "no window size";
    }
}
