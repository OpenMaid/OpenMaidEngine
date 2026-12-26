using Ome.Engine.Model;
using Ome.Engine.Sys4;
using Ome.Engine.Text;

namespace Ome.Engine.Natives;

/// <summary>The rasterizer a build's surface text draws with, and how it asks for a glyph.</summary>
/// <param name="Rasterizer">The gameplay rasterizer, behind its cache.</param>
/// <param name="Policy">What that rasterizer takes.</param>
/// <param name="FontSizes">The build's <c>TextRules.FontSizes</c>.</param>
/// <param name="Face">message:Font: scripts cannot name another.</param>
public sealed record SurfaceTextGlyphs(IGlyphMaskRasterizer Rasterizer, GlyphRasterPolicy Policy, FontSizeRule FontSizes,
                                       string Face);

/// <summary>
/// The text of a build whose text lies in surfaces (<see cref="TextRules.DrawsIntoSurfaces"/>; AGE 0.87D's text object,
/// docs/engine-re.md, "The text of 0.87D"): ten layouts, each with a surface of its own at slot 20 and up, whose text is
/// copied cell by cell over the picture on the screen; the picture that turns at a wait; and the list of choices.
/// Nothing is kept of a text but its pixels and its cells.
/// </summary>
/// <remarks>
/// <para>The object is the engine's, not a scene's: op 0x9's reset leaves the layouts, the style and the choices as they
/// are.</para>
/// <para>Engine thread only. The interpreter runs the waits (<c>VirtualMachine.SurfaceText.cs</c>) and says when a cell or
/// a picture is due.</para>
/// <para>The glyphs are drawn without smoothing. GDI's TextOutA blends a smoothed glyph's edges with the pixels under it,
/// which here are the key colour, so on a Windows that smooths fonts native shows every glyph with a green rim. The
/// systems the game was made for did not smooth them.</para>
/// </remarks>
public sealed class SurfaceText
{
    /// <summary>The text object's layouts, which no opcode tests.</summary>
    public const int LayoutCount = 10;

    /// <summary>The choices op 0x8d can add before op 0x8e shows them.</summary>
    public const int ChoiceLimit = 20;

    /// <summary>A layout's surface is this many slots above its number.</summary>
    public const int FirstLayoutSurface = 20;

    private const int KeyColour = 0x00ff00;
    private const int HighlightColour = 0x0000ff, HighlightLevel = 6 * 16;   // the four bytes at 0x43393c
    private const int ShadowOffset = 2;

    private readonly record struct Cell(int Left, int Top, int Right, int Bottom)
    {
        public int Width => Right - Left;
        public int Height => Bottom - Top;
    }

    private readonly record struct Indicator(int X, int Y, int Surface, int SourceX, int SourceY, int Width, int Height,
                                             int Frames);

    private readonly record struct Choice(string Text, int Target)
    {
        public int Cell { get; init; }
    }

    private sealed class Layout
    {
        public int X, Y, Width, Height;
        public int ResetX = 10, ResetY = 15;
        // The cells drawn since the reset, how many of them are on the screen, and where the next one starts.
        public readonly List<Cell> Cells = [];
        public int Published, NextLeft, NextTop;
        public Indicator? Indicator;
    }

    private readonly Graphics _graphics;
    private readonly SurfaceTextGlyphs? _glyphs;
    private readonly FontSizeRule _fontSizes;
    private readonly Layout[] _layouts = Enumerable.Range(0, LayoutCount).Select(_ => new Layout()).ToArray();
    private readonly List<Choice> _choices = [];
    private int _choiceLayout;
    private int _frame;

