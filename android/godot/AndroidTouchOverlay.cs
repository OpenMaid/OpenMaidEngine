using Godot;
using Ome.Engine.Hosting;
using static Ome.Android.Hosting.AndroidUiText;

public partial class AndroidMain
{
    private enum Shortcut { Cancel, Menu, Log, Auto, Skip, Screenshot, Library, Toggle }

    private static readonly Shortcut[] LeftShortcuts = [Shortcut.Cancel, Shortcut.Menu, Shortcut.Log];
    private static readonly Shortcut[] RightShortcuts = [Shortcut.Auto, Shortcut.Skip, Shortcut.Screenshot, Shortcut.Toggle];
    private static readonly Shortcut[] LibraryShortcuts = [Shortcut.Auto, Shortcut.Skip, Shortcut.Screenshot, Shortcut.Library, Shortcut.Toggle];
    private readonly Dictionary<Shortcut, Button> _shortcuts = [];
    private readonly Dictionary<int, Shortcut> _overlayTouches = [];
    private Control? _touchOverlay;
    private bool _overlayExpanded = true;

    private void CreateTouchOverlay()
    {
        if (!_host.FloatingControls) return;
        _touchOverlay = new Control { MouseFilter = MouseFilterEnum.Ignore, ZIndex = 5 };
        AddChild(_touchOverlay);
        _touchOverlay.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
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
        => AndroidUiStyle.Box(fill with { A = 0.85f }, border, InterfacePixels(1), InterfacePixels(10), 0, InterfacePixels(6));

    private void LayoutTouchOverlay()
    {
        if (_touchOverlay == null || _canvas.Width <= 0) return;
        Place(LeftShortcuts, right: false);
        Place(!_overlayExpanded ? [Shortcut.Toggle]
            : _shortcuts.ContainsKey(Shortcut.Library) ? LibraryShortcuts : RightShortcuts, right: true);
        foreach (var (action, button) in _shortcuts)
        {
            button.Text = ShortcutLabel(action);
            button.Visible = action == Shortcut.Toggle || _overlayExpanded;
        }

        void Place(Shortcut[] actions, bool right)
        {
            AndroidButtonRect[] rects = AndroidStageLayout.Column(_canvas, Size.X, Size.Y, actions.Length, right);
            for (int i = 0; i < rects.Length; i++)
            {
                var button = _shortcuts[actions[i]];
                button.Icon = AndroidUiStyle.Icon(ShortcutIcon(actions[i]), InterfacePixels(18));
                button.AddThemeFontSizeOverride("font_size", InterfacePixels(13));
                button.AddThemeConstantOverride("h_separation", InterfacePixels(1));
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
        Shortcut.Auto => T("Auto", "自动"),
        Shortcut.Skip => T("Skip", "快进"),
        Shortcut.Screenshot => T("Shot", "截图"),
        Shortcut.Library => T("Library", "游戏库"),
        _ => _overlayExpanded ? T("Hide", "隐藏") : T("Tools", "工具"),
    };

    private string ShortcutIcon(Shortcut action) => action switch
    {
        Shortcut.Cancel => AndroidUiStyle.MouseIcon,
        Shortcut.Menu => AndroidUiStyle.MenuIcon,
        Shortcut.Log => AndroidUiStyle.LogIcon,
        Shortcut.Auto => AndroidUiStyle.AutoIcon,
        Shortcut.Skip => AndroidUiStyle.SkipIcon,
        Shortcut.Screenshot => AndroidUiStyle.CameraIcon,
        Shortcut.Library => AndroidUiStyle.LibraryIcon,
        _ => _overlayExpanded ? AndroidUiStyle.HideIcon : AndroidUiStyle.ShowIcon,
    };

    private bool RouteOverlay(int finger, Vector2 position, bool down, bool cancelled)
    {
        if (down && !cancelled)
        {
            foreach (var (action, button) in _shortcuts)
            {
                if (!button.Visible || !button.GetGlobalRect().HasPoint(position)) continue;
                _overlayTouches[finger] = action;
                button.SetPressedNoSignal(true);
                return true;
            }
            return false;
        }
        if (!_overlayTouches.Remove(finger, out Shortcut captured)) return false;
        Button target = _shortcuts[captured];
        if (!cancelled && target.Visible && target.GetGlobalRect().HasPoint(position))
            ActivateShortcut(captured);
        UpdateOverlayToggles();
        return true;
    }

    private void ActivateShortcut(Shortcut action)
    {
        switch (action)
        {
            case Shortcut.Cancel: RightClick(); break;
            case Shortcut.Menu: OpenExitConfirmation(); break;
            case Shortcut.Log: _waits?.MouseWheel(120); break;
            case Shortcut.Auto: _shell?.RequestAutoMessageToggle(); break;
            case Shortcut.Skip: ToggleSkip(); break;
            case Shortcut.Screenshot: SaveAndroidScreenshot(); break;
            case Shortcut.Library: ShowSafLibrary(); break;
            case Shortcut.Toggle:
                _overlayExpanded = !_overlayExpanded;
                LayoutTouchOverlay();
                break;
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
                _ => false,
            };
            button.SetPressedNoSignal(active || _overlayTouches.ContainsValue(action));
        }
    }

    private void CloseTouchOverlay()
    {
        _touchOverlay?.Hide();
        _touchOverlay?.QueueFree();
        _touchOverlay = null;
        _shortcuts.Clear();
        _overlayTouches.Clear();
    }
}
