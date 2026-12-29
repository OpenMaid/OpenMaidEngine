using System.Buffers.Binary;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Persistence;
using Ome.Engine.Profiles;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using static GraphicsTestSupport;

/// <summary>
/// AGE 3.37C's saves (docs/sys4-format-notes.md, "Numbered saves, logical layout 2"): a numbered save with script frames
/// and pictures but no retained graphics, what a load does with its pictures, the folder a catalog without a SAVEPATH
/// saves into, and the settings file's keys.
/// </summary>
public class Age337CSavesTests
{
    private const int FramesAt = 0x4e4, FrameSize = 0x414;

    private static readonly SaveRules Rules = EngineBuilds.Age337C.Rules.Saves;

    private static NativeNumberedSaveState State()
        => NativeNumberedSaveCodec.Empty(
            [new NativeSavedScriptFrame(-1, 0, [], 1, 10), new NativeSavedScriptFrame(0, 0x20c, [4, 9], 7, -1)],
            gfxRecordSize: 0) with
        {
            BgmTrackId = 7,
            SoundEffectResourceIds = Enumerable.Range(100, 10).ToArray(),
            IntegerGlobals = [11, 22, 33], FloatGlobals = [1], StringGlobals = ["abc", "戦"],
            PointerGlobals = [44], FloatPointers = [55], StringPointers = [66],
        };

    private static int Int(byte[] payload, int at) => BinaryPrimitives.ReadInt32LittleEndian(payload.AsSpan(at));

    [Fact]
    public void LayoutTwoHasItsFramesAfterThePictureRecordsAndEndsWithTheBanks()
    {
        NativeNumberedSaveState state = State();
        byte[] payload = NativeNumberedSaveCodec.Encode(state);

        Assert.Equal((1, 0, 7), (Int(payload, 0), Int(payload, 4), Int(payload, 8)));      // the cutoff, the owner, the BGM
        Assert.Equal((100, 109), (Int(payload, 0xc), Int(payload, 0x30)));
        Assert.Equal((-1, 0, 0), (Int(payload, 0x34), Int(payload, 0x38), Int(payload, 0x3c)));   // slot 0's picture
        Assert.Equal((0, 0x20c, 2), (Int(payload, FramesAt + FrameSize), Int(payload, FramesAt + FrameSize + 4),
                                     Int(payload, FramesAt + FrameSize + 8)));
        int at = FramesAt + 2 * FrameSize;
        Assert.Equal([3, 1, 2, 1, 1, 1, 11, 22, 33], Enumerable.Range(0, 9).Select(i => Int(payload, at + i * 4)));
        // Native allocates cutoff*0x105 + 0x5ca dwords, the banks, the strings and their length, and leaves out the two of
        // the container's own (0x40d8c0). Strings end at a dword's boundary: abc\0戦\0 is 7 bytes.
        Assert.Equal((0x105 + 0x5ca + 9 + 2 + 1 - 2) * 4, payload.Length);

        NativeNumberedSaveState read = NativeNumberedSaveCodec.Decode(payload, 0, saveLayout: 2);
        Assert.False(read.HoldsRetainedGraphics);
        Assert.Equal((state.IntegerGlobals, state.StringGlobals, state.PointerGlobals),
                     (read.IntegerGlobals, read.StringGlobals, read.PointerGlobals), new Sequences());
        Assert.Equal([4, 9], read.Frames[1].ReturnIndices);
        Assert.Equal(payload, NativeNumberedSaveCodec.Encode(read));
    }

    private sealed class Sequences : IEqualityComparer<(IReadOnlyList<int>, IReadOnlyList<string>, IReadOnlyList<int>)>
    {
        public bool Equals((IReadOnlyList<int>, IReadOnlyList<string>, IReadOnlyList<int>) a,
                           (IReadOnlyList<int>, IReadOnlyList<string>, IReadOnlyList<int>) b)
            => a.Item1.SequenceEqual(b.Item1) && a.Item2.SequenceEqual(b.Item2) && a.Item3.SequenceEqual(b.Item3);

        public int GetHashCode((IReadOnlyList<int>, IReadOnlyList<string>, IReadOnlyList<int>) value) => 0;
    }

