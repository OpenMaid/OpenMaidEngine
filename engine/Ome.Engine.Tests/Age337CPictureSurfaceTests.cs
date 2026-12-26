using Ome.Engine.Diagnostics;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;

/// <summary>
/// What AGE 3.37C's drawing does that 0.87D's (<see cref="Age087DPictureSurfaceTests"/>) does not: clip rectangles and
/// key colours of the scripts' own, pictures with an alpha, blends of 256 levels by its MMX workers, ops 0x14 to 0x16 and
/// 0x32 to 0x35, and transitions on a grid that a click can end (docs/engine-re.md, "AGE 3.37C").
/// </summary>
public class Age337CPictureSurfaceTests
{
    private const int Exit = 0x2, Load = 0xa, Stretch = 0xb, Create = 0xd, Copy = 0x11,
                      Query = 0x13, ReleaseScene = 0x14, SetClip = 0x15, SetKey = 0x16, BlendColour = 0x1e, BlendTwo = 0x1f,
                      Masked = 0x2d, Fill = 0x20, FromBlack = 0x21, Wiped = 0x26, Staggered = 0x28, Scale = 0x32, Grey = 0x33, Add = 0x34,
                      Mosaic = 0x35, Reload = 0xb2, ClearReloads = 0xb3, NumberStyle = 0x13a, Number = 0x13b;
    private const int Key = 0x00ff00, Red = 0xff0000, Blue = 0x0000ff, White = 0xffffff;
    private const int Width = 8, Height = 6;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3288");

    private static Operand I(long value) => new(0, value);
    private static Operand G(int address) => new(3, address);
    private static (int, Operand[]) Op(int op, params long[] values) => (op, values.Select(I).ToArray());

    private static Graphics Screen(ResourceMap? resources = null, FrameClock? clock = null)
        => new(resources ?? HeadlessNativesTests.EmptyResources(), clock ?? new FrameClock(),
               new Sys4LogicalCanvas(Width, Height), pictures: EngineBuilds.Age337C.Rules.Gfx.Pictures);

    private static (VirtualMachine Vm, RecordingWaits Host) Run(Graphics graphics, params (int, Operand[])[] ops)
    {
        Script script = ScriptAssembler.Assemble(Table, "DRAW", ops.Append((Exit, [])).ToList(), []);
        var host = new RecordingWaits();
        var vm = new VirtualMachine(script, Table, host, build: EngineBuilds.Age337C, graphics: graphics);
        vm.Run();
        Assert.Equal("exit", vm.HaltReason);
        return (vm, host);
    }

    private static int At(Graphics graphics, int surface, int x, int y)
    {
        RgbaImage image = graphics.SurfacePixels(surface)!;
        int at = (y * image.Width + x) * 4;
        Assert.Equal(255, image.Pixels[at + 3]);
        return image.Pixels[at] << 16 | image.Pixels[at + 1] << 8 | image.Pixels[at + 2];
    }

    private static int[] Row(Graphics graphics, int surface, int y)
        => Enumerable.Range(0, graphics.SurfacePixels(surface)!.Width).Select(x => At(graphics, surface, x, y)).ToArray();

    // ---- clip rectangles and key colours ----

    [Fact]
    public void TheCopyAndTheFillKeepToTheClipRectangles()
    {
        Graphics graphics = Screen();
        Run(graphics,
            Op(Create, 60, 4, 4, 0), Op(Fill, 60, 0, 0, 4, 4, Red),
            Op(SetClip, 1, 2, 1, 4, 3),
            Op(Fill, 1, 0, 0, Width, Height, Blue),
            Op(Copy, 60, 1, 0, 0, 4, 4, 0, 0, 1));
        Assert.Equal(new int[Width], Row(graphics, 1, 0));
        Assert.Equal([0, 0, Red, Red, Blue, Blue, 0, 0], Row(graphics, 1, 1));
        Assert.Equal(new int[Width], Row(graphics, 1, 4));

        // The source's rectangle moves what it cuts, and a create sets a surface's back to all of it.
        Run(graphics,
            Op(SetClip, 60, 1, 0, 2, 4), Op(Copy, 60, 2, 0, 0, 4, 4, 0, 0, 1),
            Op(Create, 60, 4, 4, 0), Op(Fill, 60, 0, 0, 4, 4, White), Op(Copy, 60, 2, 0, 0, 4, 1, 4, 5, 1));
        Assert.Equal([0, Red, Red, 0, 0, 0, 0, 0], Row(graphics, 2, 0));
        Assert.Equal([0, 0, 0, 0, White, White, White, White], Row(graphics, 2, 5));
    }

