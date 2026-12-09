using Godot;
using Ome.Android.Hosting;
using Ome.Engine.Devices;
using Ome.Engine.Diagnostics;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Modding;
using Ome.Engine.Natives;
using Ome.Engine.Persistence;
using Ome.Engine.Profiles;
using Ome.Engine.Sys4;
using Ome.Engine.Text;
using Ome.Engine.Vm;
using Ome.Mods.Launch;
using Ome.Scripting.Lua;
using Audio = Ome.Engine.Natives.Audio;
using Script = Ome.Engine.Model.Script;
using static Ome.Android.Hosting.AndroidUiText;

public partial class AndroidMain
{
    private readonly FrameClock _clock = FrameClock.StartRealTime();
    private RunLock? _runLock;
    private Thread? _engineThread;
    private volatile bool _vmDone;
    private Exception? _vmFailure;
    private VirtualMachine? _vm;
    private InputAndWaits? _waits;
    private Movies? _movies;
    private TextManager? _text;
    private SavesAndSettings? _saves;
    private AndroidSaveStore? _androidSaveStore;
    private ShellServices? _shell;
    private Scripting? _scripting;
    private LazyModRuntime? _luaRuntime;
    private AndroidGlyphRasterizer? _rasterizer;
    private PageLocatorState? _locator;
    private bool _ffmpeg;
    private int _renderFrame;
    private int _loggedPages;

