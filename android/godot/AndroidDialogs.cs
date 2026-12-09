using Godot;
using Ome.Engine.Model;
using Ome.Engine.Modding;
using Ome.Engine.Natives;
using System.Collections.Concurrent;
using NativeTextEntry = Ome.Engine.Natives.TextEntry;
using static Ome.Android.Hosting.AndroidUiText;

public partial class AndroidMain : IShellDialogs
{
    private readonly ConcurrentQueue<(ShellDialog Request, Action Show)> _dialogRequests = new();
    private Control? _dialog;
    private Action? _cancelDialog;
    private ShellDialog? _nativeDialog;
    private bool _exitHold;

    private void OpenExitConfirmation()
    {
        if (_dialog != null || _exiting) return;
        ClearInputSilently();
        _waits?.SetFrontendModalHold(true);
        _exitHold = true;
        var choices = new List<(string Label, Action Answer)>
        {
            (_vm != null ? T("Resume", "继续游戏") : T("Cancel", "取消"), () => { }),
        };
        if (_vm != null) choices.Add((T("Return to title", "返回标题"), () => _vm?.RequestRootReload()));
        if (_safLibrary != null && _scan == null) choices.Add((T("Game library", "游戏库"), ShowSafLibrary));
        choices.Add((AlternateUiLanguage, SwitchUiLanguage));
        choices.Add((T("Quit", "退出"), () => Finish(0)));
        ShowDialog(T("Game menu", "游戏菜单"),
                   _vm != null ? T("Returning to the title or quitting loses progress since the last save.",
                                   "返回标题或退出后，上次存档之后的进度会丢失。") : "",
                   choices, cancel: () => { }, menu: true);
    }

    void IShellDialogs.ShowDiagnostic(DiagnosticBox box)
        => _dialogRequests.Enqueue((box, () => ShowDialog(box.Message.Caption, box.Message.Text,
                                                           [(T("OK", "确定"), box.Close)], box.Close)));

    void IShellDialogs.ShowScriptError(ScriptErrorBox box)
        => _dialogRequests.Enqueue((box, () =>
        {
            void Abort() => box.Answer(ScriptErrorChoice.Abort);
            ShowDialog(box.Message.Caption, box.Message.Text,
                       [(T("Abort", "中止"), Abort), (T("Retry", "重试"), () => box.Answer(ScriptErrorChoice.Retry)),
                        (T("Ignore", "忽略"), () => box.Answer(ScriptErrorChoice.Ignore))], Abort);
        }));

    void IShellDialogs.ShowSaveNeeds(SaveNeedsBox box)
        => _dialogRequests.Enqueue((box, () => ShowDialog(T("Save needs mods", "存档需要 Mod"),
            MissingSaveMod.Describe(box.Mods),
            [(T("Load", "仍然读取"), () => box.Answer(true)), (T("Cancel", "取消"), () => box.Answer(false))],
            () => box.Answer(false))));

    void IShellDialogs.ShowTextEntry(NativeTextEntry entry)
        => _dialogRequests.Enqueue((entry, () =>
        {
            var edit = new LineEdit
            {
                Text = entry.Request.InitialText,
                MaxLength = entry.Request.MaxCharacters ?? 0,
            };
            void Cancel() => entry.Answer(false, entry.Request.CurrentText);
            ShowDialog(T("Enter a name", "输入名称"), "", [(T("OK", "确定"), () => entry.Answer(true, edit.Text)), (T("Cancel", "取消"), Cancel)],
                       Cancel, edit);
            edit.GrabFocus();
        }));

    private void ServiceDialogs()
    {
        if (_nativeDialog is { IsOpen: false }) CloseDialog();
        while (_dialog == null && _dialogRequests.TryDequeue(out var pending))
        {
            if (!pending.Request.IsOpen) continue;
            ClearInputSilently();
            _nativeDialog = pending.Request;
            pending.Show();
        }
    }

    private void ShowDialog(string title, string message, IReadOnlyList<(string Label, Action Answer)> choices,
                            Action cancel, Control? edit = null, bool menu = false)
    {
        var backdrop = new ColorRect { Color = new Color(0, 0, 0, 0.55f), ZIndex = 50 };
        _dialog = backdrop;
        AddChild(backdrop);
        backdrop.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var center = new CenterContainer();
        backdrop.AddChild(center);
        center.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        var panel = new PanelContainer();
        center.AddChild(panel);
        var layout = new VBoxContainer { CustomMinimumSize = new Vector2(InterfacePixels(menu ? 340 : 420), 0) };
        layout.AddThemeConstantOverride("separation", InterfacePixels(12));
        panel.AddChild(layout);
        AddPageText(layout, title, AndroidUiStyle.Heading);
        if (menu && message.Length != 0) AddPageText(layout, message, AndroidUiStyle.Dim);
        else if (message.Length != 0)
        {
            var scroll = new ScrollContainer
            {
                CustomMinimumSize = new Vector2(0, InterfacePixels(100)),
                HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled,
            };
            layout.AddChild(scroll);
            AddPageText(scroll, message);
        }
        if (edit != null) layout.AddChild(edit);
        BoxContainer buttons = menu ? new VBoxContainer()
            : new HBoxContainer { Alignment = BoxContainer.AlignmentMode.End };
        layout.AddChild(buttons);
        for (int i = 0; i < choices.Count; i++)
        {
            var (label, answer) = choices[i];
            AddPageButton(buttons, label, () => { CloseDialog(); answer(); },
                          i == 0 ? AndroidUiStyle.Primary : menu && i == choices.Count - 1 ? AndroidUiStyle.Danger : "");
        }
        backdrop.Modulate = Colors.Transparent;
        backdrop.CreateTween().TweenProperty(backdrop, "modulate", Colors.White, 0.12);
        _cancelDialog = () => { CloseDialog(); cancel(); };
        RefreshGuiTouch();
    }

    private void CloseDialog()
    {
        _dialog?.Hide();
        _dialog?.QueueFree();
        _dialog = null;
        _cancelDialog = null;
        _nativeDialog = null;
        if (_exitHold) _waits?.SetFrontendModalHold(false);
        _exitHold = false;
        RefreshGuiTouch();
    }
}
