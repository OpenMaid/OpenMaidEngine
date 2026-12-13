using Godot;

/// <summary>The look of the app's own interface, in the colors of the desktop options panel.</summary>
internal static class AndroidUiStyle
{
    public const string Primary = "PrimaryButton", Danger = "DangerButton", Card = "GameCard", Pane = "Pane", Segment = "SegmentButton";
    public const string Dim = "DimLabel", Heading = "HeadingLabel", Badge = "BadgeLabel";

    public static readonly Color Text = new("e8ebf2"), DimText = new("a3acbe"), Accent = new("8fb0ff"),
                                 Background = new("12161e"), Surface = new("1c212b"), Raised = new("262d3b"),
                                 Border = new("3a4458"), Warning = new("ffcf70");

    public const string MouseIcon = "<rect x='6' y='3' width='12' height='18' rx='6'/><path d='M12 3v7h6'/>";
    public const string MenuIcon = "<path d='M4 7h16M4 12h16M4 17h16'/>";
    public const string LogIcon = "<circle cx='12' cy='12' r='9'/><path d='M12 7v5l3.5 2'/>";
    public const string AutoIcon = "<path d='M8 5v14l11-7z'/>";
    public const string SkipIcon = "<path d='M5 6l6 6-6 6M13 6l6 6-6 6'/>";
    public const string CameraIcon =
        "<rect x='3' y='7' width='18' height='13' rx='3'/><circle cx='12' cy='13.5' r='3.5'/><path d='M8 7l1.5-3h5l1.5 3'/>";
    public const string LibraryIcon =
        "<rect x='4' y='4' width='6.5' height='6.5' rx='1.5'/><rect x='13.5' y='4' width='6.5' height='6.5' rx='1.5'/>"
        + "<rect x='4' y='13.5' width='6.5' height='6.5' rx='1.5'/><rect x='13.5' y='13.5' width='6.5' height='6.5' rx='1.5'/>";
    public const string HideIcon = "<path d='M9 5l7 7-7 7'/>";
    public const string ShowIcon = "<path d='M15 5l-7 7 7 7'/>";

    private static readonly Dictionary<(string Shape, int Size), Texture2D> Icons = [];

    public static Texture2D Icon(string shape, int size)
    {
        if (Icons.TryGetValue((shape, size), out Texture2D? icon)) return icon;
        using var image = new Image();
        Error error = image.LoadSvgFromString(
            "<svg xmlns='http://www.w3.org/2000/svg' width='24' height='24' viewBox='0 0 24 24' fill='none' "
            + $"stroke='#ffffff' stroke-width='1.8' stroke-linecap='round' stroke-linejoin='round'>{shape}</svg>", size / 24f);
        if (error != Error.Ok) throw new InvalidOperationException($"An interface icon does not load: {error}");
        return Icons[(shape, size)] = ImageTexture.CreateFromImage(image);
    }

    public static StyleBoxFlat Box(Color fill, Color border, int width, int radius, int horizontal = 0, int vertical = 0)
    {
        var box = new StyleBoxFlat
        {
            BgColor = fill, BorderColor = border,
            ContentMarginLeft = horizontal, ContentMarginRight = horizontal,
            ContentMarginTop = vertical, ContentMarginBottom = vertical,
        };
        box.SetBorderWidthAll(width);
        box.SetCornerRadiusAll(radius);
        return box;
    }

    public static Theme Build(Font font, Func<int, int> px)
    {
        var theme = new Theme { DefaultFont = font, DefaultFontSize = px(17) };
        int line = px(1), radius = px(8);

        theme.SetColor("font_color", "Label", Text);
        LabelStyle(Dim, DimText, 14);
        LabelStyle(Heading, Text, 24);
        LabelStyle(Badge, Accent, 14);

        ButtonStyle("Button", Raised, Border, Text);
        Variation(Primary, new Color("3d5fb8"), new Color("5b7fdc"), Colors.White);
        Variation(Danger, new Color("3a2229"), new Color("7a3b48"), new Color("ffb3bd"));
        Variation(Card, Surface, Border, Text);
        Variation(Segment, Raised, Border, Text);
        theme.SetFontSize("font_size", Segment, px(15));
        foreach (string state in new[] { "normal", "hover", "disabled" })
            ((StyleBoxFlat)theme.GetStylebox(state, Segment)).SetContentMarginAll(px(6));
        foreach (string state in new[] { "pressed", "hover_pressed" })
        {
            theme.SetStylebox(state, Card, Box(new Color("26345c"), Accent, px(2), radius));
            theme.SetStylebox(state, Segment, Box(new Color("26345c"), Accent, line, radius, px(6), px(6)));
        }

        var panel = Box(Surface, Border, line, px(14), px(24), px(20));
        panel.ShadowColor = new Color(0, 0, 0, 0.45f);
        panel.ShadowSize = px(16);
        theme.SetStylebox("panel", "PanelContainer", panel);
        theme.SetTypeVariation(Pane, "PanelContainer");
        theme.SetStylebox("panel", Pane, Box(Surface, Border, line, px(12), px(16), px(14)));

        theme.SetStylebox("normal", "LineEdit", Box(Background, Border, line, radius, px(12), px(10)));
        theme.SetStylebox("focus", "LineEdit", Box(Colors.Transparent, Accent, px(2), radius));
        theme.SetColor("font_color", "LineEdit", Text);
        theme.SetStylebox("background", "ProgressBar", Box(Background, Border, line, px(6)));
        theme.SetStylebox("fill", "ProgressBar", Box(new Color("5b7fdc"), Colors.Transparent, 0, px(6)));
        theme.SetFontSize("font_size", "ProgressBar", px(13));
        theme.SetStylebox("scroll", "VScrollBar", Box(Colors.Transparent, Colors.Transparent, 0, px(3), px(3)));
        foreach (string state in new[] { "grabber", "grabber_highlight", "grabber_pressed" })
            theme.SetStylebox(state, "VScrollBar", Box(Border, Border, 0, px(3), px(3)));
        theme.SetConstant("separation", "VBoxContainer", px(8));
        theme.SetConstant("separation", "HBoxContainer", px(10));
        return theme;

        void LabelStyle(string name, Color color, int size)
        {
            theme.SetTypeVariation(name, "Label");
            theme.SetColor("font_color", name, color);
            theme.SetFontSize("font_size", name, px(size));
        }

        void Variation(string name, Color fill, Color border, Color text)
        {
            theme.SetTypeVariation(name, "Button");
            ButtonStyle(name, fill, border, text);
        }

        void ButtonStyle(string name, Color fill, Color border, Color text)
        {
            StyleBoxFlat Style(Color color) => Box(color, border, line, radius, px(16), px(8));
            theme.SetStylebox("normal", name, Style(fill));
            theme.SetStylebox("hover", name, Style(fill.Lightened(0.06f)));
            theme.SetStylebox("pressed", name, Style(fill.Darkened(0.25f)));
            theme.SetStylebox("hover_pressed", name, Style(fill.Darkened(0.25f)));
            theme.SetStylebox("disabled", name, Box(fill with { A = 0.4f }, border with { A = 0.4f }, line, radius, px(16), px(8)));
            theme.SetStylebox("focus", name, Box(Colors.Transparent, Accent, px(2), radius));
            foreach (string state in new[] { "font_color", "font_hover_color", "font_pressed_color",
                                             "font_hover_pressed_color", "font_focus_color" })
                theme.SetColor(state, name, text);
            theme.SetColor("font_disabled_color", name, DimText with { A = 0.5f });
        }
    }
}