    /// <param name="graphics">The graphics native, whose surfaces the text is drawn into.</param>
    /// <param name="glyphs">What draws the text; null for a run that draws none and takes half the size for each
    /// byte's width.</param>
    /// <param name="fontSizes">The build's <c>TextRules.FontSizes</c>, for a run without glyphs.</param>
    public SurfaceText(Graphics graphics, SurfaceTextGlyphs? glyphs, FontSizeRule fontSizes)
    {
        _graphics = graphics ?? throw new ArgumentNullException(nameof(graphics));
        _glyphs = glyphs;
        _fontSizes = glyphs?.FontSizes ?? fontSizes;
    }

    // ---- the style (ops 0x75 to 0x78) ----

    /// <summary>Op 0x75: the font's size.</summary>
    public int FontSize { get; set; } = 24;

    /// <summary>Ops 0x76 and 0x77: 0xRRGGBB of the text and of its shadow.</summary>
    public int TextColour { get; set; } = 0xffffff;

    /// <inheritdoc cref="TextColour"/>
    public int ShadowColour { get; set; }

    /// <summary>Op 0x78: a shadow two pixels right of the text and two below it.</summary>
    public bool Shadow { get; set; } = true;

    // ---- the layouts (ops 0x70, 0x71, 0x79, 0x7a and 0x6f) ----

    /// <summary>Op 0x70 (0x41ba60): where the layout lies on the screen, and a new surface of its size.</summary>
    public void DefineLayout(int slot, int width, int height, int x, int y)
    {
        Layout layout = _layouts[slot];
        (layout.X, layout.Y, layout.Width, layout.Height) = (x, y, width, height);
        _graphics.CreateOwnPictureSurface(FirstLayoutSurface + slot, width, height);
    }

    /// <summary>Op 0x71 (0x41bae0): the layout has no text, and the next cell starts at the reset position. What is on the
    /// screen stays: the script draws its window again.</summary>
    public void ResetLayout(int slot)
    {
        Layout layout = _layouts[slot];
        layout.Cells.Clear();
        layout.Published = 0;
        (layout.NextLeft, layout.NextTop) = (layout.ResetX, layout.ResetY);
        _graphics.FillPictureRect(FirstLayoutSurface + slot, 0, 0, layout.Width, layout.Height, KeyColour);
    }

    /// <summary>Op 0x79: where op 0x71 and each new line start.</summary>
    public void SetResetPosition(int slot, int x, int y) => (_layouts[slot].ResetX, _layouts[slot].ResetY) = (x, y);

    /// <summary>Op 0x7a (0x41c0d0): where the next cell starts.</summary>
    public void SetPosition(int slot, int x, int y) => (_layouts[slot].NextLeft, _layouts[slot].NextTop) = (x, y);

    /// <summary>Op 0x6f (0x41bfd0): the next cell starts a quarter of the size under the last one, at the reset position's
    /// left. It measures from the last cell, so a second line end in a row moves nothing.</summary>
    public void EndLine(int slot)
    {
        Layout layout = _layouts[slot];
        int bottom = layout.Cells.Count > 0 ? layout.Cells[^1].Bottom : layout.ResetY;
        (layout.NextLeft, layout.NextTop) = (layout.ResetX, bottom + FontSize / 4);
    }

    /// <summary>The last run's place in its layout, and the layout's width, for the page map.</summary>
    public (int Left, int Top, int Right, int LayoutWidth) LastRun { get; private set; }

    /// <summary>The layout for the readers of the shown text.</summary>
    public AdvTextLayoutSnapshot Snapshot(int slot)
    {
        Layout layout = _layouts[slot];
        return new AdvTextLayoutSnapshot(slot, layout.Width, layout.Height, layout.X, layout.Y, layout.NextLeft,
                                         layout.NextTop, layout.Width, layout.Height);
    }

    // ---- a run (ops 0x6e and 0x7d) ----

