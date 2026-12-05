using System.Text;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Xunit;

/// <summary>
/// The BGM sounds the device keeps decoded, in place of a whole file read and decoded at every start of a track
/// (memory check notes §2.7 measured that): a start of a track whose sound is kept reads no file and hands the device
/// no clip, the device is told the same loads and plays as before, and a kept sound stands only for the file as it is
/// now (<see cref="IAssetStore.Version"/>). The native runs over a recording device, and the stores over files a test
/// writes.
/// </summary>
public sealed class AudioKeptBgmTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "ome-keptbgm-" + Guid.NewGuid().ToString("N"));

    public void Dispose()
    {
        if (Directory.Exists(_root)) Directory.Delete(_root, recursive: true);
    }

    private static (AudioRig Rig, TestAudioAssets Assets) Rig(TestAudioAssets? assets = null)
    {
        assets ??= new TestAudioAssets();
        return (new AudioRig(assets: assets), assets);
    }

    // ------------------------------------------------------------------------------------------------- the native

    [Fact]
    public void AStartOfATrackTheDeviceKeepsReadsNothingAndHandsTheDeviceNoClip()
    {
        var (rig, assets) = Rig();
        rig.Audio.PlayBgm(5);
        rig.Audio.RestartBgm(5, 1);                     // op 0xb7 starts the playing track again
        rig.Audio.RestartBgm(5, 0);

        Assert.Equal(["bgm:5"], assets.BgmReads);
        Assert.Equal(["bgm:5"], rig.Device.Decoded);
        // The device is told what it was told when every start brought the file: a load and a play each.
        Assert.Equal(["load 11 Music bgm:5", "play 11 bgm:5 loop 0.0dB",
                      "load 11 Music bgm:5", "play 11 bgm:5 loop 0.0dB",
                      "load 11 Music bgm:5", "play 11 bgm:5 once 0.0dB"], rig.Device.Commands);
        Assert.Equal(["bgm:5"], rig.Device.Kept);
    }

    [Fact]
    public void ALoadReadsItsTrackOnceThoughItStartsItTwice()
    {
        // A load of a save: the scene's reset, the script's start of the track, then the saved track's restore.
        var (rig, assets) = Rig();
        rig.Audio.ResetScene();
        rig.Audio.RestartBgm(7, 1);
        rig.Audio.RestoreSaved(7, new long[10]);

        Assert.Equal(["bgm:7"], assets.BgmReads);
        Assert.Equal(["bgm:7"], rig.Device.Decoded);
        Assert.Equal(["play 11 bgm:7 loop 0.0dB", "play 11 bgm:7 loop 0.0dB"], rig.Device.CommandsStartingWith("play"));
        Assert.Equal(7, rig.Audio.CurrentBgmTrack);
    }

    [Fact]
    public void TwoTracksThatTakeTurnsAreEachReadOnceAlsoAcrossLoads()
    {
        // A field's track and its fights': the fight starts, ends, and the save is loaded (the measured battle cycle).
        const long field = 20, fight = 30;
        var (rig, assets) = Rig();
        rig.Audio.PlayBgm(field);
        for (int cycle = 0; cycle < 3; cycle++)
        {
            rig.Audio.PlayBgm(fight);
            rig.Audio.PlayBgm(field);
            rig.Audio.ResetScene();
            rig.Audio.RestartBgm(field, 1);
            rig.Audio.RestoreSaved(field, new long[10]);
        }

        Assert.Equal(["bgm:20", "bgm:30"], assets.BgmReads);
        Assert.Equal(["bgm:20", "bgm:30"], rig.Device.Decoded);
        Assert.Equal(["bgm:20", "bgm:30"], rig.Device.Kept);
        Assert.Empty(rig.Device.CommandsStartingWith("forget"));
        Assert.Equal(13, rig.Device.PlayedOn(ClassicChannels.Bgm).Count);   // every start still starts
    }

    [Fact]
    public void AThirdTrackForgetsTheOneStartedLongestAgoOnceTheChannelHasLetGoOfIt()
    {
        var (rig, assets) = Rig();
        rig.Audio.PlayBgm(5);
        rig.Audio.PlayBgm(6);
        rig.Device.Commands.Clear();

        rig.Audio.PlayBgm(7);
        Assert.Equal(["load 11 Music bgm:7", "forget bgm:5", "play 11 bgm:7 loop 0.0dB"], rig.Device.Commands);
        Assert.Equal(["bgm:6", "bgm:7"], rig.Device.Kept);
        Assert.Equal(["bgm:7", "bgm:6"], rig.Audio.KeptBgmSoundNames);

        rig.Audio.PlayBgm(6);                           // kept: channel 11's sound changes, nothing is forgotten
        Assert.Equal(["bgm:6", "bgm:7"], rig.Audio.KeptBgmSoundNames);
        rig.Audio.PlayBgm(5);                           // forgotten: read again, and 7 goes
        Assert.Equal(["bgm:5", "bgm:6", "bgm:7", "bgm:5"], assets.BgmReads);
        Assert.Equal(["bgm:5", "bgm:6"], rig.Audio.KeptBgmSoundNames);
        Assert.Equal(["bgm:6", "bgm:5"], rig.Device.Kept);
    }

    [Fact]
    public void TheNativeCountsWhatItsStartsReadAndWhatItKeeps()
    {
        // Two tracks take turns and read nothing; a third pushes the first out, whose next start reads it again.
        var assets = new TestAudioAssets(9) { BgmFileBytes = 100 };
        var (rig, _) = Rig(assets);
        rig.Audio.PlayBgm(5);
        rig.Audio.PlayBgm(6);
        rig.Audio.PlayBgm(5);
        rig.Audio.RestartBgm(5, 1);
        Assert.Equal(new Audio.BgmSoundFacts(Starts: 4, Reads: 2, ReadBytes: 200, Rereads: 0, Forgotten: 0, Kept: 2,
                                             KeptFileBytes: 200), rig.Audio.BgmSoundUse);

        rig.Audio.PlayBgm(7);                           // forgets 6's
        rig.Audio.PlayBgm(6);                           // read again, and forgets 5's
        rig.Audio.PlayBgm(9);                           // no file: no start
        assets.Unreadable.Add("bgm:8");
        rig.Audio.PlayBgm(8);                           // found and not read: no start
        Assert.Equal(new Audio.BgmSoundFacts(Starts: 6, Reads: 4, ReadBytes: 400, Rereads: 1, Forgotten: 2, Kept: 2,
                                             KeptFileBytes: 200), rig.Audio.BgmSoundUse);

        rig.Audio.ResetScene();                         // the counts are the process's
        rig.Audio.ForgetKeptSounds();
        Assert.Equal(new Audio.BgmSoundFacts(Starts: 6, Reads: 4, ReadBytes: 400, Rereads: 1, Forgotten: 3, Kept: 1,
                                             KeptFileBytes: 100), rig.Audio.BgmSoundUse);
    }

    [Fact]
    public void TheDeviceNeverKeepsMoreSoundsThanTheBound()
    {
        var (rig, _) = Rig();
        for (long track = 1; track <= 12; track++)
        {
            rig.Audio.PlayBgm(track);
            rig.Audio.PlayBgm(track % 3 + 1);
            Assert.InRange(rig.Device.Kept.Count, 1, Audio.KeptBgmSounds);
            Assert.Equal(rig.Device.Kept.Order(), rig.Audio.KeptBgmSoundNames.Order());
        }
    }

    [Fact]
    public void AFileThatChangedIsReadAgainAndTheSoundOfTheOldOneForgotten()
    {
        var (rig, assets) = Rig();
        rig.Audio.PlayBgm(5);
        rig.Audio.PlayBgm(6);
        assets.Replace("bgm:5");                        // a loose file took its place, or another language's
        rig.Device.Commands.Clear();

        rig.Audio.PlayBgm(5);
        Assert.Equal(["bgm:5", "bgm:6", "bgm:5"], assets.BgmReads);
        Assert.Equal(["load 11 Music bgm:5", "forget bgm:5", "play 11 bgm:5 loop 0.0dB"], rig.Device.Commands);
        Assert.Equal(["bgm:6", "bgm:5"], rig.Device.Kept);

        // The track that plays, replaced: its next start reads the new file, and the old sound goes with the load.
        assets.Replace("bgm:5");
        rig.Device.Commands.Clear();
        rig.Audio.RestartBgm(5, 1);
        Assert.Equal(["bgm:5", "bgm:6", "bgm:5", "bgm:5"], assets.BgmReads);
        Assert.Equal(["load 11 Music bgm:5", "forget bgm:5", "play 11 bgm:5 loop 0.0dB"], rig.Device.Commands);
        Assert.Equal(["bgm:6", "bgm:5"], rig.Device.Kept);
        rig.Audio.RestartBgm(5, 1);                     // and is kept in its turn
        Assert.Equal(4, assets.BgmReads.Count);
    }

    [Fact]
    public void ALanguageSwitchForgetsEverySoundButChannelElevens()
    {
        var (rig, assets) = Rig();
        rig.Audio.PlayBgm(5);
        rig.Audio.PlayBgm(6);
        rig.Device.Commands.Clear();

        rig.Audio.ForgetKeptSounds();
        Assert.Equal(["forget bgm:5"], rig.Device.Commands);
        Assert.Equal(["bgm:6"], rig.Device.Kept);
        Assert.True(rig.Audio.IsChannelPlaying(ClassicChannels.Bgm));

        // Channel 11 holds its track as before the switch, also after a BGM stop (ops 0xb5 and 0xba play it again).
        rig.Audio.StopBgm();
        rig.Device.Commands.Clear();
        rig.Audio.StartSoundEffect(ClassicChannels.Bgm, 1);
        Assert.Equal(["load 11 Music bgm:6", "play 11 bgm:6 loop 0.0dB"], rig.Device.Commands);
        Assert.Equal(["bgm:5", "bgm:6"], assets.BgmReads);

        rig.Audio.PlayBgm(5);                           // the forgotten one is read again
        Assert.Equal(["bgm:5", "bgm:6", "bgm:5"], assets.BgmReads);
        rig.Audio.ForgetKeptSounds();
        rig.Audio.ForgetKeptSounds();                   // with one sound kept there is nothing to forget
        Assert.Equal(["bgm:5"], rig.Device.Kept);
    }

    [Fact]
    public void AFileWithoutAVersionIsReadAtEveryStartAndOnlyChannelElevensSoundIsKept()
    {
        var (rig, assets) = Rig(new TestAudioAssets { Unversioned = true });
        rig.Audio.PlayBgm(5);
        rig.Audio.RestartBgm(5, 1);
        Assert.Equal(["bgm:5", "bgm:5"], assets.BgmReads);
        Assert.Equal(["bgm:5", "bgm:5"], rig.Device.Decoded);
        Assert.Equal(["load 11 Music bgm:5", "play 11 bgm:5 loop 0.0dB",
                      "load 11 Music bgm:5", "forget bgm:5", "play 11 bgm:5 loop 0.0dB"], rig.Device.Commands);
        Assert.Equal(["bgm:5"], rig.Device.Kept);

        rig.Audio.PlayBgm(6);
        Assert.Equal(["bgm:6"], rig.Device.Kept);

        // The channel's own start needs no file: it plays what the channel holds.
        rig.Audio.StopBgm();
        rig.Audio.StartSoundEffect(ClassicChannels.Bgm, 0);
        Assert.Equal(["bgm:5", "bgm:5", "bgm:6"], assets.BgmReads);
        Assert.Equal("play 11 bgm:6 once 0.0dB", rig.Device.Commands[^1]);
    }

    [Fact]
    public void AFileThatCannotBeReadLeavesThePlayingTrackAndIsTriedAgainAtTheNextStart()
    {
        var (rig, assets) = Rig();
        assets.Unreadable.Add("bgm:9");
        rig.Audio.PlayBgm(5);
        rig.Device.Commands.Clear();

        rig.Audio.PlayBgm(9);
        rig.Audio.RestartBgm(9, 1);
        Assert.Empty(rig.Device.Commands);
        Assert.True(rig.Audio.IsChannelPlaying(ClassicChannels.Bgm));
        Assert.Equal(["bgm:5", "bgm:9", "bgm:9"], assets.BgmReads);
        Assert.Equal(["bgm:5"], rig.Device.Kept);

        assets.Unreadable.Clear();
        rig.Audio.RestartBgm(9, 1);
        Assert.Equal(["load 11 Music bgm:9", "play 11 bgm:9 loop 0.0dB"], rig.Device.Commands);
        Assert.Equal(["bgm:5", "bgm:9"], rig.Device.Kept);
    }

    [Fact]
    public void ASceneResetSendsTheDeviceNothingAndTheKeptSoundsStay()
    {
        // scene_context_init_reset calls no backend, and no file changes at a reset.
        var (rig, assets) = Rig();
        rig.Audio.PlayBgm(5);
        rig.Audio.PlayBgm(6);
        rig.Device.Commands.Clear();

        rig.Audio.ResetScene();
        Assert.Empty(rig.Device.Commands);
        Assert.Equal(["bgm:5", "bgm:6"], rig.Device.Kept);

        rig.Audio.PlayBgm(5);
        rig.Audio.PlayBgm(6);
        Assert.Equal(["bgm:5", "bgm:6"], assets.BgmReads);
    }

    [Fact]
    public void TheFadesRestartTheDucksAndTheMusicRoutesTakeTheKeptSound()
    {
        var (rig, assets) = Rig();
        rig.Audio.PlayBgm(5);
        rig.Device.End(ClassicChannels.Bgm);            // the track ran out
        rig.Tick.Service();
        rig.Audio.FadeBgm(5000, 1000);                  // the arm plays it again, silent
        rig.Advance(2000);
        Assert.True(rig.Audio.TrySetRouteEnabled((int)AudioMixerCategory.Music, false));
        Assert.True(rig.Audio.TrySetRouteEnabled((int)AudioMixerCategory.Music, true));
        rig.Device.End(ClassicChannels.Bgm);
        rig.Tick.Service();
        rig.Audio.PlayVoice(10);                        // the duck's arm plays it again at the duck level

        Assert.Equal(4, rig.Device.PlayedOn(ClassicChannels.Bgm).Count);
        Assert.Equal(["bgm:5"], assets.BgmReads);
        Assert.Equal(["bgm:5", "voice:10"], rig.Device.Decoded);
    }

    [Fact]
    public void Age472sKeptWavePlaysItsRangeAgainAndItsXwmaTrackWhole()
    {
        var assets = new TestAudioAssets { BgmTrackFiles = [7, 1000] };
        var rig = new AudioRig(assets: assets, rules: Ome.Engine.Vm.EngineBuilds.Age472.Rules.Audio);
        rig.Audio.SetBgmPlayRange(0, 126107);
        rig.Audio.SetBgmLoopRange(5000, 121107);
        rig.Audio.PlayBgm(2);                           // a PCM wave
        rig.Audio.PlayBgm(3);                           // xWMA
        rig.Device.Commands.Clear();

        rig.Audio.PlayBgm(2);
        Assert.Equal(["load 33 Music file:7", "range 33 0 126107 5000 121107", "play 33 file:7 loop 0.0dB"],
                     rig.Device.Commands);
        rig.Device.Commands.Clear();
        rig.Audio.PlayBgm(3);
        Assert.Equal(["load 33 Music file:1000", "play 33 file:1000 loop 0.0dB"], rig.Device.Commands);
        Assert.Equal(["file:7", "file:1000"], assets.BgmReads);
        Assert.Equal(["file:7", "file:1000"], rig.Device.Decoded);

        // A sound list's file is a file as any other: the same file under another track number is the kept sound.
        Assert.Equal(0, rig.Audio.ResetSoundList(1));
        Assert.Equal(0x1000001, rig.Audio.AddToSoundList(1, 7));
        rig.Audio.PlayBgm(0x1000001);
        Assert.Equal(["file:7", "file:1000"], assets.BgmReads);
        Assert.Equal("file:7", rig.Device.PlayedOn(33)[^1]);
    }

    // ------------------------------------------------------------------------------------------------- the stores

    private static readonly string[] CatalogFiles = ["BGM005.OGG", "BGM006.OGG", "@"];

    private string Folder(string name)
    {
        string folder = Path.Combine(_root, name);
        Directory.CreateDirectory(folder);
        return folder;
    }

    private static void Write(string path, string text, DateTime? written = null)
    {
        File.WriteAllBytes(path, Encoding.ASCII.GetBytes(text));
        if (written is { } time) File.SetLastWriteTimeUtc(path, time);
    }

    private static readonly DateTime Morning = new(2026, 12, 5, 8, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void AStoresVersionNamesTheFileThatServesTheEntryWithItsSizeAndTime()
    {
        string game = Folder("game"), mod = Folder("mod");
        Write(Path.Combine(game, "DATA.ALF"), "archive", Morning);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Parse(SyntheticCatalog.Build(CatalogFiles));
        var store = new Sys4AssetStore(catalog, game, mod, game);
        AssetEntry track = catalog.ResolveName("BGM005.OGG")!;

        AssetEntry other = catalog.ResolveName("BGM006.OGG")!;

        string archived = Assert.IsType<string>(store.Version(track));
        Assert.Equal(archived, store.Version(track));                           // the same file, the same version
        Assert.Equal(archived, store.Version(other));                           // the same range of it, the same bytes
        // A sound carries its record's name, so two records over one range are still two sounds.
        var resources = new ResourceMap(catalog, store);
        Assert.NotNull(resources.AudioVersion(track));
        Assert.NotEqual(resources.AudioVersion(track), resources.AudioVersion(other));

        // A loose file in the install serves the entry in the archive's place.
        string loose = Path.Combine(game, "BGM005.OGG");
        Write(loose, "loose", Morning);
        string inInstall = Assert.IsType<string>(store.Version(track));
        Assert.NotEqual(archived, inInstall);
        Write(loose, "loose", Morning.AddMinutes(1));                           // written again at its size
        string later = Assert.IsType<string>(store.Version(track));
        Assert.NotEqual(inInstall, later);
        Write(loose, "longer", Morning.AddMinutes(1));                          // another size at the same time
        string longer = Assert.IsType<string>(store.Version(track));
        Assert.NotEqual(later, longer);

        // A mod's loose file, in the root before the install's, serves it in its turn.
        Write(Path.Combine(mod, "bgm005.ogg"), "mod", Morning);
        string modded = Assert.IsType<string>(store.Version(track));
        Assert.NotEqual(longer, modded);
        Assert.Equal("mod", Encoding.ASCII.GetString(store.ReadAll(track)));

        File.Delete(Path.Combine(mod, "bgm005.ogg"));
        Assert.Equal(longer, store.Version(track));
        File.Delete(loose);
        Assert.Equal(archived, store.Version(track));

        // Nothing serves a placeholder, or an entry whose archive is not there.
        Assert.Null(store.Version(catalog.RawSlots.Single(slot => slot.IsPlaceholder)));
        File.Delete(Path.Combine(game, "DATA.ALF"));
        Assert.Null(store.Version(track));
    }

    private sealed class Below : IAssetStore
    {
        public int Reads { get; private set; }
        public Stream Open(AssetEntry entry) => new MemoryStream(ReadAll(entry));
        public byte[] ReadAll(AssetEntry entry)
        {
            Reads++;
            return Encoding.ASCII.GetBytes("below " + entry.Name);
        }
        public string? Version(AssetEntry entry) => "below " + entry.Name;
    }

    [Fact]
    public void ALanguageSwitchGivesAnotherVersionToWhatAnotherFileServesAndReadsNothing()
    {
        string english = Path.Combine(Folder("en"), "BGM005.OGG"), german = Path.Combine(Folder("de"), "BGM005.OGG");
        Write(english, "song", Morning);
        Write(german, "Lied", Morning);
        var below = new Below();
        var store = new LanguageAssetStore(below, new LanguageAssetTable(
            new Dictionary<string, IReadOnlyList<LanguageAssetLayer>>
            {
                ["BGM005.OGG"] = [new LanguageAssetLayer("dub", false, new Dictionary<string, string>
                {
                    ["en"] = english, ["de"] = german,
                })],
            }));
        var served = new List<string>();
        store.Served += (entry, path) => served.Add(path);
        var track = new AssetEntry("BGM005.OGG", "DATA.ALF", 0, 1);
        var other = new AssetEntry("BGM006.OGG", "DATA.ALF", 0, 1);

        Assert.Equal("below BGM005.OGG", store.Version(track));
        store.Select(["en"]);
        string inEnglish = Assert.IsType<string>(store.Version(track));
        Assert.NotEqual("below BGM005.OGG", inEnglish);
        Assert.Equal("below BGM006.OGG", store.Version(other));     // no language file: the store below, as before
        store.Select(["de", "en"]);
        string inGerman = Assert.IsType<string>(store.Version(track));
        Assert.NotEqual(inEnglish, inGerman);
        store.Select(["en"]);
        Assert.Equal(inEnglish, store.Version(track));
        store.Select([]);
        Assert.Equal("below BGM005.OGG", store.Version(track));

        Assert.Empty(served);
        Assert.Equal(0, below.Reads);

        // The store that marks an entry opened passes the version through, and marks nothing.
        var opened = new List<string>();
        var tracking = new CatalogTrackingAssetStore(store, entry => opened.Add(entry.Name));
        store.Select(["en"]);
        Assert.Equal(inEnglish, tracking.Version(track));
        Assert.Empty(opened);
    }

    [Fact]
    public void AStoreThatCannotTellItsFilesApartHasNoVersion()
    {
        IAssetStore store = new NoVersion();
        Assert.Null(store.Version(new AssetEntry("BGM005.OGG", "DATA.ALF", 0, 1)));
        var resources = new ResourceMap(Sys4AssetCatalog.Parse(SyntheticCatalog.Build(CatalogFiles)), store);
        Assert.Null(Assert.IsType<AudioSource>(new ResourceAudioAssets(resources).Bgm(5)).Version);
    }

    private sealed class NoVersion : IAssetStore
    {
        public Stream Open(AssetEntry entry) => new MemoryStream(ReadAll(entry));
        public byte[] ReadAll(AssetEntry entry) => [1, 2, 3];
    }

    /// <summary>The whole way, as a game runs: the catalog, the store over an install and a mod's loose root, the
    /// store that marks an entry opened, the resource map, the game's sounds and the native. A read is an open the
    /// marking store reports.</summary>
    [Fact]
    public void OverAGamesStoreATrackIsReadOnceUntilAnotherFileServesIt()
    {
        string game = Folder("game"), mod = Folder("mod");
        Write(Path.Combine(game, "DATA.ALF"), "archive", Morning);
        Write(Path.Combine(game, "BGM005.OGG"), "five", Morning);
        Write(Path.Combine(game, "BGM006.OGG"), "six", Morning);
        Sys4AssetCatalog catalog = Sys4AssetCatalog.Parse(SyntheticCatalog.Build(CatalogFiles));
        var opened = new List<string>();
        var store = new CatalogTrackingAssetStore(new Sys4AssetStore(catalog, game, mod, game),
                                                  entry => opened.Add(entry.Name));
        var warnings = new List<string>();
        var rig = new AudioRig(assets: new ResourceAudioAssets(new ResourceMap(catalog, store), warnings.Add));

        rig.Audio.PlayBgm(5);
        rig.Audio.PlayBgm(6);
        rig.Audio.PlayBgm(5);
        rig.Audio.RestartBgm(5, 1);
        rig.Audio.RestoreSaved(6, new long[10]);
        Assert.Equal(["BGM005.OGG", "BGM006.OGG"], opened);
        Assert.Equal(["BGM005.OGG", "BGM006.OGG"], rig.Device.Decoded);
        Assert.Equal(5, rig.Device.PlayedOn(ClassicChannels.Bgm).Count);

        // A mod's loose file replaces track 5: its next start reads that file, and the old sound is forgotten.
        Write(Path.Combine(mod, "BGM005.OGG"), "five, by a mod", Morning);
        rig.Device.Commands.Clear();
        rig.Audio.PlayBgm(5);
        Assert.Equal(["BGM005.OGG", "BGM006.OGG", "BGM005.OGG"], opened);
        Assert.Equal(["load 11 Music BGM005.OGG", "forget BGM005.OGG", "play 11 BGM005.OGG loop 0.0dB"],
                     rig.Device.Commands);
        rig.Audio.RestartBgm(5, 1);
        rig.Audio.PlayBgm(6);
        Assert.Equal(3, opened.Count);

        // The install's own file changes under the track that plays (a patch written while the game runs).
        Write(Path.Combine(game, "BGM006.OGG"), "six, patched", Morning.AddHours(1));
        rig.Audio.RestartBgm(6, 1);
        Assert.Equal(["BGM005.OGG", "BGM006.OGG", "BGM005.OGG", "BGM006.OGG"], opened);
        Assert.Equal(["BGM005.OGG", "BGM006.OGG"], rig.Device.Kept.Order());
        Assert.Empty(warnings);
    }
}
