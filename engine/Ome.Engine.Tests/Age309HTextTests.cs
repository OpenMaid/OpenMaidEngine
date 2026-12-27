using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Text;
using Ome.Engine.Vm;
using static Sys3TextPlayer;
using Player = Sys3TextPlayer;

/// <summary>
/// What the text of AGE 3.09H does that 3.37C's (<see cref="Age337CTextTests"/>) does not (docs/engine-re.md, "Text in
/// 3.09H"): the third text version, which puts back what stands behind the text, the surfaces ops 0x1c2 and 0x1c3 name,
/// records without line breaks, op 0x82's own rules, words that never wrap, and numbers without a sign.
/// </summary>
public class Age309HTextTests
{
    private const int Exit = 0x2, Fill = 0x20, Create = 0xd, Show = 0x6e, EndLine = 0x6f, Define = 0x70, Reset = 0x71,
                      Wait = 0x72, Indicator = 0x73, Delay = 0x74, Size = 0x75, Colour = 0x76, EffectColour = 0x77,
                      Mode = 0x78, ResetCursor = 0x79, Redraw = 0x82, Integer = 0x8a, ShowRuby = 0x196, RubySize = 0x197,
                      EffectOffset = 0x1a4, Background = 0x1c2, Target = 0x1c3, Message = 0x1c5;
    private const int Red = 0xff0000, Blue = 0x0000ff, White = 0xffffff, Grey = 0x505050, Window = 0x304050,
                      Scene = 0x607080, Other = 0x203010;
    private const int Width = 40, Height = 30;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3309");

    private static Operand I(long value) => new(0, value);
    private static (int, Operand[]) Op(int op, params long[] values) => (op, values.Select(I).ToArray());
    private static (int, Operand[]) Text(int text) => (Show, [I(Layout), new Operand(2, text)]);
    private static (int, Operand[]) Ruby(int text, int ruby)
        => (ShowRuby, [I(Layout), new Operand(2, text), new Operand(2, ruby)]);

    // The screen in the ground's colour, the layout's surface in its window's, and surface 2, which the text stands on, in
    // the scene's.
    private static readonly (int, Operand[])[] Opening =
    [
        Op(Fill, 0, 0, 0, Width, Height, Ground), Op(Create, 2, Width, Height, 0), Op(Fill, 2, 0, 0, Width, Height, Scene),
        Op(Size, 4), Op(Mode, 0), Op(Delay, 0), Op(Colour, Red), Op(Define, Layout, 30, 22, LayoutX, LayoutY),
        Op(Fill, LayoutSurface, 0, 0, 30, 22, Window), Op(ResetCursor, Layout, 0, 0), Op(Reset, Layout),
    ];

    private static Player Play(Player player, int textVersion, string[] texts, params (int, Operand[])[] ops)
        => player.Play(EngineBuilds.Age309H, Table, Width, Height, [.. Opening, .. ops, (Exit, [])], texts, textVersion);

    private static Player Play(string[] texts, params (int, Operand[])[] ops) => Play(new Player(), 3, texts, ops);

    // ---- what stands behind the text ----

    [Theory]
    [InlineData(2, Grey, Window)]       // the shadow of the glyph before lies in the blank's cell, over the script's picture
    [InlineData(3, Scene, Scene)]       // the cell gets its ground back, and the shadow goes
    public void TheThirdVersionPutsTheGroundBackUnderEachGlyph(int version, int besideTheGlyph, int inTheCell)
    {
        Player played = Play(new Player(), version, ["あ　"], Op(EffectColour, Grey), Op(EffectOffset, 1, 1), Op(Mode, 1),
                             Text(0));
        Assert.Equal((Red, besideTheGlyph, inTheCell),
                     (played.Screen(LayoutX, LayoutY), played.Screen(LayoutX + 4, LayoutY + 2),
                      played.Screen(LayoutX + 6, LayoutY + 2)));
        // The surface has the ground in the two cells alone, 4 by 4 pixels each.
        Assert.Equal((version == 3 ? Scene : Window, Window),
                     (At(played.Graphics, LayoutSurface, 7, 3), At(played.Graphics, LayoutSurface, 8, 3)));
    }

    /// <summary>A layout's text is the engine's own drawing: it records nothing of the layout's surface, so a save says of it
    /// what native's does (docs/engine-re.md, "Saves and settings in 3.37C").</summary>
    [Fact]
    public void ATextLeavesNoMarkOnItsLayoutsSurface()
    {
        Player played = new Player().Play(EngineBuilds.Age309H, Table, Width, Height,
            [Op(Size, 4), Op(Colour, Red), Op(Define, Layout, 30, 22, LayoutX, LayoutY), Op(ResetCursor, Layout, 0, 0),
             Op(Reset, Layout), Text(0), (Exit, [])], ["あ"], 3);
        Assert.Equal(Red, At(played.Graphics, LayoutSurface, 0, 0));
        played.Graphics.State.SnapshotSurfaceRecords();
        byte[] records = played.Graphics.State.CapturePictureRecords();
        int record = LayoutSurface * GfxState.PictureRecordSize;
        Assert.Equal((-1, 0), (BitConverter.ToInt32(records, record), BitConverter.ToInt32(records, record + 8)));
    }

