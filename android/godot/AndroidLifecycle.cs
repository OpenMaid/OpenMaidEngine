using Godot;
using Ome.Engine.Persistence;

public partial class AndroidMain
{
    private double _runningSpeed = 1;

    public override void _Notification(int what)
    {
        if (!_ready || _exiting) return;
        switch ((long)what)
        {
            case NotificationApplicationPaused:
                SetAndroidPaused(true);
                break;
            case NotificationApplicationResumed:
                SetAndroidPaused(false);
                break;
            case NotificationWMGoBackRequest:
            case NotificationWMCloseRequest:
                if (!_paused)
                {
                    if (SafLibraryVisible)
                    {
                        if (_safImport?.IsBusy != true) CloseSafLibrary();
                    }
                    else if (_dialog != null) _cancelDialog?.Invoke();
                    else if (_padEditor != null) CancelPadEditorStep();
                    else OpenExitConfirmation();
                }
                break;
        }
    }

    private void SetAndroidPaused(bool paused)
    {
        if (_paused == paused) return;
        _paused = paused;
        if (paused)
        {
            _runningSpeed = _clock.Speed;
            _clock.Speed = 0;
            _waits?.SetFrontendModalHold(true);
            ClearInputSilently();
            _waits?.ApplicationActivated(false);
            CheckpointBeforePause();
            PauseAudioPlayers(true);
            GetTree().Paused = true;
        }
        else
        {
            ServiceSilentInputClear();
            _clock.Speed = _runningSpeed;
            _waits?.ApplicationActivated(true);
            // The hold counts: release only the one the pause took. An open dialog or library keeps its own.
            _waits?.SetFrontendModalHold(false);
            GetTree().Paused = false;
            PauseAudioPlayers(false);
        }
    }

    private void CheckpointBeforePause()
    {
        if (_waits is not { } waits || _saves is not { } saves || _androidSaveStore is not { } store) return;
        try
        {
            bool reachedBoundary = waits.TryInvoke(() =>
            {
                try
                {
                    saves.Profile.Save(store, NativeSystemTime.FromLocalDateTime(DateTime.Now),
                        saves.AccumulatedPlaySeconds);
                }
                finally
                {
                    store.Checkpoint();
                }
                return true;
            }, 750, out _);
            if (!reachedBoundary)
                GD.PushWarning("[android-save] Background checkpoint deferred: the VM did not reach a save boundary.");
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidDataException
                                      or ArgumentOutOfRangeException or OverflowException)
        {
            GD.PushWarning($"[android-save] Background checkpoint failed: {error.Message}");
        }
    }
}
