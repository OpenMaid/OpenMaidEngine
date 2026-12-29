using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;

/// <summary>
/// The drawing of a build whose screen is a surface (AGE 0.87D's ops 0xa to 0xf, 0x11 to 0x13, 0x1e to 0x25 and 0x2a;
/// docs/engine-re.md, "ARCGameEngine 0.87D"), each run by a script over a small screen and read back from the surfaces.
/// </summary>
public class Age087DPictureSurfaceTests
{
    private const int Exit = 0x2, Load = 0xa, Stretch = 0xb, Present = 0xc, Create = 0xd, StretchMirrored = 0xe,
                      Release = 0xf, Copy = 0x11, ToVideoMemory = 0x12, Query = 0x13, BlendColour = 0x1e, BlendTwo = 0x1f,
                      Fill = 0x20, FromBlack = 0x21, ToBlack = 0x22, FromWhite = 0x23, ToWhite = 0x24, Crossfade = 0x25,
                      Shake = 0x2a;
    private const int Key = 0x00ff00, Red = 0xff0000, Blue = 0x0000ff, White = 0xffffff;
    private const int Width = 8, Height = 6;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3087");

    private static Operand I(long value) => new(0, value);
    private static Operand G(int address) => new(3, address);
    private static (int, Operand[]) Op(int op, params long[] values) => (op, values.Select(I).ToArray());

    private static Graphics Screen(ResourceMap? resources = null, FrameClock? clock = null)
        => new(resources ?? HeadlessNativesTests.EmptyResources(), clock ?? new FrameClock(),
               new Sys4LogicalCanvas(Width, Height), pictures: EngineBuilds.Age087D.Rules.Gfx.Pictures);

