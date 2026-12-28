using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using static Sys3TextPlayer;
using Player = Sys3TextPlayer;

/// <summary>
/// Op 0x1d1 where the glyphs are copied to the screen (AGE 3.35E's 0x439c80; docs/engine-re.md, "Text in 3.35E"), which
/// みんな大好き子づくりばんちょう's history draws its messages with: a recorded group drawn from another layout's cursor.
/// </summary>
public class Age335ETextTests
{
    private const int Exit = 0x2, Fill = 0x20, Create = 0xd, Show = 0x6e, EndLine = 0x6f, Define = 0x70, Reset = 0x71,
                      Delay = 0x74, Size = 0x75, Colour = 0x76, EffectColour = 0x77, Mode = 0x78, ResetCursor = 0x79,
                      Cursor = 0x7a, Spacing = 0x8b, ShowRuby = 0x196, RubySize = 0x197, EffectOffset = 0x1a4, Background = 0x1c2,
                      History = 0x1d1;
    private const int Red = 0xff0000, White = 0xffffff, Grey = 0x505050, Window = 0x304050, Scene = 0x607080;
    private const int Width = 80, Height = 30, Row = 2, RowSurface = 22, RowX = 42, RowY = 5;

    // The catalog's table: the game's scripts have no op 0x74, which the tests stop the reveal with.
    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson);

    private static Operand I(long value) => new(0, value);
    private static (int, Operand[]) Op(int op, params long[] values) => (op, values.Select(I).ToArray());
    private static (int, Operand[]) Text(int text) => (Show, [I(Layout), new Operand(2, text)]);

    // A page's text in the first layout, then the history's row, its cursor one pixel right of and two below its corner.
    private static Player Play(int textVersion, string[] texts, (int, Operand[])[] page, params long[] history)
        => new Player().Play(EngineBuilds.Age335E with { AbiId = Table.AbiId }, Table, Width, Height,
        [
            Op(Fill, 0, 0, 0, Width, Height, Ground), Op(Create, 2, Width, Height, 0),
            Op(Fill, 2, 0, 0, Width, Height, Scene), Op(Size, 4), Op(Spacing, 0), Op(Mode, 0), Op(Delay, 0), Op(Colour, Red),
            Op(Define, Layout, 30, 22, LayoutX, LayoutY), Op(ResetCursor, Layout, 0, 0), Op(Reset, Layout),
            Op(Define, Row, 30, 22, RowX, RowY), Op(Background, Row, 2), Op(ResetCursor, Row, 0, 0), Op(Reset, Row),
            .. page,
            Op(Fill, RowSurface, 0, 0, 30, 22, Window), Op(Cursor, Row, 1, 2), Op(Colour, White),
            Op(History, [Row, 0, .. history]), (Exit, []),
        ], texts, textVersion);

    private static int OnScreen(Player played, int x, int y) => played.Screen(RowX + x, RowY + y);

    [Fact]
    public void AGroupIsDrawnFromTheCursorInTheCurrentColourAndCopied()
    {
        Player played = Play(2, ["あ", "い"], [Text(0), Op(EndLine, Layout), Text(1)], 0, 0, 0);
        Assert.Equal((Ground, White, White, Ground),
                     (OnScreen(played, 0, 2), OnScreen(played, 1, 2), OnScreen(played, 4, 5), OnScreen(played, 5, 2)));
        // The second row starts at the layout's own left, where op 0x79 put it.
        Assert.Equal((White, White, Ground), (OnScreen(played, 0, 6), OnScreen(played, 3, 9), OnScreen(played, 4, 6)));
        Assert.Equal(Window, At(played.Graphics, RowSurface, 0, 0));      // the surface keeps the script's picture
    }

    [Fact]
    public void AGroupCanStayInTheLayoutsSurface()
    {
        Player played = Play(2, ["あ"], [Text(0)], 4, 0, 0);
        Assert.Equal((White, Ground), (At(played.Graphics, RowSurface, 1, 2), OnScreen(played, 1, 2)));
    }

    /// <summary>The third text version puts the ground back under the record as a whole, so a glyph's effect stays on the
    /// cell after it, where a page's text, which goes glyph by glyph, loses it.</summary>
    [Fact]
    public void TheGroundComesBackUnderTheWholeRecord()
    {
        Player played = Play(3, ["あ　"], [Op(EffectColour, Grey), Op(EffectOffset, 1, 1), Op(Mode, 1), Text(0)], 0, 0, 0);
        Assert.Equal((White, Grey, Scene), (OnScreen(played, 1, 2), OnScreen(played, 5, 4), OnScreen(played, 7, 4)));
        Assert.Equal(Window, At(played.Graphics, RowSurface, 9, 4));      // past the record's two cells
    }

    [Fact]
    public void ARubyIsCopiedCharacterByCharacterOverItsGround()
    {
        Player played = Play(3, ["ああ", "い"],
            [Op(RubySize, 2), (ShowRuby, [I(Layout), new Operand(2, 0), new Operand(2, 1)])], 0, 0, 0);
        Assert.Equal((White, White), (OnScreen(played, 1, 2), OnScreen(played, 8, 2)));
        int[] ruby = Enumerable.Range(0, 30).Where(x => OnScreen(played, x, 1) == White).ToArray();
        Assert.Equal(2, ruby.Length);
        Assert.Equal(Ground, OnScreen(played, ruby[0] - 1, 1));
    }
}
