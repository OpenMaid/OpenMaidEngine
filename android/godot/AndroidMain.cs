using Godot;
using Ome.Engine.Hosting;
using System.Text.Json;
using static Ome.Android.Hosting.AndroidUiText;

public partial class AndroidMain : Control
{
    private const string LaunchConfig = "user://android-launch.json";
    private readonly CancellationTokenSource _closing = new();
    private readonly List<string> _scanResults = [];
    private Control? _startupPage;
    private string? _installDestination;
    private Task<AndroidGameInstall?>? _scan;
    private volatile AndroidLaunchConfig _config = new();
    private bool _packageChecked;
    private bool _ready;
    private bool _paused;
    private bool _exiting;

    public override void _Ready()
    {
        ResolveHost();
        ReadUiLanguage();
        GetTree().QuitOnGoBack = false;
        GetTree().Root.GuiEmbedSubwindows = true;
        Resized += ApplyUiTheme;
        Resized += LayoutGame;
        _ready = true;
        BeginScan();
    }

    private void BeginScan()
    {
        if (_scan != null || _exiting) return;
        StopSession();
        _scanResults.Clear();
        ShowSearchPage();
        string[] args = OS.GetCmdlineUserArgs();

        try
        {
            if (!_packageChecked)
            {
                bool smokeOnly = args.Contains("--package-smoke");
                CheckAndroidPackage(smokeOnly);
                _packageChecked = true;
                if (smokeOnly)
                {
                    Finish(0);
                    return;
                }
            }
            string workingDirectory = ProjectSettings.GlobalizePath("user://");
            string? external = OS.HasFeature("android") ? ExternalFilesDirectory() : null;
            if (_host.GameLibrary) InitializeSafLibrary(external, workingDirectory);
            _installDestination = external == null ? null : Path.Combine(external, "games");
            string configPath = _host.LaunchConfigPath ?? ProjectSettings.GlobalizePath(LaunchConfig);
            CancellationToken cancellation = _closing.Token;
            var library = _safLibrary;
            string? chosenRoot = _safSelectedRoot;
            _safSelectedRoot = null;
            _scan = Task.Run(() =>
            {
                AndroidLaunchConfig config = ReadConfig(configPath);
                _config = config;
                var roots = AndroidGameLaunch.CandidateRoots(args, config, external, workingDirectory);
                roots = ResolveSafRoots(library, chosenRoot, roots, args, config, cancellation);
                return AndroidGameLaunch.FindInstall(args, config, roots,
                    (path, status) => _scanResults.Add($"{path}\n  {status}"), cancellation);
            }, cancellation);
        }
        catch (Exception error)
        {
            StartupFailed(error);
        }
    }

    private void PollScan()
    {
        if (_scan is not { IsCompleted: true } completed) return;
        _scan = null;
        try
        {
            AndroidGameInstall install = completed.GetAwaiter().GetResult()
                ?? throw new DirectoryNotFoundException(T("No readable game installation was found.", "未找到可读取的游戏。"));
            StartSession(install, _config);
            CloseStartupPage();
            RefreshGuiTouch();
        }
        catch (Exception error)
        {
            StartupFailed(error);
        }
    }

