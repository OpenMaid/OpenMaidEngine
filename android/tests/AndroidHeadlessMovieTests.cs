using System.Diagnostics;
using Ome.Engine.Diagnostics;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;

/// <summary>
/// The headless movie regression for the Android shell (bg0): <see cref="Movies.Headless"/> resolves no payload, so op
/// 0x20f's modal movie must return at once and the run must go on to the next opcode instead of parking the engine
/// thread in <see cref="InputAndWaits.PlayModalMovieToSurface"/>.
/// </summary>
public sealed class AndroidHeadlessMovieTests
{
    private const int Surface = 42;

    [Fact]
    public void AHeadlessModalMovieWithNoPayloadReturnsAtOnceAndLeavesTheSurfaceAlone()
    {
        var clock = new FrameClock();
        using var locator = new PageLocatorState("BG0", null);
        var natives = CreateNatives(locator, clock);
        natives.Graphics.CreateSurface(Surface, 320, 240);
        byte[] before = natives.Graphics.SurfacePixels(Surface)!.Pixels.ToArray();

        var elapsed = Stopwatch.StartNew();
        natives.Waits.PlayModalMovieToSurface(0x335f, Surface, 4);
        elapsed.Stop();

        Assert.False(natives.Waits.IsModalMovieWaiting);
        Assert.False(natives.Movies.IsSurfaceActive(Surface));
        Assert.Empty(natives.Movies.SurfaceDiagnostics());
        // No decoder opened, so no frame was published over the surface the script had made.
        Assert.Equal(before, natives.Graphics.SurfacePixels(Surface)!.Pixels);
        Assert.True(elapsed.Elapsed < TimeSpan.FromSeconds(5),
                    $"the headless modal movie parked for {elapsed.Elapsed}");
    }

    [Fact]
    public void AScriptReachesTheOpcodeAfterAHeadlessModalMovie()
    {
        OpcodeTable table = OpcodeTableJson.LoadEmbedded();
        static Operand I(long value) => new(0, value);
        Script script = ScriptAssembler.Assemble(table, "BG0", new List<(int, Operand[])>
        {
            (0x1f8, [I(Surface), I(320), I(240), I(0)]),              // create-texture 42, 320x240
            (0x20f, [I(0x335f), I(Surface), I(4)]),                   // modal movie, a service movie
            (0x55, [new Operand(3, 0x1234), I(0x5678)]),              // set-global: the next opcode ran
            (0x2, []),                                                // end
        }, []);
        var clock = new FrameClock();
        using var locator = new PageLocatorState("BG0", null);
        var natives = CreateNatives(locator, clock);
        var vm = new VirtualMachine(script, table, natives.Waits, graphics: natives.Graphics, movies: natives.Movies);

        var elapsed = Stopwatch.StartNew();
        natives.Waits.RunEngine(() => vm.Run());
        elapsed.Stop();

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(0x5678L, vm.Globals[0x1234]);
        Assert.False(natives.Waits.IsModalMovieWaiting);
        Assert.Empty(natives.Movies.SurfaceDiagnostics());
        Assert.True(elapsed.Elapsed < TimeSpan.FromSeconds(10),
                    $"the script with a headless modal movie ran for {elapsed.Elapsed}");
    }

    private static (Graphics Graphics, Movies Movies, InputAndWaits Waits) CreateNatives(
        PageLocatorState locator, FrameClock clock, Func<Graphics, Movies>? makeMovies = null)
    {
        var graphics = Graphics.Headless();
        var movies = makeMovies?.Invoke(graphics) ?? Movies.Headless(graphics);
        var skip = SkipAndAuto.WithSystemClock();
        var audio = Audio.Silent(skip);
        var waits = new InputAndWaits(skip, audio, new EngineTick(audio), graphics, movies,
            ShellServices.Headless(), TextManager.Headless(graphics, skip), clock, locator,
            synchronizeExplicitPresentation: false);
        return (graphics, movies, waits);
    }
}
