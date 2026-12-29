using Ome.Engine.Diagnostics;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Persistence;
using Ome.Engine.Profiles;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Xunit;

[Trait("Category", "Workspace")]
public class NaturalBootIntegrationTests
{
    private sealed class ReachedSc0000Exception : Exception { }
    private sealed class ReachedKamidoriAdvPageException(
        string scriptName, string text, int visibleObjectCount, int audioRequestCount) : Exception
    {
        public string ScriptName { get; } = scriptName;
        public string Text { get; } = text;
        public int VisibleObjectCount { get; } = visibleObjectCount;
        public int AudioRequestCount { get; } = audioRequestCount;
    }
    private sealed class ReachedChmenuRosterException : Exception { }
    private sealed class ReachedTitleWaitException : Exception { }

    private sealed record NaturalBootResult(
        OpcodeTable Table, Sys4ScriptProvider Scripts, VirtualMachine Vm,
        NewGameInputHost Host, StopAtSc0000Sink Sink);

    private sealed class StopAtSc0000Sink : ITraceSink
    {
        public readonly List<string> Entered = new();
        public bool SawStringEqualsStub;
        public bool SawUnitDataCopyStub;
        public Action<string>? OnEnter;
        public bool TracingSteps => true;

        public void Emit(in TraceEvent e)
        {
            if (e.Kind == TraceEventKind.Stub && e.Opcode == 0x194)
                SawStringEqualsStub = true;
            if (e.Kind == TraceEventKind.Stub && e.Opcode is 0x63 or 0x1b0)
                SawUnitDataCopyStub = true;
            if (e.Kind == TraceEventKind.FrameEnter && e.Name != null)
            {
                Entered.Add(e.Name);
                OnEnter?.Invoke(e.Name);
                if (e.Name.Equals("SC0000.BIN", StringComparison.OrdinalIgnoreCase))
                    throw new ReachedSc0000Exception();
            }
        }
    }

    private sealed class StopAfterChmenuRosterSink : ITraceSink
    {
        public VirtualMachine Vm = null!;
        public bool SawIndexSort;
        public bool SawIndexSortFallback;
        public bool TracingSteps => true;

        public void Emit(in TraceEvent e)
        {
            if (e.Kind == TraceEventKind.Stub && e.Opcode == 0x12f)
                SawIndexSortFallback = true;
            if (e.Kind != TraceEventKind.Step || e.Ins == null) return;
            if (e.Opcode == 0x12f) SawIndexSort = true;

            // The step event is emitted before execution. At CHMENU@0x1dbd, the first sort has
            // completed and 0x1db8 has copied the chosen roster slot back to G[0x6718].
            if (e.Ins.Offset == 0x1dbd
                && string.Equals(Vm.DebugFrame?.CurrentScript, "CHMENU.BIN",
                                 StringComparison.OrdinalIgnoreCase))
                throw new ReachedChmenuRosterException();
        }
    }

    private sealed class KamidoriNaturalBootSink : ITraceSink
    {
        public readonly List<string> Entered = new();
        public Action<string>? OnEnter;
        public bool TracingSteps => true;

        public void Emit(in TraceEvent e)
        {
            if (e.Kind != TraceEventKind.FrameEnter || e.Name == null) return;
            Entered.Add(e.Name);
            OnEnter?.Invoke(e.Name);
        }
    }

    private sealed class NewGameInputHost : RecordingWaits
    {
        public VirtualMachine Vm = null!;
        private readonly int _titlePointerX;
        private readonly int _titlePointerY;
        private long _now;
        public int TitlePollSleeps;
        private bool _inGameStart;
        private bool _stopAtKamidoriAdvPage;
        private int _kamidoriAdvLineBaseline;
        private string _kamidoriAdvScene = "SC0000.BIN";
        private int _kamidoriAdvAudioBaseline;
        private int _gameStartPollSleeps;
        /// <summary>Stop the run at the next sleep of a frame or less, as TITLE's menu loop polls.</summary>
        public bool StopAtNextPollSleep;
        /// <summary>The longest sleep that is a menu loop's poll, in ms: 3 for 蒼海の皇女たち's TITLE (0xda).</summary>
        public long PollSleep { get; init; } = 1;
        public override long InputClockMilliseconds => _now;

        private readonly (int X, int Y)[] _gameStartPointers;
        private int _gameStartClicks;
        private readonly bool _movePointerOnto;

        /// <param name="gameStartPointer">Where GAMESTART's own page is clicked, for a game whose Game Start opens a
        /// page with a start button (魔導巧殻's 初期設定); without it GAMESTART gets the input callbacks alone.</param>
        /// <param name="gameStartPointers">Where GAMESTART's page is clicked, one point per click and the last one
        /// again after them, for a page that takes more than one (天冥のコンキスタ's scenario cards); it replaces
        /// gameStartPointer.</param>
        /// <param name="movePointerOnto">Move the pointer onto the title's entry from a pixel off before each press, as a
        /// player's does: a title that hit-tests only when the pointer has moved since it started (封緘のグラセスタ's
        /// TITLE seeds its last position at 0xe5) sees none from a pointer parked there since LOGO.</param>
        public NewGameInputHost(int titlePointerX = 400, int titlePointerY = 300, (int X, int Y)? gameStartPointer = null,
                                bool movePointerOnto = false, (int X, int Y)[]? gameStartPointers = null)
        {
            _titlePointerX = titlePointerX;
            _titlePointerY = titlePointerY;
            _gameStartPointers = gameStartPointers ?? (gameStartPointer is { } one ? [one] : []);
            _movePointerOnto = movePointerOnto;
        }

        public void BeginGameStart()
        {
            _inGameStart = true;
            _gameStartPollSleeps = 0;
            Vm.UpdateMouseButtonState(0x1, false);
            Vm.UpdateInputCallbackState(4, false);
            Vm.QueueInputCallback(10);
        }

        public void StopAtKamidoriAdvPage(string scene = "SC0000.BIN")
        {
            _stopAtKamidoriAdvPage = true;
            _kamidoriAdvScene = scene;
            _kamidoriAdvLineBaseline = Lines.Count;
            _kamidoriAdvAudioBaseline = AudioRequestCount;
        }

        public RecordingAudioDevice? AudioDevice;

        private int AudioRequestCount => AudioDevice?.Commands.Count ?? 0;

        public override void WaitForInput(Func<bool> serviceInputCallback)
        {
            if (_stopAtKamidoriAdvPage && Lines.Count > _kamidoriAdvLineBaseline)
                throw new ReachedKamidoriAdvPageException(
                    _kamidoriAdvScene, Lines[^1].Text,
                    Vm.Gfx.SnapshotVisibleObjects().Count,
                    AudioRequestCount - _kamidoriAdvAudioBaseline);
            base.WaitForInput(serviceInputCallback);
        }

        public override void Sleep(long duration)
        {
            if (StopAtNextPollSleep && duration <= 1) throw new ReachedTitleWaitException();
            base.Sleep(duration);
            _now += Math.Max(1, duration);
            if (duration > PollSleep) return;

            // TITLE's first menu entry is Game Start. Hold the pointer over its native 800x600
            // rectangle, then provide one complete primary-button edge to its raw input callback.
            int polls = _inGameStart ? ++_gameStartPollSleeps : ++TitlePollSleeps;
            int cycle = polls % 200;
            if (_inGameStart && polls <= 200) return;
            // Off the entry from 30 ms after the release to the next press, longer than the title's 16 ms callback.
            if (cycle == 150 && _movePointerOnto && !_inGameStart) Vm.UpdatePointer(_titlePointerX + 1, _titlePointerY + 1);
            if (cycle == 1)
            {
                int input = _inGameStart && polls <= 400 ? 0 : 4;
                if (!_inGameStart)
                {
                    Vm.UpdatePointer(_titlePointerX, _titlePointerY);
                    Vm.UpdateMouseButtonState(0x1, true);
                }
                else if (_gameStartPointers.Length > 0)
                {
                    var point = _gameStartPointers[Math.Min(_gameStartClicks++, _gameStartPointers.Length - 1)];
                    Vm.UpdatePointer(point.X, point.Y);
                    Vm.UpdateMouseButtonState(0x1, true);
                }
                Vm.UpdateInputCallbackState(input, true);
            }
            // TITLE polls its registered mouse callback every 50 ms and activates on the release edge.
            // Keep the button down through one callback, then release it before the next.
            else if (cycle == 120)
            {
                int input = _inGameStart && polls <= 400 ? 0 : 4;
                if (!_inGameStart || _gameStartPointers.Length > 0) Vm.UpdateMouseButtonState(0x1, false);
                Vm.UpdateInputCallbackState(input, false);
                Vm.QueueInputCallback(10); // native/main-thread release callback unlocks the menu input gate
            }
        }
    }

    private static NaturalBootResult RunNaturalNewGameToSc0000()
    {
        var table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4422");
        var scripts = Sys4ScriptProvider.Load(table);
        var host = new NewGameInputHost();
        var sink = new StopAtSc0000Sink();
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find("himegari")!;
        var vm = new VirtualMachine(scripts.RequireByName("SYSTEM4.BIN"), table, host,
            new VmOptions(MaxSteps: 5_000_000), scripts, sink,
            build: EngineBuilds.ForProfile(profile));
        host.Vm = vm;
        sink.OnEnter = name =>
        {
            if (name.Equals("GAMESTART.BIN", StringComparison.OrdinalIgnoreCase)) host.BeginGameStart();
        };

        var exception = Record.Exception(() => vm.Run());
        Assert.True(exception is ReachedSc0000Exception,
            $"halt={vm.HaltReason}; title_sleeps={host.TitlePollSleeps}; entered={string.Join(",", sink.Entered)}");
        return new NaturalBootResult(table, scripts, vm, host, sink);
    }

    [Fact]
    public void System4Root_NewGameSelectionNaturallyCallsSc0000()
    {
        var boot = RunNaturalNewGameToSc0000();
        var vm = boot.Vm;
        var host = boot.Host;
        var sink = boot.Sink;

        Assert.Equal(new[]
        {
            "SYSTEM4.BIN", "INITCONFIG.BIN", "INIT2.BIN",
        }, sink.Entered.Take(3));
        int logo = sink.Entered.IndexOf("LOGO.BIN");
        int opening = sink.Entered.IndexOf("OP.BIN");
        int init = sink.Entered.IndexOf("INIT.BIN");
        int title = sink.Entered.IndexOf("TITLE.BIN");
        Assert.True(logo >= 0 && logo < opening && opening < init && init < title,
            $"entered={string.Join(",", sink.Entered)}");
        Assert.Equal(new[] { (0x335fL, 42, 4L), (0x3364L, 42, 4L) }, host.ModalMovies);
        Assert.Contains("TITLE.BIN", sink.Entered);
        Assert.Contains("GAMESTART.BIN", sink.Entered);
        Assert.Contains("UNITECH.BIN", sink.Entered);
        Assert.Contains("CALCARR.BIN", sink.Entered);
        Assert.Equal("SC0000.BIN", sink.Entered[^1]);
        int baseBtanInit2 = sink.Entered.IndexOf("BTANINIT2.BIN");
        int appendAutorun = sink.Entered.IndexOf("$1$AUTORUN.BIN");
        int appendEbInit = sink.Entered.IndexOf("$1$EBINIT.BIN");
        int tune = sink.Entered.IndexOf("TUNE.BIN");
        Assert.Equal(new[] { 1 }, boot.Scripts.MountedAppendSelectors);
        Assert.True(baseBtanInit2 >= 0 && baseBtanInit2 < appendAutorun
            && appendAutorun < appendEbInit && appendEbInit < tune,
            $"entered={string.Join(",", sink.Entered)}");
        Assert.Equal(40, vm.Globals.GetValueOrDefault(0x7a37e + 81));       // append unit starting level
        Assert.Equal(0x0100002d, vm.Globals.GetValueOrDefault(0x6fb86 + 81)); // packed battle sprite
        Assert.Equal(1, vm.Globals.GetValueOrDefault(0));
        Assert.Equal(0x22, vm.Globals.GetValueOrDefault(0x699));
        Assert.Equal(1, vm.Globals.GetValueOrDefault(0x6c1));
        // The boot scripts own every value SC0000 reads: SYSTEM4@0x1ca copies the SFX channel table, and nothing
        // writes adv_hide_window_enabled, so it stays at the zero-filled bank's 0.
        Assert.Equal(new long[] { 0, 4, 5, 6, 9 },
            Enumerable.Range(0x6242c, 5).Select(address => vm.Globals.GetValueOrDefault(address)).ToArray());
        Assert.Equal(0, vm.Globals.GetValueOrDefault(0x62425));
        Assert.False(sink.SawStringEqualsStub);
        Assert.False(sink.SawUnitDataCopyStub);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    [Trait("Profile", "kamidori")]
    public void KamidoriSystem4Root_NewGameSelectionNaturallyCallsFirstAdvScene(
        bool translationOverlay)
    {
        string gameRoot = translationOverlay ? Paths.KamidoriTranslatedDir : Paths.KamidoriDir;
        string[] looseRoots = translationOverlay
            ? [Path.Combine(gameRoot, "patch"), gameRoot]
            : [gameRoot];
        var (reachedAdv, entered) = RunKamidoriNewGameToFirstAdvPage(gameRoot, looseRoots);
        Assert.Contains("TITLE.BIN", entered);
        Assert.Contains("GAMESTART.BIN", entered);
        Assert.Equal("SC0000.BIN", reachedAdv.ScriptName);
        Assert.NotEmpty(reachedAdv.Text);
        Assert.True(reachedAdv.VisibleObjectCount > 0);
        Assert.True(reachedAdv.AudioRequestCount > 0);
        Assert.Equal(reachedAdv.ScriptName, entered[^1]);
    }

    /// <summary>Mod loader gate 6 (plan M7): a fragment patched into the translated Kamidori SC0000
    /// (<c>patch/SC0000.bin</c>) links against the overlay base, and its line is the first ADV page of a natural
    /// new game.</summary>
    [Fact]
    [Trait("Profile", "kamidori")]
    public void KamidoriTranslatedPrologueFragmentIsTheFirstAdvPage()
    {
        string gameRoot = Paths.KamidoriTranslatedDir;
        string sys4Ini = Path.Combine(gameRoot, "SYS4INI.BIN");
        Assert.True(File.Exists(sys4Ini), $"translated Kamidori install not found at {gameRoot}");
        string[] baseRoots = [Path.Combine(gameRoot, "patch"), gameRoot];
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find("kamidori")!;
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, profile.EngineAbiId);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs);
        var store = new Sys4AssetStore(catalog, gameRoot, baseRoots);
        Ome.Mods.Linking.ModLinkBase linkBase = Ome.Mods.Linking.ModLinkBase.ForInstall("kamidori", TestEngine.Of("kamidori"), sys4Ini, catalog,
            store, table, Ome.Script.Abi.OpcodeContracts.Load(Paths.OpcodesJson),
            Ome.Mods.Linking.GameToolchain.Shipped("kamidori"));
        string source = Path.Combine(Paths.Repo, "oms", "examples", "mods", "example.kamidori-prologue-line");
        using var mod = Ome.Mods.Packages.ModPackage.Open(source);
        var link = Ome.Mods.Linking.ModLinker.Link(linkBase, [mod], []);
        Assert.True(link.Succeeded, link.Report.Render());