    [Fact]
    public void OnTheScreenOnlyTheCopyAndTheFillKeepToItsClipRectangle()
    {
        // In a window native draws the stretched copy and the blends through surface 30, whose rectangle is the screen.
        Graphics graphics = Screen();
        Run(graphics,
            Op(Create, 5, 2, 2, 0), Op(Fill, 5, 0, 0, 2, 2, Red),
            Op(SetClip, 0, 0, 0, 2, 1),
            Op(Fill, 0, 0, 0, Width, Height, Blue),
            Op(Stretch, 5, 0, 0, 0, 2, 2, 4, 2, 2, 2, 1),
            Op(BlendColour, 1, 0, 0, 4, 1, 1, 8, White));
        Assert.Equal([Blue, Blue, 0, 0, 0, 0, 0, 0], Row(graphics, 0, 0));
        Assert.Equal([0, 0, 0, 0, Red, Red, 0, 0], Row(graphics, 0, 2));
        Assert.Equal(0x7f7f7f, At(graphics, 0, 0, 4));
    }

    [Fact]
    public void AStretchedCopyIsCutByWholeQuotients()
    {
        Graphics graphics = Screen();
        var (_, host) = Run(graphics,
            Op(Create, 5, 4, 2, 0),
            Op(Fill, 5, 0, 0, 1, 2, Red), Op(Fill, 5, 1, 0, 1, 2, Blue), Op(Fill, 5, 2, 0, 2, 2, White),
            Op(Stretch, 5, 1, 0, 0, 4, 2, 2, 0, 8, 2, 1),              // twice as wide, 2 past the right edge
            Op(Stretch, 5, 2, 0, 0, 4, 2, -2, 0, 8, 2, 1));            // and 2 past the left one
        Assert.Empty(host.Warnings);
        Assert.Equal([0, 0, Red, Red, Blue, Blue, White, White], Row(graphics, 1, 0));
        Assert.Equal([Blue, Blue, White, White, White, White, 0, 0], Row(graphics, 2, 0));

        (_, host) = Run(graphics,
            Op(Stretch, 5, 1, 0, 0, 4, 2, 6, 0, 3, 2, 1));             // shrunk past an edge: AGE divides by 0
        Assert.Contains("divides by zero", Assert.Single(host.Warnings));
        Assert.Equal([0, 0, Red, Red, Blue, Blue, White, White], Row(graphics, 1, 0));
    }

    [Fact]
    public void ACopyLeavesOutTheColourTheScriptSetAndABlendStillLooksForGreen()
    {
        Graphics graphics = Screen();
        Run(graphics,
            Op(SetKey, 5, Red), Op(Create, 5, 3, 1, 0),                // the slot keeps its colour over a create
            Op(Fill, 5, 0, 0, 1, 1, Red), Op(Fill, 5, 1, 0, 1, 1, Key), Op(Fill, 5, 2, 0, 1, 1, Blue),
            Op(Fill, 1, 0, 0, Width, Height, White),
            Op(Copy, 5, 1, 0, 0, 3, 1, 0, 0, 0),
            Op(BlendTwo, 5, 1, 2, 0, 0, 3, 1, 0, 1, 3, 1, 0));
        Assert.Equal([White, Key, Blue, White, White, White, White, White], Row(graphics, 1, 0));
        Assert.Equal([Red, White, Blue, 0, 0, 0, 0, 0], Row(graphics, 2, 1));
    }

    [Fact]
    public void ASceneReleasesItsFiftySurfacesAtOnce()
    {
        Graphics graphics = Screen();
        Run(graphics, Op(Create, 41, 1, 1, 0), Op(Create, 42, 1, 1, 0), Op(Create, 91, 1, 1, 0), Op(Create, 92, 1, 1, 0),
            Op(ReleaseScene));
        Assert.Equal((true, false, false, true), (graphics.HoldsPictureSurface(41), graphics.HoldsPictureSurface(42),
                                                  graphics.HoldsPictureSurface(91), graphics.HoldsPictureSurface(92)));
    }