    [Fact]
    public void ASingleByteCharacterGetsHalfACellBack()
    {
        Player played = Play([" "], Text(0));
        Assert.Equal((Scene, Window), (At(played.Graphics, LayoutSurface, 1, 0), At(played.Graphics, LayoutSurface, 2, 0)));
    }

    [Fact]
    public void ARubyGetsItsGroundBackToo()
    {
        Player played = Play(["あい", "　　"], Op(RubySize, 2), Op(ResetCursor, Layout, 0, 6), Op(Reset, Layout), Ruby(0, 1));
        // Two ruby cells of 2 by 2 pixels spread over 8: one at 1, one at 4 or so; the row above them stays the window's.
        int[] row = Enumerable.Range(0, 9).Select(x => At(played.Graphics, LayoutSurface, x, 5)).ToArray();
        Assert.Equal(4, row.Count(pixel => pixel == Scene));
        Assert.All(Enumerable.Range(0, 9), x => Assert.Equal(Window, At(played.Graphics, LayoutSurface, x, 4)));
    }

    [Fact]
    public void AScriptNamesTheSurfaceTheTextStandsOn()
    {
        Player played = Play(["　"], Op(Create, 3, Width, Height, 0), Op(Fill, 3, 0, 0, Width, Height, Other),
                             Op(Fill, 3, LayoutX, LayoutY, 1, 1, Blue), Op(Background, Layout, 3), Text(0));
        // It is read at the place the text has on the screen.
        Assert.Equal((Blue, Other), (At(played.Graphics, LayoutSurface, 0, 0), At(played.Graphics, LayoutSurface, 1, 0)));
    }

    [Fact]
    public void AScriptNamesTheSurfaceTheTextGoesTo()
    {
        Player played = Play(["あ"], Op(Target, Layout, 2), Text(0));
        Assert.Equal((Ground, Red, Scene), (played.Screen(LayoutX, LayoutY), At(played.Graphics, 2, LayoutX, LayoutY),
                                            At(played.Graphics, 2, LayoutX + 4, LayoutY)));
        // Op 0x82 copies there too. A layout object past the ten is left alone.
        played = Play(["あ"], Text(0), Op(Colour, Blue), Op(Target, Layout, 2), Op(Target, 10, 3), Op(Redraw, Layout, 0, 0, 0, 0));
        Assert.Equal((Red, Blue), (played.Screen(LayoutX, LayoutY), At(played.Graphics, 2, LayoutX, LayoutY)));
    }

    [Fact]
    public void TheIndicatorStandsOnThatSurfaceToo()
    {
        // One picture of 2 by 2 pixels, its second column in the key colour.
        var pictures = new List<int[]>();
        int[] Mark(Player player) => [player.Screen(LayoutX + 3, LayoutY + 2), player.Screen(LayoutX + 4, LayoutY + 2)];
        Player played = Play(new Player
        {
            AtWait = (player, _) =>
            {
                pictures.Add(Mark(player));
                player.Turn(17);
                pictures.Add(Mark(player));
            },
        }, 3, [], Op(Create, 12, 2, 2, 0), Op(Fill, 12, 0, 0, 1, 2, Red), Op(Fill, 12, 1, 0, 1, 2, 0x00ff00),
           Op(Indicator, Layout, 3, 2, 12, 0, 0, 2, 2, 1, 16), Op(Wait, Layout));
        Assert.Equal([[Ground, Ground], [Red, Scene]], pictures);
        Assert.Equal([Scene, Scene], Mark(played));     // and the scene comes back, not what the screen had
    }

    // ---- lines ----

    [Fact]
    public void ALineBreakLeavesNoRecordAndARubyKeepsItsTextsMode()
    {
        Player played = Play(["あ", "い", "う"], Op(RubySize, 2), Op(Mode, 1), Ruby(0, 2), Op(EndLine, Layout), Text(1));
        Assert.Equal([("あ", 1), ("う", 1), ("い", 1)],
                     played.Vm.TextHistory.Records.Select(record => (record.Text, record.Style.RenderMode)));
        Assert.True(played.Vm.TextHistory.Records[2].Rect.Top > played.Vm.TextHistory.Records[0].Rect.Top);
    }

    [Theory]
    [InlineData("あいうえおかきく", 7)]     // seven cells of 4 pixels in 30, and the eighth wraps
    [InlineData("あいうえおかき。", 8)]     // but for the characters that end a line
    [InlineData("abcdefghijklmnopqrstu", 21)]
    public void AWordNeverWraps(string text, int inTheFirstRow)
    {
        Player played = Play([text], Text(0));
        Assert.Equal(inTheFirstRow, played.Vm.TextHistory.Records[0].Text.Length);
    }

    // ---- op 0x82 ----

