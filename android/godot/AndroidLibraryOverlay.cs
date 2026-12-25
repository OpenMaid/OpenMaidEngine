using Godot;
using Ome.Android.Hosting;
using static Ome.Android.Hosting.AndroidUiText;

public partial class AndroidLibraryOverlay : PanelContainer
{
    private AndroidGameLibrary _library = null!;
    private AndroidSafImport _saf = null!;
    private VBoxContainer _games = null!;
    private Label _title = null!;
    private Label _folder = null!;
    private Label _savesOf = null!;
    private AndroidLibraryGame? _selected;
    private Label _status = null!;
    private ProgressBar _progress = null!;
    private Button _open = null!;
    private Button _remove = null!;
    private Button _rescan = null!;
    private Button _import = null!;
    private Button _export = null!;
    private Button _pickArchive = null!;
    private Button _restore = null!;
    private Button _cancel = null!;
    private Button _close = null!;
    private readonly Dictionary<AndroidTextEncoding, Button> _encodings = [];
    private IReadOnlyList<AndroidLibraryGame> _entries = [];
    private Task<AndroidLibrarySnapshot>? _scan;
    private string? _targetToRemove;
    private string _diagnostic = "";
    private string? _runningRoot;
    private string? _runningGame;
    private Func<(string Directory, string GameId)>? _takeSaveCheckpoint;
    private Action<string, string>? _restoreArchive;
    private Label _storage = null!;
    private Func<int, int> _px = null!;

    public event Action? CloseRequested;
    public event Action<AndroidLibraryGame>? OpenRequested;

    public void SetSession(string? runningRoot, string? runningGame,
                           Func<(string Directory, string GameId)>? checkpoint, Action<string, string> restore)
    {
        (_runningRoot, _runningGame, _takeSaveCheckpoint, _restoreArchive) =
            (runningRoot, runningGame, checkpoint, restore);
        UpdateControls();
    }

    public void Initialize(AndroidGameLibrary library, AndroidSafImport saf, Func<int, int> px)
    {
        (_library, _saf, _px) = (library, saf, px);
        ProcessMode = ProcessModeEnum.Always;
        AddThemeStyleboxOverride("panel",
            AndroidUiStyle.Box(AndroidUiStyle.Background, Colors.Transparent, 0, 0, px(24), px(16)));
        var layout = new VBoxContainer();
        AddChild(layout);
        layout.AddThemeConstantOverride("separation", px(12));

        var header = new HBoxContainer();
        layout.AddChild(header);
        var titles = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        header.AddChild(titles);
        titles.AddThemeConstantOverride("separation", 0);
        titles.AddChild(new Label { Text = T("Game library", "游戏库"), ThemeTypeVariation = AndroidUiStyle.Heading });
        _storage = new Label { ThemeTypeVariation = AndroidUiStyle.Dim };
        titles.AddChild(_storage);
        _import = AddButton(header, T("Import game folder", "导入游戏目录"), ImportGame);
        _rescan = AddButton(header, T("Rescan", "重扫"), Rescan);
        _close = AddButton(header, T("Close", "关闭"), () => CloseRequested?.Invoke());

        var body = new HBoxContainer { SizeFlagsVertical = SizeFlags.ExpandFill };
        layout.AddChild(body);
        body.AddThemeConstantOverride("separation", px(16));
        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
        };
        body.AddChild(scroll);
        _games = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        scroll.AddChild(_games);

