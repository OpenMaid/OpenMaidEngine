using System.Buffers.Binary;
using System.Text.Json;
using Ome.Engine.Hosting;
using Ome.Engine.Sys4;

/// <summary>
/// The Android launch contract (bg0 on a device): the launch config the shell hands the engine, the argument list the
/// engine is started with, the roots it may look for the install in, the catalog that marks one, and the archive check
/// that runs before a headless launch. No installed game is touched: every root here is a synthetic install.
/// </summary>
public sealed class AndroidLaunchTests
{
    // ---- AndroidLaunchConfig.Parse: camelCase gameRoot and noMods, mods off unless the config says otherwise ----

    [Fact]
    public void AnEmptyConfigKeepsTheRootUnsetAndModsOff()
    {
        AndroidLaunchConfig config = AndroidLaunchConfig.Parse("{}");

        Assert.Null(config.GameRoot);
        Assert.True(config.NoMods);
    }

    [Fact]
    public void TheConfigReadsItsCamelCaseFields()
    {
        AndroidLaunchConfig config = AndroidLaunchConfig.Parse(
            """{"gameRoot":"/sdcard/Android/data/ome/files/games/bg0","noMods":false}""");

        Assert.Equal("/sdcard/Android/data/ome/files/games/bg0", config.GameRoot);
        Assert.False(config.NoMods);
    }

    [Fact]
    public void AMissingNoModsMeansModsOff()
    {
        AndroidLaunchConfig config = AndroidLaunchConfig.Parse("""{"gameRoot":"/games/bg0"}""");

        Assert.Equal("/games/bg0", config.GameRoot);
        Assert.True(config.NoMods);
    }

    [Theory]
    [InlineData("{")]
    [InlineData("")]
    [InlineData("""{"noMods":"yes"}""")]
    [InlineData("""{"gameRoot":5}""")]
    [InlineData("""{"gameRoot":true,"noMods":1}""")]
    public void MalformedJsonAndInvalidTypesAreRejected(string json)
        => Assert.Throws<JsonException>(() => AndroidLaunchConfig.Parse(json));

    // ---- AndroidGameLaunch.BuildArguments: selected root rewritten in, mods off by default ----

    [Fact]
    public void AnEmptyCommandLineGetsTheSelectedRootAndNoMods()
    {
        string root = SyntheticRoot("selected");

        string[] arguments = AndroidGameLaunch.BuildArguments([], new AndroidLaunchConfig(), root);

        Assert.Equal(root, OptionValue(arguments, "--game-root"));
        Assert.Equal(1, Count(arguments, "--game-root"));
        Assert.Equal(1, Count(arguments, "--no-mods"));
    }

    [Fact]
    public void ACliGameRootIsRewrittenToTheSelectedRoot()
    {
        string firstCliRoot = SyntheticRoot("cli");
        string lastCliRoot = SyntheticRoot("cli-last");
        string configured = SyntheticRoot("configured");
        string selected = SyntheticRoot("selected");

        string[] arguments = AndroidGameLaunch.BuildArguments(
            ["--scene", "SYSTEM4", "--game-root", firstCliRoot, "--no-mods",
             "--game-root", lastCliRoot, "--profile", "bg0"],
            new AndroidLaunchConfig(configured, NoMods: false), selected);

        // Any --game-root becomes the one the resolution selected; the command line's own --no-mods stands.
        Assert.Equal(selected, OptionValue(arguments, "--game-root"));
        Assert.Equal(1, Count(arguments, "--game-root"));
        Assert.DoesNotContain(firstCliRoot, arguments);
        Assert.DoesNotContain(lastCliRoot, arguments);
        Assert.DoesNotContain(configured, arguments);
        Assert.Equal(["--scene", "SYSTEM4", "--profile", "bg0"], WithoutLaunchOptions(arguments));
        Assert.Equal(1, Count(arguments, "--no-mods"));
    }

    [Fact]
    public void ModsOffIsInsertedOnceAndTheConfigCanAllowMods()
    {
        string root = SyntheticRoot("selected");

        Assert.Equal(1, Count(AndroidGameLaunch.BuildArguments([], new AndroidLaunchConfig(), root), "--no-mods"));
        Assert.Equal(0, Count(AndroidGameLaunch.BuildArguments(
            [], new AndroidLaunchConfig(NoMods: false), root), "--no-mods"));
        // The command line's own --no-mods outranks a config that allows mods, and is not duplicated.
        Assert.Equal(1, Count(AndroidGameLaunch.BuildArguments(
            ["--no-mods"], new AndroidLaunchConfig(NoMods: false), root), "--no-mods"));
        Assert.Equal(1, Count(AndroidGameLaunch.BuildArguments(
            ["--no-mods"], new AndroidLaunchConfig(), root), "--no-mods"));
    }