    private void StartSession(AndroidGameInstall install, AndroidLaunchConfig config)
    {
        string userDirectory = ProjectSettings.GlobalizePath("user://");
        ResolvedRun run = RunResolver.Resolve(install.Arguments, userDirectory, machineFolder: userDirectory);
        string[] args = run.Arguments.ToArray();
        Sys4AssetCatalog catalog = install.Catalog;
        var identity = new GameCatalogIdentity(catalog.Magic, catalog.Title);
        SelectedGameProfile selected = GameProfileSelection.Resolve(args, identity);
        EngineBuild build = EngineBuilds.ForProfile(selected.Profile);
        var settings = catalog.StartupSettings;
        var persistence = ResolvedGamePersistence.Resolve(selected, build.Rules.Saves, settings,
                                                            userDirectory, ArgumentValue(args, "--data-root"));
        if (!RunLock.TryAcquire(persistence.ProfileRoot, markStart: true, out _runLock, out var refusal))
            throw new IOException(refusal!.Message);
        if (_runLock.Warning is { } warning) GD.PushWarning($"[startup] {warning}");
        _overlayPrefsDirectory = persistence.ProfileRoot;

        var assetOptions = AssetLaunchOptions.Resolve(args, install.Root);
        IAssetStore assetStore = new Sys4AssetStore(catalog, install.Root, assetOptions.LooseRoots.ToArray());
        _luaRuntime = LuaModRuntime.Lazy();
        if (!LinkMods(args, userDirectory, selected, persistence, run, install.CatalogPath,
                      catalog, assetStore, _luaRuntime, out _modLayer, out _))
            throw new InvalidDataException(T($"Mod linking failed. See {persistence.DiagnosticsDirectory}.", $"Mod 链接失败，详见 {persistence.DiagnosticsDirectory}。"));
        Sys4AssetCatalog baseCatalog = catalog;
        IAssetStore baseStore = assetStore;
        LanguageAssetStore? languageAssets = null;
        string[] looseRoots = [.. assetOptions.LooseRoots];
        if (_modLayer != null)
        {
            catalog = Sys4AssetCatalog.Load(install.CatalogPath, [_modLayer.CatalogDirectory]);
            looseRoots = [_modLayer.LooseRoot, .. assetOptions.LooseRoots];
            assetStore = new Sys4AssetStore(catalog, install.Root, looseRoots);
            if (_modLayer.LanguageAssets is { Count: > 0 } languageTable)
                assetStore = languageAssets = new LanguageAssetStore(assetStore, languageTable);
        }

        var shared = new SharedProfile();
        ConfigurePersistence(persistence, shared, settings, build);
        SetSafSession(install.Root, selected.Profile.Id);
        shared.ConfigureCatalogUnlockSlots(catalog.RawSlots.Count, catalog.AppendPacks.Select(
            pack => new KeyValuePair<int, int>(pack.Key, pack.Value.RawSlots.Count)));
        var tracked = new CatalogTrackingAssetStore(assetStore, entry => shared.MarkCatalogResourceOpened(entry.PackedId));
        bool allowBmp = assetOptions.AllowBmpAsAgf || AndroidGameLaunch.HasBmpImages(looseRoots);
        if (allowBmp) GD.Print("[assets] Loose .AGF files that hold a BMP are read as images.");
        var resources = new ResourceMap(catalog, tracked, PrintWarning, allowBmp);
        OpcodeTable table = OmeRuntimeMetadata.LoadOpcodeTable(build.AbiId);
        var scripts = new Sys4ScriptProvider(table, catalog, tracked);
        string bootName = selected.Profile.NaturalBootScript;
        string? requestedScene = ArgumentValue(args, "--scene");
        string sceneName = requestedScene == null ? bootName : Path.GetFileNameWithoutExtension(requestedScene) + ".BIN";
        DebugSceneLaunchPolicy? hosted = !sceneName.Equals(bootName, StringComparison.OrdinalIgnoreCase)
            ? selected.Profile.DebugSceneLaunch : null;
        if (hosted != null && sceneName.Equals(hosted.CoordinatorScript, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException(T($"The game uses {sceneName} as its scene coordinator.", $"{sceneName} 是游戏的场景调度脚本。"));
        Script script = scripts.RequireByName(hosted?.RootScript ?? sceneName);
        _locator = new PageLocatorState(Path.GetFileNameWithoutExtension(sceneName), null);

        _clock.Speed = 1;
        SetupGameView(catalog.LogicalCanvas, ArgumentValue(args, "--render-backend") != "software");
        CreateAudioChannels();
        SkipAndAuto skip = SkipAndAuto.WithSystemClock(GodotVmOptions.CreateSkipAndAuto(settings));
        if (SettingsStore is { } messageSettings) skip.ReadSettings(messageSettings);
        var audio = new Audio(this, new ResourceAudioAssets(resources, PrintWarning), _clock, skip,
                              _audioMixerSettings, SettingsStore, rules: build.Rules.Audio,
                              volumeLimits: settings.VolumeLimits);
        var tick = new EngineTick(audio);
        var policy = LoadAndroidTextPolicy(selected.Profile.MetadataReferences.GetValueOrDefault("portableTextRendering"));
        AndroidTextSetup textSetup = PrepareTextLanguage(install, config, selected.Profile.Id, catalog, assetStore,
            looseRoots, baseCatalog, baseStore, table);
        _rasterizer = CreateAndroidRasterizer(policy, textSetup.PrefersChineseFont);
        GameFont? gameFont = GameFont.Load(catalog, tracked, PrintWarning);
        if (gameFont != null) gameFont.AddTo(_rasterizer);

        var graphics = new Graphics(resources, _clock, catalog.LogicalCanvas, print: PrintWarning)
        {
            DrawingGlyphs = () => _rasterizer,
            SpriteAlphaTest = build.Rules.Gfx.SpriteAlphaTest,
            GuardsFrameSurface = build.Rules.Gfx.GuardsFrameSurface,
            CameraHandsEffectsTheView = build.Rules.Gfx.CameraHandsEffectsTheView,
            DirectXToolKitEffects = build.Rules.Gfx.DirectXToolKitEffects,
            PlainLeafStep = build.Rules.Gfx.PlainLeafStep,
            Direct3D11PixelCentres = build.Rules.Gfx.Direct3D11PixelCentres,
            Live2DCubism3 = build.Rules.Gfx.Live2DCubism3,
            PixelShaderLevel = Graphics.PixelShaderLevelFor(SettingsStore?.LoadInt("display", "PixelShader", -1) ?? -1),
            TextureBits = SettingsStore?.LoadInt("display", "TextureBit", 32) ?? 32,
        };
        _ffmpeg = AndroidFfmpegNative.TryGetAvailability(out string? nativeError);
        if (!_ffmpeg) GD.PushWarning($"[movie] Movies.Headless selected. {nativeError}");
        _movies = _ffmpeg
            ? new Movies(graphics, new ResourceMovieAssets(resources), new AndroidFfmpegDecoderFactory(_clock),
                         new AndroidMovieAudioStreamDevice(this, AudioServer.GetOutputLatency()),
                         settings.DependMovieSound, print: PrintWarning, streamVolumeDb: audio.MovieStreamVolumeDb)
            : Movies.Headless(graphics);

        var textRules = build.Rules.Text;
        _text = new TextManager(
            graphics, skip, _clock,
            new TextDevices(_rasterizer, textRules.GlyphCoverage,
                GameplayCacheCapacity: policy.GlyphMaskCacheCapacity,
                Presented: () => _rasterizer, PresentedCacheCapacity: policy.GlyphMaskCacheCapacity,
                FontFamilies: AndroidFontFamilies(settings), FontMetrics: _rasterizer),
            textRules.Ruby.For(settings, SettingsStore?.RubyShiftMode),
            blankExtentMode: settings.BlankExtentMode == 1,
            settings: SettingsStore, locator: _locator,
            lineEnd: textRules.LineEnd.For(settings),
            extendedGlyphFace: textRules.ExtendedGlyphFace,
            aspectCalibration: textRules.AspectCalibration,
            publisherGrowsGlyphCells: textRules.PublisherGrowsGlyphCells,
            publisherMovesAliasedEffectGlyphs: textRules.PublisherMovesAliasedEffectGlyphs,
            layoutPublishersGrowOnce: textRules.LayoutPublishersGrowOnce,
            dashStrip: textRules.DashStrip,
            liveTextRedraw: textRules.LiveTextRedraw,
            liveTextRedrawFirstLayout: textRules.LiveTextRedrawFirstLayout,
            liveTextRedrawClearsEmptyLayouts: textRules.LiveTextRedrawClearsEmptyLayouts,
            fontSizes: textRules.FontSizes, redrawRestartsPen: textRules.RedrawRestartsPen);

        _shell = new ShellServices(SettingsStore, window: this, dialogs: this, print: PrintWarning);
        _shell.StartScreenMode(windowedArgument: false);
        _waits = new InputAndWaits(skip, audio, tick, graphics, _movies, _shell, _text, _clock, _locator,
                                   synchronizeExplicitPresentation: true, settings: SettingsStore, cursors: resources,
                                   cursor: this)
        {
            ClickOnUp = settings.ClickOnUp,
            WheelAdvanceBits = build.Rules.Input.WheelAdvanceBits,
            EffectSkipBits = build.Rules.Input.EffectSkipBits,
            WheelKeyDownAction = settings.WheelKeyDownAction,
        };
        VmOptions options = GodotVmOptions.Create(false, false, settings) with
        {
            ProfileId = selected.Profile.Id,
            ProbeMode = selected.ProbeMode,
        };
        _scripting = new Scripting(new ScriptMemory(options.NativeStringCodePage, graphics.GameRandom), new ScriptingSetup
        {
            Runtime = _luaRuntime,
            Stack = _modLayer?.LuaStack ?? ModRuntimeStack.Empty,
            Plan = _modLayer?.HookPlan ?? HookPlan.Empty,
            Sites = _modLayer?.ScriptSites ?? UnchangedScriptSites.Instance,
            DiagnosticsDirectory = persistence.DiagnosticsDirectory,
            StampedMods = StampedMods,
            ConsoleLayout = () => Ome.Mods.Packages.ShippedPackages.BaseLayoutOf(selected.Profile.Id),
        });
        _waits.ServiceAfterRequests(_scripting.ServiceRequests);
        _vm = new VirtualMachine(script, table, _waits, options, scripts, new GodotTraceSink(_locator),
                                 saves: _saves, shell: _shell, build: build, skipAndAuto: skip, audio: audio,
                                 tick: tick, graphics: graphics, movies: _movies, text: _text, scripting: _scripting);
        if (hosted != null)
        {
            Script destination = scripts.RequireByName(sceneName);
            var writes = hosted.CoordinatorWrites.ToDictionary(seed => seed.Address, seed => seed.Value);
            writes[hosted.PackedScriptIdAddress] = destination.PackedId;
            _vm.HostScene(new HostedSceneEntry(hosted.CoordinatorScript, destination.PackedId, writes));
        }

        GD.Print($"[android-startup] profile={selected.Profile.Id} script={build.AbiId} " +
                 $"canvas={graphics.Canvas.Width}x{graphics.Canvas.Height} click-on-up={settings.ClickOnUp} " +
                 $"movies={(_ffmpeg ? "ffmpeg-4" : "headless")} root={install.Root}");
        ApplyTextLanguage(textSetup, graphics, languageAssets);
        _vmDone = false;
        _vmFailure = null;
        _renderFrame = 0;
        _loggedPages = 0;
        if (!persistence.WritesEnabled)
        {
            string reason = persistence.ReadOnlyReason ?? T("The active game profile disables save writes.", "当前游戏配置禁用了存档写入。");
            GD.PushWarning($"[android-save] Read-only: {reason}");
            ShowDialog(T("Save storage is read-only", "存档目录为只读"), reason, [(T("OK", "确定"), () => { })], () => { });
        }
        _engineThread = new Thread(() =>
        {
            try { _waits.RunEngine(() => _vm.Run()); }
            catch (Exception error) { _vmFailure = error; }
            finally { _vmDone = true; }
        }, 8 << 20) { Name = "OME Android VM", IsBackground = true };
        _engineThread.Start();
    }

    private void ConfigurePersistence(ResolvedGamePersistence persistence, SharedProfile shared,
                                      Sys4StartupSettings startup, EngineBuild build)
    {
        INativeDatStore? saves = null;
        Sys4RegIniStore? settings = null;
        _audioMixerSettings = new AudioMixerSettings();
        if (persistence.WritesEnabled)
        {
            var native = persistence.CreateNativeDatStore()
                ?? throw new InvalidOperationException("The profile did not create a save store.");
            _androidSaveStore = new AndroidSaveStore(persistence.NativePaths.SaveDirectory,
                StampSaves(native, persistence), message => GD.Print($"[android-save] {message}"));
            GD.Print($"[android-save] Directory: {persistence.NativePaths.SaveDirectory}");
            _androidSaveStore.Recover();
            saves = _androidSaveStore;
            foreach (SharedProfileLoadFailure failure in shared.LoadRecovering(saves))
            {
                GD.PushWarning($"[save] {failure.File}: {failure.Error.Message}");
                try
                {
                    foreach (string isolated in saves.SetAsideUnreadable(failure.File))
                        GD.Print($"[android-save] Isolated {isolated}");
                }
                catch (Exception error) when (error is IOException or UnauthorizedAccessException)
                {
                    GD.PushWarning($"[save] Could not move the unreadable profile: {error.Message}");
                }
            }
            try
            {
                settings = Sys4RegIniStore.ForPath(startup, persistence.NativePaths.Sys4RegIniPath, build.Rules.Settings);
                _audioMixerSettings = settings.Load();
                shared.ReadMessageSkipEnabled = settings.LoadReadTextSkip();
            }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException)
            {
                GD.PushWarning($"[settings] Using native defaults: {error.Message}");
            }
            _audioMixerSettings.Changed += PersistAudioMixerSettings;
        }
        _saves = new SavesAndSettings(shared, saves, settings);
    }

    private void ServiceSession()
    {
        if (_waits == null || _safRestartAfterRestore) return;
        if (_vmDone)
        {
            if (_vmFailure != null) StartupFailed(_vmFailure);
            else if (_vm?.HaltReason is "exit-request" or "exit") Finish(0);
            else StartupFailed(new InvalidOperationException(T($"The game stopped: {_vm?.HaltReason}", $"游戏已停止：{_vm?.HaltReason}")));
            return;
        }

        ServiceInput();
        ServiceDialogs();
        ServiceAudio();
        _shell?.ServiceFrame();
        _movies?.ServiceFrame(++_renderFrame);
        FrameDescription? frame = _waits.RunFrameTurn(null, null, null, 4, out _);
        if (frame != null) PresentFrame(frame);
        if (_waits.Pages > _loggedPages)
        {
            _loggedPages = _waits.Pages;
            GD.Print($"[android-game] page={_loggedPages}");
        }
    }

    private void StopSession()
    {
        _vm?.RequestStop();
        _waits?.Stop();
        if (_engineThread is { } worker && !worker.Join(TimeSpan.FromSeconds(5)))
        {
            // The VM still owns devices and the save directory. Process exit releases its lock safely.
            GD.PushError("[android-game] VM did not stop within 5 seconds.");
            System.Environment.Exit(3);
        }
        try
        {
            if (_engineThread != null && _vm != null && _text != null && _saves != null)
            {
                if (_saves.FlushMessageSettingsOnShutdown(_text, _vm.SkipAndAuto) is { } settingsError)
                    GD.PushWarning($"[settings] {settingsError}");
                if (!_safRestartAfterRestore)
                {
                    SharedProfileShutdownFlushResult flush = _saves.FlushSharedProfileOnShutdown();
                    if (flush.Outcome == SharedProfileShutdownFlushOutcome.Failed)
                        GD.PushWarning($"[save] {flush.Error}");
                }
            }
        }
        finally
        {
            _engineThread = null;
            _waits = null;
            _vm = null;
            try
            {
                CloseDialog();
                ResetInputState();
                _buttonsToClear = 0;
                _keysToClear.Clear();
                _dialogRequests.Clear();
                _movies?.Shutdown();
                _movies = null;
                CloseAudioPlayers();
                CloseGameView();
                _rasterizer?.Dispose();
                _rasterizer = null;
                _scripting?.Dispose();
                _scripting = null;
                _luaRuntime?.Dispose();
                _luaRuntime = null;
                _locator?.Dispose();
                _locator = null;
                _modLayer = null;
                _shell = null;
                _saves = null;
                _androidSaveStore = null;
                _safRestartAfterRestore = false;
                _safRunningRoot = _safRunningGame = null;
                _text = null;
            }
            finally
            {
                _runLock?.Dispose();
                _runLock = null;
            }
        }
    }

    private static string? ArgumentValue(string[] args, string name)
    {
        int index = Array.LastIndexOf(args, name);
        return index >= 0 && index + 1 < args.Length ? args[index + 1] : null;
    }

    private static void PrintWarning(string message) => GD.Print(message);
}