    // Records in red, red, blue and blue with effects in grey, grey, grey and white and modes 1, 1, 0 and 0, drawn again
    // while the current style is white on blue in mode 2.
    private static (string, long, long, int)[] Drawn(int flags)
    {
        var history = new AdvTextHistory { RecordsLineBreaks = false, RubyRecordsKeepMode = true };
        history.DefineLayout(1, 640, 160, 80, 430);
        AdvTextStyle style = AdvTextStyle.Default with
        {
            PrimaryFontSize = 24, TextColor = Red, EffectColor = Grey, RenderMode = 1,
        };
        history.AppendText(1, 0, "a", style);
        history.AppendText(1, 0, "b", style);
        history.AppendText(1, 0, "c", style with { TextColor = Blue, RenderMode = 0 });
        history.AppendText(1, 0, "d", style with { TextColor = Blue, EffectColor = White, RenderMode = 0 });
        AdvTextStyle current = AdvTextStyle.Default with { TextColor = White, EffectColor = Blue, RenderMode = 2 };
        Assert.True(history.TryBuildRedrawBatch(1, 0, flags, Window, Scene, current, out AdvTextRedrawBatch batch,
                                                TextRedrawStyle.RecordChanges));
        return batch.Records.Select(record => (record.Text, record.Style.TextColor, record.Style.EffectColor,
                                               record.Style.RenderMode)).ToArray();
    }

    [Fact]
    public void ARedrawTakesTheEffectsColourFromTheRecords()
        => Assert.Equal([("a", White, Grey, 2), ("b", White, Grey, 2), ("c", White, Grey, 2), ("d", White, White, 2)],
                        Drawn(0));

    [Fact]
    public void ARedrawInGivenColoursFollowsEachChange()
    {
        Assert.Equal([("a", Red, Grey, 1), ("b", Red, Grey, 1), ("c", Blue, Grey, 0), ("d", Blue, White, 0)], Drawn(2));
        // A text recorded in the current style changes nothing, so the given colours hold.
        Player played = Play(["あ"], Text(0), Op(Redraw, Layout, 0, 2, Blue, 0));
        Assert.Equal(Blue, played.Screen(LayoutX, LayoutY));
    }

    [Fact]
    public void ARubyIsDrawnAgainWithTheEffect()
    {
        Player played = Play(["ああ", "い"], Op(RubySize, 2), Op(ResetCursor, Layout, 0, 6), Op(Reset, Layout),
                             Op(EffectColour, Grey), Op(EffectOffset, 1, 0), Op(Mode, 1), Ruby(0, 1),
                             Op(Fill, LayoutSurface, 0, 0, 30, 22, Window), Op(Redraw, Layout, 0, 4, 0, 0));
        AdvTextHistoryRect ruby = played.Vm.TextHistory.Records[1].Rect;
        Assert.Equal((Red, Grey), (At(played.Graphics, LayoutSurface, ruby.Right - 1, ruby.Top),
                                   At(played.Graphics, LayoutSurface, ruby.Right, ruby.Top)));
    }

    // ---- the text of a message ----

    [Theory]
    [InlineData(0, 9, "あい")]          // a wrap or an op 0x6f inside the message leaves nothing in it
    [InlineData(2, 4, "うえおか")]
    [InlineData(2, 3, "．．．")]        // four characters in three: the dots take the place of the last three
    [InlineData(9, 9, "")]              // no such record
    public void AMessagesTextIsReadUpToTheNextOne(int record, int limit, string text)
    {
        Player played = Play(["あ", "い", "うえおか"], Text(0), Op(EndLine, Layout), Text(1), Op(Reset, Layout), Text(2),
                             (Message, [new Operand(5, 0x10), I(Layout), I(record), I(limit)]));
        Assert.Equal(text, played.Vm.GlobalStrings[0x10]);
    }

    [Fact]
    public void ACutInsideACharacterLeavesItsFirstByte()
        // 0x82 of い and 0x81 of the first dot make ａ, and that dot's 0x44 is a D.
        => Assert.Equal("aａD．．", Cp932Text.CutWithDots("aいうえお", 4, Sys4TextEncoding.Replacing));

    // ---- numbers ----

    [Theory]
    [InlineData(-42, 4, 0x10001, "00,.")]       // C's remainders of -42 are -2 and -4: the codes below '0'
    [InlineData(42, 4, 0x10038, "42")]          // no flag asks for a sign
    [InlineData(0, 3, 0x10030, "0")]
    public void ANumberHasNoSign(int value, int width, int flags, string text)
    {
        Player played = Play([], Op(Integer, 0, 2, 0, value, width, flags));
        Assert.Equal(text, Assert.Single(played.SurfaceStrings).Item4);
    }

    [Theory]
    [InlineData(20, 21)]    // a multiple of ten draws a pixel higher, and the field is that wide
    [InlineData(22, 22)]
    [InlineData(9, 9)]
    public void AFieldIsAsWideAsTheFontIsHigh(int size, int height)
    {
        Player played = Play([], Op(Size, size), Op(Integer, 0, 2, 0, 7, 3, 0));
        Assert.Equal(2 + 2 * height, Assert.Single(played.SurfaceStrings).Item2);
    }
}