        var pane = new PanelContainer
        {
            ThemeTypeVariation = AndroidUiStyle.Pane,
            CustomMinimumSize = new Vector2(px(330), 0),
        };
        body.AddChild(pane);
        var paneScroll = new ScrollContainer { HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled };
        pane.AddChild(paneScroll);
        var actions = new VBoxContainer { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        paneScroll.AddChild(actions);
        _title = new Label { AutowrapMode = TextServer.AutowrapMode.WordSmart };
        _title.AddThemeFontSizeOverride("font_size", px(20));
        actions.AddChild(_title);
        _folder = new Label
        {
            ThemeTypeVariation = AndroidUiStyle.Dim,
            AutowrapMode = TextServer.AutowrapMode.Arbitrary,
        };
        actions.AddChild(_folder);
        _open = AddButton(actions, T("Start selected game", "启动所选游戏"), OpenSelection, AndroidUiStyle.Primary);
        actions.AddChild(new Label
        {
            Text = T("Text encoding", "文本编码"),
            ThemeTypeVariation = AndroidUiStyle.Dim,
        });
        var encodings = new HBoxContainer();
        actions.AddChild(encodings);
        encodings.AddThemeConstantOverride("separation", px(6));
        var encodingGroup = new ButtonGroup();
        foreach (var (encoding, name) in new[]
        {
            (AndroidTextEncoding.Auto, T("Auto", "自动")),
            (AndroidTextEncoding.ShiftJis, "Shift-JIS"),
            (AndroidTextEncoding.Gbk, "GBK"),
        })
        {
            Button button = AddButton(encodings, name, () => UseEncoding(encoding), AndroidUiStyle.Segment);
            button.ToggleMode = true;
            button.ButtonGroup = encodingGroup;
            button.SizeFlagsHorizontal = SizeFlags.ExpandFill;
            _encodings.Add(encoding, button);
        }
        _remove = AddButton(actions, "", RemoveSelection, AndroidUiStyle.Danger);
        _savesOf = new Label
        {
            ThemeTypeVariation = AndroidUiStyle.Dim,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
        };
        actions.AddChild(_savesOf);
        _export = AddButton(actions, T("Export saves", "导出存档"), Export);
        _pickArchive = AddButton(actions, T("Import save ZIP", "导入存档 ZIP"), () =>
        {
            _diagnostic = "";
            _saf.ImportArchive();
        });
        _restore = AddButton(actions, T("Confirm restore", "确认恢复"), Restore, AndroidUiStyle.Primary);

        var footer = new HBoxContainer { CustomMinimumSize = new Vector2(0, px(44)) };
        layout.AddChild(footer);
        _status = new Label
        {
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
        };
        footer.AddChild(_status);
        _progress = new ProgressBar
        {
            CustomMinimumSize = new Vector2(px(240), px(22)),
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
        };
        footer.AddChild(_progress);
        _cancel = AddButton(footer, T("Cancel operation", "取消操作"), _saf.Cancel);
        _saf.Changed += UpdateControls;
        UpdateControls();
    }

    public void Rescan()
    {
        if (_scan != null || _saf.IsBusy) return;
        _targetToRemove = null;
        _diagnostic = "";
        long free = _saf.AvailableStorageBytes;
        _storage.Text = free < 0 ? T("Free space unknown", "无法读取可用空间")
            : T($"{free / (1024.0 * 1024 * 1024):N1} GiB free", $"可用空间 {free / (1024.0 * 1024 * 1024):N1} GiB");
        _scan = Task.Run(() => _library.Rescan());
        UpdateControls();
    }

    public override void _Process(double delta)
    {
        _saf?.Poll();
        if (_scan is not { IsCompleted: true } task) return;
        _scan = null;
        try
        {
            AndroidLibrarySnapshot snapshot = task.GetAwaiter().GetResult();
            _entries = snapshot.Games;
            ShowGames(snapshot);
            _diagnostic = snapshot.Unsupported.Count > 0 ? snapshot.Unsupported[0].Reason
                : snapshot.Warnings.Count > 0 ? snapshot.Warnings[0] : "";
            GD.Print($"[android-saf] Library scan found {_entries.Count} game(s). {_storage.Text}");
        }
        catch (Exception error) { _diagnostic = error.Message; }
        UpdateControls();
    }