    // ---- blends ----

    [Fact]
    public void TheBlendsSumAWholeProductAndRoundItOnce()
    {
        Graphics graphics = Screen();
        Run(graphics,
            Op(Create, 5, 2, 1, 0), Op(Fill, 5, 0, 0, 1, 1, 0x010305), Op(Fill, 5, 1, 0, 1, 1, Key),
            Op(Create, 6, 2, 1, 0), Op(Fill, 6, 0, 0, 2, 1, 0x030507),
            Op(Create, 7, 2, 1, 0),
            Op(BlendTwo, 5, 6, 7, 0, 0, 2, 1, 0, 0, 2, 1, 8));
        Assert.Equal([0x020406, 0x030507], Row(graphics, 7, 0));       // 0.87D's table would give (0, 1, 2) + (1, 2, 3)

        // The colour's part is rounded by itself. A green pixel changes nothing but the blue channel under it, to 0.
        Run(graphics, Op(Fill, 7, 0, 0, 2, 1, 0x123456), Op(BlendColour, 5, 7, 0, 0, 2, 1, 8, 0x030507));
        Assert.Equal([0x000102 + 0x010203, 0x123400], Row(graphics, 7, 0));

        Run(graphics, Op(Fill, 7, 0, 0, 2, 1, 0), Op(Fill, 6, 0, 0, 1, 1, 0xfe8000), Op(Fill, 5, 0, 0, 1, 1, 0x108040),
            Op(Add, 5, 6, 7, 0, 0, 2, 1, 0, 0, 2, 1, 8));
        Assert.Equal([0xffc020, 0x030507], Row(graphics, 7, 0));       // green adds nothing
    }

    [Fact]
    public void ABlendIsCutToTheThreeSurfacesTogether()
    {
        Graphics graphics = Screen();
        var (_, host) = Run(graphics,
            Op(Create, 5, 3, 1, 0), Op(Fill, 5, 0, 0, 1, 1, Red), Op(Fill, 5, 1, 0, 1, 1, Blue),
            Op(Fill, 5, 2, 0, 1, 1, White),
            Op(BlendTwo, 5, 1, 2, 0, 0, 3, 1, -1, 0, 3, 1, 0),         // what the left edge cuts moves the source too
            Op(BlendTwo, 5, 1, 2, 0, 0, 3, 1, 6, 1, 3, 1, 0),
            Op(BlendColour, 5, 2, 0, 0, 9, 9, 0, 0));                  // as wide as the destination: reads past 5's end
        Assert.Equal([Blue, White, 0, 0, 0, 0, 0, 0], Row(graphics, 2, 0));
        Assert.Equal([0, 0, 0, 0, 0, 0, Red, Blue], Row(graphics, 2, 1));
        Assert.Contains("past its end", Assert.Single(host.Warnings));
    }

    // ---- pictures with an alpha ----

    [Fact]
    public void AWholeCopyAndABlendGoByAPicturesOwnAlpha()
    {
        var catalog = Sys4AssetCatalog.Parse(SyntheticCatalog.Build(["A.BIN", "CA.AGF"], "S3IC288 "));
        Graphics graphics = Screen(new ResourceMap(catalog, new AlphaPicture()));
        Run(graphics, Op(Load, 1, 50), Op(Fill, 1, 0, 0, Width, Height, Blue),
            Op(Copy, 50, 1, 0, 0, 4, 1, 0, 0, 1),
            Op(Copy, 50, 1, 0, 0, 4, 1, 0, 1, 0),                      // but not where the key colour is asked for
            Op(Copy, 50, 1, 0, 0, 4, 1, 6, 2, 1),
            Op(BlendTwo, 50, 1, 2, 0, 0, 4, 1, 0, 3, 4, 1, 8));
        // Alpha 255, 128, 0 and 255 over blue; green is a colour like the rest there.
        Assert.Equal([Red, 0x7f007f, Blue, Key], Row(graphics, 1, 0)[..4]);
        Assert.Equal([Red, Red, Red, Blue], Row(graphics, 1, 1)[..4]);
        Assert.Equal([Red, 0x7f007f], Row(graphics, 1, 2)[6..]);
        // Half the level leaves alphas of 127, 64, 0 and 127.
        Assert.Equal([0x7e0080, 0x3f00bf, Blue, 0x007e80], Row(graphics, 2, 3)[..4]);

        // The alpha is the picture's: it goes when the slot gets another surface.
        Run(graphics, Op(Create, 50, 4, 1, 0), Op(Fill, 50, 0, 0, 4, 1, White), Op(Copy, 50, 1, 0, 0, 4, 1, 0, 0, 1));
        Assert.Equal([White, White, White, White], Row(graphics, 1, 0)[..4]);
    }