    // ---- AndroidGameLaunch.CandidateRoots: last CLI root, then config, then external/games/*, then shared ----

    [Fact]
    public void CandidateRootsOrderTheCliRootThenTheConfigThenTheExternalFolderThenSharedRoots()
    {
        using var tree = new TempDirectory();
        string work = tree.Root;
        string cli = Directory.CreateDirectory(Path.Combine(work, "cli")).FullName;
        string configured = Directory.CreateDirectory(Path.Combine(work, "configured")).FullName;
        string external = Directory.CreateDirectory(Path.Combine(work, "external")).FullName;
        string externalGame = Directory.CreateDirectory(Path.Combine(external, "games", "bg0")).FullName;
        string sharedA = Directory.CreateDirectory(Path.Combine(work, "shared-a")).FullName;
        string sharedB = Directory.CreateDirectory(Path.Combine(work, "shared-b")).FullName;

        IReadOnlyList<string> roots = AndroidGameLaunch.CandidateRoots(
            ["--scene", "SYSTEM4", "--game-root", cli],
            new AndroidLaunchConfig(configured), external, work, [sharedA, sharedB]);

        Assert.Equal([cli, configured, externalGame, sharedA, sharedB], roots);
    }

    [Fact]
    public void TheLastCliGameRootWins()
    {
        using var tree = new TempDirectory();
        string first = Directory.CreateDirectory(Path.Combine(tree.Root, "first")).FullName;
        string second = Directory.CreateDirectory(Path.Combine(tree.Root, "second")).FullName;

        IReadOnlyList<string> roots = AndroidGameLaunch.CandidateRoots(
            ["--game-root", first, "--scene", "SYSTEM4", "--game-root", second],
            new AndroidLaunchConfig(), externalFilesDirectory: null, tree.Root);

        Assert.Equal(second, roots[0]);
        Assert.DoesNotContain(first, roots);
    }

    [Fact]
    public void RelativeRootsResolveAgainstTheWorkingDirectoryAndDuplicatesCollapse()
    {
        using var tree = new TempDirectory();
        string work = tree.Root;
        string game = Directory.CreateDirectory(Path.Combine(work, "games", "bg0")).FullName;
        string external = Directory.CreateDirectory(Path.Combine(work, "external")).FullName;

        IReadOnlyList<string> roots = AndroidGameLaunch.CandidateRoots(
            ["--game-root", Path.Combine(".", "games", "bg0")],
            new AndroidLaunchConfig(Path.Combine(work, "games", "bg0")),
            external, work,
            [game, Path.Combine(work, "games", "bg0")]);

        // The same install named by the command line, the config and a shared root is one candidate.
        Assert.Equal([game], roots);
    }

    [Fact]
    public void AnUnconfiguredLaunchOffersOnlyExistingFoldersAndAnEmptyListOffersNone()
    {
        using var tree = new TempDirectory();

        // No shared roots given: the shell's own device folders are searched, and any candidate is absolute.
        IReadOnlyList<string> defaults = AndroidGameLaunch.CandidateRoots(
            [], new AndroidLaunchConfig(), externalFilesDirectory: null, tree.Root);
        Assert.All(defaults, root => Assert.True(Path.IsPathRooted(root)));

        Assert.Empty(AndroidGameLaunch.CandidateRoots(
            [], new AndroidLaunchConfig(), externalFilesDirectory: null, tree.Root, []));
    }

    [Fact]
    public void OnlySharedRootsAreCandidatesWhenNothingElseIsConfigured()
    {
        using var tree = new TempDirectory();
        string shared = Directory.CreateDirectory(Path.Combine(tree.Root, "shared")).FullName;

        Assert.Equal([shared], AndroidGameLaunch.CandidateRoots(
            [], new AndroidLaunchConfig(), externalFilesDirectory: null, tree.Root, [shared]));
    }