    [Fact]
    public void ASaveIsReadInTheLayoutItsVersionNames()
    {
        byte[] payload = NativeNumberedSaveCodec.Encode(State());
        Assert.Throws<InvalidDataException>(() => NativeNumberedSaveCodec.Decode(payload));
        Assert.Throws<InvalidDataException>(() => NativeNumberedSaveCodec.Decode(payload, saveLayout: 1));
        Assert.Throws<InvalidDataException>(() => NativeNumberedSaveCodec.Decode(payload, 0x2d4, saveLayout: 2));
        Assert.Throws<InvalidDataException>(() => NativeNumberedSaveCodec.Encode(
            State() with { GfxObjects = [new NativeSavedGfxObject(1, new byte[0x2d4])] }));
    }

    [Fact]
    public void ANativeSaveOfTheGameAgreesWithItsProfile()
    {
        GameProfileManifest profile = GameProfileRegistry.BuiltIn.Find("bg2")!;
        NativeSaveIdentity identity = profile.Persistence.CreateExpectedNativeIdentity(Rules);
        int[] counts = identity.BankDimensions!.ToArray();
        NativeNumberedSaveState state = State() with
        {
            IntegerGlobals = new int[counts[0]], FloatGlobals = new int[counts[1]],
            StringGlobals = Enumerable.Repeat("", counts[2]).ToArray(), PointerGlobals = new int[counts[3]],
            FloatPointers = new int[counts[4]], StringPointers = new int[counts[5]],
        };
        NativeSaveMetadata metadata = identity.CreateMetadata(new NativeSystemTime(2026, 12, 6, 26, 3, 53, 0, 0), 58);

        NativeSaveInfo info = NativeSaveInfo.Read(
            NativeSaveContainerCodec.Encode(NativeNumberedSaveCodec.Encode(state), metadata), Rules.NumberedSoundEffects);

        Assert.Equal(("337C", 2, 0), (info.VersionStamp, info.Metadata.SaveVersion1, info.Metadata.SaveVersion2));
        Assert.Equal(counts, info.BankCounts);
        Assert.True(info.ReencodedSectionsAgree);
        Assert.True(info.ReencodedBytesAgree);
        Assert.Empty(info.MismatchesWith(identity));
    }

    // ---- the pictures ----

    private static readonly string[] Names = ["A.BIN", "ONE.AGF", "TWO.AGF"];

    private static Graphics Screen(List<string>? printed = null)
    {
        var catalog = Sys4AssetCatalog.Parse(SyntheticCatalog.Build(Names, "S3IC288 "));
        return new Graphics(new ResourceMap(catalog, new Pictures()), new FrameClock(), new Sys4LogicalCanvas(8, 6),
                            print: printed == null ? null : printed.Add, pictures: EngineBuilds.Age337C.Rules.Gfx.Pictures);
    }

    [Fact]
    public void ASaveNamesTheSurfacesPicturesAndALoadBringsTheFlaggedOnesBack()
    {
        Graphics saved = Screen();
        Assert.Null(saved.LoadPictureSurface(60, 1));
        Assert.Null(saved.LoadPictureSurface(61, 2));
        saved.State.SetSurfacePersistenceFlags(60, 1);
        saved.State.SnapshotSurfaceRecords();                   // op 0x71: a save writes this copy
        Assert.Null(saved.LoadPictureSurface(60, 2));           // and nothing of what a page draws after it
        NativeNumberedSaveState state = saved.WriteSaveRecords(State(), 0, []);
        Assert.Equal((1, 1, 0), (Int(state.ResourceRecords, 60 * 12), Int(state.ResourceRecords, 60 * 12 + 4),
                                 Int(state.ResourceRecords, 60 * 12 + 8)));
        Assert.Equal((2, 0), (Int(state.ResourceRecords, 61 * 12), Int(state.ResourceRecords, 61 * 12 + 4)));
        Assert.Equal(-1, Int(state.ResourceRecords, 62 * 12));

        Graphics loaded = Screen();
        Assert.Null(loaded.CreatePictureSurface(61, 5, 5));
        loaded.ReadSaveRecords(NativeGfxPersistenceCodec.Decode(NativeNumberedSaveCodec.Decode(
            NativeNumberedSaveCodec.Encode(state), 0, saveLayout: 2)), releaseAllSurfaces: false);
        Assert.True(loaded.TryGetSurfaceSize(60, out (int W, int H) size));
        Assert.Equal((2, 1), size);                             // ONE.AGF
        Assert.True(loaded.TryGetSurfaceSize(61, out size));
        Assert.Equal((5, 5), size);                             // not flagged: the surface it finds stays
        Assert.False(loaded.TryGetSurfaceSize(62, out _));
    }

