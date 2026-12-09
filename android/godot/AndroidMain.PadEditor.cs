using Godot;
using Ome.Engine.Hosting;

/// <summary>
/// The pad layout editor: the game holds still and receives no input while the player drags controls, resizes,
/// adds, removes and remaps them; Save stores the layout in the game's data directory, Cancel drops the changes.
/// </summary>
public partial class AndroidMain
{
    private AndroidPadEditor? _padEditor;
    private Control? _editorLayer;
    private Control? _keyChooser;
    private Button? _remapButton, _deleteButton, _growButton, _shrinkButton;
    private Vector2 _dragOffset;
    private bool _dragging;

    private void BeginPadEditor()
    {
        if (_touchOverlay == null || _padEditor != null || _dialog != null || _exiting) return;
        ClearInputSilently();
        _waits?.SetFrontendModalHold(true);
        var (left, right) = SafeInsets();
        _padEditor = new AndroidPadEditor(_overlayPrefs.Layout, AndroidPadLayout.Default(Size.X, Size.Y, left, right));

        var layer = new Control { ZIndex = 45, MouseFilter = MouseFilterEnum.Stop };
        _editorLayer = layer;
        AddChild(layer);
        layer.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        layer.GuiInput += OnEditorInput;
        var shade = new ColorRect { Color = new Color(0, 0, 0, 0.35f), MouseFilter = MouseFilterEnum.Ignore };
        layer.AddChild(shade);
        shade.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

        var bars = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        bars.AddThemeConstantOverride("separation", InterfacePixels(8));
        layer.AddChild(bars);
        bars.SetAnchorsAndOffsetsPreset(LayoutPreset.CenterTop);
        bars.GrowHorizontal = GrowDirection.Both;
        bars.OffsetTop = InterfacePixels(10);

        var main = Bar(bars);
        EditorButton(main, AndroidPadText.AddKey, () => ShowKeyChooser(AndroidPadText.ChooseNewKey, key => _padEditor?.Add(AndroidPadItemKind.Key, key)));
        EditorButton(main, AndroidPadText.AddDPad, () => _padEditor?.Add(AndroidPadItemKind.DPad));
        EditorButton(main, AndroidPadText.Reset, () => _padEditor?.ResetToDefault());
        EditorButton(main, AndroidPadText.Cancel, () => EndPadEditor(save: false));
        EditorButton(main, AndroidPadText.Save, () => EndPadEditor(save: true)).ThemeTypeVariation = AndroidUiStyle.Primary;

        var selection = Bar(bars);
        _shrinkButton = EditorButton(selection, AndroidPadText.Smaller, () => _padEditor?.Shrink());
        _growButton = EditorButton(selection, AndroidPadText.Larger, () => _padEditor?.Grow());
        _remapButton = EditorButton(selection, AndroidPadText.Remap, () => ShowKeyChooser(AndroidPadText.ChooseRemap, key => _padEditor?.Remap(key)));
        _deleteButton = EditorButton(selection, AndroidPadText.Delete, () => _padEditor?.RemoveSelected());
        _deleteButton.ThemeTypeVariation = AndroidUiStyle.Danger;

        var hint = new Label
        {
            Text = AndroidPadText.EditorHint,
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore,
        };
        hint.ThemeTypeVariation = AndroidUiStyle.Dim;
        hint.AddThemeConstantOverride("outline_size", InterfacePixels(4));
        hint.AddThemeColorOverride("font_outline_color", new Color(0, 0, 0, 0.8f));
        bars.AddChild(hint);

        RefreshPadEditor();
        RefreshGuiTouch();
        GD.Print("[android-pad] editor opened");

        HBoxContainer Bar(Container parent)
        {
            var panel = new PanelContainer { SizeFlagsHorizontal = SizeFlags.ShrinkCenter };
            panel.AddThemeStyleboxOverride("panel", AndroidUiStyle.Box(AndroidUiStyle.Surface with { A = 0.94f },
                AndroidUiStyle.Border, InterfacePixels(1), InterfacePixels(14), InterfacePixels(8), InterfacePixels(6)));
            parent.AddChild(panel);
            var row = new HBoxContainer();
            row.AddThemeConstantOverride("separation", InterfacePixels(6));
            panel.AddChild(row);
            return row;
        }
    }

    private Button EditorButton(Container parent, string text, Action pressed)
    {
        var button = new Button { Text = text, CustomMinimumSize = new Vector2(InterfacePixels(76), InterfacePixels(44)) };
        button.AddThemeFontSizeOverride("font_size", InterfacePixels(16));
        button.Pressed += () =>
        {
            pressed();
            RefreshPadEditor();
        };
        parent.AddChild(button);
        return button;
    }