    private void ShowGames(AndroidLibrarySnapshot snapshot)
    {
        foreach (Node child in _games.GetChildren())
        {
            _games.RemoveChild(child);
            child.QueueFree();
        }
        bool IsCurrent(AndroidLibraryGame game) =>
            _runningRoot == null ? snapshot.Active == game : _runningRoot == game.Root;
        _selected = _entries.FirstOrDefault(game => game == _selected) ?? _entries.FirstOrDefault(IsCurrent);
        var group = new ButtonGroup();
        foreach (var game in _entries)
        {
            string place = game.Managed ? T("Installed", "已安装") : T("Found", "已发现");
            string folder = Path.GetFileName(game.Root);
            string detail = folder.Equals(game.Id, StringComparison.OrdinalIgnoreCase)
                ? $"{game.Id} • {place}" : $"{game.Id} • {place} • {folder}";
            Button card = AddCard(game.Title, detail, IsCurrent(game) ? T("Current", "当前") : "");
            card.ToggleMode = true;
            card.ButtonGroup = group;
            card.SetPressedNoSignal(game == _selected);
            card.Pressed += () =>
            {
                _selected = game;
                _targetToRemove = null;
                UpdateControls();
            };
        }
        foreach (var game in snapshot.Unsupported)
        {
            Button card = AddCard(game.Title, $"{game.CatalogRevision} • {Path.GetFileName(game.Root)}",
                                  T("Not registered", "引擎未登记"));
            card.Disabled = true;
            card.Modulate = new Color(1, 1, 1, 0.55f);
            GD.Print($"[android-saf] {game.Root}: {game.Reason}");
        }
        if (_games.GetChildCount() != 0) return;
        _games.AddChild(new Label
        {
            Text = T("No games yet. Choose “Import game folder” and pick the folder that holds SYS4INI.BIN.",
                     "还没有游戏。请点“导入游戏目录”，选择含 SYS4INI.BIN 的目录。"),
            ThemeTypeVariation = AndroidUiStyle.Dim,
            AutowrapMode = TextServer.AutowrapMode.WordSmart,
        });
    }

    private Button AddCard(string title, string detail, string badge)
    {
        var card = new Button
        {
            ThemeTypeVariation = AndroidUiStyle.Card,
            CustomMinimumSize = new Vector2(0, _px(72)),
            MouseFilter = MouseFilterEnum.Pass,
        };
        _games.AddChild(card);
        var row = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        card.AddChild(row);
        row.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        row.OffsetLeft = _px(18);
        row.OffsetRight = -_px(18);
        var lines = new VBoxContainer
        {
            MouseFilter = MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = SizeFlags.ExpandFill,
            Alignment = BoxContainer.AlignmentMode.Center,
        };
        row.AddChild(lines);
        lines.AddThemeConstantOverride("separation", 0);
        lines.AddChild(new Label { Text = title, ClipText = true });
        lines.AddChild(new Label { Text = detail, ThemeTypeVariation = AndroidUiStyle.Dim, ClipText = true });
        if (badge.Length != 0)
            row.AddChild(new Label
            {
                Text = badge,
                ThemeTypeVariation = AndroidUiStyle.Badge,
                SizeFlagsVertical = SizeFlags.ShrinkCenter,
            });
        return card;
    }

    public override void _ExitTree()
    {
        if (_saf != null) _saf.Changed -= UpdateControls;
    }

    private void OpenSelection()
    {
        if (SelectedGame() is not { } game) return;
        try
        {
            var selected = _library.Select(game);
            OpenRequested?.Invoke(selected);
        }
        catch (Exception error)
        {
            _diagnostic = error.Message;
            UpdateControls();
        }
    }

    private void ImportGame()
    {
        _targetToRemove = null;
        _diagnostic = "";
        _saf.OpenGameDirectory();
    }

    private void RemoveSelection()
    {
        if (SelectedGame() is not { Managed: true } game) return;
        if (_targetToRemove != game.Id)
        {
            _targetToRemove = game.Id;
            UpdateControls();
            return;
        }
        try
        {
            if (_runningRoot == game.Root)
                throw new InvalidOperationException(T("Exit the game before removing it.", "请先退出该游戏再移除安装。"));
            string? warning = _library.Remove(game.Id);
            Rescan();
            if (warning != null) _diagnostic = warning;
        }
        catch (Exception error) { _diagnostic = error.Message; }
        _targetToRemove = null;
        UpdateControls();
    }