    private sealed class AlphaPicture : IAssetStore
    {
        private static readonly byte[] Picture = PngWriter.Write(new RgbaImage(4, 1,
            [255, 0, 0, 255, 255, 0, 0, 128, 255, 0, 0, 0, 0, 255, 0, 255]));

        public Stream Open(AssetEntry entry) => new MemoryStream(Picture);
        public byte[] ReadAll(AssetEntry entry) => Picture;
        public (byte[] Bytes, bool Png) ReadImage(AssetEntry entry) => (Picture, true);
    }

    /// <summary>Op 0x2d: an <c>.ACI</c> mask of the first surface's size draws it over the second, read at the first
    /// rectangle's place.</summary>
    [Fact]
    public void AMaskInAFileOfItsOwnDrawsOneSurfaceOverAnother()
    {
        const int MaskId = 1, NoMask = 0;
        var catalog = Sys4AssetCatalog.Parse(SyntheticCatalog.Build(["A.BIN", "SO.ACI"], "S3IC288 "));
        Graphics graphics = Screen(new ResourceMap(catalog, new Mask(4, 2, [255, 128, 0, 64, 0, 0, 255, 255])));
        var (_, host) = Run(graphics,
            Op(Create, 54, 4, 2, 0), Op(Fill, 54, 0, 0, 4, 2, Red), Op(Fill, 1, 0, 0, Width, Height, Blue),
            Op(Masked, MaskId, 54, 1, 1, 0, 0, 4, 2, 2, 1, 4, 2),
            Op(Masked, MaskId, 54, 1, 2, 2, 1, 2, 1, 0, 0, 2, 1));    // its lower right corner
        Assert.Empty(host.Warnings);
        Assert.Equal([Blue, Blue, Red, 0x7f007f, Blue, 0x3f00bf, Blue, Blue], Row(graphics, 1, 1));
        Assert.Equal([Blue, Blue, Blue, Blue, Red, Red, Blue, Blue], Row(graphics, 1, 2));
        Assert.Equal([Red, Red, 0, 0], Row(graphics, 2, 0)[..4]);

        (_, host) = Run(graphics,
            Op(Create, 54, 4, 3, 0), Op(Masked, MaskId, 54, 1, 1, 0, 0, 4, 2, 2, 1, 4, 2),
            Op(Masked, NoMask, 54, 1, 1, 0, 0, 4, 2, 2, 1, 4, 2));
        Assert.Equal(2, host.Warnings.Count);
        Assert.Contains("ファイルの縦または横のサイズが不正です X = 4 X2 = 4 Y = 2 Y2 = 3", host.Warnings[0]);
        Assert.Contains("関数：ComEfCA エラー：不正なファイルです", host.Warnings[1]);
    }

    [Fact]
    public void AMaskThatDoesNotOpenShowsItsBox()
    {
        Script script = ScriptAssembler.Assemble(Table, "DRAW", [Op(Masked, 99, 1, 1, 1, 0, 0, 4, 2, 2, 1, 4, 2), (Exit, [])], []);
        var catalog = Sys4AssetCatalog.Parse(SyntheticCatalog.Build(["A.BIN"], "S3IC288 "));
        var vm = new VirtualMachine(script, Table, new RecordingWaits(), build: EngineBuilds.Age337C,
                                    graphics: Screen(new ResourceMap(catalog, new Mask(1, 1, [0]))));
        vm.Run();
        Assert.Equal("script-error: ファイル番号 99 は不正な値です．", vm.HaltReason);
    }

    private sealed class Mask(int width, int height, byte[] alpha) : IAssetStore
    {
        public Stream Open(AssetEntry entry) => new MemoryStream(ReadAll(entry));

