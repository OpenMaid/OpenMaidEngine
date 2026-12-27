using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;

/// <summary>Op 0x31, the part of the screen the picture transitions work in (AGE 3.32I's 0x413490, docs/engine-re.md, "AGE
/// 3.32I"), and what a return to the root script leaves of it.</summary>
public class PictureTransitionAreaTests
{
    private const int Exit = 0x2, Create = 0xd, Fill = 0x20, FromBlack = 0x21, ToWhite = 0x24, Crossfade = 0x25, Wiped = 0x26,
                      Striped = 0x27, Shake = 0x2a, SetArea = 0x31;
    private const int Red = 0xff0000, Blue = 0x0000ff, White = 0xffffff, Green = 0x008000;
    private const int Width = 8, Height = 6;

    // The catalog's table: the game's scripts have some of the transitions alone.
    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson);
    private static readonly EngineBuild Build = EngineBuilds.Age332I with { AbiId = Table.AbiId };

    private static (int, Operand[]) Op(int op, params long[] values)
        => (op, values.Select(value => new Operand(0, value)).ToArray());

    private static Graphics Screen(params (int, Operand[])[] ops)
    {
        var graphics = new Graphics(HeadlessNativesTests.EmptyResources(), new FrameClock(), new Sys4LogicalCanvas(Width, Height),
                                    pictures: EngineBuilds.Age332I.Rules.Gfx.Pictures);
        // Surface 5 has a white part at (2, 1), the place of the area below. Surface 6 is red.
        Run(graphics, [Op(Fill, 0, 0, 0, Width, Height, Blue), Op(Fill, 1, 0, 0, Width, Height, Blue), Op(Create, 5, Width, Height, 0),
                       Op(Fill, 5, 0, 0, Width, Height, Green), Op(Fill, 5, 2, 1, Width, Height, White),
                       Op(Create, 6, Width, Height, 0), Op(Fill, 6, 0, 0, Width, Height, Red), .. ops]);
        return graphics;
    }

    private static void Run(Graphics graphics, params (int, Operand[])[] ops)
    {
        Script script = ScriptAssembler.Assemble(Table, "DRAW", ops.Append((Exit, [])).ToList(), []);
        var vm = new VirtualMachine(script, Table, new RecordingWaits(), build: Build, graphics: graphics);
        vm.Run();
        Assert.Equal("exit", vm.HaltReason);
    }

    // A letter per pixel: Blue, Red, White, Green, blacK, or a dot for a blend.
    private static string[] Rows(Graphics graphics, int surface)
    {
        RgbaImage image = graphics.SurfacePixels(surface)!;
        return Enumerable.Range(0, Height).Select(y => string.Concat(Enumerable.Range(0, Width).Select(x =>
        {
            int at = (y * image.Width + x) * 4;
            return (image.Pixels[at] << 16 | image.Pixels[at + 1] << 8 | image.Pixels[at + 2]) switch
            {
                Blue => 'B', Red => 'R', White => 'W', Green => 'G', 0 => 'K', _ => '.',
            };
        }))).ToArray();
    }

    private static readonly string[] RedArea = ["BBBBBBBB", "BBRRRRBB", "BBRRRRBB", "BBBBBBBB", "BBBBBBBB", "BBBBBBBB"];

    [Fact]
    public void ACrossfadeWorksInTheAreaAlone()
    {
        Graphics graphics = Screen(Op(SetArea, 2, 1, 4, 2));
        graphics.BeginPictureTransition(PictureTransitionKind.Crossfade, 5, 6, 0, 20);
        string[] first = ["BBBBBBBB", "BBGGGGBB", "BBGGWWBB", "BBBBBBBB", "BBBBBBBB", "BBBBBBBB"];   // from the corner
        Assert.Equal(first, Rows(graphics, 0));
        Assert.True(graphics.StepPictureTransition(4));
        Assert.Equal("BB....BB", Rows(graphics, 0)[1]);
        Assert.Equal("BBBBBBBB", Rows(graphics, 0)[3]);
        graphics.CompletePictureTransition();
        Assert.Equal(RedArea, Rows(graphics, 0));
        Assert.Equal(RedArea, Rows(graphics, 1));

        // As the shop has it: the whole screen again after the one crossfade.
        Run(graphics, Op(SetArea, 0, 0, Width, Height), Op(Crossfade, 5, 6, 0));
        Assert.All(Rows(graphics, 0), row => Assert.Equal("RRRRRRRR", row));
    }

    [Fact]
    public void AFadeFillsTheAreaAndEndsOnTheSourcesPartAtItsPlace()
    {
        Graphics graphics = Screen(Op(SetArea, 2, 1, 4, 2));
        graphics.BeginPictureTransition(PictureTransitionKind.FromBlack, 5, 5, 0, 20);
        Assert.Equal("BBKKKKBB", Rows(graphics, 0)[1]);
        Assert.Equal("BBBBBBBB", Rows(graphics, 0)[0]);
        graphics.CompletePictureTransition();
        Assert.Equal(["BBBBBBBB", "BBWWWWBB", "BBWWWWBB", "BBBBBBBB"], Rows(graphics, 0)[..4]);
        Assert.Equal("BBWWWWBB", Rows(graphics, 1)[1]);

        Run(graphics, Op(ToWhite, 6, 0));
        Assert.Equal(["BBBBBBBB", "BBWWWWBB"], Rows(graphics, 0)[..2]);

        // A shake ends there too, and leaves its last picture on the screen.
        graphics.BeginPictureTransition(PictureTransitionKind.ShakeVertical, 5, 5, 1, 20);
        Assert.Equal(["BBGGGGBB", "BBGGWWBB"], Rows(graphics, 0)[1..3]);
        Assert.True(graphics.StepPictureTransition(0));       // five rows down, which is past the area
        Assert.Equal(["BBBBBBBB", "BBKKKKBB", "BBKKKKBB", "BBBBBBBB"], Rows(graphics, 0)[..4]);
        Assert.False(graphics.StepPictureTransition(0));      // the last has no offset
        Assert.Equal(["BBGGGGBB", "BBGGWWBB"], Rows(graphics, 0)[1..3]);
        Assert.Equal(["BBWWWWBB", "BBWWWWBB"], Rows(graphics, 1)[1..3]);
    }

    [Theory]
    [InlineData(Wiped, 1, 0, "BBR...BB", 1)]
    [InlineData(Wiped, 1, 1, "BB...RBB", 1)]
    [InlineData(Striped, 2, 0, "BBR.R.BB", 1)]
    [InlineData(Striped, 2, 1, "BB.R.RBB", 1)]
    [InlineData(Wiped, 1, 2, "BBRRRRBB", 1)]
    [InlineData(Wiped, 1, 3, "BBRRRRBB", 3)]     // from below: the area's left edge, 2, and the two rows end at 4
    public void StripsGrowInTheArea(int op, int perStep, int type, string row, int at)
    {
        Graphics graphics = Screen(Op(SetArea, 2, 1, 4, 2));
        Assert.Null(graphics.BeginPictureStrips(6, perStep, type + (op == Striped ? 4 : 0)));
        Assert.Equal(RedArea, Rows(graphics, 1));
        Assert.True(graphics.StepPictureTransition(0));
        string[] rows = Rows(graphics, 0);
        // The last strip is past the area, where the back surface has the screen's blue: nothing shows yet.
        Assert.Equal(at == 3 ? "BBBBBBBB" : row.Replace('.', 'B'), rows[at]);
        graphics.CompletePictureTransition();
        Assert.Equal(RedArea, Rows(graphics, 0));
        Assert.Equal(RedArea, Rows(graphics, 1));
    }

    [Fact]
    public void TheStripsMustDivideTheAreaAndNotTheScreen()
    {
        Graphics graphics = Screen(Op(SetArea, 0, 0, 5, 3));
        Assert.Contains("幅", graphics.BeginPictureStrips(6, 4, 0));      // 8 is a multiple of 4, and 5 is none
        Assert.Null(graphics.BeginPictureStrips(6, 5, 0));
        graphics.CompletePictureTransition();
        Assert.Null(graphics.BeginPictureStrips(6, 3, 2));
    }

    [Fact]
    public void AnAreaOfNoSizeDrawsNothingAndAResetGivesTheScreenBack()
    {
        Graphics graphics = Screen(Op(SetArea, 3, 3, 0, 0), Op(FromBlack, 6, 0), Op(Crossfade, 5, 6, 0),
                                   Op(Shake, 6, 0, 1, 0));
        Assert.All(Rows(graphics, 0), row => Assert.Equal("BBBBBBBB", row));
        graphics.ResetScene();
        Run(graphics, Op(FromBlack, 6, 0));
        Assert.All(Rows(graphics, 0), row => Assert.Equal("RRRRRRRR", row));
    }
}