    /// <summary>The surfaces native makes for itself (the screen's, a layout's, a transition's copy) leave no trace in
    /// the records: only what a script loads, creates or draws into does.</summary>
    [Fact]
    public void TheEnginesOwnSurfacesAreNotInTheRecords()
    {
        Graphics graphics = Screen();
        Assert.Null(graphics.LoadPictureSurface(22, 1));
        Assert.Null(graphics.CreateOwnPictureSurface(22, 4, 4));     // a layout on a slot that had a picture
        Assert.Null(graphics.CreateOwnPictureSurface(32, 8, 6));
        Assert.Null(graphics.CreatePictureSurface(60, 4, 4));
        graphics.State.SnapshotSurfaceRecords();
        byte[] records = graphics.State.CapturePictureRecords();
        Assert.Equal((1, 0), (Int(records, 22 * 12), Int(records, 22 * 12 + 8)));
        Assert.Equal((-1, 1), (Int(records, 60 * 12), Int(records, 60 * 12 + 8)));
        Assert.All(Enumerable.Range(0, 100).Except([22, 60]),
                   slot => Assert.Equal((-1, 0, 0), (Int(records, slot * 12), Int(records, slot * 12 + 4),
                                                     Int(records, slot * 12 + 8))));
        Assert.True(graphics.TryGetSurfaceSize(22, out (int W, int H) size));
        Assert.Equal((4, 4), size);
    }