        public byte[] ReadAll(AssetEntry entry)
        {
            if (!entry.Name.EndsWith(".ACI", StringComparison.Ordinal)) return new byte[0x40];
            var file = new MemoryStream();
            var write = new BinaryWriter(file);
            write.Write("ACIF"u8);
            foreach (int field in new[] { 2, 0, alpha.Length, width, height, alpha.Length, alpha.Length, alpha.Length })
                write.Write(field);
            write.Write(alpha);
            return file.ToArray();
        }
    }

    // ---- ops 0x32, 0x33 and 0x35 ----

    [Fact]
    public void ARectangleIsCopiedInGreyInAveragesAndInSquares()
    {
        Graphics graphics = Screen();
        var (_, host) = Run(graphics,
            Op(Create, 5, 4, 4, 0),
            Op(Fill, 5, 0, 0, 1, 4, White), Op(Fill, 5, 1, 0, 1, 4, Red), Op(Fill, 5, 2, 0, 1, 4, Key),
            Op(Fill, 5, 3, 0, 1, 4, 0x204080),
            Op(Grey, 5, 1, 0, 0, 4, 1),
            Op(Scale, 5, 2, 0, 0, 4, 4, 0, 0, 2, 2),
            Op(Mosaic, 5, 1, 0, 0, 4, 4, 2, 2, 4, 3, 2));
        Assert.Empty(host.Warnings);
        // The length of the colour over the root of three: 254, 147 and 84. Green is copied.
        Assert.Equal([0xfefefe, 0x939393, Key, 0x545454, 0, 0, 0, 0], Row(graphics, 1, 0));
        Assert.Equal([0xff7f7f, 0x109f40], Row(graphics, 2, 0)[..2]);
        Assert.Equal([0, 0, White, White, Key, Key, 0, 0], Row(graphics, 1, 4));

        (_, host) = Run(graphics,
            Op(Grey, 5, 1, 0, 0, 5, 1), Op(Scale, 5, 5, 0, 0, 2, 2, 0, 0, 4, 4), Op(Scale, 5, 1, 0, 0, 4, 4, 6, 0, 4, 4),
            Op(Mosaic, 5, 1, 0, 0, 4, 4, 0, 0, 4, 4, 0), Op(Mosaic, 9, 1, 0, 0, 4, 4, 0, 0, 4, 4, 2));
        Assert.Equal(["GrtoM ", "GrtoAL", "GrtoAL", "GrtoMZ", "GrtoMZ"],
                     host.Warnings.Select(warning => warning.Substring(warning.IndexOf("Grto", StringComparison.Ordinal), 6)));
    }

    // ---- transitions ----

    [Theory]
    [InlineData(64, 64, 16)]
    [InlineData(65, 4, 256)]
    public void AFadeHasSixteenPicturesOrTwoHundredAndFiftySix(int interval, int apart, int pictures)
    {
        Graphics graphics = Screen();
        Run(graphics, Op(Create, 5, Width, Height, 0), Op(Fill, 5, 0, 0, Width, Height, 0x808080));
        Assert.Equal(apart, graphics.BeginPictureTransition(PictureTransitionKind.ToBlack, 5, 5, 0, interval));
        Assert.Equal((0x808080, 0x808080), (At(graphics, 0, 0, 0), At(graphics, 1, 0, 0)));
        int count = 1;
        for (; graphics.StepPictureTransition(0); count++)
            Assert.Equal(0x80 * (256 - 1 - (count - 1) * (256 / pictures)) >> 8, At(graphics, 0, 0, 0) & 0xff);
        // The rise begins at level 1, so sixteen pictures end at 241 and the last of the fade is put up by itself.
        Assert.Equal((pictures, 0, 0), (count, At(graphics, 0, 0, 0), At(graphics, 1, 0, 0)));

        graphics.BeginPictureTransition(PictureTransitionKind.FromBlack, 5, 5, 0, interval);
        Assert.Equal((0, 0), (At(graphics, 0, 0, 0), At(graphics, 1, 0, 0)));
        graphics.StepPictureTransition(0);
        Assert.Equal(0, At(graphics, 0, 0, 0));                        // one level of 0x80 is less than 1
        for (count = 1; graphics.StepPictureTransition(0); count++) { }
        Assert.Equal((pictures - 1, 0x808080, 0x808080), (count, At(graphics, 0, 0, 0), At(graphics, 1, 0, 0)));
    }

