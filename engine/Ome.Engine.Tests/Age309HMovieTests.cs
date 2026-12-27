using Ome.Engine.Devices;
using Ome.Engine.Diagnostics;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;

/// <summary>
/// Op 0x1c0 of AGE 3.09H, 幻燐の姫将軍2's opening movie (docs/engine-re.md, "Auto, input and sound in 3.09H"): over the whole
/// screen, ended by its end or a click, and its last picture stays on the screen and in surface 2.
/// </summary>
public class Age309HMovieTests
{
    private const int Exit = 0x2, Fill = 0x20, PlayOnScreen = 0x1c0;
    private const int Red = 0xff0000, Green = 0x008000, Blue = 0x0000ff, White = 0xffffff, Ground = 0x102030, Work = 0x405060;
    private const long Movie = 0xef3, Flags = 0x20006;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS3309");

    private static (int, Operand[]) Op(int op, params long[] values)
        => (op, values.Select(value => new Operand(0, value)).ToArray());

    private static Script Assemble(params (int, Operand[])[] ops)
        => ScriptAssembler.Assemble(Table, "MOVIE", [.. ops, (Exit, [])], []);

    private static MovieRig Rig(string build = "3.09H") => new(pictures: EngineBuilds.Find(build)!.Rules.Gfx.Pictures);

    // A picture of 2 by 2 pixels, which covers the screen in quarters.
    private static RgbaImage Quarters()
        => new(2, 2, [255, 0, 0, 255, 0, 128, 0, 255, 0, 0, 255, 255, 255, 255, 255, 255]);

    private static int At(Graphics graphics, int surface, int x, int y) => Sys3TextPlayer.At(graphics, surface, x, y);

    private static FrameItem Shown(MovieRig rig) => Assert.Single(rig.Graphics.LowerFrame(0).Items);

    private static void Prepare(Graphics graphics)
    {
        graphics.FillPictureRect(0, 0, 0, 800, 600, Ground);
        graphics.FillPictureRect(2, 0, 0, 800, 600, Work);
    }

    [Fact]
    public void AMovieCoversTheScreenAndItsLastPictureStays()
    {
        MovieRig rig = Rig();
        Prepare(rig.Graphics);
        Assert.True(rig.Movies.StartOnScreen(rig.Assets.Resolve(Movie)!, Movie, Flags, out _));
        Assert.Equal([FakeMovieAssets.NameOf(Movie)], rig.Assets.ReadByName);
        rig.ServiceFrame();
        FrameItem before = Shown(rig);                      // no picture yet: the screen as it was
        Assert.Equal((800, 600, 1.0), (before.Width, before.Height, before.Matrix.XX));

        rig.Decoders.Decoders[0].Frame = Quarters();
        rig.ServiceFrame();
        FrameItem during = Shown(rig);
        Assert.Equal((2, 2, 400.0, 300.0), (during.Width, during.Height, during.Matrix.XX, during.Matrix.YY));
        Assert.Equal(Ground, At(rig.Graphics, 0, 0, 0));    // the surface itself waits for the end

        rig.Decoders.Decoders[0].IsCompleted = true;
        rig.ServiceFrame();
        Assert.False(rig.Movies.IsSurfaceActive(2));
        Assert.Equal((Red, Green, Blue, White), (At(rig.Graphics, 0, 0, 0), At(rig.Graphics, 0, 799, 0),
                                                 At(rig.Graphics, 0, 399, 599), At(rig.Graphics, 0, 400, 300)));
        Assert.Equal((Red, Green, White, Work), (At(rig.Graphics, 2, 0, 0), At(rig.Graphics, 2, 1, 0),
                                                 At(rig.Graphics, 2, 1, 1), At(rig.Graphics, 2, 2, 0)));
        Assert.Equal((800, 600), (Shown(rig).Width, Shown(rig).Height));
    }

    /// <summary>The shared profile marks the movie seen where native opens it through the catalog: 冥色の隷姫's and
    /// 峰深き瀬にたゆたう唄's saves mark it, and 空帝戦騎's do not.</summary>
    [Theory]
    [InlineData("3.09H", true)]
    [InlineData("3.21F", true)]
    [InlineData("3.30D", false)]
    [InlineData("3.32I", false)]
    [InlineData("3.37C", false)]
    public void EarlierBuildsOpenTheMovieByItsName(string build, bool byName)
    {
        MovieRig rig = Rig(build);
        Assert.True(rig.Movies.StartOnScreen(rig.Assets.Resolve(Movie)!, Movie, Flags, out _));
        Assert.Equal(byName ? [FakeMovieAssets.NameOf(Movie)] : [], rig.Assets.ReadByName);
    }

