using Godot;
using Ome.Engine.Hosting;

/// <summary>
/// Draws the virtual pad: a d-pad that lights the directions held, and round key buttons showing the key cap the
/// games print and what it usually does. In the editor it also outlines every control and marks the selected one.
/// Touches reach the pad through the shell's router, so it ignores the mouse.
/// </summary>
public partial class AndroidPadView : Control
{
    internal IReadOnlyList<AndroidPadItem> Items { get; set; } = [];
    internal Func<AndroidPadKey, bool> IsPressed { get; set; } = static _ => false;
    internal double SafeLeft { get; set; }
    internal double SafeRight { get; set; }
    internal bool Editing { get; set; }
    internal int Selected { get; set; } = -1;

    internal AndroidPadPlacement Place(AndroidPadItem item)
        => AndroidPadLayout.Place(item, Size.X, Size.Y, SafeLeft, SafeRight);

    internal int HitTest(Vector2 point)
        => AndroidPadLayout.HitTest(Items, Size.X, Size.Y, point.X, point.Y, SafeLeft, SafeRight);

    public override void _Draw()
    {
        for (int i = 0; i < Items.Count; i++)
        {
            AndroidPadItem item = Items[i];
            AndroidPadPlacement place = Place(item);
            var center = new Vector2((float)place.CenterX, (float)place.CenterY);
            float r = (float)place.Radius;
            if (item.Kind == AndroidPadItemKind.DPad) DrawDPad(center, r);
            else DrawKey(item.Key, center, r);
            if (!Editing) continue;
            bool selected = i == Selected;
            DrawArc(center, r + 3, 0, Mathf.Tau, 48, selected ? AndroidPadStyle.Accent : new Color(1, 1, 1, 0.5f),
                    selected ? 4 : 1.5f, true);
            if (selected)
                DrawCircle(center + new Vector2(r * 0.72f, -r * 0.72f), Math.Max(6, r * 0.12f), AndroidPadStyle.Accent);
        }
    }

    private void DrawDPad(Vector2 c, float r)
    {
        DrawCircle(c, r, AndroidPadStyle.Surface);
        DrawArc(c, r - 1, 0, Mathf.Tau, 64, AndroidPadStyle.Outline, 1.5f, true);
        DrawCircle(c, r * 0.2f, new Color(1, 1, 1, 0.08f));
        (AndroidPadKey Key, float Angle)[] arms =
            [(AndroidPadKey.Right, 0), (AndroidPadKey.Down, Mathf.Pi / 2), (AndroidPadKey.Left, Mathf.Pi), (AndroidPadKey.Up, -Mathf.Pi / 2)];
        foreach (var (key, angle) in arms)
        {
            bool held = IsPressed(key);
            if (held)
            {
                var wedge = new List<Vector2> { c + Vector2.FromAngle(angle - 0.62f) * r * 0.28f };
                for (int s = 0; s <= 12; s++) wedge.Add(c + Vector2.FromAngle(angle - 0.62f + s * 1.24f / 12) * (r - 3));
                wedge.Add(c + Vector2.FromAngle(angle + 0.62f) * r * 0.28f);
                DrawColoredPolygon([.. wedge], new Color(AndroidPadStyle.Accent, 0.75f));
            }
            Vector2 dir = Vector2.FromAngle(angle), side = dir.Orthogonal();
            Vector2 tip = c + dir * r * 0.82f, baseCentre = c + dir * r * 0.52f;
            DrawColoredPolygon([tip, baseCentre + side * r * 0.2f, baseCentre - side * r * 0.2f],
                               held ? Colors.White : AndroidPadStyle.Text);
        }
    }

    private void DrawKey(AndroidPadKey key, Vector2 c, float r)
    {
        bool held = IsPressed(key);
        DrawCircle(c, r, held ? AndroidPadStyle.Held : AndroidPadStyle.Surface);
        DrawArc(c, r - 1, 0, Mathf.Tau, 48, held ? AndroidPadStyle.Accent : AndroidPadStyle.Outline, held ? 2.5f : 1.5f, true);
        string caption = AndroidPadText.Caption(key);
        Font font = GetThemeDefaultFont();
        bool twoLines = r >= 24 && caption.Length != 0;
        Color ink = held ? Colors.White : AndroidPadStyle.Text;
        AndroidPadStyle.DrawCentered(this, font, AndroidPadKeys.Cap(key), c - new Vector2(0, twoLines ? r * 0.2f : 0),
                                         (int)(r * (twoLines ? 0.62f : 0.72f)), r * 1.6f, ink);
        if (twoLines)
            AndroidPadStyle.DrawCentered(this, font, caption, c + new Vector2(0, r * 0.42f), (int)(r * 0.34f), r * 1.5f,
                                             held ? Colors.White : AndroidPadStyle.DimText);
    }
}