    /// <summary>
    /// A run that is shown cell by cell (0x41bce0): every two bytes of the text are one cell, drawn into the layout's
    /// surface now and shown by <see cref="PublishNextCell"/>. Native goes on past the end of a text three bytes longer than
    /// a multiple of four, into what an earlier text left there; the port ends with the last character. False for an empty
    /// text.
    /// </summary>
    public bool PrepareRun(int slot, string text)
    {
        Layout layout = _layouts[slot];
        layout.Published = layout.Cells.Count;
        (int left, int top) = (layout.NextLeft, layout.NextTop);
        foreach (IReadOnlyList<GlyphRasterRequest> pair in Pairs(Requests(text))) AppendCell(slot, pair);
        if (layout.Published == layout.Cells.Count) return false;
        LastRun = (left, top, layout.NextLeft, layout.Width);
        return true;
    }

    /// <summary>The run's next cell goes to the screen (0x41be00). False once none is left.</summary>
    public bool PublishNextCell(int slot)
    {
        Layout layout = _layouts[slot];
        if (layout.Published >= layout.Cells.Count) return false;
        ShowCell(slot, layout.Cells[layout.Published++]);
        return layout.Published < layout.Cells.Count;
    }

    /// <summary>A run shown at once (0x41bea0): one cell, however long the text is.</summary>
    public void ShowRunAtOnce(int slot, string text)
    {
        Layout layout = _layouts[slot];
        Cell cell = AppendCell(slot, Requests(text));
        layout.Published = layout.Cells.Count;
        LastRun = (cell.Left, cell.Top, cell.Right, layout.Width);
        ShowCell(slot, cell);
    }

    private Cell AppendCell(int slot, IReadOnlyList<GlyphRasterRequest> glyphs)
    {
        Layout layout = _layouts[slot];
        (int width, int height) = Extent(glyphs);
        var cell = new Cell(layout.NextLeft, layout.NextTop, layout.NextLeft + width, layout.NextTop + height);
        layout.Cells.Add(cell);
        layout.NextLeft = cell.Right;   // its top stays
        if (_glyphs != null)
            _graphics.DrawIntoPictureSurface(FirstLayoutSurface + slot, image =>
            {
                if (Shadow) Draw(image, glyphs, cell.Left + ShadowOffset, cell.Top + ShadowOffset, ShadowColour);
                Draw(image, glyphs, cell.Left, cell.Top, TextColour);
            });
        return cell;
    }

    // The key colour's pixels stay out, so the picture on the screen shows between the glyphs.
    private void ShowCell(int slot, Cell cell)
        => CopyCell(FirstLayoutSurface + slot, Graphics.ScreenSurface, cell, _layouts[slot].X, _layouts[slot].Y);

    private void CopyCell(int source, int destination, Cell cell, int offsetX, int offsetY)
        => _graphics.CopyPictureRect(new PictureCopy(source, destination, cell.Left, cell.Top, cell.Width, cell.Height,
                                                     offsetX + cell.Left, offsetY + cell.Top, cell.Width, cell.Height,
                                                     Opaque: false));

    // ---- the glyphs ----

    private IReadOnlyList<GlyphRasterRequest> Requests(string text)
        => ImmediateSurfaceTextRenderer.CreateRequests(
            text, AdvTextStyle.Default with { PrimaryFontSize = FontSize, FontFace = _glyphs?.Face ?? "", Bold = false },
            _glyphs?.Policy ?? GlyphRasterPolicy.PortableUnicode, antialias: false, fontSizes: _fontSizes)
            .Select(request => request with { DrawnByGdi = true }).ToArray();

    private static int Bytes(GlyphRasterRequest glyph) => CharacterCells.HalfCells(glyph) == 1 ? 1 : 2;

    // Two bytes of the text at a time, and whole characters: no text of a game splits one.
    private static IEnumerable<IReadOnlyList<GlyphRasterRequest>> Pairs(IReadOnlyList<GlyphRasterRequest> glyphs)
    {
        var pair = new List<GlyphRasterRequest>(2);
        int bytes = 0;
        foreach (GlyphRasterRequest glyph in glyphs)
        {
            pair.Add(glyph);
            bytes += Bytes(glyph);
            if (bytes < 2) continue;
            yield return pair;
            pair = new List<GlyphRasterRequest>(2);
            bytes = 0;
        }
        if (pair.Count > 0) yield return pair;
    }

