using Godot;
using Ome.Android.Hosting;
using System.Globalization;
using File = System.IO.File;
using static Ome.Android.Hosting.AndroidUiText;

public enum AndroidSafState
{
    Idle, PickingDirectory, CheckingSpace, Copying, Validating, RollingBack,
    Cancelling, Cancelled, Failed, Finished, PickingArchive, PreparingArchive,
}

public sealed record AndroidSafStatus(AndroidSafState State, string Message, long Bytes = 0, long TotalBytes = -1);

/// <summary>Owns one SAF transaction. Create, call and poll this object on Godot's main thread.</summary>
public sealed class AndroidSafImport : IDisposable
{
    private readonly GodotObject _plugin;
    private readonly AndroidGameLibrary _library;
    private readonly (StringName Name, Callable Callback)[] _signals;
    private string? _operation;
    private string? _path;
    private CancellationTokenSource? _cancellation;
    private Task? _work;
    private Action? _onWorkFinished;
    private bool _disposed;

    public AndroidSafStatus Status { get; private set; } = new(AndroidSafState.Idle, "");
    public bool IsBusy => _operation != null;
    public (string Path, string GameId)? ValidatedArchive { get; private set; }
    public event Action? Changed;
    public event Action<AndroidLibraryGame>? GameCommitted;

    public AndroidSafImport(GodotObject plugin, AndroidGameLibrary library)
    {
        (_plugin, _library) = (plugin, library);
        _signals =
        [
            ("saf_tree_selected", Callable.From<string, string>(OnTreeSelected)),
            ("saf_progress", Callable.From<string, string, string, string>(OnProgress)),
            ("saf_completed", Callable.From<string, string>(OnCompleted)),
            ("saf_failed", Callable.From<string, string, string>(OnFailed)),
            ("saf_cancelled", Callable.From<string>(OnCancelled)),
        ];
        int connected = 0;
        try
        {
            foreach (var (name, callback) in _signals)
            {
                Error error = _plugin.Connect(name, callback);
                if (error != Error.Ok) throw new InvalidOperationException(T($"The SAF signal {name} could not be connected ({error}).", $"无法连接 SAF 信号 {name} ({error})。"));
                connected++;
            }
        }
        catch
        {
            foreach (var (name, callback) in _signals.Take(connected)) _plugin.Disconnect(name, callback);
            throw;
        }
    }

    public void OpenGameDirectory()
    {
        if (!Begin("tree", AndroidSafState.PickingDirectory, T("Choose the game folder that holds SYS4INI.BIN.", "请选择含 SYS4INI.BIN 的游戏目录。"))) return;
        StartNative("openGameDirectoryPicker");
    }

    public void ImportArchive()
    {
        if (!Begin("import", AndroidSafState.PickingArchive, T("Choose a save ZIP.", "请选择存档 ZIP。"))) return;
        _path = _library.NewArchivePath();
        StartNative("importArchiveFile", _path);
    }

    public long AvailableStorageBytes =>
        ParseBytes(_plugin.Call("getAvailableStorageBytes", _library.GamesDirectory).AsString());

    public void DiscardValidatedArchive()
    {
        if (ValidatedArchive is not { } archive) return;
        ValidatedArchive = null;
        try { File.Delete(archive.Path); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            GD.PushWarning($"[android-saf] Archive cleanup will retry on startup. {error.Message}");
        }
        SetStatus(AndroidSafState.Idle, "");
    }

    public void ClearStatus()
    {
        if (!IsBusy) SetStatus(AndroidSafState.Idle, "");
    }

    public void ExportArchive(string checkpoint, string gameId)
    {
        if (!Begin("export", AndroidSafState.PreparingArchive, T("Packing the save snapshot.", "正在打包已完成的存档快照。"))) return;
        string path = _library.NewArchivePath();
        _path = path;
        var cancellation = _cancellation!.Token;
        try { RequireSpace(_library.ArchivesDirectory); }
        catch (Exception error)
        {
            RollBack(error.Message);
            return;
        }
        _work = Task.Run(() => AndroidSaveArchive.Create(checkpoint, gameId, path, cancellation), cancellation);
        _onWorkFinished = () =>
        {
            cancellation.ThrowIfCancellationRequested();
            SetStatus(AndroidSafState.PickingArchive, T("Choose where to save the ZIP.", "请选择存档 ZIP 的保存位置。"));
            StartNative("exportArchiveFile", path, $"{gameId}-saves-{DateTime.Now:yyyyMMdd-HHmmss}.zip");
        };
    }

    public void Cancel()
    {
        if (!IsBusy || Status.State == AndroidSafState.Cancelling) return;
        _cancellation!.Cancel();
        if (_work == null) _plugin.Call("cancelOperation");
        SetStatus(AndroidSafState.Cancelling, T("Cancelling. Waiting for cleanup.", "正在取消，等待当前操作完成清理。"));
    }

    public void Poll()
    {
        if (_work is not { IsCompleted: true } work) return;
        Action finished = _onWorkFinished!;
        _work = null;
        _onWorkFinished = null;
        try
        {
            work.GetAwaiter().GetResult();
            finished();
        }
        catch (OperationCanceledException) { RollBack(null); }
        catch (Exception error) { RollBack(error.Message); }
    }

    private bool Begin(string kind, AndroidSafState state, string message)
    {
        if (_disposed || IsBusy) return false;
        DiscardValidatedArchive();
        _operation = kind;
        _cancellation = new CancellationTokenSource();
        SetStatus(state, message);
        return true;
    }

