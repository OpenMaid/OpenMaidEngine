using Godot;
using Ome.Android.Hosting;
using Ome.Engine.Hosting;
using Ome.Engine.Persistence;
using static Ome.Android.Hosting.AndroidUiText;

public partial class AndroidMain
{
    private AndroidGameLibrary? _safLibrary;
    private AndroidSafImport? _safImport;
    private AndroidLibraryOverlay? _safOverlay;
    private string? _safSelectedRoot;
    private string? _safRunningRoot;
    private string? _safRunningGame;
    private bool _safRestartAfterRestore;

    private bool SafLibraryVisible => _safOverlay?.Visible == true;

    private void InitializeSafLibrary(string? external, string workingDirectory)
    {
        if (_safLibrary != null || !OS.HasFeature("android")) return;
        if (!Godot.Engine.HasSingleton("OmeSaf"))
        {
            GD.PushWarning("[android-saf] OmeSaf singleton is unavailable.");
            return;
        }
        try
        {
            var plugin = Godot.Engine.GetSingleton("OmeSaf");
            external ??= plugin.Call("getExternalFilesDirectory").AsString();
            if (!Path.IsPathFullyQualified(external)) throw new IOException("SAF external storage is unavailable.");
            var library = new AndroidGameLibrary(external, discoverRoots: () =>
                AndroidGameLaunch.CandidateRoots([], new AndroidLaunchConfig(), external, workingDirectory));
            foreach (string warning in library.RemoveAbandonedWork()) GD.PushWarning($"[android-saf] {warning}");
            var controller = new AndroidSafImport(plugin, library);
            _safLibrary = library;
            _safImport = controller;
            controller.GameCommitted += UseSafGame;
            GD.Print("[android-saf] OmeSaf singleton ready.");
        }
        catch (Exception error) { GD.PushWarning($"[android-saf] {error.Message}"); }
    }

    // Invoked on the launch worker. Explicit command-line and launch-config overrides retain startup precedence.
    private static IReadOnlyList<string> ResolveSafRoots(AndroidGameLibrary? library, string? chosenRoot,
        IReadOnlyList<string> roots, string[] arguments, AndroidLaunchConfig config, CancellationToken cancellation)
    {
        if (chosenRoot != null) return [chosenRoot];
        if (library == null || config.GameRoot != null || arguments.Contains("--game-root")
            || arguments.Contains("--game") || arguments.Contains("--probe")) return roots;
        try
        {
            var active = library.Rescan(cancellation).Active;
            if (active != null) return [active.Root, .. roots.Where(root => root != active.Root)];
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            // Startup retains the existing direct launch roots even if the library index is unavailable.
        }
        return roots;
    }

    private void ShowSafLibrary()
    {
        if (_safLibrary == null || _safImport == null || SafLibraryVisible || _scan != null || _dialog != null) return;
        if (_safOverlay == null)
        {
            var panel = new AndroidLibraryOverlay { ZIndex = 40 };
            AddChild(panel);
            panel.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
            panel.Initialize(_safLibrary, _safImport, InterfacePixels);
            panel.CloseRequested += CloseSafLibrary;
            panel.OpenRequested += UseSafGame;
            _safOverlay = panel;
        }
        _safOverlay.SetSession(_safRunningRoot, _androidSaveStore != null ? _safRunningGame : null,
            _androidSaveStore != null ? TakeSafCheckpoint : null, RestoreSafArchive);
        ClearInputSilently();
        _waits?.SetFrontendModalHold(true);
        _safOverlay.Show();
        _safOverlay.Rescan();
        RefreshGuiTouch();
    }

    private void CloseSafLibrary()
    {
        if (!SafLibraryVisible) return;
        _safImport?.DiscardValidatedArchive();
        _safOverlay!.Hide();
        // Release the hold ShowSafLibrary took; the hold counts, so a pause or a dialog keeps its own.
        _waits?.SetFrontendModalHold(false);
        RefreshGuiTouch();
    }

    private void UseSafGame(AndroidLibraryGame game)
    {
        _safSelectedRoot = game.Root;
        CloseSafLibrary();
        BeginScan();
    }

    private void SetSafSession(string root, string gameId)
        => (_safRunningRoot, _safRunningGame) = (root, gameId);

    private (string Directory, string GameId) TakeSafCheckpoint()
    {
        if (_waits is not { } waits || _saves is not { } saves || _androidSaveStore is not { } store
            || _safRunningGame is not { } gameId)
            throw new InvalidOperationException(T("The current game has no saves to export.", "当前游戏没有可导出的存档。"));

        if (!waits.TryInvoke(() =>
            {
                saves.Profile.Save(store, NativeSystemTime.FromLocalDateTime(DateTime.Now), saves.AccumulatedPlaySeconds);
                return store.CaptureCheckpoint();
            }, 1500, out string? checkpoint) || checkpoint == null)
            throw new IOException(T("No new save snapshot was made. Return to the game and retry.", "没有生成新的存档快照，请回到游戏后重试。"));
        return (checkpoint, gameId);
    }

    private void RestoreSafArchive(string archive, string gameId)
    {
        if (_paused || _runLock == null || _waits is not { } waits
            || _androidSaveStore is not { } store || _safRunningRoot is not { } gameRoot || gameId != _safRunningGame)
            throw new InvalidOperationException(T("Restore this backup from the game it belongs to.", "请在备份所属游戏中恢复存档。"));
        try
        {
            if (!waits.TryInvoke(() =>
                {
                    try
                    {
                        store.RestoreArchive(archive, gameId);
                        _vm?.RequestStop();
                        return true;
                    }
                    catch
                    {
                        if (store.HasPendingArchiveRestore) _vm?.RequestStop();
                        throw;
                    }
                }, 1500, out _))
                throw new IOException(T("The game did not reach a point where saves can be replaced. Retry.", "游戏未到达存档安全点，请重试。"));
            _safRestartAfterRestore = true;
        }
        catch
        {
            // Recovery replays any published transaction under the lock before the next VM reads its saves.
            _safRestartAfterRestore = store.HasPendingArchiveRestore;
            throw;
        }
        finally
        {
            if (_safRestartAfterRestore)
            {
                _safSelectedRoot = gameRoot;
                Callable.From(RestartAfterSafRestore).CallDeferred();
            }
        }
    }

    private void RestartAfterSafRestore()
    {
        CloseSafLibrary();
        BeginScan();
    }

    private void DisposeSafLibrary()
    {
        if (_safImport == null) return;
        _safImport.GameCommitted -= UseSafGame;
        _safImport.Dispose();
    }
}