    private static (VirtualMachine Vm, RecordingWaits Host) Run(Graphics graphics, params (int, Operand[])[] ops)
    {
        Script script = ScriptAssembler.Assemble(Table, "DRAW", ops.Append((Exit, [])).ToList(), []);
        var host = new RecordingWaits();
        var vm = new VirtualMachine(script, Table, host, build: EngineBuilds.Age087D, graphics: graphics);
        vm.Run();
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

    [Fact]
    public void TheScreenIsASurfaceFromTheStartAndAFrameShowsIt()
    {
        var clock = new FrameClock();
        Graphics graphics = Screen(clock: clock);
        for (int slot = 0; slot < 3; slot++) Assert.Equal((Width, Height, 0), graphics.QueryPictureSurface(slot));
        Assert.Equal((0, 0, 0), graphics.QueryPictureSurface(3));

        var (vm, host) = Run(graphics,
            Op(Fill, 0, 0, 0, Width, Height, Blue),
            Op(Fill, 1, 0, 0, Width, Height, Red),
            Op(ToVideoMemory, 1));
        Assert.Equal("exit", vm.HaltReason);
        Assert.Empty(host.Warnings);
        var screen = graphics.LowerFrame(clock.NowMs).Items.Single();
        Assert.Equal((0L, Width, Height), (screen.DynamicKey, screen.Pixels!.Width, screen.Pixels.Height));
        Assert.Equal([0, 0, 255, 255], screen.Pixels.Pixels[..4]);

        Run(graphics, Op(Present));   // the back surface, key colour and all
        Assert.Equal(Red, At(graphics, 0, 0, 0));
        Assert.Equal(Red, At(graphics, 1, 0, 0));
        Run(graphics, Op(Fill, 1, 2, 2, 1, 1, Key), Op(Present));
        Assert.Equal(Key, At(graphics, 0, 2, 2));
    }

    [Fact]
    public void ACopyIsCutToBothSurfacesAndLeavesTheKeyColourOutWhenAsked()
    {
        Graphics graphics = Screen();
        Run(graphics,
            Op(Create, 3, 4, 2, 0),
            Op(Fill, 3, 0, 0, 4, 2, Red), Op(Fill, 3, 1, 0, 1, 2, Key),
            Op(Copy, 3, 1, 0, 0, 4, 2, 0, 0, 0),        // the ninth operand 0 leaves the key colour out
            Op(Copy, 3, 1, 0, 0, 4, 2, 0, 2, 1),        // and any other copies it
            Op(Copy, 3, 1, 0, 0, 4, 2, 6, 4, 1),        // cut at the right edge
            Op(Copy, 3, 2, 0, 0, 4, 2, -2, -1, 1),      // cut at the left and top ones
            Op(Copy, 3, 2, 2, 1, 9, 9, 0, 3, 1));       // a source rectangle past its surface is cut too
        Assert.Equal([Red, 0, Red, Red, 0, 0, 0, 0], Row(graphics, 1, 0));
        Assert.Equal([Red, Key, Red, Red, 0, 0, 0, 0], Row(graphics, 1, 3));
        Assert.Equal([0, 0, 0, 0, 0, 0, Red, Key], Row(graphics, 1, 5));
        Assert.Equal([Red, Red, 0, 0, 0, 0, 0, 0], Row(graphics, 2, 0));
        Assert.Equal(0, At(graphics, 2, 0, 1));
        Assert.Equal([Red, Red, 0, 0, 0, 0, 0, 0], Row(graphics, 2, 3));
        Assert.Equal(0, At(graphics, 2, 0, 4));
    }

    [Fact]
    public void ACopyWithinASurfaceReadsWhatItHeldBefore()
    {
        Graphics graphics = Screen();
        Run(graphics,
            Op(Fill, 1, 0, 0, 1, 1, Red), Op(Fill, 1, 1, 0, 1, 1, Blue), Op(Fill, 1, 2, 0, 1, 1, White),
            Op(Copy, 1, 1, 0, 0, 3, 1, 1, 0, 1));
        Assert.Equal([Red, Red, Blue, White, 0, 0, 0, 0], Row(graphics, 1, 0));
    }

    [Fact]
    public void AStretchedCopyScalesMirrorsAndRefusesARectanglePastAnEdge()
    {
        Graphics graphics = Screen();
        var (_, host) = Run(graphics,
            Op(Create, 3, 2, 2, 0),
            Op(Fill, 3, 0, 0, 1, 1, Red), Op(Fill, 3, 1, 0, 1, 1, Blue), Op(Fill, 3, 0, 1, 2, 1, Key),
            Op(Stretch, 3, 1, 0, 0, 2, 2, 0, 0, 4, 4, 1),
            Op(StretchMirrored, 3, 1, 0, 0, 2, 2, 4, 0, 4, 4, 1, 1),      // left to right
            Op(StretchMirrored, 3, 2, 0, 0, 2, 2, 0, 0, 2, 2, 0, 2),      // top to bottom, the key colour left out
            Op(StretchMirrored, 3, 2, 0, 0, 2, 2, 4, 0, 2, 2, 0, 0));     // no mirror
        Assert.Empty(host.Warnings);
        Assert.Equal([Red, Red, Blue, Blue, Blue, Blue, Red, Red], Row(graphics, 1, 1));
        Assert.Equal(Enumerable.Repeat(Key, 8), Row(graphics, 1, 2));
        Assert.Equal([0, 0, 0, 0, Red, Blue, 0, 0], Row(graphics, 2, 0));
        Assert.Equal([Red, Blue, 0, 0, 0, 0, 0, 0], Row(graphics, 2, 1));

        int[] before = Row(graphics, 1, 0);
        (_, host) = Run(graphics,
            Op(Stretch, 3, 1, 0, 0, 3, 2, 0, 0, 4, 4, 1),      // DirectDraw cuts nothing: the source ends at 2
            Op(Stretch, 3, 1, 0, 0, 2, 2, 5, 0, 4, 4, 1),      // and the destination at 8
            Op(Stretch, 3, 1, 0, 0, 2, 2, 0, 0, 0, 4, 1));
        Assert.Equal(3, host.Warnings.Count);
        Assert.Equal(before, Row(graphics, 1, 0));
    }

    // What native AGE 0.87D's own copy took, on Windows 10: a ramp of pixels, stretched along one axis.
    [Theory]
    [InlineData(2, 3, 0, new[] { 0, 0, 1 }, new[] { 0, 1, 1 })]                              // the centre between two pixels
    [InlineData(4, 6, 0, new[] { 0, 0, 1, 2, 2, 3 }, new[] { 0, 1, 1, 2, 3, 3 })]
    [InlineData(4, 2, 0, new[] { 1, 3 }, new[] { 1, 3 })]
    [InlineData(9, 3, 0, new[] { 1, 4, 7 }, new[] { 1, 4, 7 })]
    [InlineData(10, 4, 0, new[] { 1, 4, 6, 9 }, new[] { 1, 4, 6, 9 })]
    [InlineData(160, 90, 0, new[] { 0, 2, 4, 5, 7, 9, 11, 12, 14 }, new[] { 0, 2, 4, 5, 7, 9, 11, 12, 14 })]
    [InlineData(4, 6, 1, new[] { 3, 2, 2, 1, 0, 0 }, new[] { 0, 0, 1, 2, 2, 3 })]            // left to right
    [InlineData(4, 6, 2, new[] { 0, 0, 1, 2, 2, 3 }, new[] { 3, 2, 2, 1, 0, 0 })]            // top to bottom
    [InlineData(5, 3, 1, new[] { 3, 1, 0 }, new[] { 0, 1, 3 })]
    public void AStretchedCopyTakesThePixelsDirectDrawDoes(int from, int to, int mirror, int[] columns, int[] rows)
    {
        var ramp = new RgbaImage(from, from, new byte[4 * from * from]);
        for (int y = 0; y < from; y++)
            for (int x = 0; x < from; x++) PictureSurfaceOps.Fill(ramp, x, y, 1, 1, 0xff0000 | y << 8 | x);
        var copy = new RgbaImage(to, to, new byte[4 * to * to]);
        PictureSurfaceOps.Stretch(ramp, copy, 0, 0, from, from, 0, 0, to, to, opaque: true, (PictureMirror)mirror);
        Assert.Equal(columns, columns.Select((_, x) => (int)copy.Pixels[4 * x + 2]));
        Assert.Equal(rows, rows.Select((_, y) => (int)copy.Pixels[4 * y * to + 1]));
    }

    [Fact]
    public void WorkThatNamesNoSurfaceIsSkippedWithNativesTrace()
    {
        Graphics graphics = Screen();
        var (vm, host) = Run(graphics,
            Op(Copy, 40, 1, 0, 0, 1, 1, 0, 0, 1),
            Op(Copy, 5, 1, 0, 0, 1, 1, 0, 0, 1),
            Op(Copy, 1, 5, 0, 0, 1, 1, 0, 0, 1),
            Op(Fill, 5, 0, 0, 1, 1, Red),
            Op(Create, 40, 4, 4, 0),
            Op(BlendColour, 5, 1, 0, 0, 1, 1, 8, Red),
            Op(BlendTwo, 1, 5, 0, 0, 0, 1, 1, 0, 0, 1, 1, 8),
            Op(BlendColour, 1, 0, 6, 0, 4, 1, 8, Red),         // a blend's rectangle is not cut
            Op(BlendColour, 1, 0, 0, 0, 1, 1, 17, Red));       // a level past 16 draws nothing and says nothing
        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(8, host.Warnings.Count);
        Assert.Contains("不正なsrcsurface", host.Warnings[0]);
        Assert.Contains("コピー元のサーフェイスに画像が読み込まれていません SURFACE=5", host.Warnings[1]);
        Assert.Contains("コピー先のサーフェイスに画像が読み込まれていません SURFACE=5", host.Warnings[2]);
        Assert.All(Row(graphics, 1, 0), pixel => Assert.Equal(0, pixel));
    }

    [Fact]
    public void ASurfaceIsMadeAskedForAndReleased()
    {
        Graphics graphics = Screen();
        var (vm, _) = Run(graphics,
            Op(Create, 3, 5, 4, 1),
            (Query, [I(3), G(0x10), G(0x11), G(0x12)]),
            Op(Release, 3),
            (Query, [I(3), G(0x13), G(0x14), G(0x15)]),
            Op(Create, 4, 5, 4, 1), Op(Create, 4, 0, 4, 1));    // a size it cannot make leaves the slot empty
        Assert.Equal([5L, 4, 0, 0, 0, 0], Enumerable.Range(0x10, 6).Select(address => vm.Globals[address]));
        Assert.False(graphics.HoldsPictureSurface(4));
    }

    /// <summary>The blend table (0x416df0): two levels that make the whole add up to the value, but for the two halves,
    /// which lose an odd value's half.</summary>
    [Fact]
    public void TheBlendLevelsAreSixteenths()
    {
        Assert.Equal((0, 255), (Sixteenths(0, 255), Sixteenths(16, 255)));
        Assert.Equal((15, 240), (Sixteenths(1, 255), Sixteenths(15, 255)));
        Assert.Equal(127, Sixteenths(8, 255));
        for (int level = 0; level <= 16; level++)
            for (int value = 0; value < 256; value++)
                Assert.Equal(level == 8 ? value & ~1 : value,
                             Sixteenths(level, (byte)value) + Sixteenths(16 - level, (byte)value));
    }

    private static int Sixteenths(int level, byte value) => PictureSurfaceOps.Share(level * 16, value);

    [Fact]
    public void ABlendMixesAColourOrASecondSurfaceByItsLevel()
    {
        Graphics graphics = Screen();
        Run(graphics,
            Op(Fill, 1, 0, 0, Width, Height, 0x204060), Op(Fill, 1, 1, 0, 1, 1, Key),
            Op(BlendColour, 1, 0, 0, 0, 2, 1, 4, White));
        // 12/16 of the source and 4/16 of white; the key colour's pixel is copied as it is.
        Assert.Equal([0x18 + 0x3f << 16 | 0x30 + 0x3f << 8 | 0x48 + 0x3f, Key, 0, 0, 0, 0, 0, 0], Row(graphics, 0, 0));

        Run(graphics,
            Op(Fill, 2, 0, 0, Width, Height, Red), Op(Fill, 2, 4, 1, 1, 1, Blue),
            Op(BlendTwo, 1, 2, 0, 0, 0, 2, 1, 3, 1, 2, 1, 12));
        // The first is read at its own place, the second at the destination's; under a key pixel the second shows alone.
        Assert.Equal([0, 0, 0, 0x08 + 0xc0 << 16 | 0x10 << 8 | 0x18, Blue, 0, 0, 0], Row(graphics, 0, 1));
    }

    // ---- transitions ----

    [Theory]
    [InlineData(FromBlack, 0x000000, true)]
    [InlineData(FromWhite, 0xffffff, true)]
    [InlineData(ToBlack, 0x000000, false)]
    [InlineData(ToWhite, 0xffffff, false)]
    public void AFadeGoesThroughFifteenLevelsAndLeavesItsLastPictureInTheBackSurface(int op, int colour, bool fadeIn)
    {
        const int Picture = 0x806040;
        Graphics graphics = Screen();
        Run(graphics, Op(Create, 5, Width, Height, 0), Op(Fill, 5, 0, 0, Width, Height, Picture),
            Op(Create, 32, 2, 2, 0));
        PictureTransitionKind kind = op switch
        {
            FromBlack => PictureTransitionKind.FromBlack, ToBlack => PictureTransitionKind.ToBlack,
            FromWhite => PictureTransitionKind.FromWhite, _ => PictureTransitionKind.ToWhite,
        };
        graphics.BeginPictureTransition(kind, 5, 5, 0, 20);
        Assert.Equal(fadeIn ? colour : Picture, At(graphics, 0, 0, 0));
        var shown = new List<int>();
        bool more;
        do
        {
            more = graphics.StepPictureTransition(0);
            shown.Add(At(graphics, 0, 0, 0));
        } while (more);
        Assert.Equal(16, shown.Count);
        int Mixed(int level) => Enumerable.Range(0, 3).Aggregate(0, (rgb, channel) => rgb << 8
            | Sixteenths(16 - level, (byte)(Picture >> 16 - channel * 8))
            + Sixteenths(level, (byte)(colour >> 16 - channel * 8)));
        Assert.Equal(Enumerable.Range(0, 16).Select(step => Mixed(fadeIn ? 15 - step : step + 1)), shown);
        Assert.Equal(fadeIn ? Picture : colour, shown[^1]);
        Assert.Equal(shown[^1], At(graphics, 1, 0, 0));
        Assert.False(graphics.HoldsPictureSurface(32));    // native's scratch surface, whatever a script kept there

        // The opcode runs the same transition to its end where no clock drives it.
        Run(graphics, Op(Fill, 0, 0, 0, Width, Height, Red), (op, [I(5), I(20)]));
        Assert.Equal(shown[^1], At(graphics, 0, 3, 3));
        Assert.Equal(shown[^1], At(graphics, 1, 3, 3));
    }

    [Fact]
    public void ALateStepTakesWholeLevelsOffAFade()
    {
        Graphics graphics = Screen();
        Run(graphics, Op(Create, 5, Width, Height, 0), Op(Fill, 5, 0, 0, Width, Height, 0x101010),
            Op(Create, 6, Width, Height, 0), Op(Fill, 6, 0, 0, Width, Height, 0x909090));
        graphics.BeginPictureTransition(PictureTransitionKind.Crossfade, 5, 6, 0, 20);
        Assert.Equal(0x101010, At(graphics, 0, 0, 0));
        Assert.True(graphics.StepPictureTransition(3));        // level 1 and three more
        Assert.Equal(0x303030, At(graphics, 0, 0, 0));
        Assert.True(graphics.StepPictureTransition(0));
        Assert.Equal(0x0b0b0b + 0x2d2d2d, At(graphics, 0, 0, 0));
        Assert.False(graphics.StepPictureTransition(100));     // never past the last
        Assert.Equal(0x909090, At(graphics, 0, 0, 0));
        Assert.Equal(0x909090, At(graphics, 1, 0, 0));
        Assert.False(graphics.PictureTransitionRunning);
    }

    [Fact]
    public void AShakeMovesTheScreenOverBlackAndEndsWhereItBegan()
    {
        var graphics = new Graphics(HeadlessNativesTests.EmptyResources(), new FrameClock(), new Sys4LogicalCanvas(40, 40),
                                    pictures: EngineBuilds.Age087D.Rules.Gfx.Pictures);
        graphics.CreatePictureSurface(5, 40, 40);
        graphics.FillPictureRect(5, 0, 0, 40, 40, Red);
        (int X, int Y) Offset()
        {
            int x = 0, y = 0;
            while (x < 40 && Enumerable.Range(0, 40).All(row => At(graphics, 0, x, row) == 0)) x++;
            while (y < 40 && Enumerable.Range(0, 40).All(column => At(graphics, 0, column, y) == 0)) y++;
            return (x, y);
        }

        foreach ((int kind, (int, int)[] offsets) in new[]
                 {
                     (0, new[] { (0, 14), (0, 10), (0, 5), (0, 0) }),
                     (1, new[] { (14, 0), (10, 0), (5, 0), (0, 0) }),
                     (2, new[] { (14, 14), (10, 10), (5, 5), (0, 0) }),
                 })
        {
            graphics.BeginPictureTransition(PictureTransitionKind.ShakeVertical + kind, 5, 5, 3, 20);
            Assert.Equal((0, 0), Offset());
            var seen = new List<(int, int)>();
            bool more;
            do
            {
                more = graphics.StepPictureTransition(0);
                seen.Add(Offset());
            } while (more);
            Assert.Equal(offsets, seen);
            Assert.Equal(Red, At(graphics, 1, 0, 0));
        }

        var (vm, host) = Run(Screen(), Op(Shake, 1, 20, 5, 3));    // no fourth kind
        Assert.Equal("exit", vm.HaltReason);
        Assert.Contains("Typeは0から2の間", Assert.Single(host.Warnings));
    }

    [Fact]
    public void WhileMessagesAreSkippedATransitionPutsItsLastPictureUpAtOnce()
    {
        Graphics graphics = Screen();
        Script script = ScriptAssembler.Assemble(Table, "SKIP",
        [
            Op(Create, 5, Width, Height, 0), Op(Fill, 5, 0, 0, Width, Height, Blue), Op(Create, 32, 2, 2, 0),
            Op(Crossfade, 1, 5, 100), (Exit, []),
        ], []);
        SkipAndAuto skip = SkipAndAuto.WithSystemClock();
        var host = new RecordingWaits();
        var vm = new VirtualMachine(script, Table, host, build: EngineBuilds.Age087D, graphics: graphics, skipAndAuto: skip);
        skip.SetScriptFastForward(true);
        vm.Run();
        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal((Blue, Blue), (At(graphics, 0, 0, 0), At(graphics, 1, 0, 0)));
        Assert.True(graphics.HoldsPictureSurface(32));    // no transition ran, so its scratch surface was not made
    }

    // ---- pictures ----

    [Fact]
    public void APictureIsLoadedAtItsOwnSizeAndNeverIntoTheScreensSurfaces()
    {
        var catalog = Sys4AssetCatalog.Parse(SyntheticCatalog.Build(["A.BIN", "BG.AGF"], "S3IC087 "));
        var resources = new ResourceMap(catalog, new OnePng());
        Graphics graphics = Screen(resources);
        var (vm, host) = Run(graphics, Op(Load, 1, 3), (Query, [I(3), G(0x10), G(0x11), G(0x12)]),
                             Op(Copy, 3, 0, 0, 0, 3, 2, 0, 0, 1));
        Assert.Equal("exit", vm.HaltReason);
        Assert.Empty(host.Diagnostics);
        Assert.Equal((3L, 2L), (vm.Globals[0x10], vm.Globals[0x11]));
        Assert.Equal([Red, Blue, White, 0, 0, 0, 0, 0], Row(graphics, 0, 0));

        foreach (int slot in new[] { 0, 1, 2, 40 })
        {
            (vm, host) = Run(Screen(resources), Op(Load, 1, slot));
            Assert.Contains("BG.AGF", Assert.Single(host.Diagnostics).Text);
        }
    }

    private sealed class OnePng : IAssetStore
    {
        private static readonly byte[] Picture = PngWriter.Write(new RgbaImage(3, 2,
        [
            255, 0, 0, 255, 0, 0, 255, 255, 255, 255, 255, 255,
            255, 0, 0, 255, 0, 0, 255, 255, 255, 255, 255, 255,
        ]));

        public Stream Open(AssetEntry entry) => new MemoryStream(ReadAll(entry));
        public byte[] ReadAll(AssetEntry entry) => Picture;
        public (byte[] Bytes, bool Png) ReadImage(AssetEntry entry) => (Picture, true);
    }

    /// <summary>A build that draws objects has none of these. No SYS4 game's scripts run them, so its opcode table has
    /// none; the build refuses them by itself too, as an opcode without a handler. The shake, op <c>0x2a</c>, is not among
    /// them: a SYS4 build has it for its own surfaces.</summary>
    [Fact]
    public void ABuildWithObjectsHasNoneOfTheOpcodes()
    {
        OpcodeTable sys4 = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4422");
        foreach (int op in new[] { Load, Stretch, Present, Create, StretchMirrored, Release, Copy, ToVideoMemory, Query,
                                   BlendColour, BlendTwo, Fill, FromWhite })
        {
            Assert.False(sys4.TryGetDefinition(op, out _));
            Assert.True(Table.TryGetDefinition(op, out OpcodeDefinition def));
            Script script = ScriptAssembler.Assemble(Table, "SYS4",
                [(op, Enumerable.Range(0, def.Argc).Select(i => op == Query && i > 0 ? G(i) : I(1)).ToArray()), (Exit, [])], []);
            var vm = new VirtualMachine(script, Table, new RecordingWaits(), build: EngineBuilds.Age424J with { AbiId = Table.AbiId });
            vm.Run();
            Assert.StartsWith("unsupported", vm.HaltReason);
        }
    }
}