    private void OnTreeSelected(string uri, string _)
    {
        if (_operation != "tree") return;
        if (_cancellation!.IsCancellationRequested)
        {
            RollBack(null);
            return;
        }
        try
        {
            _operation = "copy";
            _path = _library.NewImportPath();
            SetStatus(AndroidSafState.CheckingSpace, T("Checking the folder size and free space.", "正在查询目录大小和可用空间。"));
            RequireSpace(_library.GamesDirectory);
            StartNative("startCopyTreeToDir", uri, _path);
        }
        catch (Exception error) { RollBack(error.Message); }
    }

    private void OnProgress(string kind, string phase, string completed, string total)
    {
        if (_operation != kind || _cancellation!.IsCancellationRequested) return;
        if (phase == "checking")
            SetStatus(AndroidSafState.CheckingSpace, T("Checking the source size and free space.", "正在查询来源大小和可用空间。"));
        else
            SetStatus(AndroidSafState.Copying, kind == "export" ? T("Exporting saves.", "正在导出存档。") : T("Copying.", "正在复制。"),
                      ParseBytes(completed), ParseBytes(total));
    }

    private void OnCompleted(string kind, string _)
    {
        if (_operation != kind) return;
        if (kind == "export")
        {
            string message = DeleteArchive() is { } problem ? T($"Saves exported. {problem}", $"存档已导出。{problem}") : T("Saves exported.", "存档已导出。");
            Finish(AndroidSafState.Finished, message);
            return;
        }
        // The plugin returns a canonical Android path. Only use the path assigned by the library.
        if (_cancellation!.IsCancellationRequested)
        {
            RollBack(null);
            return;
        }
        string path = _path!;
        var cancellation = _cancellation.Token;
        SetStatus(AndroidSafState.Validating, kind == "copy" ? T("Checking the game folder.", "正在校验游戏目录。") : T("Checking the save ZIP.", "正在校验存档 ZIP。"));
        if (kind == "copy")
        {
            Task<AndroidLibraryGame> work = Task.Run(() => _library.CommitImport(path, cancellation), cancellation);
            _work = work;
            _onWorkFinished = () =>
            {
                AndroidLibraryGame game = work.GetAwaiter().GetResult();
                Finish(AndroidSafState.Finished, T($"Installed and selected {game.Title}.", $"已安装并选中 {game.Title}。"));
                GameCommitted?.Invoke(game);
            };
        }
        else
        {
            Task<string> work = Task.Run(() => AndroidSaveArchive.Validate(path, cancellation), cancellation);
            _work = work;
            _onWorkFinished = () =>
            {
                string game = work.GetAwaiter().GetResult();
                cancellation.ThrowIfCancellationRequested();
                ValidatedArchive = (path, game);
                Finish(AndroidSafState.Finished, T($"The backup of {game} is valid. Restoring it restarts the game.", $"已校验 {game} 的备份。确认恢复后将重新启动游戏。"));
            };
        }
    }

    private void OnFailed(string kind, string code, string detail)
    {
        if (_operation != kind) return;
        string reason = code switch
        {
            "permission_revoked" => T("Access to the document was revoked. Select it again. ", "文档访问授权失效，请重新选择。"),
            "no_space" => T("The destination is out of space. ", "目标存储空间不足。"),
            "cleanup_failed" => T("Cleanup failed. ", "暂存清理失败。"),
            _ => T("The file operation failed. ", "文件操作失败。"),
        };
        RollBack($"{reason}{detail}");
    }

    private void OnCancelled(string kind)
    {
        if (_operation == kind) RollBack(null);
    }

    private void StartNative(StringName method, params Variant[] arguments)
    {
        try
        {
            _plugin.Call("setChineseUi", Chinese);
            if (!_plugin.Call(method, arguments).AsBool()) RollBack(T("The file picker is busy. Retry later.", "SAF 插件正忙，请稍后重试。"));
        }
        catch (Exception error) { RollBack(error.Message); }
    }

    private void RequireSpace(string path) =>
        AndroidGameLibrary.CheckFreeSpace(ParseBytes(_plugin.Call("getAvailableStorageBytes", path).AsString()));

    private static long ParseBytes(string value) =>
        long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out long bytes) ? bytes : -1;

    private void RollBack(string? message)
    {
        if (!IsBusy) return;
        SetStatus(AndroidSafState.RollingBack, T("Cleaning up.", "正在清理暂存。"));
        try
        {
            if (_operation == "copy" && _path != null) _library.DiscardImport(_path);
            if (_operation is "import" or "export" && DeleteArchive() is { } problem) message = $"{message} {problem}".Trim();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            message = T($"{message} Cleanup failed: {error.Message}", $"{message} 暂存清理失败：{error.Message}").Trim();
        }
        Finish(message == null ? AndroidSafState.Cancelled : AndroidSafState.Failed, message ?? T("Cancelled.", "已取消。"));
    }

    private string? DeleteArchive()
    {
        if (_path == null || !File.Exists(_path)) return null;
        try { File.Delete(_path); return null; }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return T($"Cleanup will be retried at the next start: {error.Message}", $"暂存清理将在下次启动重试：{error.Message}");
        }
    }

    private void Finish(AndroidSafState state, string message)
    {
        GD.Print($"[android-saf] {_operation} {state}: {message}");
        _operation = null;
        _path = null;
        _cancellation?.Dispose();
        _cancellation = null;
        SetStatus(state, message);
    }

    private void SetStatus(AndroidSafState state, string message, long bytes = 0, long total = -1)
    {
        Status = new AndroidSafStatus(state, message, bytes, total);
        Changed?.Invoke();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        DiscardValidatedArchive();
        // At exit Android may already have released the plugin singleton, and its connections with it.
        if (GodotObject.IsInstanceValid(_plugin))
        {
            if (IsBusy) Cancel();
            foreach (var (name, callback) in _signals) _plugin.Disconnect(name, callback);
        }
        else _cancellation?.Cancel();
        _cancellation?.Dispose();
    }
}