    private static AndroidLaunchConfig ReadConfig(string path)
    {
        try { return AndroidLaunchConfig.Parse(System.IO.File.ReadAllText(path)); }
        catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException)
        {
            return new AndroidLaunchConfig();
        }
        catch (Exception error) when (error is JsonException or IOException or UnauthorizedAccessException)
        {
            throw new InvalidDataException(T($"{LaunchConfig}: {error.Message} Edit or remove this file and retry.", $"{LaunchConfig}：{error.Message} 请修改或删除该文件后重试。"), error);
        }
    }

    private string? ExternalFilesDirectory()
    {
        try
        {
            var runtime = Godot.Engine.GetSingleton("AndroidRuntime")
                ?? throw new InvalidOperationException("Godot AndroidRuntime is unavailable.");
            using var context = CallJava(runtime, "getApplicationContext").AsGodotObject() as JavaObject
                ?? throw new InvalidOperationException("Android application context is unavailable.");
            // Godot 4.7's Java bridge expects a String argument. Android resolves the empty type to the files root.
            using var directory = CallJava(context, "getExternalFilesDir", "").AsGodotObject() as JavaObject
                ?? throw new IOException(T("Android external storage is unavailable.", "Android 外部存储不可用。"));
            string path = CallJava(directory, "getAbsolutePath").AsString();
            if (Path.IsPathFullyQualified(path)) return path;
            throw new IOException("Android returned no absolute external files directory.");
        }
        catch (Exception error)
        {
            _scanResults.Add(T($"App-specific external storage\n  {error.Message}", $"应用专属外部存储\n  {error.Message}"));
            return null;
        }
    }

    private static Variant CallJava(GodotObject target, StringName method, params Variant[] args)
    {
        Variant value = target.Call(method, args);
        using JavaObject? exception = JavaClassWrapper.GetException();
        if (exception != null)
            throw new IOException($"Android {method} failed: {exception.Call("toString").AsString()}");
        return value;
    }

    private void StartupFailed(Exception error)
    {
        GD.PushError($"[android-startup] {error}\n{string.Join("\n", _scanResults)}");
        StopSession();
        if (OS.GetCmdlineUserArgs().Contains("--package-smoke"))
        {
            Finish(1);
            return;
        }
        string destination = _installDestination ?? T("the app-specific external files directory under games", "应用专属外部存储下的 games 目录");
        string help = _host.LaunchedByApp
            ? T("Check the game folder in the app that opened this game, then open it again.",
                "请在打开本游戏的应用中检查游戏目录，然后重新打开。")
            : _packageChecked
            ? T("Copy the whole installed game folder (the one holding SYS4INI.BIN) into /sdcard/Download/OME/, "
                + $"or, if Android denies access there, into:\n{destination}",
                $"请将含 SYS4INI.BIN 的完整游戏目录复制到 /sdcard/Download/OME/。如果系统不允许访问，请放入：\n{destination}")
            : T("Reinstall the Android Debug APK to restore the packaged runtime resources.", "请重新安装 Android Debug APK，以恢复内置运行资源。");
        ShowStartupPage(error.Message, help, string.Join("\n", _scanResults), failed: true);
    }

    private void ShowSearchPage() => ShowStartupPage(T("Looking for game files…", "正在查找游戏文件…"));

    private void ShowStartupPage(string message, string help = "", string details = "", bool failed = false)
    {
        CloseStartupPage();
        var background = new ColorRect { Color = AndroidUiStyle.Background, ZIndex = 30 };
        _startupPage = background;
        AddChild(background);
        background.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        if (failed) FillFailurePage(background, message, help, details);
        else FillSearchPage(background, message);
        RefreshGuiTouch();
    }

    private void FillSearchPage(Control page, string message)
    {
        var center = new CenterContainer();
        page.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var layout = new VBoxContainer();
        center.AddChild(layout);
        layout.AddThemeConstantOverride("separation", InterfacePixels(14));
        AddIcon(layout, 96);
        layout.AddChild(new Label
        {
            Text = "OpenMaidEngine",
            ThemeTypeVariation = AndroidUiStyle.Heading,
            HorizontalAlignment = HorizontalAlignment.Center,
        });
        layout.AddChild(new Label
        {
            Text = message,
            ThemeTypeVariation = AndroidUiStyle.Dim,
            HorizontalAlignment = HorizontalAlignment.Center,
        });
    }

    private void FillFailurePage(Control page, string message, string help, string details)
    {
        var margin = new MarginContainer();
        page.AddChild(margin);
        margin.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        foreach (string edge in new[] { "left", "top", "right", "bottom" })
            margin.AddThemeConstantOverride("margin_" + edge, InterfacePixels(28));
        var layout = new VBoxContainer();
        margin.AddChild(layout);
        layout.AddThemeConstantOverride("separation", InterfacePixels(16));

        var header = new HBoxContainer();
        layout.AddChild(header);
        header.AddThemeConstantOverride("separation", InterfacePixels(14));
        AddIcon(header, 48);
        header.AddChild(new Label
        {
            Text = T("OpenMaidEngine could not start", "OpenMaidEngine 无法启动"),
            ThemeTypeVariation = AndroidUiStyle.Heading,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
        });
        AddPageButton(header, AlternateUiLanguage, SwitchUiLanguage);

        var pane = new PanelContainer
        {
            ThemeTypeVariation = AndroidUiStyle.Pane,
            SizeFlagsVertical = SizeFlags.ExpandFill,
        };
        layout.AddChild(pane);
        var scroll = new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        pane.AddChild(scroll);
        var text = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        scroll.AddChild(text);
        text.AddThemeConstantOverride("separation", InterfacePixels(14));
        AddPageText(text, message).AddThemeColorOverride("font_color", AndroidUiStyle.Warning);
        AddPageText(text, help);
        if (details.Length != 0)
            AddPageText(text, T("Checked locations", "已检查的位置") + "\n" + details, AndroidUiStyle.Dim);

        var actions = new HBoxContainer();
        layout.AddChild(actions);
        if (_host.LaunchedByApp)
        {
            AddPageButton(actions, T("Close", "关闭"), () => Finish(1), AndroidUiStyle.Primary);
            return;
        }
        if (_safLibrary != null)
            AddPageButton(actions, T("Game library", "游戏库"), ShowSafLibrary, AndroidUiStyle.Primary);
        AddPageButton(actions, T("Retry scan", "重新扫描"), BeginScan,
                      _safLibrary == null ? AndroidUiStyle.Primary : "");
    }

    private void AddIcon(Container parent, int size) => parent.AddChild(new TextureRect
    {
        Texture = ShellAssets.IconTexture(InterfacePixels(size)),
        StretchMode = TextureRect.StretchModeEnum.KeepCentered,
    });

    private static Label AddPageText(Control parent, string text, string variation = "")
    {
        var label = new Label
        {
            Text = text,
            ThemeTypeVariation = variation,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
        };
        parent.AddChild(label);
        return label;
    }

    private void AddPageButton(Container parent, string text, Action action, string variation = "")
    {
        var button = new Button
        {
            Text = text,
            ThemeTypeVariation = variation,
            CustomMinimumSize = new Vector2(InterfacePixels(112), InterfacePixels(48)),
        };
        button.Pressed += action;
        parent.AddChild(button);
    }

    private void CloseStartupPage()
    {
        if (_startupPage == null) return;
        _startupPage.Hide();
        _startupPage.QueueFree();
        _startupPage = null;
    }

    private int InterfacePixels(int pixels) => AndroidStageLayout.Pixels(pixels, Size.Y);

    private void RefreshGuiTouch()
        => Input.EmulateMouseFromTouch = _startupPage != null || _dialog != null || SafLibraryVisible || _padEditor != null;

    private void Finish(int code)
    {
        _exiting = true;
        _closing.Cancel();
        StopSession();
        GetTree().Quit(code);
    }

    public override void _Process(double delta)
    {
        if (_paused || _exiting) return;
        PollScan();
        ServiceSession();
    }

    public override void _ExitTree()
    {
        DisposeSafLibrary();
        _closing.Cancel();
        StopSession();
        _closing.Dispose();
    }
}
