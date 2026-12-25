using Godot;

/// <summary>The virtual pad's look, built on <see cref="AndroidUiStyle"/>'s colours: translucent controls over the
/// game, and the accent for keys held down or functions switched on.</summary>
internal static class AndroidPadStyle
{
    public static readonly Color Surface = AndroidUiStyle.Surface with { A = 0.82f };
    public static readonly Color Held = new("2f4a8a");
    public static readonly Color Outline = AndroidUiStyle.Border with { A = 0.9f };
    public static readonly Color Text = AndroidUiStyle.Text;
    public static readonly Color DimText = AndroidUiStyle.DimText;
    public static readonly Color Accent = AndroidUiStyle.Accent;

    public const string SettingsIcon =
        "<path d='M4 6h9M17 6h3M4 12h3M11 12h9M4 18h11M19 18h1'/>"
        + "<circle cx='15' cy='6' r='2'/><circle cx='9' cy='12' r='2'/><circle cx='17' cy='18' r='2'/>";
    public const string PadIcon =
        "<rect x='2' y='7' width='20' height='11' rx='5.5'/><path d='M7 10.5v4M5 12.5h4'/>"
        + "<circle cx='15.5' cy='11.5' r='1'/><circle cx='18' cy='14' r='1'/>";
    public const string RestoreIcon =
        "<circle cx='5' cy='12' r='1.3'/><circle cx='12' cy='12' r='1.3'/><circle cx='19' cy='12' r='1.3'/>";

    /// <summary>Text centred on <paramref name="center"/>, shrunk to fit <paramref name="maxWidth"/>.</summary>
    public static void DrawCentered(CanvasItem canvas, Font font, string text, Vector2 center, int size, float maxWidth,
                                    Color color)
    {
        if (text.Length == 0 || size < 1) return;
        Vector2 measured = font.GetStringSize(text, HorizontalAlignment.Left, -1, size);
        if (measured.X > maxWidth && measured.X > 0)
        {
            size = Math.Max(6, (int)(size * maxWidth / measured.X));
            measured = font.GetStringSize(text, HorizontalAlignment.Left, -1, size);
        }
        float ascent = font.GetAscent(size), descent = font.GetDescent(size);
        canvas.DrawString(font, new Vector2(center.X - measured.X / 2, center.Y + (ascent - descent) / 2), text,
                          HorizontalAlignment.Left, -1, size, color);
    }
}