    // GetTextExtentPoint32A: the advances' sum by the font's tmHeight.
    private (int Width, int Height) Extent(IReadOnlyList<GlyphRasterRequest> glyphs)
    {
        if (glyphs.Count == 0) return (0, 0);
        if (_glyphs == null)
            return (glyphs.Sum(Bytes) * (Math.Max(0, FontSize) / 2), glyphs[0].PixelHeight);
        int width = 0, height = 0;
        foreach (GlyphRasterRequest glyph in glyphs)
        {
            GlyphMask mask = _glyphs.Rasterizer.Rasterize(glyph);
            width += mask.CellAdvanceX;
            height = Math.Max(height, mask.CellHeight);
        }
        return (width, height);
    }

    private void Draw(RgbaImage image, IReadOnlyList<GlyphRasterRequest> glyphs, int x, int y, int rgb)
    {
        foreach (GlyphRasterRequest glyph in glyphs)
        {
            GlyphMask mask = _glyphs!.Rasterizer.Rasterize(glyph);
            AgeGlyphMaskCompositor.DrawSolid(image, mask, x,
                                             y + AgeGlyphMaskCompositor.CellTopToBaseline(mask, glyph.PixelHeight), rgb);
            x += mask.CellAdvanceX;
        }
    }

    // ---- the picture that turns at a wait (op 0x73) ----

    /// <summary>How long each of its pictures stays: one time for every layout (ctx+0xbae4), the last op 0x73's.</summary>
    public int IndicatorPeriodMs { get; private set; }

    /// <summary>Op 0x73 (0x41c150): the pictures of a layout's wait, side by side in a surface, and their place in the
    /// layout.</summary>
    public void ConfigureIndicator(int slot, int x, int y, int surface, int sourceX, int sourceY, int width, int height,
                                   int frames, int periodMs)
    {
        _layouts[slot].Indicator = new Indicator(x, y, surface, sourceX, sourceY, width, height, frames);
        IndicatorPeriodMs = periodMs;
    }

    /// <summary>A wait begins (0x41c1e0 with -1): the picture under the indicator is kept in the work surface, at the same
    /// place, and the indicator starts from its first picture. False for a layout without one.</summary>
    public bool BeginIndicator(int slot)
    {
        _frame = 0;
        if (_layouts[slot].Indicator is not { } indicator) return false;
        CopyUnderIndicator(slot, indicator, Graphics.ScreenSurface, Graphics.WorkSurface);
        return true;
    }

    /// <summary>The indicator's next picture, over what was kept.</summary>
    public void DrawIndicator(int slot)
    {
        if (_layouts[slot].Indicator is not { } indicator) return;
        int x = _layouts[slot].X + indicator.X, y = _layouts[slot].Y + indicator.Y;
        _graphics.BlendPictures(indicator.Surface, Graphics.WorkSurface, Graphics.ScreenSurface,
                                indicator.SourceX + _frame * indicator.Width, indicator.SourceY, indicator.Width,
                                indicator.Height, x, y, indicator.Width, indicator.Height, level: 0);
        _frame = indicator.Frames > 0 ? (_frame + 1) % indicator.Frames : 0;
    }

    /// <summary>The wait ended (0x41c1e0 with -2): what the indicator covered comes back.</summary>
    public void EndIndicator(int slot)
    {
        if (_layouts[slot].Indicator is { } indicator)
            CopyUnderIndicator(slot, indicator, Graphics.WorkSurface, Graphics.ScreenSurface);
    }