    /// <summary>Op 0x1af reads a thumbnail with a picture load's own loader, and native says 0 of a file that is no
    /// picture too, whose surface goes.</summary>
    [Fact]
    public void AThumbnailIsAPictureWithoutAResource()
    {
        string root = Directory.CreateTempSubdirectory("ome-337c-thumbnail").FullName;
        try
        {
            NativeSaveIdentity identity = GameProfileRegistry.BuiltIn.Find("bg2")!.Persistence.CreateExpectedNativeIdentity(Rules);
            var store = new DirectoryNativeDatStore(root, identity);
            store.SaveNumberedThumbnail(4, NumberedThumbnailCodec.Encode(Image(2, 1, (x, _) => [10, 20, (byte)x, 255])));
            store.SaveNumberedThumbnail(5, [0x42, 0x4d, 1]);
            var saves = new SavesAndSettings(store: store);
            Graphics graphics = Screen();
            Assert.Null(graphics.CreatePictureSurface(60, 5, 5));
            Assert.Null(graphics.SetPictureClip(60, 0, 0, 1, 1));

            Assert.Equal(0, saves.LoadThumbnail(graphics, 4, 60));
            Assert.Equal((-1, 0), Record(graphics, 60));
            Assert.Equal((2, 1, 0), graphics.QueryPictureSurface(60));
            Assert.Null(graphics.FillPictureRect(60, 0, 0, 2, 1, 0xff0000));      // the clip is the thumbnail's
            Assert.Equal(255, graphics.SurfacePixels(60)!.Pixels[4]);

            Assert.Null(graphics.CreatePictureSurface(60, 5, 5));
            Assert.Equal(0, saves.LoadThumbnail(graphics, 5, 60));
            Assert.Equal(-1, Record(graphics, 60).Resource);
            Assert.False(graphics.TryGetSurfaceSize(60, out _));

            Assert.Equal(1, saves.LoadThumbnail(graphics, 6, 60));                // no file: nothing changes
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }

    private static (int Resource, int Written) Record(Graphics graphics, int slot)
    {
        graphics.State.SnapshotSurfaceRecords();
        byte[] records = graphics.State.CapturePictureRecords();
        return (Int(records, slot * 12), Int(records, slot * 12 + 8));
    }

    [Fact]
    public void ALoadGoesOnPastAPictureItCannotRead()
    {
        var printed = new List<string>();
        Graphics graphics = Screen(printed);
        graphics.ReadSaveRecords(new GfxPersistenceSnapshot(
            [new GfxSurfacePersistenceState(60, 99, -1, false, true), new GfxSurfacePersistenceState(61, 2, -1, false, true)],
            [], 0, 0, new GfxState.GfxObject()), releaseAllSurfaces: false);
        Assert.Contains("surface 60", Assert.Single(printed));
        Assert.True(graphics.TryGetSurfaceSize(61, out _));
    }

    private sealed class Pictures : IAssetStore
    {
        public Stream Open(AssetEntry entry) => new MemoryStream(ReadAll(entry));
        public byte[] ReadAll(AssetEntry entry)
            => PngWriter.Write(Image(entry.Name == "ONE.AGF" ? 2 : 3, 1, (_, _) => [1, 2, 3, 255]));
        public (byte[] Bytes, bool Png) ReadImage(AssetEntry entry) => (ReadAll(entry), true);
    }

    // ---- the shared SAVE.DAT ----

    /// <summary>Below SaveVersion 2.10 the table of seen resources is written as it is in memory (0x40d290): a dword per
    /// catalog slot, index * 0x53d6f99 + 0xb0b0b0b0 for a seen one, whose low word alone is tested.</summary>
    [Fact]
    public void TheSharedSaveHoldsTheSeenMarksAsTheyAre()
    {
        NativeSaveIdentity identity = GameProfileRegistry.BuiltIn.Find("bg2")!.Persistence.CreateExpectedNativeIdentity(Rules);
        NativeSaveMetadata metadata = identity.CreateMetadata(new NativeSystemTime(2026, 12, 6, 26, 3, 53, 0, 0), 58);
        var profile = new SharedProfile();
        profile.ConfigureCatalogUnlockSlots(6);
        profile.MarkCatalogResourceOpened(0);
        profile.MarkCatalogResourceOpened(5);

        byte[] file = SharedProfilePayloadCodec.Encode(profile.Snapshot(), metadata);

        Assert.Equal([6, unchecked((int)0xb0b0b0b0), 0, 0, 0, 0, unchecked((int)(5 * 0x53d6f99u + 0xb0b0b0b0u))],
                     Enumerable.Range(0, 7).Select(i => Int(file, i * 4)));
        // A mark that native read and wrote again has kept its low word and that word's sign.
        BinaryPrimitives.WriteInt32LittleEndian(file.AsSpan(4), unchecked((short)0xb0b0));
        var loaded = new SharedProfile();
        loaded.Replace(SharedProfilePayloadCodec.Decode(file, metadata));
        Assert.Equal([0u, 5u], loaded.UnlockedCatalogResources());
    }

    // ---- files ----

    /// <summary>set:SavePath's default is SAVE. AGE 0.87D has no such setting, and its catalog states no SAVEVERSION
    /// either.</summary>
    [Theory]
    [InlineData("200", null, "SAVE")]
    [InlineData("200", @"Own\Place", "Own/Place")]   // the catalog's separator is Windows', the folder's the platform's
    [InlineData("200", "", "")]
    [InlineData(null, null, "")]
    public void ACatalogWithoutASavePathSavesIntoTheEnginesDefault(string? saveVersion, string? savePath, string folder)
    {
        var pairs = new List<(string, string)>();
        if (saveVersion != null) pairs.Add(("SAVEVERSION", saveVersion));
        if (savePath != null) pairs.Add(("SAVEPATH", savePath));
        Sys4StartupSettings settings = Sys4AssetCatalog.Parse(
            SyntheticCatalog.Build(["A.BIN"], pairs.ToArray(), "S3IC288 ", "x")).StartupSettings;
        string root = Path.Combine(Path.GetTempPath(), "ome-337c-saves");
        Assert.Equal(Path.GetFullPath(Path.Combine(root, folder)).TrimEnd(Path.DirectorySeparatorChar),
                     Sys4PersistencePaths.ResolveProfileOverride(settings, root).SaveDirectory.TrimEnd(Path.DirectorySeparatorChar));
    }

    /// <summary>The keys of the SYS3REG.INI native 3.37C writes, in its order.</summary>
    [Fact]
    public void TheSettingsAreTheBuildsOwn()
    {
        Assert.Equal(
            [
                "display:UseDirectDrawEmuration", "display:UseWideSurface", "display:ScreenMode", "display:FullScreenBit",
                "display:UseIVideoWindow",
                "sound:Sound", "sound:Music", "sound:SE", "sound:Voice", "sound:UseDirectSound",
                "sound:UseDirectSoundEmuration", "sound:DirectSoundCooperativeLevel", "sound:Volume0", "sound:Volume1",
                "sound:Volume2", "sound:Volume3", "sound:MusicFadeOnVoicePlaying", "sound:MusicFadeOnVoicePlayingVolume",
                "message:Font", "message:RMouseEvent", "message:MessageSpeed", "message:MesWinAlpha", "message:UseAntiFont",
                "message:AutoMessageTime0", "message:AutoMessageTime1", "message:ReadTextSkip",
                "system:SaveBMPPath", "system:UseMMX", "system:EffectSkipOnClick", "system:OutErrorLog",
            ],
            EngineBuilds.Age337C.Rules.Settings.BoundKeys.Select(key => $"{key.Section}:{key.Key}"));
    }
}
