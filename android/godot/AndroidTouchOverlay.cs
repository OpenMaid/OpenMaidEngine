using Godot;
using Ome.Engine.Hosting;
using static Ome.Android.Hosting.AndroidUiText;

public partial class AndroidMain
{
    private enum Shortcut { Cancel, Menu, Log, Settings, Auto, Skip, Screenshot, Library, Pad, Toggle }

    private static readonly Shortcut[] LeftShortcuts = [Shortcut.Cancel, Shortcut.Log, Shortcut.Menu, Shortcut.Settings];
    private static readonly Shortcut[] RightShortcuts = [Shortcut.Auto, Shortcut.Skip, Shortcut.Screenshot, Shortcut.Pad, Shortcut.Toggle];
    private static readonly Shortcut[] LibraryShortcuts =
        [Shortcut.Auto, Shortcut.Skip, Shortcut.Screenshot, Shortcut.Library, Shortcut.Pad, Shortcut.Toggle];
    private readonly Dictionary<Shortcut, Button> _shortcuts = [];
    private readonly Dictionary<int, Shortcut> _overlayTouches = [];
    private Control? _touchOverlay;

    /// <summary>Every floating control is hidden but the small restore handle.</summary>
    private bool OverlayCollapsed => _overlayPrefs.Hidden || _padEditor != null;

    private void CreateTouchOverlay()
    {
        if (!_host.FloatingControls) return;
        _touchOverlay = new Control { MouseFilter = MouseFilterEnum.Ignore, ZIndex = 5 };
        AddChild(_touchOverlay);
        _touchOverlay.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        CreateVirtualPad(_touchOverlay);
        foreach (Shortcut action in Enum.GetValues<Shortcut>())
        {
            if (action == Shortcut.Library && _safLibrary == null) continue;
            var button = new Button
            {
                FocusMode = FocusModeEnum.None,
                MouseFilter = MouseFilterEnum.Ignore,
                ToggleMode = true,
                ClipText = true,
                IconAlignment = HorizontalAlignment.Center,
                VerticalIconAlignment = VerticalAlignment.Top,
            };
            // A button is as tall as its largest style, so the theme's roomier ones are all replaced.
            foreach (string state in new[] { "normal", "hover", "disabled" })
                button.AddThemeStyleboxOverride(state, ShortcutStyle(AndroidUiStyle.Surface, AndroidUiStyle.Border));
            foreach (string state in new[] { "pressed", "hover_pressed" })
                button.AddThemeStyleboxOverride(state, ShortcutStyle(new Color("2f4a8a"), AndroidUiStyle.Accent));
            _shortcuts.Add(action, button);
            _touchOverlay.AddChild(button);
        }
    }

    private StyleBoxFlat ShortcutStyle(Color fill, Color border)
        => AndroidUiStyle.Box(fill with { A = 0.85f }, border, InterfacePixels(1), InterfacePixels(10), InterfacePixels(8), InterfacePixels(6));

    private void LayoutTouchOverlay()
    {
        if (_touchOverlay == null || _canvas.Width <= 0) return;
        var (safeLeft, safeRight) = SafeInsets();
        LayoutVirtualPad(safeLeft, safeRight);
        bool collapsed = OverlayCollapsed;
        foreach (var (action, button) in _shortcuts)
        {
            button.Text = collapsed ? "" : ShortcutLabel(action);
            button.Visible = _padEditor == null && (!collapsed || action == Shortcut.Toggle);
        }
        if (collapsed)
        {
            // Hidden: one small handle in the top right corner brings everything back.
            var handle = _shortcuts[Shortcut.Toggle];
            int side = InterfacePixels(40), gap = InterfacePixels(10);
            handle.Icon = AndroidUiStyle.Icon(AndroidPadStyle.RestoreIcon, InterfacePixels(20));
            handle.IconAlignment = HorizontalAlignment.Center;
            handle.VerticalIconAlignment = VerticalAlignment.Center;
            handle.Size = new Vector2(side * 1.3f, side);
            handle.Position = new Vector2(Size.X - (float)safeRight - handle.Size.X - gap, gap);
            return;
        }
        bool top = PadShown;
        double safe = Math.Max(safeLeft, safeRight);
        Place(LeftShortcuts, right: false);
        Place(_shortcuts.ContainsKey(Shortcut.Library) ? LibraryShortcuts : RightShortcuts, right: true);

        void Place(Shortcut[] actions, bool right)
        {
            AndroidButtonRect[] rects = AndroidStageLayout.Column(_canvas, Size.X, Size.Y, actions.Length, right, top, safe);
            for (int i = 0; i < rects.Length; i++)
            {
                var button = _shortcuts[actions[i]];
                button.Icon = AndroidUiStyle.Icon(ShortcutIcon(actions[i]), InterfacePixels(18));
                // Beside the pad the rows are short, so the icon goes left of the label instead of above it.
                button.IconAlignment = top ? HorizontalAlignment.Left : HorizontalAlignment.Center;
                button.VerticalIconAlignment = top ? VerticalAlignment.Center : VerticalAlignment.Top;
                button.AddThemeFontSizeOverride("font_size", InterfacePixels(13));
                button.AddThemeConstantOverride("h_separation", InterfacePixels(top ? 6 : 1));
                button.Position = new Vector2((float)rects[i].X, (float)rects[i].Y);
                button.Size = new Vector2((float)rects[i].Width, (float)rects[i].Height);
            }
        }
    }

