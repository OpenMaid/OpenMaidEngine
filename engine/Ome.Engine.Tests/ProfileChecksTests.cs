using System.Text;
using System.Text.RegularExpressions;
using Ome.Engine.Profiles;
using Ome.Engine.Sys4;
using Ome.Launcher.Core;
using Ome.Mods.Launch;

/// <summary>
/// Launcher spec §8.5 (launcher plan §5.9, gate 8): the checks of a profile. The link check's report equals
/// <c>omp check</c>'s for the same profile, run as a process, and no check writes a file. On a synthetic Kamidori
/// install, as gate 6 builds it.
/// </summary>
public sealed class ProfileChecksTests : IDisposable
{
    private const string KamidoriRevision = "S4IC433 ", KamidoriTitle = "神採りアルケミーマイスター";
    private static readonly CheckOptions Options = new(MachineRegistry: (_, _) => null);
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ome-checks-" + Guid.NewGuid().ToString("N"));
    private readonly OmeHome _home;
    private readonly string _install;
    private readonly string _fingerprint;

    public ProfileChecksTests()
    {
        _install = Path.Combine(_root, "install");
        Directory.CreateDirectory(_install);
        File.WriteAllBytes(Path.Combine(_install, "SYS4INI.BIN"), Sys4StartupSettingsTests.BuildCatalog(
            [.. SharedLinkBaseTests.ScriptsTheModulesRun("kamidori"), "GATESIX.BIN"], KamidoriRevision, KamidoriTitle));
        _home = new OmeHome(Path.Combine(_root, "home"), OmeHomeKind.Explicit);
        _fingerprint = Installs.Recognize(_install, GameProfileRegistry.BuiltIn).Fingerprint!;
    }

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
    }

    /// <summary>A Kamidori mod whose one new script runs <paramref name="runs"/>.</summary>
    private void Package(string id, string runs, string target = "native")
    {
        string folder = Path.Combine(_home.ModsDirectory("kamidori"), id);
        string script = "S" + new string(id.Where(char.IsAsciiLetterOrDigit).ToArray()).ToUpperInvariant();
        Directory.CreateDirectory(Path.Combine(folder, "scripts"));
        File.WriteAllText(Path.Combine(folder, "manifest.toml"),
            $"omp = {(target == "native" ? 1 : 3)}\nid = \"{id}\"\nname = \"{id}\"\nversion = \"1.0.0\"\n[scripts]\nnames = [\"{script}\"]\n"
            + $"[game]\nprofile = \"kamidori\"\ntarget = \"{target}\"\n");
        File.WriteAllText(Path.Combine(folder, "scripts", script + ".oms"),
            $"oms 1\nscript \"{script}\"\nuse kamidori.scripts\n\n    run {runs}\n    exit\n");
    }

    /// <summary>Godot ends at its start on a method and a driver that do not go together, so the Graphics check
    /// refuses the start: the profile's choice over the launcher's, on the system asked for.</summary>
    [Fact]
    public void AMethodAndADriverThatDoNotGoTogetherFailTheGraphicsCheck()
    {
        ProfileEntry profile = Profile("graphics", document => document with
        {
            Launcher = document.Launcher with { Rendering = new RenderingChoice(Method: "mobile") },
        });
        CheckOptions windows = Options with { Platform = OmePlatform.Windows };
        ProfileCheck passed = ProfileChecks.Run(profile, windows)[ProfileCheckKind.Graphics];
        Assert.Equal((CheckStatus.Passed, "the rendering method \"mobile\" and the graphics driver \"default\" go together"),
                     (passed.Status, passed.Message));
        Assert.Equal(CheckStatus.Passed,
                     ProfileChecks.Run(profile, windows with { Rendering = new RenderingChoice("compatibility", "d3d12") })
                         [ProfileCheckKind.Graphics].Status);

        ProfileCheckResult refused = ProfileChecks.Run(profile, windows with { Rendering = new RenderingChoice(Driver: "opengl3") });
        Assert.False(refused.CanPlay);
        Assert.False(refused.Running);
        Assert.Equal((CheckStatus.Failed, "the rendering method \"mobile\" does not draw on the graphics driver \"opengl3\"; "
                                          + "it draws on \"vulkan\" or \"d3d12\"; change one on the Advanced tab or in the "
                                          + "launcher's settings"),
                     (refused[ProfileCheckKind.Graphics].Status, refused[ProfileCheckKind.Graphics].Message));

        ProfileCheck linux = ProfileChecks.Run(profile, Options with
        {
            Platform = OmePlatform.Linux, Rendering = new RenderingChoice(Driver: "d3d12"),
        })[ProfileCheckKind.Graphics];
        Assert.Equal(CheckStatus.Failed, linux.Status);
        Assert.Contains("Windows only", linux.Message);
    }

    private ProfileEntry Profile(string id, Func<ProfileDocument, ProfileDocument> change)
        => ProfileStore.Create(_home, LauncherSettings.Defaults, id,
                               change(ProfileDocument.New("Gate 8", "kamidori", _install, _fingerprint, _home))).Profile;

    private static ProfileModEntry On(string id) => new(id, true);

    /// <summary>Every file and folder under the test root, with each file's size and last-write time.</summary>
    private List<string> Snapshot()
        => Directory.EnumerateFileSystemEntries(_root, "*", SearchOption.AllDirectories).Order(StringComparer.Ordinal)
            .Select(path => File.Exists(path)
                ? $"{path} {new FileInfo(path).Length} {File.GetLastWriteTimeUtc(path):O}"
                : path)
            .ToList();

    [Fact]
    public void TheLinkCheckReportsWhatOmpCheckPrintsAndNoCheckWritesAFile()
    {
        Package("gate.one", "GATESIX");
        ProfileEntry profile = Profile("gate", document => document with
        {
            Mods = document.Mods! with { Order = [On("gate.one")] },
        });

        List<string> before = Snapshot();
        ProfileCheckResult result = ProfileChecks.Run(profile, Options);
        Assert.Equal(before, Snapshot());
        Assert.All(result.Checks, check => Assert.True(check.Status == CheckStatus.Passed, check.ToString()));
        Assert.True(result.CanPlay);
        Assert.False(result.Running);

        var cli = OmeCliProcess.Run(_root, "omp", "check", RunResolver.DataRootOption, profile.Root);
        Assert.True(cli.Exit == 0, $"exit {cli.Exit}\n{cli.Output}\n{cli.Error}");
        Assert.Equal(cli.Output.ReplaceLineEndings("\n"), result.Link!.Text.ReplaceLineEndings("\n"));
        Assert.Contains("load order: gate.one", result.Link.Text);
    }

    [Fact]
    public void AToolchainThatDoesNotBuildIsAWarningWhenNoModCompiles()
    {
        // Modding from a release spec §5.3: an install that lacks the scripts kamidori.adv runs still plays a stack that
        // compiles nothing; the Link check says what a compiling mod would meet.
        File.WriteAllBytes(Path.Combine(_install, "SYS4INI.BIN"), Sys4StartupSettingsTests.BuildCatalog(
            ["GATESIX.BIN"], KamidoriRevision, KamidoriTitle));
        string fingerprint = Installs.Recognize(_install, GameProfileRegistry.BuiltIn).Fingerprint!;
        ProfileEntry profile = ProfileStore.Create(_home, LauncherSettings.Defaults, "bare",
            ProfileDocument.New("Bare", "kamidori", _install, fingerprint, _home)).Profile;

        ProfileCheckResult result = ProfileChecks.Run(profile, Options);

        ProfileCheck link = Assert.Single(result.Checks, check => check.Kind == ProfileCheckKind.Link);
        Assert.Equal(CheckStatus.Warning, link.Status);
        Assert.Contains("but a mod that compiles a fragment or new script would not: the OMS modules of "
                        + "<engine>/mods/kamidori-base do not build against this install", link.Message);
        Assert.True(result.CanPlay);
        Assert.Contains("toolchain: kamidori-base ", result.Link!.Text);
    }

    /// <summary>SYS3 design §5.5: a game that plays its disc's tracks starts without them, silent, so the check warns and
    /// says what would give it music. A game with its music in its files has no such row.</summary>
    [Fact]
    public void AGameThatPlaysItsDiscsTracksIsCheckedForThem()
    {
        string install = Path.Combine(_root, "bunny");
        Directory.CreateDirectory(install);
        File.WriteAllBytes(Path.Combine(install, "SYS3INI.BIN"),
                           Sys4StartupSettingsTests.BuildCatalog(["SYSTEM3.BIN"], "S3IC087 ", "めいどいんばに～"));
        // The launcher refuses a game below P3, so this one is taken as it will be.
        string manifest = File.ReadAllText(Path.Combine(Paths.Repo, "engine/Ome.Engine/Profiles/maidinbunny.json"));
        var registry = new GameProfileRegistry([.. GameProfileRegistry.BuiltIn.Profiles.Where(game => game.Id != "maidinbunny"),
            GameProfileRegistry.Parse(new MemoryStream(Encoding.UTF8.GetBytes(
                Regex.Replace(manifest, "\"play\": \"P\\d\"", "\"play\": \"P3\""))), "bunny.json")]);
        CheckOptions options = Options with { Registry = registry };
        string fingerprint = Installs.Recognize(install, registry).Fingerprint!;
        ProfileEntry profile = ProfileStore.Create(_home, LauncherSettings.Defaults, "bunny",
            ProfileDocument.New("Bunny", "maidinbunny", install, fingerprint, _home)).Profile;

        ProfileCheckResult silent = ProfileChecks.Run(profile, options);
        Assert.Equal(CheckStatus.Warning, silent[ProfileCheckKind.Music].Status);
        Assert.StartsWith($"there is no music: the game plays its disc's tracks, and {install} holds neither an image",
                          silent[ProfileCheckKind.Music].Message);
        Assert.True(silent.CanPlay);

        Directory.CreateDirectory(Path.Combine(install, "CD"));
        File.WriteAllBytes(Path.Combine(install, "CD", "Track02.wav"), [0]);
        ProfileCheck found = ProfileChecks.Run(profile, options)[ProfileCheckKind.Music];
        Assert.Equal((CheckStatus.Passed, "the music is 1 file in CD"), (found.Status, found.Message));

        Assert.DoesNotContain(ProfileChecks.Run(Profile("kamidori", document => document), Options).Checks,
                              check => check.Kind == ProfileCheckKind.Music);
    }

    [Fact]
    public void TheChecksNameWhatStopsPlayAndWhatASkippedLinkDrops()
    {
        Package("gate.one", "GATESIX");
        Package("gate.bad", "NOSUCHSCRIPT");
        Package("gate.ext", "GATESIX", target: "extended");
        ProfileEntry profile = Profile("states", document => document with
        {
            Install = document.Install with { Fingerprint = "sha256:" + new string('0', 64) },
            Mods = document.Mods! with
            {
                Order = [On("gate.one"), On("gate.bad"), On("gate.ext"), On("gate.gone")],
                SkipFailed = true,
            },
        });

        ProfileCheckResult result;
        Assert.True(RunLock.TryAcquire(profile.Root, markStart: true, out RunLock? running, out _));
        using (running) result = ProfileChecks.Run(profile, Options);
        Assert.False(result.CanPlay);
        Assert.True(result.Running);
        Assert.Equal(CheckStatus.Passed, result[ProfileCheckKind.Install].Status);
        Assert.Equal(CheckStatus.Warning, result[ProfileCheckKind.Fingerprint].Status);
        Assert.Equal(CheckStatus.Passed, result[ProfileCheckKind.Root].Status);
        ProfileCheck packages = result[ProfileCheckKind.Packages];
        Assert.Equal(CheckStatus.Failed, packages.Status);
        Assert.Contains("gate.ext: Compatibility mode refuses it", packages.Message);
        Assert.Contains("gate.gone: the profile lists it", packages.Message);
        Assert.DoesNotContain("gate.bad", packages.Message);
        ProfileCheck link = result[ProfileCheckKind.Link];
        Assert.True(link.Status == CheckStatus.Warning, link + "\n" + result.Link!.Text);
        Assert.Equal(["gate.bad", "gate.ext", "gate.gone"], result.Link!.Dropped);
        Assert.Equal(["gate.one"], result.Link.Order);

        // "Accept the install as it is now" records the installed fingerprint.
        ProfileChecks.AcceptInstall(profile, result.Install.Fingerprint!, _home);
        Assert.Equal(_fingerprint, ProfileDocuments.Read(profile.Root)!.Document.Install.Fingerprint);
    }

    [Fact]
    public void AMissingInstallStopsPlayAndARootWithoutALockFileIsProbedWithoutAFileLeft()
    {
        ProfileEntry profile = Profile("moved", document => document with
        {
            Install = document.Install with { Root = Path.Combine(_root, "nowhere") },
        });
        File.Delete(Path.Combine(profile.Root, RunLock.FileName));
        List<string> before = Snapshot();
        ProfileCheckResult result = ProfileChecks.Run(profile, Options);
        Assert.Equal(before, Snapshot());
        Assert.False(result.CanPlay);
        Assert.False(result.Running);
        Assert.Equal(CheckStatus.Failed, result[ProfileCheckKind.Install].Status);
        Assert.EndsWith("holds no SYS4INI.BIN or SYS3INI.BIN; locate the install", result[ProfileCheckKind.Install].Message);
        Assert.Equal(CheckStatus.NotRun, result[ProfileCheckKind.Fingerprint].Status);
        Assert.Equal(CheckStatus.NotRun, result[ProfileCheckKind.Link].Status);
        Assert.Equal(CheckStatus.Passed, result[ProfileCheckKind.Root].Status);
        Assert.Equal(CheckStatus.Passed, result[ProfileCheckKind.Lock].Status);
    }

    [Fact]
    public void AnOverlayThatIsGoneFailsTheInstallByNameAndTheLinkWaits()
    {
        string patch = Path.Combine(_install, "patch");
        Directory.CreateDirectory(patch);
        ProfileEntry profile = Profile("overlay", document => document with
        {
            Install = document.Install with { Overlays = [patch] },
        });
        ProfileCheckResult result = ProfileChecks.Run(profile, Options);
        Assert.Equal(CheckStatus.Passed, result[ProfileCheckKind.Install].Status);
        Assert.Empty(result.MissingOverlays);
        Assert.NotEqual(CheckStatus.NotRun, result[ProfileCheckKind.Link].Status);

        // The engine refuses a start without it (--overlay-root): the check says so instead of the run failing.
        Directory.Delete(patch);
        result = ProfileChecks.Run(profile, Options);
        Assert.False(result.CanPlay);
        Assert.Equal(CheckStatus.Failed, result[ProfileCheckKind.Install].Status);
        Assert.Equal($"the overlay folder {patch} is not there, and the engine does not start without its overlays; "
                     + "put the folder back or turn it off", result[ProfileCheckKind.Install].Message);
        Assert.Equal([patch], result.MissingOverlays);
        Assert.Equal(CheckStatus.Passed, result[ProfileCheckKind.Fingerprint].Status);
        Assert.Equal((CheckStatus.NotRun, "needs the overlay folders"),
                     (result[ProfileCheckKind.Link].Status, result[ProfileCheckKind.Link].Message));
        Assert.NotNull(result.Install.Catalog);
    }
}
