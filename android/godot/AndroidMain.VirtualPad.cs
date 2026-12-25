using Godot;
using Ome.Engine.Hosting;

/// <summary>
/// The virtual pad: keyboard keys for the scenes that want them (maps, menus, battles), drawn over the game and kept
/// per game with the settings in <see cref="AndroidOverlayPrefs"/>. Off by default, so story players see only the
/// shortcut columns.
/// </summary>
public partial class AndroidMain
{
    /// <summary>The pad control each pad finger is on.</summary>
    private readonly Dictionary<int, int> _padFingers = [];
    private AndroidPadView? _padView;
    private AndroidVirtualPad? _pad;
    private AndroidOverlayPrefs _overlayPrefs = new();
    /// <summary>The running game's own data directory, which keeps its pad settings.</summary>
    private string? _overlayPrefsDirectory;

    private bool PadShown => _touchOverlay != null && _overlayPrefs.VirtualKeys && !_overlayPrefs.Hidden && _padEditor == null;

    private void CreateVirtualPad(Control overlay)
    {
        _overlayPrefs = AndroidOverlayPrefs.Load(_overlayPrefsDirectory);
        _pad = new AndroidVirtualPad(SendPadKey, vk => _heldKeys.Contains(vk) || (vk == ControlKey && _skipHeld));
        _padView = new AndroidPadView { MouseFilter = MouseFilterEnum.Ignore, IsPressed = key => _pad?.IsPressed(key) == true };
        overlay.AddChild(_padView);
        _padView.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
    }

    /// <summary>The display cutouts on the left and right, in this control's pixels.</summary>
    private (double Left, double Right) SafeInsets()
    {
        if (!OS.HasFeature("android")) return (0, 0);
        Rect2I safe = DisplayServer.GetDisplaySafeArea();
        Vector2I window = DisplayServer.WindowGetSize();
        if (window.X <= 0 || safe.Size.X <= 0) return (0, 0);
        double scale = Size.X / window.X;
        return (Math.Max(0, safe.Position.X) * scale, Math.Max(0, window.X - safe.End.X) * scale);
    }

    private void LayoutVirtualPad(double safeLeft, double safeRight)
    {
        if (_padView == null || _touchOverlay == null) return;
        _touchOverlay.Modulate = new Color(1, 1, 1, _padEditor != null ? 1 : _overlayPrefs.Alpha);
        _padView.Visible = PadShown || _padEditor != null;
        _padView.SafeLeft = safeLeft;
        _padView.SafeRight = safeRight;
        _padView.Editing = _padEditor != null;
        _padView.Items = _padEditor?.Items
            ?? _overlayPrefs.Layout ?? AndroidPadLayout.Default(Size.X, Size.Y, safeLeft, safeRight);
        _padView.Selected = _padEditor?.Selected ?? -1;
        _padView.QueueRedraw();
    }

    private bool PressPad(int finger, Vector2 position, ulong now)
    {
        if (!PadShown || _pad == null || _padView == null) return false;
        int hit = _padView.HitTest(position);
        if (hit < 0) return false;
        if (!ServiceSilentInputClear()) return true;
        AndroidPadItem item = _padView.Items[hit];
        _padFingers[finger] = hit;
        _pad.Set(finger, AndroidPadLayout.KeysAt(item, _padView.Place(item), position.X, position.Y), now);
        _padView.QueueRedraw();
        return true;
    }

    private bool DragPad(int finger, Vector2 position, ulong now)
    {
        if (!_padFingers.TryGetValue(finger, out int index) || _pad == null || _padView == null) return false;
        var items = _padView.Items;
        AndroidPadKey[] keys = [];
        if (index < items.Count && items[index].Kind == AndroidPadItemKind.DPad)
            keys = AndroidPadLayout.KeysAt(items[index], _padView.Place(items[index]), position.X, position.Y);
        else
        {
            // Sliding off a key releases it, and onto another key presses that one. The finger stays the pad's, so the
            // game never sees it.
            int hit = _padView.HitTest(position);
            if (hit >= 0 && items[hit].Kind == AndroidPadItemKind.Key)
            {
                _padFingers[finger] = hit;
                keys = [items[hit].Key];
            }
        }
        _pad.Set(finger, keys, now);
        _padView.QueueRedraw();
        return true;
    }