    [Fact]
    public void ATransitionCoversThePartTheSourceDoesAndACrossfadeWantsTwoAlike()
    {
        Graphics graphics = Screen();
        Run(graphics, Op(Fill, 0, 0, 0, Width, Height, Blue), Op(Create, 5, 2, 2, 0), Op(Fill, 5, 0, 0, 2, 2, Red),
            Op(Create, 6, 3, 2, 0), Op(Fill, 6, 0, 0, 3, 2, White));
        graphics.BeginPictureTransition(PictureTransitionKind.ToWhite, 5, 5, 0, 16);
        Assert.Equal([Red, Red, Blue], Row(graphics, 0, 0)[..3]);
        Assert.True(graphics.StepPictureTransition(6));
        Assert.Equal([0xfe6060, 0xfe6060, Blue], Row(graphics, 0, 0)[..3]);
        graphics.CompletePictureTransition();
        Assert.Equal((White, White), (At(graphics, 0, 7, 5), At(graphics, 1, 7, 5)));   // the last picture is the screen's

        // Two sizes: AGE refuses to begin, and its main loop ends on the level the last transition left.
        graphics.BeginPictureTransition(PictureTransitionKind.Crossfade, 5, 6, 0, 16);
        Assert.Equal(White, At(graphics, 0, 0, 0));
        Assert.False(graphics.StepPictureTransition(0));
        Assert.Equal((White, White), (At(graphics, 0, 0, 0), At(graphics, 0, 2, 0)));
    }

    [Theory]
    [InlineData(0, 2, new[] { "RR......", "RRRR....", "RRRRRR..", "RRRRRRRR" })]
    [InlineData(1, 4, new[] { "....RRRR", "RRRRRRRR" })]
    [InlineData(4, 2, new[] { "R...R...", "RR..RR..", "RRR.RRR.", "RRRRRRRR" })]
    [InlineData(5, 4, new[] { ".R.R.R.R", "RRRRRRRR" })]
    [InlineData(8, 2, new[] { "R.......", "RR..R...", "RRR.RR..", "RRRRRRR.", "RRRRRRRR" })]
    [InlineData(9, 2, new[] { ".......R", "...R..RR", "..RR.RRR", ".RRRRRRR", "RRRRRRRR" })]
    public void APictureIsRevealedInStrips(int kind, int perStep, string[] pictures)
    {
        Graphics graphics = Screen();
        Run(graphics, Op(Create, 5, Width, Height, 0), Op(Fill, 5, 0, 0, Width, Height, Red));
        Assert.Null(graphics.BeginPictureStrips(5, perStep, kind));
        Assert.Equal((0, Red), (At(graphics, 0, 0, 0), At(graphics, 1, 0, 0)));
        var seen = new List<string>();
        bool more;
        do
        {
            more = graphics.StepPictureTransition(0);
            seen.Add(string.Concat(Row(graphics, 0, Height - 1).Select(pixel => pixel == Red ? 'R' : '.')));
        } while (more);
        Assert.Equal(pictures, seen);
    }

    [Fact]
    public void AStripRevealIsRefusedWhereTheScreenIsNoMultiple()
    {
        Graphics graphics = Screen();
        var (_, host) = Run(graphics, Op(Create, 5, Width, Height, 0), Op(Fill, 5, 0, 0, Width, Height, Red),
                            Op(Wiped, 5, 10, 3, 0), Op(Wiped, 5, 10, 4, 2), Op(Wiped, 5, 10, 2, 5));
        Assert.Equal(3, host.Warnings.Count);
        Assert.Equal(0, At(graphics, 0, 0, 0));
        Run(graphics, Op(Staggered, 5, 10, 3, 3));                     // six rows in three strips, from below
        Assert.Equal((Red, Red), (At(graphics, 0, 0, 0), At(graphics, 1, 0, 0)));
    }