    [Fact]
    public void AMovieThatCannotPlayLeavesTheSurfaces()
    {
        MovieRig rig = Rig();
        Prepare(rig.Graphics);
        rig.Decoders.Failure = new InvalidDataException("no movie");
        Assert.False(rig.Movies.StartOnScreen(rig.Assets.Resolve(Movie)!, Movie, Flags, out _));
        Assert.Equal((Ground, Work), (At(rig.Graphics, 0, 0, 0), At(rig.Graphics, 2, 0, 0)));
        Assert.Equal(800, Shown(rig).Width);
    }

    [Theory]
    [InlineData(false)]     // it plays to its end
    [InlineData(true)]      // a click ends it, whatever the script would say
    public void TheScriptWaitsForItsEndOrAClick(bool click)
    {
        MovieRig rig = Rig();
        Script script = Assemble(Op(Fill, 0, 0, 0, 800, 600, Ground), Op(PlayOnScreen, Movie), Op(Fill, 0, 0, 0, 1, 1, White));
        var clock = new FrameClock();
        using var locator = new PageLocatorState("MOVIE", null);
        InputAndWaits waits = HeadlessNativesTests.Waits(locator, clock, graphics: rig.Graphics, movies: rig.Movies);
        var vm = new VirtualMachine(script, Table, waits, build: EngineBuilds.Age309H, graphics: rig.Graphics,
                                    movies: rig.Movies);
        Task engine = Task.Run(() => waits.RunEngine(() => vm.Run()));
        bool shown = false, ended = false;
        var deadline = DateTime.UtcNow + VmRunThread.HangGuard;
        for (int frame = 1; !engine.IsCompleted && DateTime.UtcNow < deadline; frame++)
        {
            clock.Advance(0.016);
            if (!shown && rig.Decoders.Decoders.Count == 1) rig.Decoders.Decoders[0].Frame ??= Quarters();
            rig.Movies.ServiceFrame(frame);
            shown |= waits.RunFrameTurn(null, null, null, 4, out _)?.Items is [{ Width: 2 }];
            if (shown && !ended)
            {
                Assert.True(waits.IsModalMovieWaiting);
                if (click) waits.SignalInput();
                else rig.Decoders.Decoders[0].IsCompleted = true;
                ended = true;
            }
            Thread.Sleep(1);
        }
        Assert.True(engine.Wait(VmRunThread.HangGuard), "the engine thread did not end");
        Assert.True(shown, "no frame showed the movie");
        Assert.Equal("exit", vm.HaltReason);
        Assert.False(waits.IsModalMovieWaiting);
        Assert.Equal((White, Red, Green), (At(rig.Graphics, 0, 0, 0), At(rig.Graphics, 0, 1, 0), At(rig.Graphics, 0, 799, 0)));
        rig.Movies.ServiceFrame(0);
        Assert.True(rig.Decoders.Decoders[0].Disposed);
    }

    [Fact]
    public void TheOpAsksForTheMusicsVolumeAndASkippableMovie()
    {
        var host = new RecordingWaits();
        var vm = new VirtualMachine(Assemble(Op(PlayOnScreen, Movie)), Table, host, build: EngineBuilds.Age309H,
                                    graphics: Rig().Graphics);
        vm.Run();
        Assert.Equal((Movie, 2, Flags), Assert.Single(host.ModalMovies));
        Assert.Equal(AudioMixerCategory.Music, MovieSoundRoute.Resolve(Flags, dependMovieSound: 0));
        Assert.True(MovieFlagBits.IsServiceMovie(Flags));
    }

    [Theory]
    [InlineData(PlayOnScreen, 1)]
    [InlineData(0x17, 2)]
    [InlineData(0x37, 11)]
    public void ABuildThatDrawsObjectsStopsAtTheOpcode(int op, int operands)
    {
        var vm = new VirtualMachine(Assemble(Op(op, new long[operands])), Table, new RecordingWaits(),
                                    build: EngineBuilds.Age424J with { AbiId = Table.AbiId });
        vm.Run();
        Assert.StartsWith("unsupported", vm.HaltReason);
    }
}