    [Fact]
    public void ProbingSkipsIncompleteInstallsAndKeepsTheFirstReadableCatalog()
    {
        using var tree = new TempDirectory();
        string missing = Path.Combine(tree.Root, "missing");
        string truncated = Directory.CreateDirectory(Path.Combine(tree.Root, "truncated")).FullName;
        string ready = Directory.CreateDirectory(Path.Combine(tree.Root, "bg0")).FullName;
        string later = Path.Combine(tree.Root, "later");
        byte[] directory = SyntheticCatalog.Expanded([], fileNames: ["SYSTEM4.BIN"]);
        const int bootSizeOffset = 4 + 256 + 4 + 76; // archive count, archive name, file count, offset within row
        BinaryPrimitives.WriteUInt32LittleEndian(directory.AsSpan(bootSizeOffset, 4), 4);
        byte[] catalog = SyntheticCatalog.Wrap(directory, "S4IC415", "戦女神ZERO");
        File.WriteAllBytes(Path.Combine(truncated, "SYS4INI.BIN"), catalog);
        File.WriteAllBytes(Path.Combine(truncated, "DATA.ALF"), [0]);
        File.WriteAllBytes(Path.Combine(ready, "sys4ini.bin"), catalog);
        File.WriteAllBytes(Path.Combine(ready, "data.alf"), [0, 0, 0, 0]);
        var checkedPaths = new List<(string Path, string Reason)>();

        var selected = AndroidGameLaunch.FindInstall([], new AndroidLaunchConfig(), [missing, truncated, ready, later],
            (path, reason) => checkedPaths.Add((path, reason)));

        Assert.NotNull(selected);
        Assert.Equal(ready, selected.Root);
        Assert.Equal("S4IC415", selected.Catalog.Magic);
        Assert.Contains("--no-mods", selected.Arguments);
        Assert.Equal([missing, truncated, ready], checkedPaths.Select(probe => probe.Path));
        Assert.Contains("DATA.ALF (required by SYSTEM4.BIN)", checkedPaths[1].Reason);
    }

    [Fact]
    public void ScanKeepsAppendCatalogAndIgnoresAnEmptyData7Archive()
    {
        using var tree = new TempDirectory();
        const string title = "戦女神ZERO";
        const int recordSizeField = 4 + 256 + 4 + 76;
        byte[] directory = SyntheticCatalog.Expanded([], fileNames: ["SYSTEM4.BIN"]);
        BinaryPrimitives.WriteUInt32LittleEndian(directory.AsSpan(recordSizeField, 4), 4);
        File.WriteAllBytes(Path.Combine(tree.Root, "SYS4INI.BIN"),
            SyntheticCatalog.Wrap(directory, "S4IC415", title));
        File.WriteAllBytes(Path.Combine(tree.Root, "DATA.ALF"), new byte[4]);

        var (append, _) = Sys4AppendCatalogWriter.Write("S4AC415 ", title, 2, "DATA7.ALF",
            [new Sys4AppendCatalogWriter.File("UNUSED.AGF", [])]);
        File.WriteAllBytes(Path.Combine(tree.Root, "APPEND.AAI"), append);

        var reports = new List<string>();
        var install = AndroidGameLaunch.FindInstall([], new AndroidLaunchConfig(), [tree.Root],
            (_, report) => reports.Add(report));
        Assert.True(install != null, string.Join(Environment.NewLine, reports));
        Assert.True(install.Catalog.AppendPacks.ContainsKey(2));
        Assert.False(File.Exists(Path.Combine(tree.Root, "DATA7.ALF")));
    }

    [Fact]
    public void CancellationStopsTheScanBeforeProbingAnyLocation()
    {
        Assert.Throws<OperationCanceledException>(() => AndroidGameLaunch.FindInstall(
            [], new AndroidLaunchConfig(), [SyntheticRoot("cancelled")],
            (_, _) => throw new InvalidOperationException("A cancelled scan visited a directory"),
            new CancellationToken(canceled: true)));
    }

    // ---- AndroidGameLaunch.FindCatalog: the catalog whatever its case, read-only, and what a missing one reports ----

    [Fact]
    public void FindCatalogFindsTheCatalogWhateverItsCaseEvenWhenReadOnly()
    {
        using var tree = new TempDirectory();
        string catalog = Path.Combine(tree.Root, "sys4ini.bin");
        File.WriteAllBytes(catalog, [1, 2, 3]);
        File.SetAttributes(catalog, FileAttributes.ReadOnly);

        string found = AndroidGameLaunch.FindCatalog(tree.Root);

        Assert.True(File.Exists(found));
        Assert.Equal("SYS4INI.BIN", Path.GetFileName(found), ignoreCase: true);
        Assert.Equal(Path.GetFullPath(tree.Root), Path.GetDirectoryName(Path.GetFullPath(found)));
    }

    [Fact]
    public void FindCatalogReportsAMissingCatalogAndAMissingRoot()
    {
        using var tree = new TempDirectory();

        Assert.Throws<FileNotFoundException>(() => AndroidGameLaunch.FindCatalog(tree.Root));
        Assert.Throws<DirectoryNotFoundException>(
            () => AndroidGameLaunch.FindCatalog(Path.Combine(tree.Root, "missing")));
    }

    // ---- AndroidGameLaunch.ValidateArchives: live rows only, read-only, ranges must fit the archive ----

