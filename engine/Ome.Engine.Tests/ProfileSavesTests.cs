using Ome.Engine.Frontend.Shell;
using Ome.Engine.Profiles;
using Ome.Engine.Sys4;
using Ome.Launcher.Core;
using Ome.Mods.Launch;
using Ome.Mods.Linking;
using Ome.Mods.Packages;
using Xunit;

namespace Ome.Engine.Tests;

/// <summary>Launcher spec §8.3 and §8.4 Saves (launcher plan §5.5; gate 7's adoption and selector cases): starting a
/// profile from the bare engine's data or the original game's saves, copying saves in with their selectors, and the
/// counts. On synthetic folders: a fake Godot user folder and a fake local application data folder.</summary>
public sealed class ProfileSavesTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ome-profile-saves-" + Guid.NewGuid().ToString("N"));
    private readonly OmeHome _home;
    private readonly string _install;
    private readonly string _godotUser;

    /// <summary>Kamidori's layout: the saves in SAVE beneath the settings folder.</summary>
    private static readonly Sys4StartupSettings Startup = Sys4StartupSettings.FromPairs(
    [
        new("USEAPPDATAFOLDER", "1"),
        new("REGFILEPATH", @"Eushully\Kamidori"),
        new("SAVEPATH", @"Eushully\Kamidori\SAVE"),
    ]);

    public ProfileSavesTests()
    {
        _home = new OmeHome(Path.Combine(_root, "home"), OmeHomeKind.Explicit);
        _install = Path.Combine(_root, "games", "kamidori");
        _godotUser = Path.Combine(_root, "godot-user");
        Directory.CreateDirectory(_install);
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private static GameProfileManifest Kamidori => GameProfileRegistry.BuiltIn.Find("kamidori")!;

    private static void Write(string path, string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }

    /// <summary>A package; <paramref name="lua"/> makes it a Lua library, which has no <c>[game]</c> table.</summary>
    private static void Package(string folder, string id, string target = "native", string requires = "", bool lua = false)
    {
        Write(Path.Combine(folder, id, "manifest.toml"),
              $"omp = {(target == "native" && !lua ? 1 : 3)}\nid = \"{id}\"\nname = \"{id}\"\nversion = \"1.0.0\"\n"
              + (lua ? "[lua]\napi = 1\n" : $"[game]\nprofile = \"kamidori\"\ntarget = \"{target}\"\n") + requires);
        if (lua) Write(Path.Combine(folder, id, "lua", "init.lua"), "return {}");
    }

    private ProfileDocument Document() => ProfileDocument.New("Kamidori", "kamidori", _install, null, _home);

    private string Profile(string id, params (string File, string Text)[] files)
    {
        string root = ProfileStore.Create(_home, LauncherSettings.Defaults, id, Document()).Profile.Root;
        foreach (var (file, text) in files) Write(Path.Combine(root, file), text);
        return root;
    }

    [Fact]
    public void AdoptingTheBareEnginesDataRunsTheStackItRan()
    {
        BareEngineData data = BareEngineData.For(Kamidori, _godotUser);
        Assert.Equal(Path.Combine(_godotUser, "games", "kamidori"), data.Root);
        string mods = data.ModsDirectory;
        foreach (string id in new[] { "example.alpha", "example.bravo", "example.charlie" }) Package(mods, id);
        Package(mods, "example.delta", target: "extended");
        Write(Path.Combine(mods, "broken", "manifest.toml"), "omp = 1\nid = \n");
        Write(Path.Combine(mods, ModLaunch.LoadOrderFile), "# the bare engine's order\nexample.bravo\n-example.charlie\nexample.gone\n");
        Write(Path.Combine(mods, NumberStore.SelectorsFile), "[selectors]\n\"example.alpha\" = 1\n");
        Write(Path.Combine(data.Root, "SAVE", "SAVE01.DAT"), "save one");
        Write(Path.Combine(data.Root, "SAVE", "SAVE01.mods.toml"), "stamp");
        Write(Path.Combine(data.Root, "SAVE", "SAVE.DAT"), "shared");
        Write(Path.Combine(data.Root, "SYS4REG.INI"), "[display]\nScreenMode=1\n");
        Write(data.SharedOmeIni, "[ui]\nLanguage=en\n[later]\nKept=1\n");

        AdoptionPlan plan = Adoption.Plan(data, Document());
        // load-order.txt's listed ids that are there, in order, then the others by id; disabled ones stay off.
        Assert.Equal(["example.bravo", "example.alpha", "example.delta"], plan.Document.Mods!.Enabled);
        Assert.Equal(ProfileMode.Extended, plan.Document.Mode);
        Assert.Contains("targets extended", plan.NeedsExtended["example.delta"]);
        Assert.Contains("cannot be read", Assert.Single(plan.Notes));
        Assert.Equal([_home.ModsDirectory("kamidori"), _home.CommonModsDirectory, mods], plan.Document.Mods.Folders);

        string root = Adoption.Adopt(_home, LauncherSettings.Defaults, "adopted", data, plan, Startup).Profile.Root;
        ProfileFile file = ProfileFile.TryRead(root)!;
        Assert.Equal(ProfileMode.Extended, file.Mode);
        Assert.Equal(["example.bravo", "example.alpha", "example.delta"], file.Mods!.Enabled);
        Assert.Equal("save one", File.ReadAllText(Path.Combine(root, "SAVE", "SAVE01.DAT")));
        Assert.True(File.Exists(Path.Combine(root, "SAVE", "SAVE01.mods.toml")));
        Assert.True(File.Exists(Path.Combine(root, "SAVE", "SAVE.DAT")));
        Assert.Equal(1, NumberStore.Load(Path.Combine(root, "mods")).Selectors["example.alpha"]);
        Assert.Contains("ScreenMode=1", File.ReadAllText(Path.Combine(root, "SYS4REG.INI")));
        // The shared OME.INI is copied as it is, keys the port does not know included.
        Assert.Equal(File.ReadAllText(data.SharedOmeIni), File.ReadAllText(Path.Combine(root, PortOptions.FileName)));
        Assert.False(File.Exists(Path.Combine(root, "mods", ModLaunch.LoadOrderFile)));
    }

    [Fact]
    public void AStackTheNativeModeRunsStaysInCompatibility()
    {
        BareEngineData data = BareEngineData.For(Kamidori, _godotUser);
        Package(data.ModsDirectory, "example.alpha");
        AdoptionPlan plan = Adoption.Plan(data, Document());
        Assert.Equal(ProfileMode.Native, plan.Document.Mode);
        Assert.Empty(plan.NeedsExtended);
    }

    [Fact]
    public void TheNativeRefusalsAreTheModeChecksRule()
    {
        string library = Path.Combine(_root, "library");
        Package(library, "example.plain");
        Package(library, "example.lua", lua: true);
        Package(library, "example.user", requires: "[[requires]]\nid = \"example.lua\"\n");
        Package(library, "example.base-user", requires: "[[requires]]\nid = \"kamidori-base\"\n");
        IReadOnlyDictionary<string, string> refusals = ModeCheck.NativeRefusals(
            ModLaunch.Candidates(library).Select(path => PackageIndex.Read(path)));
        Assert.False(refusals.ContainsKey("example.plain"));
        Assert.Equal("it ships Lua", refusals["example.lua"]);
        Assert.Contains("requires example.lua", refusals["example.user"]);
        Assert.Contains("requires kamidori-base", refusals["example.base-user"]);
    }

    [Fact]
    public void TheOriginalGamesSavesComeWithTheirSettings()
    {
        string local = Path.Combine(_root, "local-app-data");
        Write(Path.Combine(local, "Eushully", "Kamidori", "SAVE", "SAVE02.DAT"), "native");
        Write(Path.Combine(local, "Eushully", "Kamidori", "SAVE", "SAVE02.STH"), "thumbnail");
        Write(Path.Combine(local, "Eushully", "Kamidori", "SYS4REG.INI"), "[display]\nScreenMode=0\n");
        SaveSource native = SaveSource.Native(Startup, _install, local);
        Assert.Null(native.NumberFolder);

        string root = ProfileStore.Create(_home, LauncherSettings.Defaults, "from-native", Document(), fill: root =>
            ProfileSaves.CopyInLocked(root, Startup, native, withSettings: true, replace: false)).Profile.Root;
        Assert.Equal("native", File.ReadAllText(Path.Combine(root, "SAVE", "SAVE02.DAT")));
        Assert.True(File.Exists(Path.Combine(root, "SAVE", "SAVE02.STH")));
        Assert.Contains("ScreenMode=0", File.ReadAllText(Path.Combine(root, "SYS4REG.INI")));
        Assert.False(File.Exists(Path.Combine(root, "mods", NumberStore.SelectorsFile)));
    }

    [Fact]
    public void AgreeingSelectorsMergeAndClashingOnesAreRefused()
    {
        string source = Profile("source", ("SAVE/SAVE01.DAT", "one"),
                                ("mods/selectors.toml", "[selectors]\n\"example.alpha\" = 1\n\"example.bravo\" = 2\n"));
        string agrees = Profile("agrees", ("mods/selectors.toml", "[selectors]\n\"example.alpha\" = 1\n\"example.zulu\" = 3\n"));
        SaveCopyResult result = ProfileSaves.CopyIn(agrees, Startup, SaveSource.FromProfile(source, Startup),
                                                    withSettings: false, replace: false);
        Assert.Equal(["SAVE01"], result.Copied);
        Assert.Equal(new Dictionary<string, int> { ["example.alpha"] = 1, ["example.bravo"] = 2, ["example.zulu"] = 3 },
                     NumberStore.Load(Path.Combine(agrees, "mods")).Selectors);

        string twoNumbers = Profile("two-numbers", ("mods/selectors.toml", "[selectors]\n\"example.alpha\" = 5\n"));
        var refused = Assert.Throws<SaveCopyRefusedException>(() => ProfileSaves.CopyIn(
            twoNumbers, Startup, SaveSource.FromProfile(source, Startup), withSettings: false, replace: false));
        Assert.Contains("example.alpha has selector 5 in one and 1 in the other", refused.Message);
        Assert.False(Directory.Exists(Path.Combine(twoNumbers, "SAVE")));

        string twoPackages = Profile("two-packages", ("mods/selectors.toml", "[selectors]\n\"example.yankee\" = 2\n"));
        refused = Assert.Throws<SaveCopyRefusedException>(() => ProfileSaves.CopyIn(
            twoPackages, Startup, SaveSource.FromProfile(source, Startup), withSettings: false, replace: false));
        Assert.Contains("selector 2 is example.yankee's in one and example.bravo's in the other", refused.Message);
        Assert.Equal("[selectors]\n\"example.yankee\" = 2\n",
                     File.ReadAllText(Path.Combine(twoPackages, "mods", NumberStore.SelectorsFile)));
    }

    [Fact]
    public void AReplacedSlotKeepsNoneOfTheOldOnesFiles()
    {
        string source = Profile("source", ("SAVE/SAVE01.DAT", "new"), ("SAVE/SAVE02.DAT", "two"));
        string target = Profile("target", ("SAVE/SAVE01.DAT", "old"), ("SAVE/SAVE01.mods.toml", "old stamp"),
                                ("SAVE/SAVE03.DAT", "kept"));
        SaveSource from = SaveSource.FromProfile(source, Startup);
        Assert.Equal(["SAVE01"], ProfileSaves.WouldReplace(from, Path.Combine(target, "SAVE")));
        var refused = Assert.Throws<SaveCopyRefusedException>(
            () => ProfileSaves.CopyIn(target, Startup, from, withSettings: false, replace: false));
        Assert.Equal(["SAVE01"], refused.Details);
        Assert.Equal("old", File.ReadAllText(Path.Combine(target, "SAVE", "SAVE01.DAT")));

        SaveCopyResult result = ProfileSaves.CopyIn(target, Startup, from, withSettings: false, replace: true);
        Assert.Equal(["SAVE01", "SAVE02"], result.Copied);
        Assert.Equal(["SAVE01"], result.Replaced);
        Assert.Equal("new", File.ReadAllText(Path.Combine(target, "SAVE", "SAVE01.DAT")));
        Assert.False(File.Exists(Path.Combine(target, "SAVE", "SAVE01.mods.toml")));
        Assert.Equal("kept", File.ReadAllText(Path.Combine(target, "SAVE", "SAVE03.DAT")));

        SaveCounts counts = ProfileSaves.Count(Path.Combine(target, "SAVE"), Kamidori);
        Assert.Equal(3, counts.Saves);
        Assert.Equal(new DirectoryInfo(Path.Combine(target, "SAVE")).GetFiles("SAVE0?.DAT").Max(file => file.LastWriteTimeUtc),
                     counts.LastWrittenUtc);
        Assert.Equal(new SaveCounts(0, null), ProfileSaves.Count(Path.Combine(_root, "no-saves"), Kamidori));
    }

    [Fact]
    public void OnlyTheSaveFilesMoveWhenTheSavesSitInTheRoot()
    {
        // A game with no SAVEPATH saves into the profile's root, and native AGE into the install: only the numbered
        // saves with their files and the shared SAVE.DAT and RT.DAT are saves there.
        Sys4StartupSettings bare = Sys4StartupSettings.FromPairs([]);
        string source = Profile("source", ("SAVE01.DAT", "one"), ("SAVE01.STH", "thumb"), ("SAVE01.modstate.json", "{}"),
                                ("SAVE.DAT", "shared"), ("$$RT.DAT", "temporary"), ("RT.BAK", "backup"),
                                ("notes.txt", "mine"), ("SAVE/inside.txt", "a folder"));
        string target = Profile("target", ("SAVE.DAT", "old shared"), ("notes.txt", "theirs"));
        File.WriteAllText(Path.Combine(source, ProfileFile.FileName),
                          File.ReadAllText(Path.Combine(source, ProfileFile.FileName)).Replace("Kamidori", "Source"));
        string document = File.ReadAllText(Path.Combine(target, ProfileFile.FileName));
        SaveSource from = SaveSource.FromProfile(source, bare);
        Assert.Equal(Path.GetFullPath(source), Path.GetFullPath(from.SaveDirectory));
        Assert.Equal(["SAVE.DAT"], ProfileSaves.WouldReplace(from, target));

        SaveCopyResult result = ProfileSaves.CopyIn(target, bare, from, withSettings: false, replace: true);
        Assert.Equal(["RT.DAT", "SAVE.DAT", "SAVE01"], result.Copied);
        Assert.Equal("shared", File.ReadAllText(Path.Combine(target, "SAVE.DAT")));
        foreach (string file in new[] { "SAVE01.DAT", "SAVE01.STH", "SAVE01.modstate.json", "$$RT.DAT", "RT.BAK" })
            Assert.True(File.Exists(Path.Combine(target, file)), file);
        Assert.Equal("theirs", File.ReadAllText(Path.Combine(target, "notes.txt")));
        Assert.False(Directory.Exists(Path.Combine(target, "SAVE")));
        Assert.Equal(document, File.ReadAllText(Path.Combine(target, ProfileFile.FileName)));
    }

    /// <summary>AGE 0.87D's scripts name their saves themselves (SAVEA.DAT to SAVER.DAT, and SAVEX.DAT for what every play
    /// shares), and native keeps them beside the game, so they are told by what is in them.</summary>
    [Fact]
    public void SavesTheScriptsNameThemselvesAreKnownByTheirContent()
    {
        GameProfileManifest bunny = GameProfileRegistry.BuiltIn.Find("maidinbunny")!;
        Assert.Equal("SAVEX.DAT", bunny.Persistence.SharedSave);
        Assert.Equal("SAVE.DAT", Kamidori.Persistence.SharedSave);
        Sys4StartupSettings bare = Sys4StartupSettings.FromPairs([]).Of(SysGeneration.Sys3);
        string install = Path.Combine(_root, "games", "maidinbunny");
        Write(Path.Combine(install, "SaveX.dat"), "S3SD shared");
        Write(Path.Combine(install, "OTHER.DAT"), "S3IC not a save");
        Write(Path.Combine(install, "SHORT.DAT"), "S3");
        SaveSource native = SaveSource.Native(bare, install);
        Assert.True(ProfileSaves.HasAny(native.SaveDirectory));
        Assert.Equal(new SaveCounts(0, null), ProfileSaves.Count(install, bunny));

        Write(Path.Combine(install, "SAVEA.DAT"), "S3SD one");
        Write(Path.Combine(install, "SAVER.DAT"), "S3SD eighteen");
        Assert.Equal(2, ProfileSaves.Count(install, bunny).Saves);

        string target = Profile("bunny", ("SAVEA.DAT", "S3SD old"), ("notes.DAT", "mine"));
        Assert.Equal(["SAVEA.DAT"], ProfileSaves.WouldReplace(native, target));
        SaveCopyResult result = ProfileSaves.CopyIn(target, bare, native, withSettings: false, replace: true);
        Assert.Equal(["SAVEA.DAT", "SAVER.DAT", "SAVEX.DAT"], result.Copied);
        Assert.Equal(["SAVEA.DAT"], result.Replaced);
        Assert.Equal("S3SD one", File.ReadAllText(Path.Combine(target, "SAVEA.DAT")));
        Assert.Equal("mine", File.ReadAllText(Path.Combine(target, "notes.DAT")));
        Assert.False(File.Exists(Path.Combine(target, "OTHER.DAT")));
        Directory.Delete(install, recursive: true);
        Assert.False(ProfileSaves.HasAny(install));

        // A save's stamp moves with it, and a replaced save leaves none beside the new one.
        string modded = Profile("modded", ("SAVEA.DAT", "S3SD modded"), ("SAVEA.mods.toml", "stamp"), ("other.toml", "mine"));
        Assert.Equal(["SAVEA.DAT"], ProfileSaves.CopyIn(target, bare, SaveSource.FromProfile(modded, bare), false, true).Copied);
        Assert.Equal(("S3SD modded", "stamp"), (File.ReadAllText(Path.Combine(target, "SAVEA.DAT")),
                                                File.ReadAllText(Path.Combine(target, "SAVEA.mods.toml"))));
        Assert.False(File.Exists(Path.Combine(target, "other.toml")));
        string plain = Profile("plain", ("SAVEA.DAT", "S3SD plain"));
        ProfileSaves.CopyIn(target, bare, SaveSource.FromProfile(plain, bare), withSettings: false, replace: true);
        Assert.False(File.Exists(Path.Combine(target, "SAVEA.mods.toml")));
    }

    /// <summary>For a game with one longer list the numbers of the mods' files go with the saves, as its selectors do
    /// (SYS3 mods design §5.2).</summary>
    [Fact]
    public void AgreeingFileNumbersMergeAndClashingOnesAreRefused()
    {
        Sys4StartupSettings bare = Sys4StartupSettings.FromPairs([]).Of(SysGeneration.Sys3);
        (string, string)[] Numbers(string mod, string file, int number) =>
        [
            ("SAVE" + file[0] + ".DAT", "S3SD"), ("mods/files.toml", $"[files.\"{mod}\"]\n\"{file}\" = {number}\n"),
        ];
        string target = Profile("target", Numbers("alpha", "A.BIN", 3150));
        ProfileSaves.CopyIn(target, bare, SaveSource.FromProfile(Profile("agrees", Numbers("alpha", "B.BIN", 3151)), bare), false, false);
        Assert.Equal("file alpha A.BIN 3150\nfile alpha B.BIN 3151\n", NumberStore.Load(Path.Combine(target, "mods")).KeyText);

        var refused = Assert.Throws<SaveCopyRefusedException>(() => ProfileSaves.CopyIn(
            target, bare, SaveSource.FromProfile(Profile("clashes", Numbers("beta", "C.BIN", 3150)), bare), false, false));
        Assert.Contains("number 3150 is alpha's A.BIN in one and beta's C.BIN in the other", refused.Message);
        Assert.False(File.Exists(Path.Combine(target, "SAVEC.DAT")));
    }

    [Fact]
    public void SavesAreNotCopiedIntoOrOutOfARunningProfile()
    {
        string source = Profile("source", ("SAVE/SAVE01.DAT", "one"));
        string target = Profile("target");
        foreach (string running in new[] { source, target })
        {
            Assert.True(RunLock.TryAcquire(running, markStart: true, out RunLock? held, out _));
            using (held)
                Assert.Throws<ProfileBusyException>(() => ProfileSaves.CopyIn(
                    target, Startup, SaveSource.FromProfile(source, Startup), withSettings: false, replace: false));
        }
        Assert.False(Directory.Exists(Path.Combine(target, "SAVE")));
    }
}
