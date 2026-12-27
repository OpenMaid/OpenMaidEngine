using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Modding;
using Ome.Engine.Sys4;

namespace Ome.Engine.Natives;

// The modal waits: the engine thread blocks, running nothing, while the shell native's dialog is open (native's
// message boxes and AGERC's dialogs freeze its main loop); and the modal movies of ops 0x20f and 0x1c0 (run-state 0x2000),
// which run the tick, since native services its main loop during one.
public sealed partial class InputAndWaits
{

    /// <summary>A modal movie, op 0x20f's or 0x1c0's, parks the engine thread.</summary>
    public bool IsModalMovieWaiting => _scene.ModalMovieWaiting;

    /// <summary>A recoverable runtime discrepancy: the shell native writes it where the front end's log goes, in its
    /// encoding (the interface's default writes standard error, which the console's code page would garble).</summary>
    public void ReportWarning(string message) => _shell.ReportWarning(message);

    /// <summary>Op 0x1b4's box: the engine thread blocks until it is dismissed.</summary>
    public void ShowDiagnosticMessage(DiagnosticMessage message)
    {
        if (Stopping) return;
        _timeline?.Event("diagnostic-message", new()
        {
            ["caption"] = message.Caption,
            ["text"] = message.Text,
        });
        DiagnosticBox box = _shell.OpenDiagnostic(message);
        while (!Stopping && !WaitModal(box.Closed, 50)) { }
    }

    /// <summary>The interpreter error box (中止/再試行/無視): the engine thread blocks until the dialog answers. A stop
    /// aborts; a root reload (タイトルに戻る) retries, so the VM reaches its next opcode boundary and reloads.</summary>
    public ScriptErrorChoice ShowScriptError(DiagnosticMessage message)
    {
        if (_stopAndReload.StopRequested) return ScriptErrorChoice.Abort;
        _timeline?.Event("script-error", new()
        {
            ["caption"] = message.Caption,
            ["text"] = message.Text,
        });
        ScriptErrorBox box = _shell.OpenScriptError(message);
        while (!Stopping && !WaitModal(box.Closed, 50)) { }
        if (_stopAndReload.StopRequested) return ScriptErrorChoice.Abort;
        if (_stopAndReload.ReloadRequested) return ScriptErrorChoice.Retry;
        return box.Choice;
    }

    /// <summary>AGERC's full-width editor: the engine thread blocks until it answers. Not accepted, with the current
    /// text, unless answered.</summary>
    public FullwidthTextEditResult EditFullwidthString(FullwidthTextEditRequest request)
    {
        if (Stopping) return new(false, request.CurrentText);
        _timeline?.Event("fullwidth-text-edit", new()
        {
            ["current"] = request.CurrentText,
            ["initial"] = request.InitialText,
        });
        TextEntry entry = _shell.OpenTextEntry(request);
        while (!Stopping && !WaitModal(entry.Closed, 50)) { }
        return entry.Result;
    }

    /// <summary>The question before a load of a save that needs mods the stack lacks (mod stages spec §4.3): the
    /// engine thread blocks until the dialog answers. A stop or a return to the title while it is open does not load,
    /// and neither does a front end with no dialogs.</summary>
    public bool ConfirmSaveNeeds(IReadOnlyList<MissingSaveMod> mods)
    {
        if (Stopping) return false;
        _timeline?.Event("save-needs-mods", new()
        {
            ["mods"] = string.Join(", ", mods.Select(mod => mod.Id)),
        });
        SaveNeedsBox box = _shell.OpenSaveNeeds(mods);
        while (!Stopping && !WaitModal(box.Closed, 50)) { }
        return !Stopping && box.Load;
    }

    /// <summary>The modal movie service polls native's input latch on its first tick, and a held action 4 stops a
    /// service movie: the next <see cref="PlayModalMovieToSurface"/> returns as cancelled at once.</summary>
    public void CancelNextModalMovie() => _scene.ModalMovieCancelPending = true;

    /// <summary>Op 0x20f: play a movie to <paramref name="surfaceSlot"/> and park the engine thread until it reaches
    /// its end or the player cancels it, which only a service movie allows (<see cref="MovieFlagBits.IsServiceMovie"/>).
    /// The decoder stays asynchronous; the front end keeps publishing frames.</summary>
    public void PlayModalMovieToSurface(long resourceId, int surfaceSlot, long movieFlags)
        => PlayModalMovie(resourceId, surfaceSlot, movieFlags, wholeScreen: false);

    /// <summary>Op 0x1c0 of a build whose screen is a surface: <see cref="PlayModalMovieToSurface"/> over the whole screen
    /// (<see cref="Movies.StartOnScreen"/>). No surface release follows it, so the wait ends the movie itself, and its last
    /// picture stays.</summary>
    public void PlayModalMovieOnScreen(long resourceId, long movieFlags)
        => PlayModalMovie(resourceId, Graphics.WorkSurface, movieFlags, wholeScreen: true);

    private void PlayModalMovie(long resourceId, int surfaceSlot, long movieFlags, bool wholeScreen)
    {
        bool skippable = MovieFlagBits.IsServiceMovie(movieFlags);
        bool cancelAtStart = _scene.ModalMovieCancelPending && skippable;
        _scene.ModalMovieCancelPending = false;
        AssetEntry? asset = _movies.ResolveModal(resourceId);
        if (asset == null) return;

        _scene.ModalMovieCancelled = cancelAtStart;
        _scene.ModalMovieSkippable = skippable;
        _scene.ModalMovieWaiting = true;
        bool scriptSuspended = false;
        long playbackId = 0;
        try
        {
            if (!(wholeScreen
                    ? _movies.StartOnScreen(asset, resourceId, movieFlags, out playbackId)
                    : _movies.StartModal(asset, resourceId, surfaceSlot, movieFlags, out playbackId))) return;
            _timeline?.State("modal-movie-wait", new()
            {
                ["resource"] = resourceId, ["playback"] = playbackId,
                ["surface"] = surfaceSlot, ["file"] = asset.Name,
            });
            scriptSuspended = SuspendScriptForPresentation();
            RequestSynchronizedPresentation();
            while (!Stopping && !_scene.ModalMovieCancelled)
            {
                if (!_movies.IsSurfaceActive(surfaceSlot)) break;
                WaitAndTick(_frameSignal, 50);
            }

            // Cancellation is a completed modal presentation from the script's perspective. The
            // wrapper's following surface-release opcode performs the ordinary decoder teardown.
            if (_scene.ModalMovieCancelled && !wholeScreen)
                _movies.MarkCompleted(playbackId);
            _timeline?.State("running", new()
            {
                ["modal_movie_complete"] = !_scene.ModalMovieCancelled,
                ["modal_movie_cancelled"] = _scene.ModalMovieCancelled,
            });
        }
        finally
        {
            if (wholeScreen) _movies.EndPlayback(playbackId);
            ResumeScriptAfterPresentation(scriptSuspended);
            _scene.ModalMovieWaiting = false;
            _scene.ModalMovieCancelled = false;
            _scene.ModalMovieSkippable = false;
        }
    }
}