    [Fact]
    public void TheClockKeepsAGridAndAClickEndsAFineFadeAlone()
    {
        var clock = new FrameClock();
        Graphics graphics = Screen(clock: clock);
        using var locator = new PageLocatorState("DRAW", null);
        InputAndWaits waits = HeadlessNativesTests.Waits(locator, clock, graphics: graphics);
        Run(graphics, Op(Create, 5, Width, Height, 0), Op(Fill, 5, 0, 0, Width, Height, Red));

        // Frames of 30 ms and pictures 20 ms apart: the sixteenth falls due at 320 ms, late steps and all.
        Task fade = Begin(20);
        for (int frame = 0; frame < 10; frame++) Frame(0.030);
        Assert.False(fade.Wait(100));
        Frame(0.030);
        Assert.True(fade.Wait(TimeSpan.FromSeconds(5)));

        // A click takes 2^28 intervals off a fade of single levels, which is more than are left. Sixteen levels times as
        // many are nothing in 32 bits, so there it brings the next picture and no more.
        fade = Begin(160);
        waits.TryPollEffectTriggers(1 << InputBindings.AdvanceAction, effectSkipOnClick: true);
        Assert.True(fade.Wait(TimeSpan.FromSeconds(5)));
        Assert.Equal(Red, At(graphics, 0, 0, 0));
        fade = Begin(20);
        waits.TryPollEffectTriggers(1 << InputBindings.AdvanceAction, effectSkipOnClick: true);
        Assert.False(fade.Wait(100));
        waits.Stop();
        Assert.True(fade.Wait(TimeSpan.FromSeconds(5)));
        Assert.True(graphics.StepPictureTransition(0));
        Assert.Equal(0x100000, At(graphics, 0, 0, 0));                 // the second picture, at level 239

        Task Begin(long interval)
        {
            interval = graphics.BeginPictureTransition(PictureTransitionKind.FromBlack, 5, 5, 0, interval);
            Task run = Task.Run(() => waits.WaitForPictureTransition(interval));
            Assert.True(SpinWait.SpinUntil(() => waits.IsTransitionWaiting, TimeSpan.FromSeconds(5)));
            return run;
        }

        void Frame(double seconds)
        {
            clock.Advance(seconds);
            waits.PulseFrame();
        }
    }

    [Fact]
    public void AFadeWhosePicturesAreAlwaysLateStillShowsThem()
    {
        // At two thousand times the speed an interval of 20 ms is a hundredth of a millisecond, which is less than a
        // picture of this size takes to draw: after the first, the fade never waits for one to fall due.
        FrameClock clock = FrameClock.StartRealTime();
        clock.Speed = 2000;
        var graphics = new Graphics(HeadlessNativesTests.EmptyResources(), clock, new Sys4LogicalCanvas(640, 480),
                                    pictures: EngineBuilds.Age337C.Rules.Gfx.Pictures);
        using var locator = new PageLocatorState("DRAW", null);
        InputAndWaits waits = HeadlessNativesTests.Waits(locator, clock, graphics: graphics);
        Run(graphics, Op(Create, 5, 640, 480, 0), Op(Fill, 5, 0, 0, 640, 480, Red));
        bool halfway = false, over = false;
        using var started = new ManualResetEventSlim(false);
        Task engine = Task.Run(() => waits.RunEngine(() =>
        {
            started.Set();
            while (!Volatile.Read(ref halfway) && !Volatile.Read(ref over))
                waits.WaitForPictureTransition(
                    graphics.BeginPictureTransition(PictureTransitionKind.FromBlack, 5, 5, 0, 20));
        }));
        Assert.True(started.Wait(TimeSpan.FromSeconds(5)));
        var time = System.Diagnostics.Stopwatch.StartNew();
        while (!Volatile.Read(ref halfway) && time.Elapsed < TimeSpan.FromSeconds(5))
            waits.RunFrameTurn(null, null, () =>
            {
                if (At(graphics, 0, 0, 0) is not (0 or Red)) Volatile.Write(ref halfway, true);
            }, 10, out _);
        Volatile.Write(ref over, true);
        Assert.True(engine.Wait(TimeSpan.FromSeconds(10)));
        Assert.True(halfway);
    }

    // ---- ops 0x13a and 0x13b: numbers of pictures ----

    // The ten digits as columns of a pixel, digit n in the colour n + 1, but for the 3 in the key colour.
    private static readonly (int, Operand[])[] Digits =
    [
        Op(Create, 12, 10, 1, 0),
        .. Enumerable.Range(0, 10).Select(n => Op(Fill, 12, n, 0, 1, 1, n == 3 ? Key : n + 1)),
        Op(NumberStyle, 2, 12, 0, 0, 1, 1),
    ];