    private string ShortcutLabel(Shortcut action) => action switch
    {
        Shortcut.Cancel => T("R-Click", "右键"),
        Shortcut.Menu => T("Menu", "菜单"),
        Shortcut.Log => T("Log", "历史"),
        Shortcut.Settings => AndroidPadText.Settings,
        Shortcut.Auto => T("Auto", "自动"),
        Shortcut.Skip => T("Skip", "快进"),
        Shortcut.Screenshot => T("Shot", "截图"),
        Shortcut.Library => T("Library", "游戏库"),
        Shortcut.Pad => AndroidPadText.Keys,
        _ => T("Hide", "隐藏"),
    };

    private string ShortcutIcon(Shortcut action) => action switch
    {
        Shortcut.Cancel => AndroidUiStyle.MouseIcon,
        Shortcut.Menu => AndroidUiStyle.MenuIcon,
        Shortcut.Log => AndroidUiStyle.LogIcon,
        Shortcut.Settings => AndroidPadStyle.SettingsIcon,
        Shortcut.Auto => AndroidUiStyle.AutoIcon,
        Shortcut.Skip => AndroidUiStyle.SkipIcon,
        Shortcut.Screenshot => AndroidUiStyle.CameraIcon,
        Shortcut.Library => AndroidUiStyle.LibraryIcon,
        Shortcut.Pad => AndroidPadStyle.PadIcon,
        _ => AndroidUiStyle.HideIcon,
    };

    private bool RouteOverlay(int finger, Vector2 position, bool down, bool cancelled)
    {
        ulong now = Time.GetTicksMsec();
        if (down && !cancelled)
        {
            foreach (var (action, button) in _shortcuts)
            {
                if (!button.Visible || !button.GetGlobalRect().HasPoint(position)) continue;
                _overlayTouches[finger] = action;
                button.SetPressedNoSignal(true);
                return true;
            }
            return PressPad(finger, position, now);
        }
        if (ReleasePad(finger, now)) return true;
        if (!_overlayTouches.Remove(finger, out Shortcut captured)) return false;
        Button target = _shortcuts[captured];
        if (!cancelled && target.Visible && target.GetGlobalRect().HasPoint(position))
            ActivateShortcut(captured);
        UpdateOverlayToggles();
        return true;
    }

    /// <summary>A moving finger the overlay owns: a shortcut shows whether lifting would press it, and a pad touch
    /// follows the d-pad or slides between keys.</summary>
    private bool RouteOverlayDrag(int finger, Vector2 position)
    {
        if (_overlayTouches.TryGetValue(finger, out Shortcut action))
        {
            _shortcuts[action].SetPressedNoSignal(_shortcuts[action].GetGlobalRect().HasPoint(position));
            return true;
        }
        return DragPad(finger, position, Time.GetTicksMsec());
    }

    private void ActivateShortcut(Shortcut action)
    {
        switch (action)
        {
            case Shortcut.Cancel: RightClick(); break;
            case Shortcut.Menu: OpenExitConfirmation(); break;
            case Shortcut.Log: _waits?.MouseWheel(120); break;
            case Shortcut.Settings: ShowPadSettings(); break;
            case Shortcut.Auto: _shell?.RequestAutoMessageToggle(); break;
            case Shortcut.Skip: ToggleSkip(); break;
            case Shortcut.Screenshot: SaveAndroidScreenshot(); break;
            case Shortcut.Library: ShowSafLibrary(); break;
            case Shortcut.Pad: SetVirtualKeys(!_overlayPrefs.VirtualKeys); break;
            case Shortcut.Toggle: SetOverlayHidden(!_overlayPrefs.Hidden); break;
        }
    }

    private void UpdateOverlayToggles()
    {
        foreach (var (action, button) in _shortcuts)
        {
            bool active = action switch
            {
                Shortcut.Skip => _skipHeld,
                Shortcut.Auto => _vm?.SkipAndAuto.AutoMessageEnabled == true,
                Shortcut.Pad => _overlayPrefs.VirtualKeys,
                _ => false,
            };
            button.SetPressedNoSignal(active || _overlayTouches.ContainsValue(action));
        }
    }

    private void CloseTouchOverlay()
    {
        CloseVirtualPad();
        _touchOverlay?.Hide();
        _touchOverlay?.QueueFree();
        _touchOverlay = null;
        _shortcuts.Clear();
        _overlayTouches.Clear();
    }
}