    private void RefreshPadEditor()
    {
        if (_padEditor == null) return;
        int selected = _padEditor.Selected;
        AndroidPadItem? item = selected >= 0 ? _padEditor.Items[selected] : null;
        bool any = item != null;
        if (_shrinkButton != null) _shrinkButton.Disabled = !any;
        if (_growButton != null) _growButton.Disabled = !any;
        if (_deleteButton != null) _deleteButton.Disabled = !any;
        if (_remapButton != null)
        {
            _remapButton.Disabled = item?.Kind != AndroidPadItemKind.Key;
            _remapButton.Text = item?.Kind == AndroidPadItemKind.Key ? AndroidPadText.RemapTo(item.Key) : AndroidPadText.Remap;
        }
        LayoutTouchOverlay();
    }

    private void OnEditorInput(InputEvent input)
    {
        if (_padEditor == null || _padView == null || _keyChooser != null) return;
        switch (input)
        {
            case InputEventMouseButton { ButtonIndex: MouseButton.Left } button when button.Pressed:
            {
                int hit = _padView.HitTest(button.Position);
                _padEditor.Select(hit);
                _dragging = hit >= 0;
                if (_dragging)
                {
                    var place = _padView.Place(_padEditor.Items[hit]);
                    _dragOffset = button.Position - new Vector2((float)place.CenterX, (float)place.CenterY);
                }
                RefreshPadEditor();
                break;
            }
            case InputEventMouseButton { ButtonIndex: MouseButton.Left }:
                _dragging = false;
                break;
            case InputEventMouseMotion motion when _dragging && _padEditor.Selected >= 0:
            {
                Vector2 centre = motion.Position - _dragOffset;
                _padEditor.MoveTo(centre.X / Size.X, centre.Y / Size.Y);
                // Store where the control really is, so it never sits partly off a screen of another shape.
                var place = _padView.Place(_padEditor.Items[_padEditor.Selected]);
                _padEditor.MoveTo(place.CenterX / Size.X, place.CenterY / Size.Y);
                RefreshPadEditor();
                break;
            }
            default:
                return;
        }
        _editorLayer?.AcceptEvent();
    }

    /// <summary>A grid of every key a pad button may send, by key cap and usual function.</summary>
    private void ShowKeyChooser(string title, Action<AndroidPadKey> chosen)
    {
        if (_editorLayer == null || _keyChooser != null) return;
        var backdrop = new ColorRect { Color = new Color(0, 0, 0, 0.5f), MouseFilter = MouseFilterEnum.Stop };
        _keyChooser = backdrop;
        _editorLayer.AddChild(backdrop);
        backdrop.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var center = new CenterContainer { MouseFilter = MouseFilterEnum.Ignore };
        backdrop.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var panel = new PanelContainer();
        center.AddChild(panel);
        var layout = new VBoxContainer();
        layout.AddThemeConstantOverride("separation", InterfacePixels(10));
        panel.AddChild(layout);
        layout.AddChild(new Label { Text = title, ThemeTypeVariation = AndroidUiStyle.Heading });
        var grid = new GridContainer { Columns = 6 };
        grid.AddThemeConstantOverride("h_separation", InterfacePixels(6));
        grid.AddThemeConstantOverride("v_separation", InterfacePixels(6));
        layout.AddChild(grid);
        foreach (AndroidPadKey key in AndroidPadKeys.Mappable)
        {
            var button = new Button
            {
                Text = $"{AndroidPadKeys.Cap(key)}\n{AndroidPadText.Caption(key)}",
                CustomMinimumSize = new Vector2(InterfacePixels(84), InterfacePixels(58)),
            };
            button.AddThemeFontSizeOverride("font_size", InterfacePixels(15));
            button.Pressed += () =>
            {
                CloseKeyChooser();
                chosen(key);
                RefreshPadEditor();
            };
            grid.AddChild(button);
        }
        var cancel = new Button { Text = AndroidPadText.Cancel, CustomMinimumSize = new Vector2(0, InterfacePixels(44)) };
        cancel.Pressed += CloseKeyChooser;
        layout.AddChild(cancel);
    }

    private void CloseKeyChooser()
    {
        _keyChooser?.QueueFree();
        _keyChooser = null;
    }

    /// <summary>Back while editing: close the key list first, else leave without saving.</summary>
    private void CancelPadEditorStep()
    {
        if (_keyChooser != null) CloseKeyChooser();
        else EndPadEditor(save: false);
    }

    private void EndPadEditor(bool save)
    {
        if (_padEditor == null) return;
        AndroidPadEditor editor = _padEditor;
        _padEditor = null;
        _dragging = false;
        CloseKeyChooser();
        _editorLayer?.QueueFree();
        _editorLayer = null;
        _remapButton = _deleteButton = _growButton = _shrinkButton = null;
        _waits?.SetFrontendModalHold(false);
        RefreshGuiTouch();
        GD.Print($"[android-pad] editor closed save={save} items={editor.Items.Count} default={editor.IsDefault}");
        if (save && _touchOverlay != null)
        {
            UpdateOverlayPrefs(_overlayPrefs with { Layout = editor.Result, VirtualKeys = true, Hidden = false });
            ShowScreenshotNotice(editor.IsDefault ? AndroidPadText.Restored : AndroidPadText.Saved);
        }
        else LayoutTouchOverlay();
    }
}