    [Theory]
    [InlineData(205, 0, new[] { 0, 0, 0, 3, 1, 6, 0, 0 })]
    [InlineData(205, 1, new[] { 0, 1, 1, 3, 1, 6, 0, 0 })]             // padded with zeros
    [InlineData(205, 2, new[] { 0, 0, 3, 1, 6, 0, 0, 0 })]             // in the middle
    [InlineData(205, 4, new[] { 0, 3, 1, 6, 0, 0, 0, 0 })]             // at the left
    [InlineData(0, 0, new[] { 0, 0, 0, 0, 0, 1, 0, 0 })]
    [InlineData(234, 0, new[] { 0, 0, 0, 3, 0, 5, 0, 0 })]             // the 3 is in the key colour
    [InlineData(234, 0x10000, new[] { 0, 0, 0, 3, Key, 5, 0, 0 })]
    public void ANumbersDigitsAreCopiedFromTheStylesPicture(int value, int flags, int[] row)
    {
        Graphics graphics = Screen();
        var (_, host) = Run(graphics, [.. Digits, Op(Number, 2, value, 1, 1, 2, 5, flags)]);
        Assert.Empty(host.Warnings);
        Assert.Equal(row, Row(graphics, 1, 2));
    }

    [Fact]
    public void ANumberInAStyleThatWasNeverSetIsTraced()
    {
        // AGE tells an unset style by its surface, 0, so one whose digits lie on the screen counts as unset too.
        Graphics graphics = Screen();
        var (_, host) = Run(graphics, [.. Digits, Op(NumberStyle, 4, 0, 0, 0, 1, 1),
                                       Op(Number, 3, 1, 1, 0, 0, 1, 0), Op(Number, 4, 1, 1, 0, 0, 1, 0)]);
        Assert.Equal(2, host.Warnings.Count);
        Assert.All(host.Warnings, warning => Assert.Contains("CGNumberの引数が不正です．", warning));
        Assert.Equal(new int[Width], Row(graphics, 1, 0));
    }

    // ---- ops 0xb2 and 0xb3: which pictures a loaded save brings back ----

    [Fact]
    public void ASurfacesReloadFlagLastsUntilTheNextSceneClearsIt()
    {
        Graphics graphics = Screen();
        Run(graphics, Op(Reload, 60, 1), Op(Reload, 61, 1), Op(Create, 60, 4, 4, 0), Op(Reload, 61, 0));
        Assert.Equal([60], Reloaded(graphics));
        // Both tables have it at once: the live one, and the copy op 0x71 makes for a save.
        Assert.Equal((1, 0), (SavedReload(graphics, 60), SavedReload(graphics, 61)));

        Run(graphics, Op(ClearReloads));
        Assert.Empty(Reloaded(graphics));
        Assert.Equal(0, SavedReload(graphics, 60));
    }

    [Fact]
    public void ASurfaceIsMarkedAsDrawnIntoByTheScriptsDrawingAlone()
    {
        Graphics graphics = Screen();
        Run(graphics, Op(Create, 60, 4, 4, 0), Op(FromBlack, 1, 0), Op(Fill, 61, 0, 0, 1, 1, Red));
        // A transition's drawing is the engine's; a fill marks its surface before it finds none there.
        Assert.Equal([60, 61], Drawn(graphics));
        Run(graphics, Op(Copy, 60, 2, 0, 0, 1, 1, 0, 0, 1), Op(BlendTwo, 60, 60, 1, 0, 0, 1, 1, 0, 0, 1, 1, 8));
        Assert.Equal([1, 2, 60, 61], Drawn(graphics));
    }

    private static int[] Drawn(Graphics graphics)
    {
        graphics.State.SnapshotSurfaceRecords();
        byte[] records = graphics.State.CapturePictureRecords();
        return [.. Enumerable.Range(0, 100).Where(slot => BitConverter.ToInt32(records, slot * 12 + 8) == 1)];
    }

    private static int[] Reloaded(Graphics graphics)
        => [.. graphics.State.CapturePersistenceSnapshot().Surfaces.Where(surface => surface.ReloadOnRestore).Select(surface => surface.Slot)];

    private static int SavedReload(Graphics graphics, int slot)
        => BitConverter.ToInt32(graphics.State.CaptureNativeSurfaceRecords(), slot * 20 + 8);
}
