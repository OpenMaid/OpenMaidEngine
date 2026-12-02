using System;
using Ome.Engine.Frontend.Shell;
using Godot;

/// <summary>
/// Godot presentation of the port's question before a load of a save its mods marked as needing them, when the
/// running stack lacks some (docs/superpowers/specs/2026-12-02-mod-stages-design.md, §4.3). AGE has no such box: this
/// one is laid out as the port lays out AGE's message boxes (<see cref="ScriptErrorDialog"/>: a white message area
/// with an icon over a COLOR_BTNFACE button strip, in the system message font), with a wider text column, since it
/// lists each mod with its reason. Its two answers are 読み込む and 読み込まない; the second is the default, and what
/// the ✕ and Esc give.
/// <para>The box shows the shell's language (<see cref="ShellSaveNeedsDialog"/>); the drive protocol lists it in
/// Japanese, and its buttons answer to the Japanese and the shown labels.</para>
/// </summary>
public partial class SaveNeedsDialog : Win32Dialog
{
    // The message boxes' layout (ScriptErrorDialog), but for the text's wrap width and the buttons' widths, which
    // follow their labels.
    private const int TextLeft = 62, TextTop = 23, TextWrap = 380, TextRight = 28, TextBottom = 23;
    private const int StripHeight = 40, ButtonTop = 7, ButtonHeight = 23, ButtonMinWidth = 75, ButtonPad = 24;
    private const int ButtonGap = 7, ButtonRight = 15;
    private const int Decline = 1;

    private readonly ShellSaveNeedsDialog _shown;
    private readonly ShellSaveNeedsDialog _japanese;
    private readonly Win32ClassicButton[] _buttons = new Win32ClassicButton[2];
    private bool _completed;

    /// <summary>The answer: true to load the save anyway.</summary>
    public event Action<bool>? Completed;

    public SaveNeedsDialog(ShellSaveNeedsDialog shown, ShellSaveNeedsDialog japanese)
        : this(shown, japanese, Layout(shown)) { }

    private SaveNeedsDialog(ShellSaveNeedsDialog shown, ShellSaveNeedsDialog japanese,
                            (Win32StaticText Text, Vector2I Client, int White, int[] Widths) layout)
        : base(shown.Title, layout.Client, closeEnabled: true)
    {
        _shown = shown;
        _japanese = japanese;
        int width = layout.Client.X;

        Client.AddChild(new ColorRect
        {
            Color = Win32DialogStyle.Window, Size = new Vector2(width, layout.White),
            MouseFilter = Control.MouseFilterEnum.Ignore,
        });
        Client.AddChild(new Win32DialogIcon(Win32DialogIcon.Kind.Asterisk) { Position = new Vector2(21, 23) });
        layout.Text.Position = new Vector2(TextLeft, TextTop);
        Client.AddChild(layout.Text);

        Win32Font font = Win32DialogStyle.MessageFont;
        int right = width - ButtonRight;
        for (int i = _buttons.Length - 1; i >= 0; i--)
        {
            bool load = i != Decline;
            var button = new Win32ClassicButton(shown.Buttons[i], font)
            {
                IsDefault = i == Decline,
                Position = new Vector2(right - layout.Widths[i], layout.White + ButtonTop),
                Size = new Vector2(layout.Widths[i], ButtonHeight),
            };
            button.Pressed += () => Complete(load);
            Client.AddChild(button);
            _buttons[i] = button;
            right -= layout.Widths[i] + ButtonGap;
        }

        WindowInput += OnWindowInput;
    }

    private static (Win32StaticText, Vector2I, int, int[]) Layout(ShellSaveNeedsDialog shown)
    {
        Win32Font font = Win32DialogStyle.MessageFont;
        var message = new Win32StaticText(shown.Text.TrimEnd('\n'), font, TextWrap);
        int textWidth = (int)Mathf.Ceil(message.ContentWidth) + 2;
        int textHeight = message.LineCount * font.LineHeight + 2;
        message.Size = new Vector2(textWidth, textHeight);
        int white = TextTop + Math.Max(textHeight, 32) + TextBottom;

        int[] widths = new int[shown.Buttons.Count];
        int strip = ButtonRight * 2;
        for (int i = 0; i < widths.Length; i++)
        {
            widths[i] = Math.Max(ButtonMinWidth, (int)Mathf.Ceil(font.Width(shown.Buttons[i].Replace("&", ""))) + ButtonPad);
            strip += widths[i] + (i > 0 ? ButtonGap : 0);
        }
        int width = Math.Max(TextLeft + textWidth + TextRight, strip);
        return (message, new Vector2I(width, white + StripHeight), white, widths);
    }

    public void Open(Vector2I client)
    {
        _completed = false;
        Vector2I window = NativeWindowSize(Size - new Vector2I(2, CaptionHeight + 2));
        PopupAtNativeWindow((client - window) / 2);
        _buttons[Decline].GrabFocus();
    }

    // Each label's '&' letter answers at once, and Esc declines. Enter, Space, Tab and the arrows reach the focused
    // button through Godot's focus handling.
    private void OnWindowInput(InputEvent e)
    {
        if (e is not InputEventKey { Pressed: true, Echo: false } key) return;
        if (key.Keycode == Key.Escape)
        {
            Complete(false);
            SetInputAsHandled();
            return;
        }
        for (int i = 0; i < _buttons.Length; i++)
        {
            if (MenuItem.MnemonicOf(_shown.Buttons[i]) is not { } mnemonic
                || (long)key.Keycode != char.ToUpperInvariant(mnemonic))
                continue;
            Complete(i != Decline);
            SetInputAsHandled();
            return;
        }
    }

    protected override void OnCloseButton() => Complete(false);

    /// <summary>The dialog as the drive protocol lists it: in Japanese, whatever the shell shows.</summary>
    public System.Text.Json.Nodes.JsonObject Describe()
    {
        var buttons = new System.Text.Json.Nodes.JsonArray();
        foreach (string text in _japanese.Buttons) buttons.Add((System.Text.Json.Nodes.JsonNode?)text);
        return new System.Text.Json.Nodes.JsonObject
        {
            ["title"] = _japanese.Title, ["text"] = _japanese.Text, ["buttons"] = buttons,
        };
    }

    /// <summary>Press a button by its Japanese or shown label (ampersands, a Japanese label's mnemonic suffix and case
    /// ignored). Returns the Japanese label, or null when none matches.</summary>
    public string? Press(string button)
    {
        string wanted = Normalize(button);
        for (int i = 0; i < _buttons.Length; i++)
        {
            if (Normalize(_japanese.Buttons[i]) != wanted && Normalize(_japanese.Buttons[i].Split('(')[0]) != wanted
                && Normalize(_shown.Buttons[i]) != wanted)
                continue;
            Complete(i != Decline);
            return _japanese.Buttons[i];
        }
        return null;
    }

    private static string Normalize(string text) => text.Replace("&", "").Trim().ToLowerInvariant();

    private void Complete(bool load)
    {
        if (_completed) return;
        _completed = true;
        Hide();
        Completed?.Invoke(load);
    }
}