    private void CopyUnderIndicator(int slot, Indicator indicator, int source, int destination)
    {
        int x = _layouts[slot].X + indicator.X, y = _layouts[slot].Y + indicator.Y;
        _graphics.CopyPictureRect(new PictureCopy(source, destination, x, y, indicator.Width, indicator.Height, x, y,
                                                  indicator.Width, indicator.Height, Opaque: true));
    }

    // ---- the choices (ops 0x8d and 0x8e) ----

    /// <summary>The choices added since the last one was taken.</summary>
    public int ChoiceCount => _choices.Count;

    /// <summary>The choice drawn in the highlight's colour, or -1.</summary>
    public int HighlightedChoice { get; private set; } = -1;

    /// <summary>Op 0x8d (0x41c3a0): a choice and the code offset it leads to. False past the twentieth.</summary>
    public bool AddChoice(string text, int target)
    {
        if (_choices.Count >= ChoiceLimit) return false;
        _choices.Add(new Choice(text, target));
        return true;
    }

    /// <summary>
    /// Op 0x8e (0x41c410): each choice on a line of its own in the layout, one size in from the left, under half a line's
    /// space when the layout holds text. The work surface keeps the layout's part of the screen, the choices in it, at
    /// its top left corner: the highlight is drawn from there.
    /// </summary>
    public void ShowChoices(int slot)
    {
        Layout layout = _layouts[slot];
        _graphics.CopyPictureRect(new PictureCopy(Graphics.ScreenSurface, Graphics.WorkSurface, layout.X, layout.Y,
                                                  layout.Width, layout.Height, 0, 0, layout.Width, layout.Height,
                                                  Opaque: true));
        _choiceLayout = slot;
        if (layout.Cells.Count > 0) layout.NextTop += FontSize / 2;
        for (int i = 0; i < _choices.Count; i++)
        {
            layout.NextLeft += FontSize;
            ShowRunAtOnce(slot, _choices[i].Text);
            _choices[i] = _choices[i] with { Cell = layout.Cells.Count - 1 };
            CopyCell(FirstLayoutSurface + slot, Graphics.WorkSurface, layout.Cells[^1], 0, 0);
            EndLine(slot);
        }
    }

    /// <summary>The choice under a point of the screen (0x41c5a0), its edges included, or -1.</summary>
    public int ChoiceAt(int x, int y)
    {
        Layout layout = _layouts[_choiceLayout];
        for (int i = 0; i < _choices.Count; i++)
        {
            Cell cell = ChoiceCell(i);
            if (x >= layout.X + cell.Left && x <= layout.X + cell.Right
                && y >= layout.Y + cell.Top && y <= layout.Y + cell.Bottom) return i;
        }
        return -1;
    }

    /// <summary>The highlight moves to a choice, or to none with -1 (0x41c6a0).</summary>
    public void HighlightChoice(int index)
    {
        if (index == HighlightedChoice) return;
        Layout layout = _layouts[_choiceLayout];
        if (HighlightedChoice >= 0)
            CopyCell(Graphics.WorkSurface, Graphics.ScreenSurface, ChoiceCell(HighlightedChoice), layout.X, layout.Y);
        HighlightedChoice = index;
        if (index < 0) return;
        Cell cell = ChoiceCell(index);
        _graphics.BlendPictureColour(Graphics.WorkSurface, Graphics.ScreenSurface, cell.Left, cell.Top, cell.Width,
                                     cell.Height, layout.X + cell.Left, layout.Y + cell.Top, HighlightLevel,
                                     HighlightColour);
    }

    /// <summary>The player takes a choice (0x41c800): where it leads, and the list is empty again. Null when the number is
    /// no choice's, and the list stays.</summary>
    public int? TakeChoice(int index)
    {
        if ((uint)index >= (uint)_choices.Count) return null;
        int target = _choices[index].Target;
        _choices.Clear();
        HighlightedChoice = -1;
        return target;
    }

    private Cell ChoiceCell(int index) => _layouts[_choiceLayout].Cells[_choices[index].Cell];
}