    [Fact]
    public void ValidateArchivesAcceptsRangesThatFit()
    {
        using var tree = new TempDirectory();
        File.WriteAllBytes(Path.Combine(tree.Root, "DATA.ALF"), new byte[8]);

        AndroidGameLaunch.ValidateArchives(tree.Root,
        [
            new AssetEntry("A.AGF", "DATA.ALF", 0, 4),
            new AssetEntry("B.AGF", "DATA.ALF", 4, 4),
        ]);
    }

    [Fact]
    public void ValidateArchivesOpensTheArchiveReadOnlyAndIgnoresItsNamesCase()
    {
        using var tree = new TempDirectory();
        string archive = Path.Combine(tree.Root, "data.alf");
        File.WriteAllBytes(archive, new byte[8]);
        File.SetAttributes(archive, FileAttributes.ReadOnly);

        // A write-open of the read-only archive would fail; the catalog's spelling of the name is not the file's.
        AndroidGameLaunch.ValidateArchives(tree.Root, [new AssetEntry("A.AGF", "DATA.ALF", 0, 8)]);
    }

    [Theory]
    [InlineData(4L, 8L)]     // the range runs past the end
    [InlineData(16L, 1L)]    // the offset is past the end
    public void ATruncatedArchiveIsRejected(long offset, long size)
    {
        using var tree = new TempDirectory();
        File.WriteAllBytes(Path.Combine(tree.Root, "DATA.ALF"), new byte[8]);

        Assert.Throws<InvalidDataException>(() => AndroidGameLaunch.ValidateArchives(
            tree.Root, [new AssetEntry("A.AGF", "DATA.ALF", offset, size)]));
    }

    [Fact]
    public void AMissingArchiveIsReported()
    {
        using var tree = new TempDirectory();

        Assert.Throws<FileNotFoundException>(() => AndroidGameLaunch.ValidateArchives(
            tree.Root, [new AssetEntry("A.AGF", "MISSING.ALF", 0, 4)]));
    }

    [Fact]
    public void PlaceholdersAndEmptyRecordsAreNotChecked()
    {
        using var tree = new TempDirectory();

        AndroidGameLaunch.ValidateArchives(tree.Root,
        [
            new AssetEntry("@", "DATA7.ALF", 0, 4, IsPlaceholder: true),
            new AssetEntry("EMPTY.AGF", "NONE.ALF", 0, 0),
            new AssetEntry("@", "NONE.ALF", 0, 0, IsPlaceholder: true),
        ]);
    }

    [Fact]
    public void Data7IsSkippedUntilItHasALiveRow()
    {
        using var tree = new TempDirectory();
        var placeholder = new AssetEntry("@", "DATA7.ALF", 0, 4, IsPlaceholder: true);
        var empty = new AssetEntry("EMPTY.AGF", "DATA7.ALF", 0, 0);

        AndroidGameLaunch.ValidateArchives(tree.Root, [placeholder, empty]);

        Assert.Throws<FileNotFoundException>(() => AndroidGameLaunch.ValidateArchives(
            tree.Root, [placeholder, empty, new AssetEntry("MOVIE.AGF", "DATA7.ALF", 0, 4)]));
    }

    // ---- helpers ----

    /// <summary>The last value an option is given, as the engine would read it.</summary>
    private static string? OptionValue(IReadOnlyList<string> arguments, string name)
    {
        string? value = null;
        for (int index = 0; index + 1 < arguments.Count; index++)
            if (arguments[index] == name) value = arguments[++index];
        return value;
    }

    private static int Count(IReadOnlyList<string> arguments, string value)
        => arguments.Count(argument => argument == value);

    /// <summary>The arguments without the launch options under test, so the rest's order can be compared.</summary>
    private static string[] WithoutLaunchOptions(IReadOnlyList<string> arguments)
    {
        var rest = new List<string>();
        for (int index = 0; index < arguments.Count; index++)
        {
            if (arguments[index] == "--game-root") { index++; continue; }
            if (arguments[index] == "--no-mods") continue;
            rest.Add(arguments[index]);
        }
        return [.. rest];
    }

    private static string SyntheticRoot(string name)
        => Path.GetFullPath(Path.Combine(Path.GetTempPath(), "ome-android-" + name));

    /// <summary>A directory a test builds a synthetic install in, removed with everything in it.</summary>
    private sealed class TempDirectory : IDisposable
    {
        public string Root { get; } = Path.Combine(
            Path.GetTempPath(), "ome-android-tests", Guid.NewGuid().ToString("N"));

        public TempDirectory() => Directory.CreateDirectory(Root);

        public void Dispose()
        {
            if (!Directory.Exists(Root)) return;
            foreach (string file in Directory.EnumerateFiles(Root, "*", SearchOption.AllDirectories))
                File.SetAttributes(file, FileAttributes.Normal);
            Directory.Delete(Root, recursive: true);
        }
    }
}