    private void UseEncoding(AndroidTextEncoding encoding)
    {
        if (SelectedGame() is not { } game || _library.TextEncoding(game.Id) == encoding) return;
        try
        {
            _library.SetTextEncoding(game.Id, encoding);
            _diagnostic = T("The text encoding takes effect the next time the game starts.",
                            "文本编码在下次启动该游戏时生效。");
        }
        catch (Exception error) { _diagnostic = error.Message; }
        UpdateControls();
    }

    private void Export()
    {
        if (_takeSaveCheckpoint == null) return;
        _diagnostic = "";
        try
        {
            var checkpoint = _takeSaveCheckpoint();
            _saf.ExportArchive(checkpoint.Directory, checkpoint.GameId);
        }
        catch (Exception error)
        {
            _diagnostic = error.Message;
            UpdateControls();
        }
    }

    private void Restore()
    {
        if (_saf.ValidatedArchive is not { } archive || archive.GameId != _runningGame) return;
        try
        {
            _restoreArchive?.Invoke(archive.Path, archive.GameId);
            _saf.DiscardValidatedArchive();
        }
        catch (Exception error)
        {
            _diagnostic = error.Message;
            UpdateControls();
        }
    }

    private AndroidLibraryGame? SelectedGame() => _selected;

    private void UpdateControls()
    {
        bool scanning = _scan != null;
        bool busy = _saf.IsBusy || scanning;
        AndroidSafStatus status = _saf.Status;
        AndroidLibraryGame? game = SelectedGame();
        _title.Text = game?.Title ?? T("No game selected", "未选择游戏");
        _folder.Text = game?.Root ?? "";
        _open.Disabled = busy || game == null;
        AndroidTextEncoding chosen = game == null ? AndroidTextEncoding.Auto : _library.TextEncoding(game.Id);
        foreach (var (encoding, button) in _encodings)
        {
            button.Disabled = busy || game == null;
            button.SetPressedNoSignal(encoding == chosen);
        }
        _remove.Visible = game is { Managed: true };
        _remove.Disabled = busy;
        _remove.Text = _targetToRemove == null ? T("Remove install", "移除安装") : T("Confirm removal", "确认移除");
        _rescan.Disabled = _import.Disabled = busy;
        _export.Disabled = busy || _takeSaveCheckpoint == null;
        _pickArchive.Disabled = busy || _runningGame == null;
        _restore.Disabled = busy;
        _restore.Visible = _saf.ValidatedArchive is { } archive && archive.GameId == _runningGame;
        _savesOf.Text = _runningGame == null ? T("Start a game to manage its saves.", "启动游戏后可管理存档。")
            : T($"Saves of the running game ({_runningGame})", $"当前运行游戏的存档（{_runningGame}）");
        _cancel.Visible = _saf.IsBusy;
        _cancel.Disabled = !_saf.IsBusy || status.State == AndroidSafState.Cancelling;
        _close.Disabled = _saf.IsBusy;
        _progress.Visible = status.State == AndroidSafState.Copying && status.TotalBytes > 0;
        _progress.Value = status.TotalBytes > 0 ? 100.0 * status.Bytes / status.TotalBytes : 0;
        string bytes = status.State == AndroidSafState.Copying && status.Bytes >= 0
            ? $"  {status.Bytes / (1024.0 * 1024):N1} MiB" : "";
        string message = _saf.ValidatedArchive is { } backup && backup.GameId != _runningGame
            ? T($"This backup is for {backup.GameId}. Restore it from that game.", $"此备份属于 {backup.GameId}。请在对应游戏中恢复。") : status.Message + bytes;
        _status.Text = scanning ? T("Scanning game folders.", "正在扫描游戏目录。") : string.IsNullOrEmpty(_diagnostic) ? message : _diagnostic;
    }

    private Button AddButton(Container parent, string text, Action action, string variation = "")
    {
        var button = new Button
        {
            Text = text,
            ThemeTypeVariation = variation,
            CustomMinimumSize = new Vector2(0, _px(44)),
            SizeFlagsVertical = SizeFlags.ShrinkCenter,
            MouseFilter = MouseFilterEnum.Pass,
        };
        button.Pressed += action;
        parent.AddChild(button);
        return button;
    }
}