        string layer = Path.Combine(Path.GetTempPath(), "ome-gate6-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(layer);
        try
        {
            File.WriteAllBytes(Path.Combine(layer, "SC0000.BIN"), link.Scripts["SC0000.BIN"].Bytes);
            var (reachedAdv, _) = RunKamidoriNewGameToFirstAdvPage(gameRoot, [layer, ..baseRoots]);
            Assert.Equal("[OMS] A mod inserted this line before the prologue's first page.", reachedAdv.Text);
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>創刻のアテリアル's P2 gate (docs/adding-a-game.md, step 6): its own boot goes through the logo, whose
    /// fades are AGE 4.38D's polygon objects, and the title, which builds the 3D scene, to SC0000's first page, with
    /// no opcode skipped. Game Start goes straight to SC0000: GAMESTART.BIN shows no page of its own.</summary>
    [Fact]
    [Trait("Profile", "arterial")]
    public void ArterialSystem4Root_NewGameSelectionNaturallyReachesTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("arterial");
        // The title's Game Start entry (tools/drive/arterial.toml, title.start).
        var (reachedAdv, entered) = RunNewGameToFirstAdvPage("arterial", gameRoot, [gameRoot], 510, 284);
        Assert.Contains("LOGO.BIN", entered);
        Assert.Contains("TITLE.BIN", entered);
        Assert.Equal("SC0000.BIN", reachedAdv.ScriptName);
        Assert.EndsWith("重苦しい風が吹く。", reachedAdv.Text);
        Assert.True(reachedAdv.VisibleObjectCount > 0);
    }

    /// <summary>戦女神VERITA's P2 gate (docs/adding-a-game.md, step 6): its own boot goes through the title to SC0000's
    /// first page, with no opcode skipped. Game Start goes straight to SC0000, as on native AGE
    /// (tools/drive/scenarios/verita-opening.steps).</summary>
    [Fact]
    [Trait("Profile", "verita")]
    public void VeritaSystem4Root_NewGameSelectionNaturallyReachesTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("verita");
        // The title's Game Start entry (tools/drive/verita.toml, title.start).
        var (reachedAdv, entered) = RunNewGameToFirstAdvPage("verita", gameRoot, [gameRoot], 183, 338);
        Assert.Contains("TITLE.BIN", entered);
        Assert.Equal("SC0000.BIN", reachedAdv.ScriptName);
        Assert.EndsWith("フレスラント王国の国土の大半を占める広大なマータ砂漠。", reachedAdv.Text);
        Assert.True(reachedAdv.VisibleObjectCount > 0);
    }