    private bool ReleasePad(int finger, ulong now)
    {
        if (!_padFingers.Remove(finger) || _pad == null) return false;
        _pad.Release(finger, now);
        _padView?.QueueRedraw();
        return true;
    }

    /// <summary>Lifts every pad finger with ordinary key-ups, as when the pad goes away.</summary>
    private void ReleasePadFingers()
    {
        _padFingers.Clear();
        _pad?.ReleaseAll(Time.GetTicksMsec());
        _padView?.QueueRedraw();
    }

    /// <summary>Forgets every pad touch and returns the keys still down, for a clear without edges.</summary>
    private int[] TakePadKeysForSilentClear()
    {
        _padFingers.Clear();
        _padView?.QueueRedraw();
        return _pad?.TakeForSilentClear() ?? [];
    }

    private void SendPadKey(int virtualKey, bool down)
    {
        _waits?.Key(virtualKey, down);
        GD.Print($"[android-pad] vk=0x{virtualKey:x2} {(down ? "down" : "up")}");
    }

    private void SetVirtualKeys(bool on)
    {
        if (!on) ReleasePadFingers();
        UpdateOverlayPrefs(_overlayPrefs with { VirtualKeys = on });
        ShowScreenshotNotice(on ? AndroidPadText.KeysOn : AndroidPadText.KeysOff);
    }

    private void SetOverlayHidden(bool hidden)
    {
        if (hidden) ReleasePadFingers();
        UpdateOverlayPrefs(_overlayPrefs with { Hidden = hidden });
        if (hidden) ShowScreenshotNotice(AndroidPadText.Hidden);
    }

    private void UpdateOverlayPrefs(AndroidOverlayPrefs prefs)
    {
        _overlayPrefs = prefs;
        if (_overlayPrefsDirectory != null)
        {
            try { prefs.Save(_overlayPrefsDirectory); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException)
            {
                GD.PushWarning($"[android-pad] Settings not saved: {error.Message}");
            }
        }
        LayoutTouchOverlay();
        UpdateOverlayToggles();
    }

    /// <summary>The pad's settings: on or off, the controls' opacity, and the way into the layout editor.</summary>
    private void ShowPadSettings()
    {
        if (_dialog != null || _exiting || _touchOverlay == null) return;
        ClearInputSilently();
        _waits?.SetFrontendModalHold(true);
        _exitHold = true;
        var content = new VBoxContainer();
        content.AddThemeConstantOverride("separation", InterfacePixels(14));
        AddSegmentRow(content, AndroidPadText.VirtualKeys, [AndroidPadText.Off, AndroidPadText.On],
                      _overlayPrefs.VirtualKeys ? 1 : 0, index => SetVirtualKeys(index == 1));
        AddSegmentRow(content, AndroidPadText.Opacity, AndroidPadText.OpacityLevels, _overlayPrefs.Opacity,
                      index => UpdateOverlayPrefs(_overlayPrefs with { Opacity = index }));
        AddPageButton(content, AndroidPadText.Customize, () =>
        {
            CloseDialog();
            BeginPadEditor();
        });
        AddPageText(content, AndroidPadText.SettingsHint, AndroidUiStyle.Dim);
        ShowDialog(AndroidPadText.SettingsTitle, "", [(AndroidPadText.Done, () => { })], () => { }, content);
    }

    private void AddSegmentRow(Container parent, string title, string[] labels, int selected, Action<int> chosen)
    {
        var row = new HBoxContainer();
        row.AddThemeConstantOverride("separation", InterfacePixels(6));
        row.AddChild(new Label { Text = title, SizeFlagsHorizontal = SizeFlags.ExpandFill, VerticalAlignment = VerticalAlignment.Center });
        var group = new ButtonGroup();
        for (int i = 0; i < labels.Length; i++)
        {
            int index = i;
            var button = new Button
            {
                Text = labels[i],
                ThemeTypeVariation = AndroidUiStyle.Segment,
                ToggleMode = true,
                ButtonGroup = group,
                ButtonPressed = i == selected,
                CustomMinimumSize = new Vector2(InterfacePixels(76), InterfacePixels(44)),
            };
            button.Pressed += () => chosen(index);
            row.AddChild(button);
        }
        parent.AddChild(row);
    }

    private void CloseVirtualPad()
    {
        EndPadEditor(save: false);
        _padView = null;
        _pad = null;
        _padFingers.Clear();
    }
}