    /// <summary>戦女神ZERO's P2 gate (docs/adding-a-game.md, step 6): its own boot goes through the logo and opening
    /// movies and the title, then GAMESTART's game-mode box (BUNKI), whose 通常 goes to SC0000's first page, with no
    /// opcode skipped (tools/drive/scenarios/bg0-opening.steps).</summary>
    [Fact]
    [Trait("Profile", "bg0")]
    public void Bg0System4Root_NewGameSelectionNaturallyReachesTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("bg0");
        // The title's Game Start entry (tools/drive/bg0.toml, title.start).
        var (reachedAdv, entered) = RunNewGameToFirstAdvPage("bg0", gameRoot, [gameRoot], 700, 95);
        Assert.Contains("TITLE.BIN", entered);
        Assert.Contains("GAMESTART.BIN", entered);
        Assert.Contains("BUNKI.BIN", entered);
        Assert.Equal("SC0000.BIN", reachedAdv.ScriptName);
        Assert.EndsWith("「よし、これでこっちの動きは封じた！」", reachedAdv.Text);
        Assert.True(reachedAdv.VisibleObjectCount > 0);
    }

    /// <summary>蒼海の皇女たち's P2 gate (docs/adding-a-game.md, step 6): its own boot goes through the logo movie and the
    /// title to SC0100's first page, with no opcode skipped (tools/drive/scenarios/soukai-opening.steps).</summary>
    [Fact]
    [Trait("Profile", "soukai")]
    public void SoukaiSystem4Root_NewGameSelectionNaturallyReachesTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("soukai");
        // The title's GameStart entry (tools/drive/soukai.toml, title.start).
        var (reachedAdv, entered) = RunNewGameToFirstAdvPage("soukai", gameRoot, [gameRoot], 410, 314,
                                                          firstScene: "SC0100.BIN", movePointerOnto: true,
                                                          pollSleep: 3);
        Assert.Contains("TITLE.BIN", entered);
        Assert.Contains("GAMESTART.BIN", entered);
        Assert.Equal("SC0100.BIN", reachedAdv.ScriptName);
        Assert.EndsWith("「艦長に、注目！」", reachedAdv.Text);
        Assert.True(reachedAdv.VisibleObjectCount > 0);
    }

    /// <summary>蒼海のヴァルキュリア's P2 gate (docs/adding-a-game.md, step 6): its own boot goes through the logo movie, the
    /// title and the prologue's movie to SC0000's first page, with no opcode skipped
    /// (tools/drive/scenarios/soukaiv-opening.steps).</summary>
    [Fact]
    [Trait("Profile", "soukaiv")]
    public void SoukaivSystem4Root_NewGameSelectionNaturallyReachesTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("soukaiv");
        // The title's GAME START entry (tools/drive/soukaiv.toml, title.start).
        var (reachedAdv, entered) = RunNewGameToFirstAdvPage("soukaiv", gameRoot, [gameRoot], 815, 346,
                                                          movePointerOnto: true, pollSleep: 3);
        Assert.Contains("TITLE.BIN", entered);
        Assert.Contains("GAMESTART.BIN", entered);
        Assert.Contains("PROLOGUE.BIN", entered);
        Assert.Equal("SC0000.BIN", reachedAdv.ScriptName);
        Assert.EndsWith("「深度１２０！　艦首を上げろ！」", reachedAdv.Text);
        Assert.True(reachedAdv.VisibleObjectCount > 0);
    }

    /// <summary>P2 (docs/adding-a-game.md): 魔導巧殻's own boot reaches SC0000's first page with no opcode skipped,
    /// through the title, GAMESTART's 初期設定 page and the PROLOGUE movie.</summary>
    [Fact]
    [Trait("Profile", "koukaku")]
    public void KoukakuSystem4Root_NewGameSelectionNaturallyReachesTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("koukaku");
        // The title's Game Start entry and GAMESTART's ゲーム開始 (tools/drive/koukaku.toml, title.start and
        // start.begin).
        var (reachedAdv, entered) = RunNewGameToFirstAdvPage("koukaku", gameRoot, [gameRoot], 160, 560, (995, 475),
                                                          maxSteps: 20_000_000);   // SC0000 comes after 8.9M steps
        Assert.Contains("TITLE.BIN", entered);
        Assert.Contains("GAMESTART.BIN", entered);
        Assert.Contains("PROLOGUE.BIN", entered);
        Assert.Equal("SC0000.BIN", reachedAdv.ScriptName);
        // The two U+E000 are cp932 0xF040, a glyph of the game's own (SC0000.BIN's string at 0x10d91).
        Assert.EndsWith("一面を覆い尽くす、焼け焦げた木々や兵\uE000\uE000。", reachedAdv.Text);
        Assert.True(reachedAdv.VisibleObjectCount > 0);
    }

    /// <summary>P2 (docs/adding-a-game.md): 天秤のLa DEA。's own boot reaches SC0000's first page with no opcode
    /// skipped, through the title and GAMESTART's 初期設定 page. SYSTEM4 stops and levels the three voices as it boots
    /// (ops 0x2f6 and 0x2f8), and the page plays its voice after stopping them.</summary>
    [Fact]
    [Trait("Profile", "ladea")]
    public void LaDeaSystem4Root_NewGameSelectionNaturallyReachesTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("ladea");
        // The title's Game Start entry and GAMESTART's ゲーム開始 (tools/drive/ladea.toml, title.start and start.begin).
        var (reachedAdv, entered) = RunNewGameToFirstAdvPage("ladea", gameRoot, [gameRoot], 160, 620, (1005, 638),
                                                          maxSteps: 20_000_000);
        Assert.Contains("TITLE.BIN", entered);
        Assert.Contains("GAMESTART.BIN", entered);
        Assert.Equal("SC0000.BIN", reachedAdv.ScriptName);
        Assert.Equal("神殺しと呼ばれる男がいる。", reachedAdv.Text);
        Assert.True(reachedAdv.VisibleObjectCount > 0);
    }

    /// <summary>P2 (docs/adding-a-game.md): 神のラプソディ's own boot reaches SC0000's first page with no opcode
    /// skipped, through the logo, the title and GAMESTART's 初期設定 page. The page is 悠久に近しき刻の彼方 and the
    /// extended font's joined dash (CP932 0xF041 and 0xF043, U+E001 and U+E003), drawn in six runs around the ruby
    /// over 悠久, 刻 and 彼方, so the last line the host hears is the dash.</summary>
    [Fact]
    [Trait("Profile", "rhapsody")]
    public void RhapsodySystem4Root_NewGameSelectionNaturallyReachesTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("rhapsody");
        // The title's Game Start entry and GAMESTART's ゲーム開始 (tools/drive/rhapsody.toml, title.start and
        // start.begin).
        var (reachedAdv, entered) = RunNewGameToFirstAdvPage("rhapsody", gameRoot, [gameRoot], 1000, 335, (1015, 652),
                                                          maxSteps: 20_000_000);
        Assert.Contains("LOGO.BIN", entered);
        Assert.Contains("TITLE.BIN", entered);
        Assert.Contains("GAMESTART.BIN", entered);
        Assert.Equal("SC0000.BIN", reachedAdv.ScriptName);
        Assert.Equal("", reachedAdv.Text);
        Assert.True(reachedAdv.VisibleObjectCount > 0);
    }

    /// <summary>P2 (docs/adding-a-game.md): 珊海王の円環's own boot reaches the tutorial's first page with no opcode
    /// skipped, through the title and GAMESTART's scenario posters, whose first, チュートリアル編, is selected at first;
    /// 開始 starts it at SC0700 (tools/drive/scenarios/sankai-opening.steps).</summary>
    [Fact]
    [Trait("Profile", "sankai")]
    public void SankaiSystem4Root_NewGameSelectionNaturallyReachesTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("sankai");
        // The title's Game Start entry and GAMESTART's 開始 (tools/drive/sankai.toml, title.start and start.begin).
        var (reachedAdv, entered) = RunNewGameToFirstAdvPage("sankai", gameRoot, [gameRoot], 418, 405, (1010, 675),
                                                          maxSteps: 20_000_000, firstScene: "SC0700.BIN");
        Assert.Contains("TITLE.BIN", entered);
        Assert.Contains("GAMESTART.BIN", entered);
        Assert.Equal("SC0700.BIN", reachedAdv.ScriptName);
        Assert.Equal("「おかえりなさいませ、ご主人様。ボクの名前はアナスタシア。ここからはゲームのチュートリアルなのです」",
                     reachedAdv.Text);
        Assert.True(reachedAdv.VisibleObjectCount > 0);
    }

    /// <summary>P2 (docs/adding-a-game.md): 天結いキャッスルマイスター's own boot reaches the prologue's first page with
    /// no opcode skipped, through the title and GAMESTART's settings; ゲーム開始 starts the narration at SN0000 through
    /// NOVEL (tools/drive/scenarios/amayui-opening.steps).</summary>
    [Fact]
    [Trait("Profile", "amayui")]
    public void AmayuiSystem4Root_NewGameSelectionNaturallyReachesTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("amayui");
        // The title's Game Start entry and GAMESTART's ゲーム開始 (tools/drive/amayui.toml, title.start and start.begin).
        var (reachedAdv, entered) = RunNewGameToFirstAdvPage("amayui", gameRoot, [gameRoot], 1178, 370, (810, 603),
                                                          maxSteps: 20_000_000, firstScene: "SN0000.BIN");
        Assert.Contains("TITLE.BIN", entered);
        Assert.Contains("GAMESTART.BIN", entered);
        Assert.Contains("NOVEL.BIN", entered);
        Assert.Equal("SN0000.BIN", reachedAdv.ScriptName);
        Assert.Equal("呼ばれる神々の戦いがあった。", reachedAdv.Text);
        Assert.True(reachedAdv.VisibleObjectCount > 0);
    }

    /// <summary>P2 (docs/adding-a-game.md): 封緘のグラセスタ's own boot reaches the prologue's first page with no
    /// opcode skipped, through the title and GAMESTART's settings; ゲーム開始 starts the narration at SN0000 through NOVEL
    /// (tools/drive/scenarios/fuukan-opening.steps).</summary>
    [Fact]
    [Trait("Profile", "fuukan")]
    public void FuukanSystem4Root_NewGameSelectionNaturallyReachesTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("fuukan");
        // The title's Game Start entry and GAMESTART's ゲーム開始 (tools/drive/fuukan.toml, title.start and start.begin).
        var (reachedAdv, entered) = RunNewGameToFirstAdvPage("fuukan", gameRoot, [gameRoot], 1080, 160, (1237, 798),
                                                          maxSteps: 20_000_000, firstScene: "SN0000.BIN",
                                                          movePointerOnto: true);
        Assert.Contains("TITLE.BIN", entered);
        Assert.Contains("GAMESTART.BIN", entered);
        Assert.Contains("NOVEL.BIN", entered);
        Assert.Equal("SN0000.BIN", reachedAdv.ScriptName);
        Assert.Equal("連邦』両国における争いがたびたび行われていた。", reachedAdv.Text);
        Assert.True(reachedAdv.VisibleObjectCount > 0);
    }

    /// <summary>P2 (docs/adding-a-game.md): 天冥のコンキスタ's own boot reaches the prologue's first page with no
    /// opcode skipped, through the title and GAMESTART's scenario cards: a new profile shows the newest card, two clicks
    /// on its left arrow reach メインシナリオ, and its name plate starts the narration at SN0000 through NOVEL
    /// (tools/drive/scenarios/tenmei-opening.steps).</summary>
    [Fact]
    [Trait("Profile", "tenmei")]
    public void TenmeiSystem4Root_NewGameSelectionNaturallyReachesTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("tenmei");
        // The title's GAME START, then GAMESTART's start.previous twice and start.begin (tools/drive/tenmei.toml).
        var (reachedAdv, entered) = RunNewGameToFirstAdvPage("tenmei", gameRoot, [gameRoot], 480, 480,
                                                          maxSteps: 20_000_000, firstScene: "SN0000.BIN",
                                                          movePointerOnto: true,
                                                          gameStartPointers: [(912, 688), (912, 688), (1140, 688)]);
        Assert.Contains("TITLE.BIN", entered);
        Assert.Contains("GAMESTART.BIN", entered);
        Assert.Contains("NOVEL.BIN", entered);
        Assert.Equal("SN0000.BIN", reachedAdv.ScriptName);
        Assert.Equal("が勢力圏として治めていた。", reachedAdv.Text);
        Assert.True(reachedAdv.VisibleObjectCount > 0);
    }

    /// <summary>P2 (docs/adding-a-game.md): 天結いラビリンスマイスター's own boot reaches the prologue's first page with no
    /// opcode skipped, through the title's Game Start and GAMESTART's 初期設定, whose 探索開始 starts the narration at
    /// SN0000 through NOVEL (tools/drive/scenarios/labyrinth-opening.steps).</summary>
    [Fact]
    [Trait("Profile", "labyrinth")]
    public void LabyrinthSystem4Root_NewGameSelectionNaturallyReachesTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("labyrinth");
        // The title's Game Start, then GAMESTART's start.begin (tools/drive/labyrinth.toml).
        var (reachedAdv, entered) = RunNewGameToFirstAdvPage("labyrinth", gameRoot, [gameRoot], 415, 450,
                                                          maxSteps: 20_000_000, firstScene: "SN0000.BIN",
                                                          movePointerOnto: true, gameStartPointers: [(413, 825)]);
        Assert.Contains("TITLE.BIN", entered);
        Assert.Contains("GAMESTART.BIN", entered);
        Assert.Contains("NOVEL.BIN", entered);
        Assert.Equal("SN0000.BIN", reachedAdv.ScriptName);
        Assert.Equal("がありました。", reachedAdv.Text);
        Assert.True(reachedAdv.VisibleObjectCount > 0);
    }

    /// <summary>P2 (docs/adding-a-game.md): 百千の定にかわたれし剋's own boot, the first of a SYS5 game, reaches the prologue's
    /// first page with no opcode skipped, through the title's Game Start and GAMESTART's 初期設定, whose ゲームを開始する
    /// starts the narration at SN0000 through NOVEL (tools/drive/scenarios/hyakusen-opening.steps).</summary>
    [Fact]
    [Trait("Profile", "hyakusen")]
    public void HyakusenSystem5Root_NewGameSelectionNaturallyReachesTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("hyakusen");
        // The title's Game Start, then GAMESTART's start.begin (tools/drive/hyakusen.toml).
        var (reachedAdv, entered) = RunNewGameToFirstAdvPage("hyakusen", gameRoot, [gameRoot], 300, 440,
                                                          maxSteps: 40_000_000, firstScene: "SN0000.BIN",
                                                          movePointerOnto: true, gameStartPointers: [(1160, 760)]);
        Assert.Contains("TITLE.BIN", entered);
        Assert.Contains("GAMESTART.BIN", entered);
        Assert.Contains("NOVEL.BIN", entered);
        Assert.Equal("SN0000.BIN", reachedAdv.ScriptName);
        Assert.Equal("ラウルバーシュ大陸南方、絹の海に面するセテトリ地方\ue001\ue003", reachedAdv.Text);
        Assert.True(reachedAdv.VisibleObjectCount > 0);
    }

    /// <summary>M1's sample package (docs/adding-a-game.md, section 1) for 百千の定にかわたれし剋: its line is the first page of
    /// scene 1 in SC0000, past SN0000's narration, and holds letters CP932 lacks. The scene pass enters SC0000 twice: scene 0
    /// only hands the prologue to NOVEL.</summary>
    [Fact]
    [Trait("Profile", "hyakusen")]
    public void HyakusenPrologueFragmentIsTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("hyakusen");
        string layer = LinkedExample("hyakusen", "example.hyakusen-prologue-line");
        try
        {
            Assert.Equal(["SC0000.BIN"], Directory.EnumerateFiles(layer).Select(Path.GetFileName));
            var (reachedAdv, entered) = RunNewGameToFirstAdvPage(
                "hyakusen", gameRoot, [layer, gameRoot], 300, 440, maxSteps: 40_000_000, firstScene: "SC0000.BIN",
                firstSceneEntry: 2, movePointerOnto: true, gameStartPointers: [(1160, 760)]);
            Assert.Contains("SN0000.BIN", entered);
            Assert.Equal("SC0000.BIN", reachedAdv.ScriptName);
            Assert.Equal("[OMS] A mod inserted this line before the first scene's opening page. Déjà vu, naïve, Zürich.", reachedAdv.Text);
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>A scene of a mod's own in 百千の定にかわたれし剋 (docs/modding/games/hyakusen.md, "A scene of its own"): the mod's
    /// catalog comes after the game's own appends, INIT2's op 0x143 runs its AUTO, and GAMESTART's end names its scene.</summary>
    [Fact]
    [Trait("Profile", "hyakusen")]
    public void HyakusenNewSceneModPlaysItsSceneBeforeTheStorysFirst()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("hyakusen");
        string layer = LinkedExample("hyakusen", "example.hyakusen-new-scene");
        try
        {
            Assert.Equal(["APPEND03.AAI", "APPEND03.ALF", "GAMESTART.BIN"],
                         Directory.EnumerateFiles(layer).Select(Path.GetFileName).Order(StringComparer.Ordinal));
            var (reachedAdv, entered) = RunNewGameToFirstAdvPage(
                "hyakusen", gameRoot, [layer, gameRoot], 300, 440, maxSteps: 40_000_000, firstScene: "$3$SCENE.BIN",
                movePointerOnto: true, gameStartPointers: [(1160, 760)], appendRoot: layer);
            Assert.Equal("$3$SCENE.BIN", reachedAdv.ScriptName);
            Assert.Equal("[OMS] This scene is in the mod's own catalog, and a new game plays it before the story's first one.",
                         reachedAdv.Text);
            Assert.Contains("$3$AUTO.BIN", entered);
            Assert.DoesNotContain("SC0000.BIN", entered);
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>A new game of めいどいんばに～ (AGE 0.87D): the player holds the confirm key through the opening movie and
    /// lets go at the title, presses it there on 初めから, and stops at the first page. The clock is the instructions'
    /// (this engine's title and its scenes wait in loops that ask for the time) and the waits'.</summary>
    private sealed class MaidInBunnyNewGame : RecordingWaits, IInputAndWaits, ITraceSink
    {
        private const int Confirm = 0x5a;   // Z, which SYSTEM3 gives action 4
        private const int TitleLoop = 0x3ba;
        private const int StepsInAMillisecond = 20;

        private long _now, _steps, _titleLoopSince = -1;
        public VirtualMachine Vm = null!;
        public readonly List<string> Entered = [];

        public bool TracingSteps => true;
        public override long InputClockMilliseconds => _now;

        public void Emit(in TraceEvent e)
        {
            if (e.Kind == TraceEventKind.FrameEnter && e.Name != null)
            {
                Entered.Add(e.Name);
                Vm.UpdateKeyboardVirtualKeyState(Confirm, e.Name == "OP.BIN");
            }
            if (e.Kind != TraceEventKind.Step) return;
            if (++_steps % StepsInAMillisecond == 0) _now++;
            if (e.Ins?.Offset != TitleLoop || Vm.DebugFrame?.CurrentScript != "TITLE.BIN") return;
            if (_titleLoopSince < 0) (_titleLoopSince, _) = (_now, Vm.UpdateKeyboardVirtualKeyState(Confirm, false));
            if (_now - _titleLoopSince == 1000) Vm.UpdateKeyboardVirtualKeyState(Confirm, true);
        }

        public override void Sleep(long duration)
        {
            base.Sleep(duration);
            _now += duration;
        }

        // Its first page ends the run.
        bool IInputAndWaits.WaitForSurfaceText(SurfaceTextWait wait, Func<long, long?> service, bool newPage)
        {
            if (wait == SurfaceTextWait.Page) throw new ReachedTitleWaitException();
            return false;       // the interpreter shows the rest of the run
        }
    }

    /// <summary>The installed めいどいんばに～, with the files a link made: the layer's longer list in place of the install's,
    /// and its loose scripts before the install's.</summary>
    private static (Sys4AssetCatalog Catalog, Sys4AssetStore Store, OpcodeTable Table, string GameRoot) MaidInBunny(
        Ome.Mods.Linking.MountedModLayer? layer = null)
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("maidinbunny");
        string catalogFile = Path.Combine(gameRoot, "SYS3INI.BIN");
        Assert.True(File.Exists(catalogFile), $"maidinbunny install not found at {gameRoot}");
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(catalogFile, TestEngine.Of("maidinbunny").NewFiles,
                                                         layer == null ? [] : [layer.CatalogDirectory]);
        var store = layer == null ? new Sys4AssetStore(catalog, gameRoot, [gameRoot])
                                  : new Sys4AssetStore(catalog, gameRoot, layer.LooseRoot, gameRoot);
        return (catalog, store, OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3087"), gameRoot);
    }

    /// <summary>Links an example mod of the repository against the installed めいどいんばに～ into <paramref name="folder"/>.</summary>
    private static Ome.Mods.Linking.MountedModLayer LinkedMaidInBunnyExample(string example, string folder)
    {
        var (catalog, store, table, gameRoot) = MaidInBunny();
        var linkBase = Ome.Mods.Linking.ModLinkBase.ForInstall("maidinbunny", TestEngine.Of("maidinbunny"),
            Path.Combine(gameRoot, "SYS3INI.BIN"), catalog, store, table,
            Ome.Script.Abi.OpcodeContracts.Load(Paths.OpcodesJson), Ome.Mods.Linking.GameToolchain.Shipped("maidinbunny"));
        using var mod = Ome.Mods.Packages.ModPackage.Open(Path.Combine(Paths.Repo, "oms", "examples", "mods", example));
        var prepared = Ome.Mods.Linking.ModStack.Prepare(linkBase, [mod], [], folder);
        Assert.True(prepared.Succeeded, prepared.Report.Render());
        return prepared.Layer!;
    }

    /// <summary>M1's sample package (docs/adding-a-game.md, section 1): the example fragment links against めいどいんばに～'s
    /// prologue through the game's ADV module, and its page is the first of a natural new game.</summary>
    [Fact]
    [Trait("Profile", "maidinbunny")]
    public void MaidInBunnyPrologueFragmentIsTheFirstPage()
    {
        string folder = Directory.CreateTempSubdirectory("ome-maidinbunny-line-").FullName;
        try
        {
            var layer = LinkedMaidInBunnyExample("example.maidinbunny-prologue-line", folder);
            var player = RunMaidInBunnyNewGame(MaidInBunny(layer)).Player;
            Assert.Equal("S_001.BIN", player.Entered[^1]);
            Assert.Equal(["エレナ", "　[OMS] A mod put this page first."], player.Lines.Select(line => line.Text));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    /// <summary>A mod's own script and picture in めいどいんばに～, at numbers past the game's list (SYS3 mods design §5.2): the
    /// first room gets a signpost of the mod's, a wall under it and an event cell before it, which runs the mod's scene.</summary>
    [Fact]
    [Trait("Profile", "maidinbunny")]
    public void MaidInBunnySignpostModPutsItsPostAndItsSceneIntoTheFirstRoom()
    {
        string folder = Directory.CreateTempSubdirectory("ome-maidinbunny-sign-").FullName;
        try
        {
            var layer = LinkedMaidInBunnyExample("example.maidinbunny-signpost", folder);
            Assert.Equal([("SIGN.AGF", 0xc4f), ("SIGN.BIN", 0xc4e)],
                         layer.Manifest.Numbers!["example.maidinbunny-signpost"].Select(pair => (pair.Key, pair.Value)).Order());
            var (catalog, store, table, _) = MaidInBunny(layer);
            var scripts = new Sys4ScriptProvider(table, catalog, store);
            EngineBuild build = EngineBuilds.Age087D;
            var graphics = new Graphics(new ResourceMap(catalog, store), new FrameClock(), catalog.LogicalCanvas,
                                        pictures: build.Rules.Gfx.Pictures);
            var memory = new ScriptMemory();
            var player = new SurfacePages();
            VirtualMachine Run(Script script)
            {
                var vm = new VirtualMachine(script, table, player, provider: scripts, build: build, graphics: graphics, memory: memory);
                // The scene ends by loading Elena's own pictures again, which her clothes choose in play.
                foreach (int picture in new[] { 0xa07, 0xa08, 0xa09, 0xa0a }) vm.SeedGlobal(picture, 0xb);
                vm.Run();
                Assert.Equal("exit", vm.HaltReason);
                return vm;
            }
            var cells = Run(scripts.RequireByName("MAP_E07B.BIN")).Globals;
            const int Cell = 7 * 17 + 9, Post = 4;          // object 0 is Elena, and 1 to 3 are the room's enemies
            Assert.Equal((5L, 1L, 8L, 0xc4eL), (cells[0x4ca], cells[0x4 + Cell - 17], cells[0x4 + Cell], cells[0x102 + Cell]));
            Assert.Equal((360L, 220L, 0xaL), (cells[0x2d5 + Post], cells[0x339 + Post], cells[0x465 + Post]));
            Assert.Equal((40, 60), (graphics.SurfacePixels(0xa)!.Width, graphics.SurfacePixels(0xa)!.Height));
            Run(scripts.GetById(0xc4e)!);
            Assert.Equal(["　", "　　　　　　[OMS] This post is a mod's work.", "エレナ", "　Nobody told me there", "　was a signpost here."],
                         player.Lines.Select(line => line.Text));
        }
        finally
        {
            Directory.Delete(folder, recursive: true);
        }
    }

    /// <summary>Shows each text whole and goes on at the end of each page.</summary>
    private sealed class SurfacePages : RecordingWaits, IInputAndWaits
    {
        bool IInputAndWaits.WaitForSurfaceText(SurfaceTextWait wait, Func<long, long?> service, bool newPage) => false;
    }

    [Fact]
    [Trait("Profile", "maidinbunny")]
    public void MaidInBunnySystem3Root_NewGameSelectionNaturallyReachesTheFirstPage()
    {
        var (player, graphics, rig, saved) = RunMaidInBunnyNewGame(MaidInBunny());
        Assert.Equal(["SYSTEM3.BIN", "TITLE.BIN", "OP.BIN", "INIT2.BIN", "S_001.BIN"], player.Entered);
        Assert.Equal(["エレナ", "　よし・・・・・と", "　お掃除終わり"], player.Lines.Select(line => line.Text));
        // The scene, Elena's portrait (an ear) and the message window over both, as native AGE has them there.
        Assert.Equal((640, 480), (graphics.SurfacePixels(0)!.Width, graphics.SurfacePixels(0)!.Height));
        Assert.Equal([4, 33, 47, 255], graphics.PixelAt(0, 320, 220));
        Assert.Equal([233, 234, 243, 255], graphics.PixelAt(0, 100, 250));
        Assert.Equal([200, 198, 193, 255], graphics.PixelAt(0, 620, 460));
        // The disc's music: the title's and S_001's. The key held here ends the opening before its own (track 2).
        Assert.Equal(["play 11 M_BUNNY.img track 15 loop 0.0dB", "play 11 M_BUNNY.img track 6 loop 0.0dB"],
                     rig.Device.Commands.Where(command => command.StartsWith("play 11 ", StringComparison.Ordinal)));
        // S_001 has marked the shared save (0x53, 0x58).
        Assert.Equal(["SAVEX.DAT"], saved);
    }

    /// <summary>Boots めいどいんばに～ and starts a new game, whose first page ends the run. Returns the names of the save files
    /// it wrote too.</summary>
    private static (MaidInBunnyNewGame Player, Graphics Graphics, AudioRig Rig, string?[] Saved) RunMaidInBunnyNewGame(
        (Sys4AssetCatalog Catalog, Sys4AssetStore Store, OpcodeTable Table, string GameRoot) game)
    {
        var (catalog, store, table, gameRoot) = game;
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find("maidinbunny")!;
        var scripts = new Sys4ScriptProvider(table, catalog, store);
        EngineBuild build = EngineBuilds.ForProfile(profile);
        var graphics = new Graphics(new ResourceMap(catalog, store), new FrameClock(), catalog.LogicalCanvas,
                                    pictures: build.Rules.Gfx.Pictures);
        string saveFolder = Directory.CreateTempSubdirectory("ome-maidinbunny-boot-").FullName;
        try
        {
            NativeSaveIdentity identity = profile.Persistence.ResolveNativeIdentity(
                catalog.StartupSettings, build.Rules.Saves);
            var saves = new SavesAndSettings(store: new DirectoryNativeDatStore(saveFolder, identity),
                                             saveFileNames: id => catalog.ResolvePacked(id)?.Name);
            var rig = new AudioRig(rules: build.Rules.Audio, assets: new ResourceAudioAssets(
                new ResourceMap(catalog, store), disc: DiscMusic.Open(gameRoot)));
            var player = new MaidInBunnyNewGame();
            var vm = new VirtualMachine(scripts.RequireByName(profile.NaturalBootScript), table, player,
                                        new VmOptions(MaxSteps: 20_000_000), scripts, player, build: build, saves: saves,
                                        skipAndAuto: rig.Skip, audio: rig.Audio, tick: rig.Tick, graphics: graphics);
            player.Vm = vm;
            Exception? end = Record.Exception(() => vm.Run());
            Assert.True(end is ReachedTitleWaitException,
                        $"exception={end}; halt={vm.HaltReason}; entered={string.Join(",", player.Entered)}");
            Assert.Null(vm.CompatibilityFailure);
            Assert.Empty(player.Warnings);
            return (player, graphics, rig, Directory.EnumerateFiles(saveFolder).Select(Path.GetFileName).ToArray());
        }
        finally
        {
            Directory.Delete(saveFolder, recursive: true);
        }
    }

    /// <summary>The player of a SYS3 game whose title and choices poll the mouse between sleeps: it presses each of
    /// <paramref name="choices"/> in the script that asks, and ends the run at a text wait.</summary>
    /// <param name="choices">For a script by its name, the point it presses. One that asks twice has two, the second
    /// pressed <see cref="NextChoice"/> after the first.</param>
    private sealed class System3NewGame(params (string Script, int X, int Y)[] choices) : RecordingWaits, ITraceSink
    {
        private readonly Stack<string> _running = [];
        private long _now, _since;
        private string? _asking;
        private const long NextChoice = 5000;
        public VirtualMachine Vm = null!;
        /// <summary>The text wait the run ends at: 1 is the first.</summary>
        public int LastPage = 1;
        public readonly List<string> Entered = [];

        public bool TracingSteps => false;
        public override long InputClockMilliseconds => _now;

        public void Emit(in TraceEvent e)
        {
            if (e.Kind == TraceEventKind.FrameEnter)
            {
                _running.Push(e.Name ?? "");
                if (e.Name != null) Entered.Add(e.Name);
            }
            else if (e.Kind == TraceEventKind.FrameExit) _running.TryPop(out _);
        }

        public override void Sleep(long duration)
        {
            base.Sleep(duration);
            _now += Math.Max(1, duration);
            // The innermost of them: one can call the next, and a script that asks draws through others that it calls.
            string? script = _running.FirstOrDefault(name => choices.Any(choice => choice.Script == name));
            if (script != _asking) (_asking, _since) = (script, _now);
            if (script == null) return;
            // Its callback runs every 100 ms, finds the choice under a pointer that moved, and takes it on the release.
            (string Script, int X, int Y)[] asked = [.. choices.Where(choice => choice.Script == script)];
            long turn = Math.Min((_now - _since) / NextChoice, asked.Length - 1), here = _now - _since - turn * NextChoice;
            Vm.UpdatePointer(asked[turn].X, here < 300 ? 200 : asked[turn].Y);
            Vm.UpdateMouseButtonState(0x1, here is >= 600 and < 900);
        }

        public override void WaitForInput(Func<bool> serviceInputCallback)
        {
            if (++Waits >= LastPage) throw new ReachedTitleWaitException();
        }
    }

    /// <summary>Boots 戦女神2, starts a new game and runs to that text wait (<see cref="RunSystem3NewGame"/>).</summary>
    private static (System3NewGame Player, Graphics Graphics, AudioRig Rig) RunIkusaMegami2NewGame(
        int lastPage = 1, string? layer = null)
        => RunSystem3NewGame("bg2", new System3NewGame(("TITLE.BIN", 400, 307)) { LastPage = lastPage }, layer);

    /// <summary>Boots a SYS3 game that keeps its music in files, and runs it until its player ends the run.
    /// <paramref name="layer"/> is a folder of files a link made: loose scripts, which win over the install's, and append
    /// catalogs.</summary>
    private static (System3NewGame Player, Graphics Graphics, AudioRig Rig) RunSystem3NewGame(
        string game, System3NewGame player, string? layer = null)
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall(game);
        string catalogFile = Path.Combine(gameRoot, "SYS3INI.BIN");
        Assert.True(File.Exists(catalogFile), $"{game} install not found at {gameRoot}");
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find(game)!;
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, profile.EngineAbiId);
        string[] layers = layer == null ? [] : [layer];
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(catalogFile, NewFiles.AppendCatalogs, layers);
        var store = new Sys4AssetStore(catalog, gameRoot, [.. layers, gameRoot]);
        var scripts = new Sys4ScriptProvider(table, catalog, store);
        EngineBuild build = EngineBuilds.ForProfile(profile);
        var graphics = new Graphics(new ResourceMap(catalog, store), new FrameClock(), catalog.LogicalCanvas,
                                    pictures: build.Rules.Gfx.Pictures);
        var rig = new AudioRig(rules: build.Rules.Audio, assets: new ResourceAudioAssets(new ResourceMap(catalog, store)));
        var vm = new VirtualMachine(scripts.RequireByName(profile.NaturalBootScript), table, player,
                                    new VmOptions(MaxSteps: 40_000_000), scripts, player, build: build,
                                    skipAndAuto: rig.Skip, audio: rig.Audio, tick: rig.Tick, graphics: graphics);
        player.Vm = vm;
        Exception? end = Record.Exception(() => vm.Run());
        Assert.True(end is ReachedTitleWaitException,
                    $"exception={end}; halt={vm.HaltReason}; entered={string.Join(",", player.Entered)}");
        Assert.Null(vm.CompatibilityFailure);
        Assert.Empty(player.Warnings);
        return (player, graphics, rig);
    }

    /// <summary>Links an example mod of the repository against the installed game, one of SYS3 with append catalogs, and
    /// writes what the link made into a folder, which the caller deletes.</summary>
    private static string LinkedSystem3Example(string game, string example)
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall(game);
        string catalogFile = Path.Combine(gameRoot, "SYS3INI.BIN");
        Assert.True(File.Exists(catalogFile), $"{game} install not found at {gameRoot}");
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, GameProfileRegistry.BuiltIn.Find(game)!.EngineAbiId);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(catalogFile, NewFiles.AppendCatalogs);
        Ome.Mods.Linking.ModLinkBase linkBase = Ome.Mods.Linking.ModLinkBase.ForInstall(game, TestEngine.Of(game),
            catalogFile, catalog, new Sys4AssetStore(catalog, gameRoot, [gameRoot]), table,
            Ome.Script.Abi.OpcodeContracts.Load(Paths.OpcodesJson), Ome.Mods.Linking.GameToolchain.Shipped(game));
        using var mod = Ome.Mods.Packages.ModPackage.Open(Path.Combine(Paths.Repo, "oms", "examples", "mods", example));
        var link = Ome.Mods.Linking.ModLinker.Link(linkBase, [mod], []);
        Assert.True(link.Succeeded, link.Report.Render());
        string layer = Directory.CreateTempSubdirectory($"ome-{game}-").FullName;
        foreach (var (name, script) in link.Scripts) File.WriteAllBytes(Path.Combine(layer, name), script.Bytes);
        foreach (Ome.Mods.Linking.LinkedCatalog linked in link.Catalogs)
        {
            var (index, archive) = linked.Write(linkBase.AppendMagic, linkBase.CatalogTitle);
            File.WriteAllBytes(Path.Combine(layer, linked.CatalogFile), index);
            File.WriteAllBytes(Path.Combine(layer, linked.ArchiveFile), archive);
        }
        return layer;
    }

    /// <summary>M1's sample package (docs/adding-a-game.md, section 1): the example fragment links against 戦女神2's
    /// prologue through the game's ADV module, and its page is the first of a natural new game.</summary>
    [Fact]
    [Trait("Profile", "bg2")]
    public void IkusaMegami2PrologueFragmentIsTheFirstPage()
    {
        string layer = LinkedSystem3Example("bg2", "example.bg2-prologue-line");
        try
        {
            var (player, _, _) = RunIkusaMegami2NewGame(lastPage: 2, layer);
            Assert.Equal("SC2990.BIN", player.Entered[^1]);
            Assert.Equal(["[OMS] A mod put this page before the first.", "若い兵士", "　気温、湿度、変化なし…と。これで…いいんですか、",
                          "　シルエラ隊長？"], player.Lines.Select(line => line.Text));
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>A mod's own append catalog beside 戦女神2's one (SYS3 mods design §6): SYSTEM3 runs its startup script by the
    /// call the link adds, which renames an item, and the prologue runs its scene, whose second page shows that name.
    /// The scene gives the prologue back as it was.</summary>
    [Fact]
    [Trait("Profile", "bg2")]
    public void IkusaMegami2NewSceneModPlaysItsSceneBeforeTheProloguesFirstPage()
    {
        string layer = LinkedSystem3Example("bg2", "example.bg2-new-scene");
        try
        {
            Assert.Equal(["APPEND01.AAI", "APPEND01.ALF", "SC2990.BIN", "SYSTEM3.BIN"],
                         Directory.EnumerateFiles(layer).Select(Path.GetFileName).Order(StringComparer.Ordinal));
            var (player, _, _) = RunIkusaMegami2NewGame(lastPage: 3, layer);
            // INIT2 is the last of the five table scripts, and the startup script comes before the logo.
            Assert.Equal(["INIT2.BIN", "$1$AUTO.BIN", "LOGO.BIN"], player.Entered.SkipWhile(name => name != "INIT2.BIN").Take(3));
            Assert.Equal(["SC2990.BIN", "$1$SCENE.BIN"], player.Entered.TakeLast(2));
            Assert.Equal(["[OMS] This scene is in the mod's own catalog.", "The prologue runs it before its first page.",
                          "The bag of a new game holds", "[MOD] The mod's earring",
                          "若い兵士", "　気温、湿度、変化なし…と。これで…いいんですか、", "　シルエラ隊長？"],
                         player.Lines.Select(line => line.Text));
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    [Fact]
    [Trait("Profile", "bg2")]
    public void IkusaMegami2System3Root_NewGameSelectionNaturallyReachesTheFirstPage()
    {
        var (player, graphics, rig) = RunIkusaMegami2NewGame();
        Assert.Equal(["SYSTEM3.BIN", "ITINIT.BIN", "AMINIT.BIN", "EPINIT.BIN", "CHINIT2.BIN", "INIT2.BIN", "LOGO.BIN",
                      "FINIT.BIN", "CHINIT.BIN", "INIT.BIN", "CALCBATP.BIN", "TITLE.BIN", "SC2990.BIN"],
                     player.Entered.Distinct());
        Assert.Equal(["若い兵士", "　気温、湿度、変化なし…と。これで…いいんですか、", "　シルエラ隊長？"],
                     player.Lines.Select(line => line.Text));
        // The scene's picture and the message window over it, as native AGE has them there.
        Assert.Equal((800, 600), (graphics.SurfacePixels(0)!.Width, graphics.SurfacePixels(0)!.Height));
        Assert.Equal([165, 76, 81, 255], graphics.PixelAt(0, 400, 100));
        Assert.Equal([123, 12, 18, 255], graphics.PixelAt(0, 600, 200));
        Assert.Equal([52, 58, 17, 255], graphics.PixelAt(0, 40, 480));
        Assert.Equal(["play 11 BGM021.OGG once 0.0dB", "play 11 BGM007.OGG loop 0.0dB"],
                     rig.Device.Commands.Where(command => command.StartsWith("play 11 ", StringComparison.Ordinal)));
    }

    /// <summary>Boots 幻燐の姫将軍2, starts a new game and runs to that text wait (<see cref="RunSystem3NewGame"/>):
    /// GAMESTART asks for the game or its novel, and CONFIG for the settings it is played with.</summary>
    private static (System3NewGame Player, Graphics Graphics, AudioRig Rig) RunGenrinNoKishougun2NewGame(
        int lastPage = 1, string? layer = null)
        => RunSystem3NewGame("pg2", new System3NewGame(
            ("TITLE.BIN", 400, 307), ("GAMESTART.BIN", 600, 300), ("CONFIG.BIN", 716, 352)) { LastPage = lastPage }, layer);

    /// <summary>M1's sample package for 幻燐の姫将軍2, as 戦女神2's.</summary>
    [Fact]
    [Trait("Profile", "pg2")]
    public void GenrinNoKishougun2PrologueFragmentIsTheFirstPage()
    {
        string layer = LinkedSystem3Example("pg2", "example.pg2-prologue-line");
        try
        {
            var (player, _, _) = RunGenrinNoKishougun2NewGame(lastPage: 2, layer);
            Assert.Equal(["現在の設定でゲームを開始します。", "[OMS] A mod put this page before the first.",
                          "　　　 ～カルッシャ王国・ユーリエの街周辺～"], player.Lines.Select(line => line.Text));
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>A mod's own append catalog beside 幻燐の姫将軍2's own: the game's own append is the first selector, so the
    /// mod's is the second. Its startup script runs after INIT2 and what INIT2 calls, and before the logo; the game's
    /// append has a first script too, which ends at once.</summary>
    [Fact]
    [Trait("Profile", "pg2")]
    public void GenrinNoKishougun2NewSceneModPlaysItsSceneBeforeTheProloguesFirstPage()
    {
        string layer = LinkedSystem3Example("pg2", "example.pg2-new-scene");
        try
        {
            Assert.Equal(["APPEND02.AAI", "APPEND02.ALF", "SC000.BIN", "SYSTEM3.BIN"],
                         Directory.EnumerateFiles(layer).Select(Path.GetFileName).Order(StringComparer.Ordinal));
            var (player, _, _) = RunGenrinNoKishougun2NewGame(lastPage: 3, layer);
            Assert.Equal(["NINIT.BIN", "$1$AUTORUN.BIN", "$2$AUTO.BIN", "LOGO.BIN"],
                         player.Entered.SkipWhile(name => name != "NINIT.BIN").Take(4));
            Assert.Contains("$2$SCENE.BIN", player.Entered);
            Assert.Equal(["現在の設定でゲームを開始します。", "[OMS] This scene is in the mod's own catalog.",
                          "The prologue runs it before its first page.", "The first item of the game is now called",
                          "[MOD] The mod's water", "　　　 ～カルッシャ王国・ユーリエの街周辺～"],
                         player.Lines.Select(line => line.Text));
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>幻燐の姫将軍2's own boot and new game, to SC000's first page.</summary>
    [Fact]
    [Trait("Profile", "pg2")]
    public void GenrinNoKishougun2System3Root_NewGameSelectionNaturallyReachesTheFirstPage()
    {
        var (player, graphics, rig) = RunGenrinNoKishougun2NewGame();
        Assert.Equal(["SYSTEM3.BIN", "INIT2.BIN", "ITINIT.BIN", "CHINIT2.BIN", "EPINIT.BIN", "AMINIT.BIN", "LNINIT.BIN",
                      "SHRINIT.BIN", "SPINIT.BIN", "CNINIT.BIN", "NINIT.BIN", "LOGO.BIN", "INIT.BIN", "CHINIT.BIN",
                      "TITLE.BIN", "GAMESTART.BIN", "SC000.BIN", "CONFIG.BIN", "FANIME.BIN"], player.Entered.Distinct());
        Assert.Equal(["現在の設定でゲームを開始します。", "　　　 ～カルッシャ王国・ユーリエの街周辺～"],
                     player.Lines.Select(line => line.Text));
        // The scene's picture and the message window over it, as native AGE has them there.
        Assert.Equal((800, 600), (graphics.SurfacePixels(0)!.Width, graphics.SurfacePixels(0)!.Height));
        Assert.Equal([129, 65, 79, 255], graphics.PixelAt(0, 400, 100));
        Assert.Equal([94, 41, 71, 255], graphics.PixelAt(0, 600, 200));
        Assert.Equal([66, 134, 122, 255], graphics.PixelAt(0, 40, 480));
        Assert.Equal(["play 11 BGM021.OGG once 0.0dB", "play 11 BGM039.OGG loop 0.0dB"],
                     rig.Device.Commands.Where(command => command.StartsWith("play 11 ", StringComparison.Ordinal)));
    }

    /// <summary>Boots 空帝戦騎, starts a new game and runs to that text wait (<see cref="RunSystem3NewGame"/>): a click ends
    /// the title's opening and the next one takes its entry; GAMESTART, which SC000 calls, asks for one of four captains
    /// and then for the difficulty.</summary>
    private static (System3NewGame Player, Graphics Graphics, AudioRig Rig) RunKuuteiSenkiNewGame(
        int lastPage = 1, string? layer = null)
        => RunSystem3NewGame("kuutei", new System3NewGame(
            ("TITLE.BIN", 400, 422), ("TITLE.BIN", 400, 422),
            ("GAMESTART.BIN", 400, 75), ("GAMESTART.BIN", 400, 425)) { LastPage = lastPage }, layer);

    /// <summary>Boots 冥色の隷姫, starts a new game with the settings as they stand and runs to that text wait
    /// (<see cref="RunSystem3NewGame"/>).</summary>
    private static (System3NewGame Player, Graphics Graphics, AudioRig Rig) RunMeishokuNoReikiNewGame(
        int lastPage = 1, string? layer = null)
        => RunSystem3NewGame("reiki", new System3NewGame(("TITLE.BIN", 590, 90), ("GAMESTART.BIN", 636, 284))
        {
            LastPage = lastPage,
        }, layer);

    /// <summary>冥色の隷姫's own boot and new game, to the first page of its prologue.</summary>
    [Fact]
    [Trait("Profile", "reiki")]
    public void MeishokuNoReikiSystem3Root_NewGameSelectionNaturallyReachesTheFirstPage()
    {
        var (player, graphics, rig) = RunMeishokuNoReikiNewGame();
        Assert.Equal(["SYSTEM3.BIN", "INIT2.BIN", "MPINIT2.BIN", "BRINIT2.BIN", "COINIT2.BIN", "CNINIT2.BIN",
                      "EBINIT.BIN", "LBINIT.BIN", "RTINIT.BIN", "SPINIT.BIN", "ITINIT.BIN", "MOINIT.BIN",
                      "AMINIT.BIN", "PLINIT.BIN", "PLINIT2.BIN", "AFINIT.BIN", "FOINIT.BIN", "ACINIT.BIN",
                      "BTANINIT2.BIN", "CGINIT.BIN", "IFINIT.BIN", "ORINIT.BIN", "EXINIT.BIN", "LOGO.BIN", "OP.BIN",
                      "INIT.BIN", "CHINIT.BIN", "MPINIT.BIN", "CNINIT.BIN", "TITLE.BIN", "GAMESTART.BIN",
                      "ORGANIZE.BIN", "ADDUNIT.BIN", "DECIDESUMMON.BIN", "CALCCNPO.BIN", "CALCMAPDATA.BIN",
                      "SETMUSIC.BIN", "SCJUMP.BIN", "CHECKADV.BIN", "SCSELECT.BIN", "SC480.BIN", "SETEVLAYER.BIN"],
                     player.Entered.Distinct());
        Assert.Equal(["～　ルア＝グレイスメイル　領　～", "青珊瑚の森"], player.Lines.Select(line => line.Text.Trim('　')));
        // The window over the wood, as native AGE has them there.
        Assert.Equal((800, 600), (graphics.SurfacePixels(0)!.Width, graphics.SurfacePixels(0)!.Height));
        Assert.Equal([62, 187, 217, 255], graphics.PixelAt(0, 400, 400));
        Assert.Equal([4, 87, 103, 255], graphics.PixelAt(0, 300, 60));
        Assert.Equal([160, 142, 101, 255], graphics.PixelAt(0, 729, 581));
        Assert.Equal(["play 11 BGM027.OGG once 0.0dB"],
                     rig.Device.Commands.Where(command => command.StartsWith("play 11 ", StringComparison.Ordinal)));
    }

    /// <summary>Boots 峰深き瀬にたゆたう唄, starts a new game with the settings as they stand and runs to that text wait
    /// (<see cref="RunSystem3NewGame"/>).</summary>
    private static (System3NewGame Player, Graphics Graphics, AudioRig Rig) RunMinefukakiSeNiTayutauUtaNewGame(
        int lastPage = 1, string? layer = null)
        => RunSystem3NewGame("tayuuta", new System3NewGame(("TITLE.BIN", 400, 321), ("GAMESTART.BIN", 632, 384))
        {
            LastPage = lastPage,
        }, layer);

    /// <summary>峰深き瀬にたゆたう唄's own boot and new game, to the first page of its prologue.</summary>
    [Fact]
    [Trait("Profile", "tayuuta")]
    public void MinefukakiSeNiTayutauUtaSystem3Root_NewGameSelectionNaturallyReachesTheFirstPage()
    {
        var (player, graphics, rig) = RunMinefukakiSeNiTayutauUtaNewGame();
        Assert.Equal(["SYSTEM3.BIN", "INIT2.BIN", "AMINIT.BIN", "AFFADINIT.BIN", "EBINIT.BIN", "ITINIT.BIN",
                      "LAINIT.BIN", "MPINIT.BIN", "MPINIT2.BIN", "OBINIT.BIN", "BTANINIT2.BIN", "SPINIT.BIN",
                      "CGINIT.BIN", "RTINIT.BIN", "IMINIT.BIN", "CHINIT2.BIN", "TMINIT.BIN", "OPINIT.BIN", "LOGO.BIN",
                      "OP.BIN", "INIT.BIN", "CHINIT.BIN", "SETTIME.BIN", "SETADVFLAG.BIN", "TITLE.BIN",
                      "GAMESTART.BIN", "SCJUMP.BIN", "SCSELECT.BIN", "SC0000.BIN", "UNITECH.BIN", "OPENSKILL.BIN",
                      "CLASSCHANGE.BIN", "CCINIT.BIN", "LVUP.BIN", "CALCPTPARA.BIN", "RECOVER.BIN", "BELT.BIN"],
                     player.Entered.Distinct());
        Assert.Equal(["果てしなく続く蒼き山脈と、その峰を縫う柔らかな川のせせらぎ。"], player.Lines.Select(line => line.Text));
        // The window over the mountains, as native AGE has them there.
        Assert.Equal((800, 600), (graphics.SurfacePixels(0)!.Width, graphics.SurfacePixels(0)!.Height));
        Assert.Equal([95, 120, 177, 255], graphics.PixelAt(0, 400, 200));
        Assert.Equal([223, 187, 48, 255], graphics.PixelAt(0, 300, 500));
        Assert.Equal([120, 97, 60, 255], graphics.PixelAt(0, 650, 419));
        Assert.Equal(["play 11 BGM030.OGG once 0.0dB", "play 11 BGM006.OGG loop 0.0dB", "play 11 BGM010.OGG loop 0.0dB"],
                     rig.Device.Commands.Where(command => command.StartsWith("play 11 ", StringComparison.Ordinal)));
    }

    /// <summary>Boots みんな大好き子づくりばんちょう, starts a new game with the options as they stand and runs to that text wait
    /// (<see cref="RunSystem3NewGame"/>).</summary>
    private static (System3NewGame Player, Graphics Graphics, AudioRig Rig) RunMinnaDaisukiKozukuriBanchouNewGame(
        int lastPage = 1, string? layer = null)
        => RunSystem3NewGame("kozukuri", new System3NewGame(("TITLE.BIN", 724, 134), ("GAMESTART.BIN", 580, 362))
                                         { LastPage = lastPage }, layer);

    /// <summary>みんな大好き子づくりばんちょう's own boot and new game, to the first page of its prologue.</summary>
    [Fact]
    [Trait("Profile", "kozukuri")]
    public void MinnaDaisukiKozukuriBanchouSystem3Root_NewGameSelectionNaturallyReachesTheFirstPage()
    {
        var (player, graphics, rig) = RunMinnaDaisukiKozukuriBanchouNewGame();
        string[] tables = ["AMINIT", "MPINIT", "ESINIT", "ISINIT", "EMINIT", "EBINIT", "ITINIT", "SKINIT", "OPINIT", "TRINIT",
                           "CAINIT", "CGINIT", "SPINIT", "VAINIT", "SCINIT", "LAINIT", "OBINIT", "BTANINIT", "BTANINIT2"];
        // The base's tables, then each append's own by its AUTORUN, then the title and the new game.
        Assert.Equal([.. new[] { "SYSTEM3", "INITCONFIG", "INIT2" }, .. tables, "EBINIT2", "CAINIT2", "SKINIT2", "MPINIT2",
                      .. new[] { "$1$", "$2$", "$3$" }.SelectMany(append => tables.Prepend("AUTORUN").Select(name => append + name)),
                      "LOGO", "INIT", "TITLE", "GAMESTART", "ALLMAP", "SETADVFLAG", "SCJUMP", "CHECKCHSTATE", "SC0000",
                      "SETCHSTATE", "SHOWBN", "SLIDECS"],
                     player.Entered.Distinct().Select(name => Path.GetFileNameWithoutExtension(name)));
        Assert.Equal(["「お兄ちゃん、おはよう！」"], player.Lines.Select(line => line.Text));
        // The room, the two faces' frames and the text window over the floor, as native AGE has them there.
        Assert.Equal((800, 600), (graphics.SurfacePixels(0)!.Width, graphics.SurfacePixels(0)!.Height));
        Assert.Equal([103, 71, 48, 255], graphics.PixelAt(0, 400, 200));
        Assert.Equal([200, 168, 155, 255], graphics.PixelAt(0, 100, 420));
        Assert.Equal([115, 153, 143, 255], graphics.PixelAt(0, 400, 560));
        Assert.Equal([190, 187, 161, 255], graphics.PixelAt(0, 690, 320));
        Assert.Equal(["play 11 BGM022.OGG loop 0.0dB", "play 11 BGM023.OGG loop 0.0dB", "play 11 BGM013.OGG loop 0.0dB"],
                     rig.Device.Commands.Where(command => command.StartsWith("play 11 ", StringComparison.Ordinal)));
    }

    /// <summary>M1's sample package for みんな大好き子づくりばんちょう, as 戦女神2's.</summary>
    [Fact]
    [Trait("Profile", "kozukuri")]
    public void MinnaDaisukiKozukuriBanchouPrologueFragmentIsTheFirstPage()
    {
        string layer = LinkedSystem3Example("kozukuri", "example.kozukuri-prologue-line");
        try
        {
            var (player, _, _) = RunMinnaDaisukiKozukuriBanchouNewGame(lastPage: 2, layer);
            Assert.Equal(["[OMS] A mod put this page", "before the first one.", "「お兄ちゃん、おはよう！」"],
                         player.Lines.Select(line => line.Text));
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>A mod's own append catalog in みんな大好き子づくりばんちょう, after the game's three. SYSTEM3 runs the first script of
    /// each itself, so the link leaves SYSTEM3 as it is.</summary>
    [Fact]
    [Trait("Profile", "kozukuri")]
    public void MinnaDaisukiKozukuriBanchouNewSceneModPlaysItsSceneBeforeTheProloguesFirstPage()
    {
        string layer = LinkedSystem3Example("kozukuri", "example.kozukuri-new-scene");
        try
        {
            Assert.Equal(["APPEND04.AAI", "APPEND04.ALF", "SC0000.BIN"],
                         Directory.EnumerateFiles(layer).Select(Path.GetFileName).Order(StringComparer.Ordinal));
            var (player, _, _) = RunMinnaDaisukiKozukuriBanchouNewGame(lastPage: 3, layer);
            Assert.Equal(["$3$BTANINIT2.BIN", "$4$AUTO.BIN", "LOGO.BIN"],
                         player.Entered.SkipWhile(name => name != "$3$BTANINIT2.BIN").Take(3));
            Assert.Contains("$4$SCENE.BIN", player.Entered);
            Assert.Equal(["[OMS] This scene is in the mod's own", "catalog, and the prologue runs it.", "Item 1: ",
                          "[MOD] The mod's item", "「お兄ちゃん、おはよう！」"],
                         player.Lines.Select(line => line.Text));
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>Boots 魔法が世界を救います！, starts a new game and runs to that text wait (<see cref="RunSystem3NewGame"/>).
    /// </summary>
    private static (System3NewGame Player, Graphics Graphics, AudioRig Rig) RunMahouGaSekaiOSukuimasuNewGame(
        int lastPage = 1, string? layer = null)
        => RunSystem3NewGame("mahosuku", new System3NewGame(("TITLE.BIN", 430, 103)) { LastPage = lastPage }, layer);

    /// <summary>魔法が世界を救います！'s own boot and new game, to the first page of its first chapter.</summary>
    [Fact]
    [Trait("Profile", "mahosuku")]
    public void MahouGaSekaiOSukuimasuSystem3Root_NewGameSelectionNaturallyReachesTheFirstPage()
    {
        var (player, graphics, rig) = RunMahouGaSekaiOSukuimasuNewGame();
        Assert.Equal(["SYSTEM3.BIN", "INIT2.BIN", "RTINIT.BIN", "ITINIT.BIN", "CGINIT.BIN", "EBINIT.BIN", "ROINIT.BIN",
                      "BAINIT.BIN", "BTANINIT2.BIN", "LOGO.BIN", "OP.BIN", "INIT.BIN", "ADDITEM.BIN", "TITLE.BIN",
                      "GAMESTART.BIN", "SCSELECT.BIN", "SC000.BIN"],
                     player.Entered.Distinct());
        Assert.Equal(["　昔々、あるところに悪い竜がいました。"], player.Lines.Select(line => line.Text));
        // The window and its buttons over the dark screen, as native AGE has them there.
        Assert.Equal((800, 600), (graphics.SurfacePixels(0)!.Width, graphics.SurfacePixels(0)!.Height));
        Assert.Equal([0, 0, 0, 255], graphics.PixelAt(0, 400, 200));
        Assert.Equal([112, 99, 92, 255], graphics.PixelAt(0, 170, 430));
        Assert.Equal([125, 1, 226, 255], graphics.PixelAt(0, 641, 411));
        Assert.Equal([71, 70, 68, 255], graphics.PixelAt(0, 185, 577));
        Assert.Equal(["play 11 BGM021.OGG once 0.0dB"],
                     rig.Device.Commands.Where(command => command.StartsWith("play 11 ", StringComparison.Ordinal)));
    }

    /// <summary>M1's sample package for 魔法が世界を救います！, as 戦女神2's.</summary>
    [Fact]
    [Trait("Profile", "mahosuku")]
    public void MahouGaSekaiOSukuimasuPrologueFragmentIsTheFirstPage()
    {
        string layer = LinkedSystem3Example("mahosuku", "example.mahosuku-prologue-line");
        try
        {
            var (player, _, _) = RunMahouGaSekaiOSukuimasuNewGame(lastPage: 2, layer);
            Assert.Equal(["[OMS] A mod put this page", "before the first one.", "　昔々、あるところに悪い竜がいました。"],
                         player.Lines.Select(line => line.Text));
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>A mod's own append catalog in 魔法が世界を救います！, whose install has none, so the mod's is the first
    /// selector. Its startup script runs after INIT2 and the tables INIT2 calls, and before the logo.</summary>
    [Fact]
    [Trait("Profile", "mahosuku")]
    public void MahouGaSekaiOSukuimasuNewSceneModPlaysItsSceneBeforeTheProloguesFirstPage()
    {
        string layer = LinkedSystem3Example("mahosuku", "example.mahosuku-new-scene");
        try
        {
            Assert.Equal(["APPEND01.AAI", "APPEND01.ALF", "SC000.BIN", "SYSTEM3.BIN"],
                         Directory.EnumerateFiles(layer).Select(Path.GetFileName).Order(StringComparer.Ordinal));
            var (player, _, _) = RunMahouGaSekaiOSukuimasuNewGame(lastPage: 3, layer);
            Assert.Equal(["BTANINIT2.BIN", "$1$AUTO.BIN", "LOGO.BIN"],
                         player.Entered.SkipWhile(name => name != "BTANINIT2.BIN").Take(3));
            Assert.Contains("$1$SCENE.BIN", player.Entered);
            Assert.Equal(["[OMS] This scene is in the mod's own catalog,", "and the prologue runs it.", "The mod",
                          "Item 1: ", "[MOD] The mod's item", "　昔々、あるところに悪い竜がいました。"],
                         player.Lines.Select(line => line.Text));
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>M1's sample package for 峰深き瀬にたゆたう唄, as 戦女神2's.</summary>
    [Fact]
    [Trait("Profile", "tayuuta")]
    public void MinefukakiSeNiTayutauUtaPrologueFragmentIsTheFirstPage()
    {
        string layer = LinkedSystem3Example("tayuuta", "example.tayuuta-prologue-line");
        try
        {
            var (player, _, _) = RunMinefukakiSeNiTayutauUtaNewGame(lastPage: 2, layer);
            Assert.Equal(["[OMS] A mod put this page", "before the first one.",
                          "果てしなく続く蒼き山脈と、その峰を縫う柔らかな川のせせらぎ。"],
                         player.Lines.Select(line => line.Text));
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>A mod's own append catalog in 峰深き瀬にたゆたう唄, whose install has none, so the mod's is the first
    /// selector. Its startup script runs after INIT2 and the tables INIT2 calls, and before the logo.</summary>
    [Fact]
    [Trait("Profile", "tayuuta")]
    public void MinefukakiSeNiTayutauUtaNewSceneModPlaysItsSceneBeforeTheProloguesFirstPage()
    {
        string layer = LinkedSystem3Example("tayuuta", "example.tayuuta-new-scene");
        try
        {
            Assert.Equal(["APPEND01.AAI", "APPEND01.ALF", "SC0000.BIN", "SYSTEM3.BIN"],
                         Directory.EnumerateFiles(layer).Select(Path.GetFileName).Order(StringComparer.Ordinal));
            var (player, _, _) = RunMinefukakiSeNiTayutauUtaNewGame(lastPage: 3, layer);
            Assert.Equal(["OPINIT.BIN", "$1$AUTO.BIN", "LOGO.BIN"],
                         player.Entered.SkipWhile(name => name != "OPINIT.BIN").Take(3));
            Assert.Contains("$1$SCENE.BIN", player.Entered);
            Assert.Equal(["[OMS] This scene is in the mod's own catalog,", "and the prologue runs it.", "The mod",
                          "Item 1: ", "[MOD] The mod's item",
                          "果てしなく続く蒼き山脈と、その峰を縫う柔らかな川のせせらぎ。"],
                         player.Lines.Select(line => line.Text));
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>M1's sample package for 冥色の隷姫, as 戦女神2's. The page stands in the upper window, as the game's own
    /// first page does.</summary>
    [Fact]
    [Trait("Profile", "reiki")]
    public void MeishokuNoReikiPrologueFragmentIsTheFirstPage()
    {
        string layer = LinkedSystem3Example("reiki", "example.reiki-prologue-line");
        try
        {
            var (player, _, _) = RunMeishokuNoReikiNewGame(lastPage: 2, layer);
            Assert.Equal(["[OMS] A mod put this page", "before the first one.",
                          "～　ルア＝グレイスメイル　領　～", "青珊瑚の森"],
                         player.Lines.Select(line => line.Text.Trim('　')));
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>A mod's own append catalog in 冥色の隷姫, whose install has none, so the mod's is the first selector. Its
    /// startup script runs in INIT2, after the tables INIT2 calls: this game runs INIT2 from SYSTEM3 at a boot and from
    /// CALLBACK_LOAD at a load.</summary>
    [Fact]
    [Trait("Profile", "reiki")]
    public void MeishokuNoReikiNewSceneModPlaysItsSceneBeforeTheProloguesFirstPage()
    {
        string layer = LinkedSystem3Example("reiki", "example.reiki-new-scene");
        try
        {
            Assert.Equal(["APPEND01.AAI", "APPEND01.ALF", "INIT2.BIN", "SC480.BIN"],
                         Directory.EnumerateFiles(layer).Select(Path.GetFileName).Order(StringComparer.Ordinal));
            var (player, _, _) = RunMeishokuNoReikiNewGame(lastPage: 3, layer);
            Assert.Equal(["EXINIT.BIN", "$1$AUTO.BIN", "LOGO.BIN"],
                         player.Entered.SkipWhile(name => name != "EXINIT.BIN").Take(3));
            Assert.Contains("$1$SCENE.BIN", player.Entered);
            Assert.Equal(["[OMS] This scene is in the mod's own catalog,", "and the prologue runs it.", "The mod",
                          "Item 1: ", "[MOD] The mod's item",
                          "～　ルア＝グレイスメイル　領　～", "青珊瑚の森"],
                         player.Lines.Select(line => line.Text.Trim('　')));
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>M1's sample package for 空帝戦騎, as 戦女神2's.</summary>
    [Fact]
    [Trait("Profile", "kuutei")]
    public void KuuteiSenkiPrologueFragmentIsTheFirstPage()
    {
        string layer = LinkedSystem3Example("kuutei", "example.kuutei-prologue-line");
        try
        {
            var (player, _, _) = RunKuuteiSenkiNewGame(lastPage: 2, layer);
            Assert.Equal(["[OMS] A mod put this page", "before the first one.", "さあ、冒険譚を始めよう。"],
                         player.Lines.Select(line => line.Text));
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>A mod's own append catalog in 空帝戦騎, which has none, so the mod's is the first selector. Its startup script
    /// runs after INIT2 and the tables INIT2 calls, and before the logo.</summary>
    [Fact]
    [Trait("Profile", "kuutei")]
    public void KuuteiSenkiNewSceneModPlaysItsSceneBeforeTheProloguesFirstPage()
    {
        string layer = LinkedSystem3Example("kuutei", "example.kuutei-new-scene");
        try
        {
            Assert.Equal(["APPEND01.AAI", "APPEND01.ALF", "SC000.BIN", "SYSTEM3.BIN"],
                         Directory.EnumerateFiles(layer).Select(Path.GetFileName).Order(StringComparer.Ordinal));
            var (player, _, _) = RunKuuteiSenkiNewGame(lastPage: 3, layer);
            Assert.Equal(["MOINIT.BIN", "$1$AUTO.BIN", "LOGO.BIN"],
                         player.Entered.SkipWhile(name => name != "MOINIT.BIN").Take(3));
            Assert.Contains("$1$SCENE.BIN", player.Entered);
            Assert.Equal(["[OMS] This scene is in the mod's own", "catalog, and the prologue runs it.", "The mod ",
                          "Card 301: ", "[MOD] The mod's card", "さあ、冒険譚を始めよう。"],
                         player.Lines.Select(line => line.Text));
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>空帝戦騎's own boot and new game, to SC000's first page.</summary>
    [Fact]
    [Trait("Profile", "kuutei")]
    public void KuuteiSenkiSystem3Root_NewGameSelectionNaturallyReachesTheFirstPage()
    {
        var (player, graphics, rig) = RunKuuteiSenkiNewGame();
        Assert.Equal(["SYSTEM3.BIN", "INIT2.BIN", "AMINIT.BIN", "EBINIT.BIN", "RTINIT.BIN", "CDINIT.BIN", "SPINIT.BIN",
                      "EFINIT.BIN", "MOINIT.BIN", "LOGO.BIN", "OP.BIN", "INIT.BIN", "CHINIT.BIN", "TITLE.BIN", "SC000.BIN",
                      "GAMESTART.BIN", "FANIME.BIN"], player.Entered.Distinct());
        Assert.Equal(["さあ、冒険譚を始めよう。"], player.Lines.Select(line => line.Text));
        // A black scene and the message window over it, as native AGE has them there.
        Assert.Equal((800, 600), (graphics.SurfacePixels(0)!.Width, graphics.SurfacePixels(0)!.Height));
        Assert.Equal([0, 0, 0, 255], graphics.PixelAt(0, 400, 100));
        Assert.Equal([82, 62, 50, 255], graphics.PixelAt(0, 140, 460));
        Assert.Equal([126, 109, 93, 255], graphics.PixelAt(0, 440, 500));
        Assert.Equal([177, 138, 115, 255], graphics.PixelAt(0, 440, 580));
        Assert.Equal(["play 11 BGM028.OGG once 0.0dB", "play 11 BGM031.OGG loop 0.0dB"],
                     rig.Device.Commands.Where(command => command.StartsWith("play 11 ", StringComparison.Ordinal)));
    }

    /// <summary>M1's sample package (docs/adding-a-game.md, section 1): the example fragment links against
    /// 天結いラビリンスマイスター's first scene through the game's ADV module, and its line is the first page of SC0000's scene 1,
    /// the first ADV scene a natural new game plays once SN0000's narration is done (SN0000 ends by setting scene 1 and
    /// the scene mode). The scene pass enters SC0000 twice: scene 0 only hands the prologue to NOVEL.</summary>
    [Fact]
    [Trait("Profile", "labyrinth")]
    public void LabyrinthPrologueFragmentIsTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("labyrinth");
        string sys4Ini = Path.Combine(gameRoot, "SYS4INI.BIN");
        Assert.True(File.Exists(sys4Ini), $"labyrinth install not found at {gameRoot}");
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find("labyrinth")!;
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, profile.EngineAbiId);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs);
        var store = new Sys4AssetStore(catalog, gameRoot, [gameRoot]);
        Ome.Mods.Linking.ModLinkBase linkBase = Ome.Mods.Linking.ModLinkBase.ForInstall("labyrinth", TestEngine.Of("labyrinth"), sys4Ini, catalog,
            store, table, Ome.Script.Abi.OpcodeContracts.Load(Paths.OpcodesJson),
            Ome.Mods.Linking.GameToolchain.Shipped("labyrinth"));
        string source = Path.Combine(Paths.Repo, "oms", "examples", "mods", "example.labyrinth-prologue-line");
        using var mod = Ome.Mods.Packages.ModPackage.Open(source);
        var link = Ome.Mods.Linking.ModLinker.Link(linkBase, [mod], []);
        Assert.True(link.Succeeded, link.Report.Render());

        string layer = Path.Combine(Path.GetTempPath(), "ome-labyrinth-line-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(layer);
        try
        {
            File.WriteAllBytes(Path.Combine(layer, "SC0000.BIN"), link.Scripts["SC0000.BIN"].Bytes);
            // The title's Game Start and GAMESTART's start.begin, as the boot test above.
            var (reachedAdv, entered) = RunNewGameToFirstAdvPage(
                "labyrinth", gameRoot, [layer, gameRoot], 415, 450, maxSteps: 40_000_000, firstScene: "SC0000.BIN",
                firstSceneEntry: 2, movePointerOnto: true, gameStartPointers: [(413, 825)]);
            Assert.Contains("SN0000.BIN", entered);
            Assert.Equal("SC0000.BIN", reachedAdv.ScriptName);
            Assert.Equal("[OMS] A mod inserted this line before the first scene's opening page.", reachedAdv.Text);
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>M1's sample package (docs/adding-a-game.md, section 1): the example fragment links against
    /// 天冥のコンキスタ's first stage scene through the game's ADV module, and its line is the first page of SC2000, the
    /// first ADV scene a natural new game plays once SN0000's narration is done (FIELD's start for stage 1 walks
    /// SCJUMP's context 4, which chooses scene 2000).</summary>
    [Fact]
    [Trait("Profile", "tenmei")]
    public void TenmeiPrologueFragmentIsTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("tenmei");
        string sys4Ini = Path.Combine(gameRoot, "SYS4INI.BIN");
        Assert.True(File.Exists(sys4Ini), $"tenmei install not found at {gameRoot}");
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find("tenmei")!;
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, profile.EngineAbiId);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs);
        var store = new Sys4AssetStore(catalog, gameRoot, [gameRoot]);
        Ome.Mods.Linking.ModLinkBase linkBase = Ome.Mods.Linking.ModLinkBase.ForInstall("tenmei", TestEngine.Of("tenmei"), sys4Ini, catalog,
            store, table, Ome.Script.Abi.OpcodeContracts.Load(Paths.OpcodesJson),
            Ome.Mods.Linking.GameToolchain.Shipped("tenmei"));
        string source = Path.Combine(Paths.Repo, "oms", "examples", "mods", "example.tenmei-prologue-line");
        using var mod = Ome.Mods.Packages.ModPackage.Open(source);
        var link = Ome.Mods.Linking.ModLinker.Link(linkBase, [mod], []);
        Assert.True(link.Succeeded, link.Report.Render());

        string layer = Path.Combine(Path.GetTempPath(), "ome-tenmei-line-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(layer);
        try
        {
            File.WriteAllBytes(Path.Combine(layer, "SC2000.BIN"), link.Scripts["SC2000.BIN"].Bytes);
            // The title's GAME START and GAMESTART's メインシナリオ card, as the boot test above.
            var (reachedAdv, entered) = RunNewGameToFirstAdvPage(
                "tenmei", gameRoot, [layer, gameRoot], 480, 480, maxSteps: 40_000_000, firstScene: "SC2000.BIN",
                movePointerOnto: true, gameStartPointers: [(912, 688), (912, 688), (1140, 688)]);
            Assert.Contains("SN0000.BIN", entered);
            Assert.Contains("FIELD.BIN", entered);
            Assert.Equal("SC2000.BIN", reachedAdv.ScriptName);
            Assert.Equal("[OMS] A mod inserted this line before the first stage's opening page.", reachedAdv.Text);
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>M1's sample package (docs/adding-a-game.md, section 1): the example fragment links against 珊海王の円環's
    /// tutorial scene through the game's ADV module, and its line is the first ADV page of a natural new game.</summary>
    [Fact]
    [Trait("Profile", "sankai")]
    public void SankaiTutorialFragmentIsTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("sankai");
        string sys4Ini = Path.Combine(gameRoot, "SYS4INI.BIN");
        Assert.True(File.Exists(sys4Ini), $"sankai install not found at {gameRoot}");
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find("sankai")!;
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, profile.EngineAbiId);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs);
        var store = new Sys4AssetStore(catalog, gameRoot, [gameRoot]);
        Ome.Mods.Linking.ModLinkBase linkBase = Ome.Mods.Linking.ModLinkBase.ForInstall("sankai", TestEngine.Of("sankai"), sys4Ini, catalog,
            store, table, Ome.Script.Abi.OpcodeContracts.Load(Paths.OpcodesJson),
            Ome.Mods.Linking.GameToolchain.Shipped("sankai"));
        string source = Path.Combine(Paths.Repo, "oms", "examples", "mods", "example.sankai-tutorial-line");
        using var mod = Ome.Mods.Packages.ModPackage.Open(source);
        var link = Ome.Mods.Linking.ModLinker.Link(linkBase, [mod], []);
        Assert.True(link.Succeeded, link.Report.Render());

        string layer = Path.Combine(Path.GetTempPath(), "ome-sankai-line-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(layer);
        try
        {
            File.WriteAllBytes(Path.Combine(layer, "SC0700.BIN"), link.Scripts["SC0700.BIN"].Bytes);
            // The title's Game Start entry and GAMESTART's 開始, as the boot test above.
            var (reachedAdv, _) = RunNewGameToFirstAdvPage("sankai", gameRoot, [layer, gameRoot], 418, 405,
                                                           (1010, 675), maxSteps: 20_000_000, firstScene: "SC0700.BIN");
            Assert.Equal("SC0700.BIN", reachedAdv.ScriptName);
            Assert.Equal("[OMS] A mod inserted this line before the tutorial's first page.", reachedAdv.Text);
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>M1's sample package (docs/adding-a-game.md, section 1): the example fragment links against
    /// 天結いキャッスルマイスター's prologue through the game's ADV module, and its line is the first page of SC0000, the
    /// first ADV scene a natural new game plays once SN0000's narration is done.</summary>
    [Fact]
    [Trait("Profile", "amayui")]
    public void AmayuiPrologueFragmentIsTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("amayui");
        string sys4Ini = Path.Combine(gameRoot, "SYS4INI.BIN");
        Assert.True(File.Exists(sys4Ini), $"amayui install not found at {gameRoot}");
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find("amayui")!;
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, profile.EngineAbiId);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs);
        var store = new Sys4AssetStore(catalog, gameRoot, [gameRoot]);
        Ome.Mods.Linking.ModLinkBase linkBase = Ome.Mods.Linking.ModLinkBase.ForInstall("amayui", TestEngine.Of("amayui"), sys4Ini, catalog,
            store, table, Ome.Script.Abi.OpcodeContracts.Load(Paths.OpcodesJson),
            Ome.Mods.Linking.GameToolchain.Shipped("amayui"));
        string source = Path.Combine(Paths.Repo, "oms", "examples", "mods", "example.amayui-prologue-line");
        using var mod = Ome.Mods.Packages.ModPackage.Open(source);
        var link = Ome.Mods.Linking.ModLinker.Link(linkBase, [mod], []);
        Assert.True(link.Succeeded, link.Report.Render());

        string layer = Path.Combine(Path.GetTempPath(), "ome-amayui-line-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(layer);
        try
        {
            File.WriteAllBytes(Path.Combine(layer, "SC0000.BIN"), link.Scripts["SC0000.BIN"].Bytes);
            // The title's Game Start entry and GAMESTART's ゲーム開始, as the boot test above. SC0000's first step only
            // selects SN0000 and returns (NOVEL plays it); its second entry plays the prologue's first page.
            var (reachedAdv, entered) = RunNewGameToFirstAdvPage("amayui", gameRoot, [layer, gameRoot], 1178, 370,
                                                                 (810, 603), maxSteps: 40_000_000,
                                                                 firstScene: "SC0000.BIN", firstSceneEntry: 2);
            Assert.Contains("SN0000.BIN", entered);
            Assert.Equal("SC0000.BIN", reachedAdv.ScriptName);
            Assert.Equal("[OMS] A mod inserted this line before the prologue's first page.", reachedAdv.Text);
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>M1's sample package (docs/adding-a-game.md, section 1): the example fragment links against
    /// 封緘のグラセスタ's prologue through the game's ADV module, and its line is the first page of SC0000, the first
    /// ADV scene a natural new game plays once SN0000's narration is done.</summary>
    [Fact]
    [Trait("Profile", "fuukan")]
    public void FuukanPrologueFragmentIsTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("fuukan");
        string sys4Ini = Path.Combine(gameRoot, "SYS4INI.BIN");
        Assert.True(File.Exists(sys4Ini), $"fuukan install not found at {gameRoot}");
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find("fuukan")!;
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, profile.EngineAbiId);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs);
        var store = new Sys4AssetStore(catalog, gameRoot, [gameRoot]);
        Ome.Mods.Linking.ModLinkBase linkBase = Ome.Mods.Linking.ModLinkBase.ForInstall("fuukan", TestEngine.Of("fuukan"), sys4Ini, catalog,
            store, table, Ome.Script.Abi.OpcodeContracts.Load(Paths.OpcodesJson),
            Ome.Mods.Linking.GameToolchain.Shipped("fuukan"));
        string source = Path.Combine(Paths.Repo, "oms", "examples", "mods", "example.fuukan-prologue-line");
        using var mod = Ome.Mods.Packages.ModPackage.Open(source);
        var link = Ome.Mods.Linking.ModLinker.Link(linkBase, [mod], []);
        Assert.True(link.Succeeded, link.Report.Render());

        string layer = Path.Combine(Path.GetTempPath(), "ome-fuukan-line-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(layer);
        try
        {
            File.WriteAllBytes(Path.Combine(layer, "SC0000.BIN"), link.Scripts["SC0000.BIN"].Bytes);
            // The title's Game Start entry and GAMESTART's ゲーム開始, as the boot test above. SC0000's first step only
            // sets the NOVEL mode for SN0000 and returns; its second entry plays the prologue's first page.
            var (reachedAdv, entered) = RunNewGameToFirstAdvPage("fuukan", gameRoot, [layer, gameRoot], 1080, 160,
                                                                 (1237, 798), maxSteps: 40_000_000,
                                                                 firstScene: "SC0000.BIN", firstSceneEntry: 2,
                                                                 movePointerOnto: true);
            Assert.Contains("SN0000.BIN", entered);
            Assert.Equal("SC0000.BIN", reachedAdv.ScriptName);
            Assert.Equal("[OMS] A mod inserted this line before the prologue's first page.", reachedAdv.Text);
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>M1's sample package (docs/adding-a-game.md, section 1): the example fragment links against
    /// 天秤のLa DEA。's opening scene through the game's ADV module, and its line is the first ADV page of a natural
    /// new game.</summary>
    [Fact]
    [Trait("Profile", "ladea")]
    public void LaDeaPrologueFragmentIsTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("ladea");
        string sys4Ini = Path.Combine(gameRoot, "SYS4INI.BIN");
        Assert.True(File.Exists(sys4Ini), $"ladea install not found at {gameRoot}");
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find("ladea")!;
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, profile.EngineAbiId);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs);
        var store = new Sys4AssetStore(catalog, gameRoot, [gameRoot]);
        Ome.Mods.Linking.ModLinkBase linkBase = Ome.Mods.Linking.ModLinkBase.ForInstall("ladea", TestEngine.Of("ladea"), sys4Ini, catalog,
            store, table, Ome.Script.Abi.OpcodeContracts.Load(Paths.OpcodesJson),
            Ome.Mods.Linking.GameToolchain.Shipped("ladea"));
        string source = Path.Combine(Paths.Repo, "oms", "examples", "mods", "example.ladea-prologue-line");
        using var mod = Ome.Mods.Packages.ModPackage.Open(source);
        var link = Ome.Mods.Linking.ModLinker.Link(linkBase, [mod], []);
        Assert.True(link.Succeeded, link.Report.Render());

        string layer = Path.Combine(Path.GetTempPath(), "ome-ladea-line-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(layer);
        try
        {
            File.WriteAllBytes(Path.Combine(layer, "SC0000.BIN"), link.Scripts["SC0000.BIN"].Bytes);
            // The title's Game Start entry and GAMESTART's ゲーム開始, as the boot test above.
            var (reachedAdv, _) = RunNewGameToFirstAdvPage("ladea", gameRoot, [layer, gameRoot], 160, 620, (1005, 638),
                                                           maxSteps: 20_000_000);
            Assert.Equal("SC0000.BIN", reachedAdv.ScriptName);
            Assert.Equal("[OMS] A mod inserted this line before the opening scene's first page.", reachedAdv.Text);
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>M1's sample package (docs/adding-a-game.md, section 1): the example fragment links against
    /// 神のラプソディ's opening scene through the game's ADV module, and its line is the first ADV page of a natural
    /// new game.</summary>
    [Fact]
    [Trait("Profile", "rhapsody")]
    public void RhapsodyPrologueFragmentIsTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("rhapsody");
        string sys4Ini = Path.Combine(gameRoot, "SYS4INI.BIN");
        Assert.True(File.Exists(sys4Ini), $"rhapsody install not found at {gameRoot}");
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find("rhapsody")!;
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, profile.EngineAbiId);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs);
        var store = new Sys4AssetStore(catalog, gameRoot, [gameRoot]);
        Ome.Mods.Linking.ModLinkBase linkBase = Ome.Mods.Linking.ModLinkBase.ForInstall("rhapsody", TestEngine.Of("rhapsody"), sys4Ini, catalog,
            store, table, Ome.Script.Abi.OpcodeContracts.Load(Paths.OpcodesJson),
            Ome.Mods.Linking.GameToolchain.Shipped("rhapsody"));
        string source = Path.Combine(Paths.Repo, "oms", "examples", "mods", "example.rhapsody-prologue-line");
        using var mod = Ome.Mods.Packages.ModPackage.Open(source);
        var link = Ome.Mods.Linking.ModLinker.Link(linkBase, [mod], []);
        Assert.True(link.Succeeded, link.Report.Render());

        string layer = Path.Combine(Path.GetTempPath(), "ome-rhapsody-line-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(layer);
        try
        {
            File.WriteAllBytes(Path.Combine(layer, "SC0000.BIN"), link.Scripts["SC0000.BIN"].Bytes);
            // The title's Game Start entry and GAMESTART's ゲーム開始, as the boot test above.
            var (reachedAdv, _) = RunNewGameToFirstAdvPage("rhapsody", gameRoot, [layer, gameRoot], 1000, 335,
                                                           (1015, 652), maxSteps: 20_000_000);
            Assert.Equal("SC0000.BIN", reachedAdv.ScriptName);
            Assert.Equal("[OMS] A mod inserted this line before the opening scene's first page.", reachedAdv.Text);
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>M1's sample package (docs/adding-a-game.md, section 1): the example fragment links against 魔導巧殻's
    /// opening scene through the game's ADV module, and its line is the first ADV page of a natural new game.</summary>
    [Fact]
    [Trait("Profile", "koukaku")]
    public void KoukakuPrologueFragmentIsTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("koukaku");
        string sys4Ini = Path.Combine(gameRoot, "SYS4INI.BIN");
        Assert.True(File.Exists(sys4Ini), $"koukaku install not found at {gameRoot}");
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find("koukaku")!;
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, profile.EngineAbiId);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs);
        var store = new Sys4AssetStore(catalog, gameRoot, [gameRoot]);
        Ome.Mods.Linking.ModLinkBase linkBase = Ome.Mods.Linking.ModLinkBase.ForInstall("koukaku", TestEngine.Of("koukaku"), sys4Ini, catalog,
            store, table, Ome.Script.Abi.OpcodeContracts.Load(Paths.OpcodesJson),
            Ome.Mods.Linking.GameToolchain.Shipped("koukaku"));
        string source = Path.Combine(Paths.Repo, "oms", "examples", "mods", "example.koukaku-prologue-line");
        using var mod = Ome.Mods.Packages.ModPackage.Open(source);
        var link = Ome.Mods.Linking.ModLinker.Link(linkBase, [mod], []);
        Assert.True(link.Succeeded, link.Report.Render());

        string layer = Path.Combine(Path.GetTempPath(), "ome-koukaku-line-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(layer);
        try
        {
            File.WriteAllBytes(Path.Combine(layer, "SC0000.BIN"), link.Scripts["SC0000.BIN"].Bytes);
            // The title's Game Start entry and GAMESTART's ゲーム開始, as the boot test above.
            var (reachedAdv, _) = RunNewGameToFirstAdvPage("koukaku", gameRoot, [layer, gameRoot], 160, 560, (995, 475),
                                                           maxSteps: 20_000_000);
            Assert.Equal("SC0000.BIN", reachedAdv.ScriptName);
            Assert.Equal("[OMS] A mod inserted this line before the opening scene's first page.", reachedAdv.Text);
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>M1's sample package (docs/adding-a-game.md, section 1): the example fragment links against
    /// 戦女神ZERO's opening scene through the game's ADV module, and its line is the first ADV page of a natural new
    /// game.</summary>
    [Fact]
    [Trait("Profile", "bg0")]
    public void Bg0PrologueFragmentIsTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("bg0");
        string sys4Ini = Path.Combine(gameRoot, "SYS4INI.BIN");
        Assert.True(File.Exists(sys4Ini), $"bg0 install not found at {gameRoot}");
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find("bg0")!;
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, profile.EngineAbiId);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs);
        var store = new Sys4AssetStore(catalog, gameRoot, [gameRoot]);
        Ome.Mods.Linking.ModLinkBase linkBase = Ome.Mods.Linking.ModLinkBase.ForInstall("bg0", TestEngine.Of("bg0"), sys4Ini, catalog,
            store, table, Ome.Script.Abi.OpcodeContracts.Load(Paths.OpcodesJson),
            Ome.Mods.Linking.GameToolchain.Shipped("bg0"));
        string source = Path.Combine(Paths.Repo, "oms", "examples", "mods", "example.bg0-prologue-line");
        using var mod = Ome.Mods.Packages.ModPackage.Open(source);
        var link = Ome.Mods.Linking.ModLinker.Link(linkBase, [mod], []);
        Assert.True(link.Succeeded, link.Report.Render());

        string layer = Path.Combine(Path.GetTempPath(), "ome-bg0-line-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(layer);
        try
        {
            File.WriteAllBytes(Path.Combine(layer, "SC0000.BIN"), link.Scripts["SC0000.BIN"].Bytes);
            // The title's Game Start entry (tools/drive/bg0.toml, title.start), as the boot test above.
            var (reachedAdv, _) = RunNewGameToFirstAdvPage("bg0", gameRoot, [layer, gameRoot], 700, 95);
            Assert.Equal("SC0000.BIN", reachedAdv.ScriptName);
            Assert.Equal("[OMS] A mod inserted this line before the opening scene's first page.", reachedAdv.Text);
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>A game's example of that name linked, and what native would load written into a new folder: the patched
    /// scripts and the mod's append catalog.</summary>
    private static string LinkedExample(string game, string name)
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall(game);
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find(game)!;
        string sys4Ini = Path.Combine(gameRoot, SysGeneration.Find(profile.SysGenerationId)!.CatalogFile);
        Assert.True(File.Exists(sys4Ini), $"{game} install not found at {gameRoot}");
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, profile.EngineAbiId);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs);
        var store = new Sys4AssetStore(catalog, gameRoot, [gameRoot]);
        Ome.Mods.Linking.ModLinkBase linkBase = Ome.Mods.Linking.ModLinkBase.ForInstall(game, TestEngine.Of(game), sys4Ini, catalog,
            store, table, Ome.Script.Abi.OpcodeContracts.Load(Paths.OpcodesJson),
            Ome.Mods.Linking.GameToolchain.Shipped(game));
        using var mod = Ome.Mods.Packages.ModPackage.Open(Path.Combine(Paths.Repo, "oms", "examples", "mods", name));
        var link = Ome.Mods.Linking.ModLinker.Link(linkBase, [mod], []);
        Assert.True(link.Succeeded, link.Report.Render());

        string layer = Path.Combine(Path.GetTempPath(), $"ome-{game}-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(layer);
        foreach (var (script, linked) in link.Scripts) File.WriteAllBytes(Path.Combine(layer, script), linked.Bytes);
        foreach (Ome.Mods.Linking.LinkedCatalog linked in link.Catalogs)
        {
            var (aai, alf) = linked.Write(linkBase.AppendMagic, linkBase.CatalogTitle);
            File.WriteAllBytes(Path.Combine(layer, linked.CatalogFile), aai);
            File.WriteAllBytes(Path.Combine(layer, linked.ArchiveFile), alf);
        }
        return layer;
    }

    /// <summary>M1's sample package for 蒼海の皇女たち, as 戦女神ZERO's.</summary>
    [Fact]
    [Trait("Profile", "soukai")]
    public void SoukaiPrologueFragmentIsTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("soukai");
        string layer = LinkedExample("soukai", "example.soukai-prologue-line");
        try
        {
            Assert.Equal(["SC0100.BIN"], Directory.EnumerateFiles(layer).Select(Path.GetFileName));
            var (reachedAdv, _) = RunNewGameToFirstAdvPage("soukai", gameRoot, [layer, gameRoot], 410, 314,
                                                          firstScene: "SC0100.BIN", movePointerOnto: true, pollSleep: 3);
            Assert.Equal("SC0100.BIN", reachedAdv.ScriptName);
            Assert.Equal("[OMS] A mod put this page before the first one.", reachedAdv.Text);
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>A scene of a mod's own in 蒼海の皇女たち (docs/modding/games/soukai.md, "A scene of its own"). The install has no
    /// append catalogs and runs no op 0x143, so the mod's is the first, and the link puts that op into INIT2 to run its startup
    /// script. SCJUMP's end then has the story begin with the mod's scene.</summary>
    [Fact]
    [Trait("Profile", "soukai")]
    public void SoukaiNewSceneModPlaysItsSceneBeforeTheStorysFirst()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("soukai");
        string layer = LinkedExample("soukai", "example.soukai-new-scene");
        try
        {
            Assert.Equal(["APPEND01.AAI", "APPEND01.ALF", "INIT2.BIN", "SCJUMP.BIN"],
                         Directory.EnumerateFiles(layer).Select(Path.GetFileName).Order(StringComparer.Ordinal));
            var (reachedAdv, entered) = RunNewGameToFirstAdvPage("soukai", gameRoot, [layer, gameRoot], 410, 314,
                                                                firstScene: "$1$SCENE.BIN", movePointerOnto: true,
                                                                pollSleep: 3, appendRoot: layer);
            Assert.Equal("$1$SCENE.BIN", reachedAdv.ScriptName);
            Assert.Equal("[OMS] This scene is in the mod's own catalog, and the story runs it before its first one.", reachedAdv.Text);
            Assert.Contains("$1$AUTO.BIN", entered);
            Assert.DoesNotContain("SC0100.BIN", entered);
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>M1's sample package for 蒼海のヴァルキュリア, past the prologue's movie and the pictures after it.</summary>
    [Fact]
    [Trait("Profile", "soukaiv")]
    public void SoukaivPrologueFragmentIsTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("soukaiv");
        string layer = LinkedExample("soukaiv", "example.soukaiv-prologue-line");
        try
        {
            Assert.Equal(["SC0000.BIN"], Directory.EnumerateFiles(layer).Select(Path.GetFileName));
            var (reachedAdv, _) = RunNewGameToFirstAdvPage("soukaiv", gameRoot, [layer, gameRoot], 815, 346,
                                                          movePointerOnto: true, pollSleep: 3);
            Assert.Equal("SC0000.BIN", reachedAdv.ScriptName);
            Assert.EndsWith("[OMS] A mod put this page before the first one.", reachedAdv.Text);
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>A scene of a mod's own in 蒼海のヴァルキュリア (docs/modding/games/soukaiv.md, "A scene of its own"), as 蒼海の皇女たち's:
    /// no append catalogs and no op 0x143, so the link puts that op into INIT2 to run its startup script.</summary>
    [Fact]
    [Trait("Profile", "soukaiv")]
    public void SoukaivNewSceneModPlaysItsSceneBeforeTheStorysFirst()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("soukaiv");
        string layer = LinkedExample("soukaiv", "example.soukaiv-new-scene");
        try
        {
            Assert.Equal(["APPEND01.AAI", "APPEND01.ALF", "INIT2.BIN", "SCJUMP.BIN"],
                         Directory.EnumerateFiles(layer).Select(Path.GetFileName).Order(StringComparer.Ordinal));
            var (reachedAdv, entered) = RunNewGameToFirstAdvPage("soukaiv", gameRoot, [layer, gameRoot], 815, 346,
                                                                firstScene: "$1$SCENE.BIN", movePointerOnto: true,
                                                                pollSleep: 3, appendRoot: layer);
            Assert.Equal("$1$SCENE.BIN", reachedAdv.ScriptName);
            Assert.Equal("[OMS] This scene is in the mod's own catalog, and the story runs it before its first one.", reachedAdv.Text);
            Assert.Contains("$1$AUTO.BIN", entered);
            Assert.DoesNotContain("SC0000.BIN", entered);
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>M1's sample package (docs/adding-a-game.md, section 1): the example fragment links against
    /// 戦女神VERITA's opening scene through the game's ADV module, and its line is the first ADV page of a natural new
    /// game.</summary>
    [Fact]
    [Trait("Profile", "verita")]
    public void VeritaPrologueFragmentIsTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("verita");
        string sys4Ini = Path.Combine(gameRoot, "SYS4INI.BIN");
        Assert.True(File.Exists(sys4Ini), $"verita install not found at {gameRoot}");
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find("verita")!;
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, profile.EngineAbiId);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs);
        var store = new Sys4AssetStore(catalog, gameRoot, [gameRoot]);
        Ome.Mods.Linking.ModLinkBase linkBase = Ome.Mods.Linking.ModLinkBase.ForInstall("verita", TestEngine.Of("verita"), sys4Ini, catalog,
            store, table, Ome.Script.Abi.OpcodeContracts.Load(Paths.OpcodesJson),
            Ome.Mods.Linking.GameToolchain.Shipped("verita"));
        string source = Path.Combine(Paths.Repo, "oms", "examples", "mods", "example.verita-prologue-line");
        using var mod = Ome.Mods.Packages.ModPackage.Open(source);
        var link = Ome.Mods.Linking.ModLinker.Link(linkBase, [mod], []);
        Assert.True(link.Succeeded, link.Report.Render());

        string layer = Path.Combine(Path.GetTempPath(), "ome-verita-line-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(layer);
        try
        {
            File.WriteAllBytes(Path.Combine(layer, "SC0000.BIN"), link.Scripts["SC0000.BIN"].Bytes);
            var (reachedAdv, _) = RunNewGameToFirstAdvPage("verita", gameRoot, [layer, gameRoot], 183, 338);
            Assert.Equal("SC0000.BIN", reachedAdv.ScriptName);
            Assert.Equal("[OMS] A mod inserted this line before the opening scene's first page.", reachedAdv.Text);
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>Op 0x24a's counters (Graphics.TextureMemory) at 戦女神VERITA's title, where its menu loop first polls
    /// (TITLE@0xd7), are native's surfaces' there. Native AGE's surface slots held two 1024 x 576 render targets and
    /// 18,398,624 bytes of other textures at TITLE@0xd7 (read with Frida, 2026-11-25); its counters held 1,753,088 bytes
    /// more, the display background's texture, which the port leaves out (docs/engine-re.md, "Texture memory
    /// counters").</summary>
    [Fact]
    [Trait("Profile", "verita")]
    public void VeritasTitleHoldsTheTexturesNativeCountsForOp0x24a()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("verita");
        string sys4Ini = Path.Combine(gameRoot, "SYS4INI.BIN");
        Assert.True(File.Exists(sys4Ini), $"verita install not found at {gameRoot}");
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find("verita")!;
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, profile.EngineAbiId);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs);
        var store = new Sys4AssetStore(catalog, gameRoot, [gameRoot]);
        var scripts = new Sys4ScriptProvider(table, catalog, store);
        var graphics = new Graphics(new ResourceMap(catalog, store), new FrameClock(), catalog.LogicalCanvas);
        var rig = new AudioRig();
        var host = new NewGameInputHost(183, 338) { AudioDevice = rig.Device, Clock = rig.Clock };
        var sink = new KamidoriNaturalBootSink
        {
            OnEnter = name => host.StopAtNextPollSleep |= name.Equals("TITLE.BIN", StringComparison.OrdinalIgnoreCase),
        };
        var vm = new VirtualMachine(
            scripts.RequireByName(profile.NaturalBootScript), table, host,
            new VmOptions(MaxSteps: 5_000_000), scripts, sink,
            build: EngineBuilds.ForProfile(profile), skipAndAuto: rig.Skip, audio: rig.Audio, tick: rig.Tick,
            graphics: graphics);
        host.Vm = vm;

        Exception? exception = Record.Exception(() => vm.Run());

        Assert.True(exception is ReachedTitleWaitException,
            $"exception={exception?.GetType().Name ?? "none"}; halt={vm.HaltReason}; entered={string.Join(",", sink.Entered)}");
        Assert.Null(vm.CompatibilityFailure);
        Assert.Equal((4_718_592, 18_398_624), graphics.TextureMemory());
    }

    /// <summary>M1's sample package (docs/adding-a-game.md, section 1): the example fragment links against
    /// 創刻のアテリアル's opening scene through the game's ADV module, and its line is the first ADV page of a natural
    /// new game.</summary>
    [Fact]
    [Trait("Profile", "arterial")]
    public void ArterialPrologueFragmentIsTheFirstAdvPage()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("arterial");
        string sys4Ini = Path.Combine(gameRoot, "SYS4INI.BIN");
        Assert.True(File.Exists(sys4Ini), $"arterial install not found at {gameRoot}");
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find("arterial")!;
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, profile.EngineAbiId);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs);
        var store = new Sys4AssetStore(catalog, gameRoot, [gameRoot]);
        Ome.Mods.Linking.ModLinkBase linkBase = Ome.Mods.Linking.ModLinkBase.ForInstall("arterial", TestEngine.Of("arterial"), sys4Ini, catalog,
            store, table, Ome.Script.Abi.OpcodeContracts.Load(Paths.OpcodesJson),
            Ome.Mods.Linking.GameToolchain.Shipped("arterial"));
        string source = Path.Combine(Paths.Repo, "oms", "examples", "mods", "example.arterial-prologue-line");
        using var mod = Ome.Mods.Packages.ModPackage.Open(source);
        var link = Ome.Mods.Linking.ModLinker.Link(linkBase, [mod], []);
        Assert.True(link.Succeeded, link.Report.Render());

        string layer = Path.Combine(Path.GetTempPath(), "ome-arterial-line-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(layer);
        try
        {
            File.WriteAllBytes(Path.Combine(layer, "SC0000.BIN"), link.Scripts["SC0000.BIN"].Bytes);
            var (reachedAdv, _) = RunNewGameToFirstAdvPage("arterial", gameRoot, [layer, gameRoot], 510, 284);
            Assert.Equal("SC0000.BIN", reachedAdv.ScriptName);
            Assert.Equal("[OMS] A mod inserted this line before the opening scene's first page.", reachedAdv.Text);
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    /// <summary>A script mod of 創刻のアテリアル's (docs/modding/games/arterial.md, "Catalogs, scenes and saves"): the
    /// example's catalog takes selector 5, after the install's four appends, and op 0x143 runs its record 0 at the end
    /// of INIT2. That writes the scene's record, the SCJUMP chain's slot 5 and 龍司's third name.</summary>
    [Fact]
    [Trait("Profile", "arterial")]
    public void ArterialNewSceneModRegistersItsSceneAndRenamesAtBoot()
    {
        string gameRoot = Environment.GetEnvironmentVariable("OME_GAME_ROOT") ?? Paths.GameInstall("arterial");
        string sys4Ini = Path.Combine(gameRoot, "SYS4INI.BIN");
        Assert.True(File.Exists(sys4Ini), $"arterial install not found at {gameRoot}");
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find("arterial")!;
        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, profile.EngineAbiId);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs);
        var store = new Sys4AssetStore(catalog, gameRoot, [gameRoot]);
        Ome.Mods.Linking.ModLinkBase linkBase = Ome.Mods.Linking.ModLinkBase.ForInstall("arterial", TestEngine.Of("arterial"), sys4Ini, catalog,
            store, table, Ome.Script.Abi.OpcodeContracts.Load(Paths.OpcodesJson),
            Ome.Mods.Linking.GameToolchain.Shipped("arterial"));
        string source = Path.Combine(Paths.Repo, "oms", "examples", "mods", "example.arterial-new-scene");
        using var mod = Ome.Mods.Packages.ModPackage.Open(source);
        var link = Ome.Mods.Linking.ModLinker.Link(linkBase, [mod], []);
        Assert.True(link.Succeeded, link.Report.Render());
        Ome.Mods.Linking.LinkedCatalog linked = Assert.Single(link.Catalogs);
        Assert.Equal(5, linked.Selector);

        string layer = Path.Combine(Path.GetTempPath(), "ome-arterial-scene-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(layer);
        try
        {
            var (aai, alf) = linked.Write(linkBase.AppendMagic, linkBase.CatalogTitle);
            File.WriteAllBytes(Path.Combine(layer, linked.CatalogFile), aai);
            File.WriteAllBytes(Path.Combine(layer, linked.ArchiveFile), alf);
            Sys4AssetCatalog mounted = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs, [layer]);
            var scripts = new Sys4ScriptProvider(table, mounted, new Sys4AssetStore(mounted, gameRoot, [gameRoot]));
            var session = new GameSession();
            SceneResult result = session.RunScene(scripts.RequireByName("INIT2.BIN"), table, new HeadlessWaits(),
                                                  provider: scripts, build: EngineBuilds.ForProfile(profile));
            Assert.True(result.Halt is null or "exit" or "end", result.Halt);

            // Records 0 to 2 are AUTO, OFFER and SCENE: scene 9990's script, the chain's slot of selector 5, and
            // character_names[12][2] (GS[0x4154 + 6 * 12 + 2]).
            Assert.Equal(linked.Records[2].Number, (uint)session.Globals[0x214b71 + 0x2706]);
            Assert.Equal(linked.Records[1].Number, (uint)session.Globals[0x4525dd + 5]);
            Assert.Equal(0x10001df, session.Globals[0x4525dd + 1]);   // the first append's $1$SCJUMP stays
            Assert.Equal("[MOD] 傷だらけの男", session.GlobalStrings[0x4154 + 6 * 12 + 2]);
        }
        finally
        {
            Directory.Delete(layer, recursive: true);
        }
    }

    private static (ReachedKamidoriAdvPageException Reached, List<string> Entered) RunKamidoriNewGameToFirstAdvPage(
        string gameRoot, string[] looseRoots)
        // Kamidori's 1024x576 title menu begins at x=606; its first row spans y=286..340.
        => RunNewGameToFirstAdvPage("kamidori", gameRoot, looseRoots, 700, 300);

    private static (ReachedKamidoriAdvPageException Reached, List<string> Entered) RunNewGameToFirstAdvPage(
        string profileId, string gameRoot, string[] looseRoots, int titlePointerX, int titlePointerY,
        (int X, int Y)? gameStartPointer = null, long maxSteps = 5_000_000, string firstScene = "SC0000.BIN",
        int firstSceneEntry = 1, bool movePointerOnto = false, (int X, int Y)[]? gameStartPointers = null,
        long pollSleep = 1, string? appendRoot = null)
    {
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find(profileId)!;
        string catalogPath = Path.Combine(gameRoot, SysGeneration.Find(profile.SysGenerationId)!.CatalogFile);
        Assert.True(File.Exists(catalogPath), $"{profileId} install not found at {gameRoot}");

        OpcodeTable table = OpcodeTableJson.Load(Paths.OpcodesJson, profile.EngineAbiId);
        // A mod's append catalog, where the caller has written one.
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Load(catalogPath, NewFiles.AppendCatalogs, appendRoot is null ? [] : [appendRoot]);
        var scripts = new Sys4ScriptProvider(
            table, catalog, new Sys4AssetStore(catalog, gameRoot, looseRoots));
        EngineBuild build = EngineBuilds.ForProfile(profile);
        var rig = new AudioRig(rules: build.Rules.Audio);
        var host = new NewGameInputHost(titlePointerX, titlePointerY, gameStartPointer, movePointerOnto, gameStartPointers)
        {
            AudioDevice = rig.Device, Clock = rig.Clock, PollSleep = pollSleep,
        };
        var sink = new KamidoriNaturalBootSink();
        var vm = new VirtualMachine(
            scripts.RequireByName(profile.NaturalBootScript), table, host,
            new VmOptions(MaxSteps: maxSteps), scripts, sink,
            build: build, skipAndAuto: rig.Skip, audio: rig.Audio, tick: rig.Tick);
        host.Vm = vm;
        sink.OnEnter = name =>
        {
            if (name.Equals("GAMESTART.BIN", StringComparison.OrdinalIgnoreCase)) host.BeginGameStart();
            // The scene's firstSceneEntry-th entry arms the stop (a scene that a dispatcher enters more than once).
            if (name.Equals(firstScene, StringComparison.OrdinalIgnoreCase) && --firstSceneEntry == 0)
                host.StopAtKamidoriAdvPage(firstScene);
        };

        Exception? exception = Record.Exception(() => vm.Run());
        Assert.True(exception is ReachedKamidoriAdvPageException,
            $"exception={exception?.GetType().Name ?? "none"}; halt={vm.HaltReason}; "
            + $"title_sleeps={host.TitlePollSleeps}; entered={string.Join(",", sink.Entered)}");
        var reachedAdv = Assert.IsType<ReachedKamidoriAdvPageException>(exception);
        Assert.Null(vm.CompatibilityFailure);
        return (reachedAdv, sink.Entered);
    }

    [Fact]
    public void NaturalNewGamePartyStateSurvivesRealChmenuRosterSort()
    {
        var boot = RunNaturalNewGameToSc0000();
        Assert.Equal(2, boot.Vm.Globals.GetValueOrDefault(0x6718));
        Assert.Equal(0x13, boot.Vm.Globals.GetValueOrDefault(0x673c + 2));
        Assert.Equal(2, boot.Vm.Globals.GetValueOrDefault(0x67a0 + 2));

        var sink = new StopAfterChmenuRosterSink();
        var menuVm = new VirtualMachine(boot.Scripts.RequireByName("CHMENU.BIN"), boot.Table,
            new RecordingWaits(), new VmOptions(MaxSteps: 5_000_000), boot.Scripts, sink);
        sink.Vm = menuVm;
        foreach (var (address, value) in boot.Vm.Globals) menuVm.SeedGlobal(address, value);
        foreach (var (address, value) in boot.Vm.GlobalStrings) menuVm.GlobalStrings[address] = value;

        var exception = Record.Exception(() => menuVm.Run());

        Assert.IsType<ReachedChmenuRosterException>(exception);
        Assert.True(sink.SawIndexSort);
        Assert.False(sink.SawIndexSortFallback);
        Assert.Equal(2, menuVm.Globals.GetValueOrDefault(0x6718));
    }
}
