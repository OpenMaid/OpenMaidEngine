using Ome.Engine.Persistence;
using System.Buffers.Binary;

public class NativeSaveDiffTests
{
    private const int GfxRecordSize = 0x2e4;

    private static readonly NativeSaveMetadata Metadata = new(
        NativeSaveMagic.S4SD, 1, "test", new NativeSystemTime(2026, 11, 0, 8, 12, 0, 0, 0), 100, 3, 10);

    private static NativeNumberedSaveState BaseState()
        => NativeNumberedSaveCodec.Empty(
               [new NativeSavedScriptFrame(-1, 0x10, new[] { 4 }, 8, -1)], GfxRecordSize) with
           {
               BgmTrackId = 5,
               IntegerGlobals = new[] { 0, 1, 2, 3 },
               StringGlobals = new[] { "a", "b" },
               GfxObjects = [new NativeSavedGfxObject(0xc382, new byte[GfxRecordSize])],
           };

    // Each container gets its own random transform seed, so the files differ even for equal payloads.
    private static NativeSaveDocument Container(NativeNumberedSaveState state, NativeSaveMetadata? metadata = null)
        => NativeSaveContainerCodec.Decode(
            NativeSaveContainerCodec.Encode(NativeNumberedSaveCodec.Encode(state), metadata ?? Metadata));

    [Fact]
    public void EqualPayloadsMatchWhateverTheirEncoding()
    {
        NativeSaveComparison comparison = NativeSaveDiff.Compare(Container(BaseState()), Container(BaseState()));

        Assert.True(comparison.Numbered);
        Assert.Empty(comparison.Differences);
    }

    [Fact]
    public void NumberedSavesDifferBySectionKeyAndField()
    {
        NativeNumberedSaveState a = BaseState();
        byte[] surfaces = (byte[])a.SurfaceRecords.Clone();
        BinaryPrimitives.WriteInt32LittleEndian(surfaces.AsSpan(0x20 * 20 + 16), 1);   // slot 0x20's created flag
        byte[] gfx = new byte[GfxRecordSize];
        BinaryPrimitives.WriteInt32LittleEndian(gfx.AsSpan(0x58), 400);
        NativeNumberedSaveState b = a with
        {
            BgmTrackId = 6,
            SurfaceRecords = surfaces,
            IntegerGlobals = new[] { 0, 1, 0x320a, 3 },
            StringGlobals = new[] { "a", "c" },
            GfxObjects = [new NativeSavedGfxObject(0xc382, gfx), new NativeSavedGfxObject(0xc44b, gfx)],
        };

        NativeSaveComparison comparison = NativeSaveDiff.Compare(
            Container(a), Container(b, Metadata with { AccumulatedPlaySeconds = 160 }));

        Assert.True(comparison.Numbered);
        Assert.Equal(
            new[]
            {
                new NativeSaveDifference(NativeSaveDiff.Metadata, 0, "play-seconds", "100", "160"),
                new NativeSaveDifference(NativeSaveDiff.Header, 0, "bgm", "5", "6"),
                new NativeSaveDifference(NativeSaveDiff.SurfaceRecords, 0x20, "created", "0", "1"),
                new NativeSaveDifference(NativeSaveDiff.IntegerGlobals, 2, "", "2", "12810 (0x320a)"),
                new NativeSaveDifference(NativeSaveDiff.StringGlobals, 1, "", "\"b\"", "\"c\""),
                new NativeSaveDifference(NativeSaveDiff.GfxObjects, 0xc382, "+0x58", "0", "400 (0x190)"),
                new NativeSaveDifference(NativeSaveDiff.GfxObjects, 0xc44b, "present", "no", "yes"),
            },
            comparison.Differences);
    }

    /// <summary>AGE 4.82J's aligned record has padding dwords that native never writes (NativeGfxSaveLayout.IsPadding):
    /// what its memory held there is no difference.</summary>
    [Fact]
    public void TheAlignedRecordsPaddingIsNotCompared()
    {
        const int size = NativeGfxSaveLayout.AlignedMatrixRecordSize;
        byte[] Record(int junk, int translationX)
        {
            byte[] record = new byte[size];
            foreach (int at in new[] { 0x6c, 0x254, 0x258, 0x25c, 0x2f4, 0x2f8, 0x2fc })
                BinaryPrimitives.WriteInt32LittleEndian(record.AsSpan(at), junk);
            BinaryPrimitives.WriteInt32LittleEndian(record.AsSpan(0x1a0), translationX);
            return record;
        }
        NativeNumberedSaveState State(int junk, int translationX)
            => NativeNumberedSaveCodec.Empty([new NativeSavedScriptFrame(-1, 0x10, new[] { 4 }, 8, -1)], size) with
            {
                GfxObjects = [new NativeSavedGfxObject(0xc382, Record(junk, translationX))],
                RangeTransformRecord = Record(junk, 0),
            };

        Assert.Empty(NativeSaveDiff.Compare(Container(State(0x77a94f70, 7)), Container(State(0, 7))).Differences);
        Assert.Equal([new NativeSaveDifference(NativeSaveDiff.GfxObjects, 0xc382, "+0x1a0", "7", "8")],
                     NativeSaveDiff.Compare(Container(State(0x77a94f70, 7)), Container(State(0, 8))).Differences);
        Assert.Equal([0x6c, 0x254, 0x258, 0x25c, 0x2f4, 0x2f8, 0x2fc],
                     Enumerable.Range(0, size / 4).Select(i => i * 4)
                         .Where(NativeGfxSaveLayout.FromRecordSize(size).IsPadding));
        Assert.False(NativeGfxSaveLayout.FromRecordSize(GfxRecordSize).IsPadding(0x6c));
    }

    /// <summary>Two shared SAVE.DAT files compare by their cells and unlocks: the unlock tables' words are
    /// encrypted under each session's key, and the tail, which differs here, is heap residue.</summary>
    [Fact]
    public void SharedProfilesCompareByTheirCellsAndUnlocksNotTheirWords()
    {
        static NativeSaveDocument Shared(uint cell, string text, long[] seen, uint residue)
        {
            var profile = new SharedProfile();
            profile.ConfigureCatalogUnlockSlots(16);
            foreach (long id in seen) profile.MarkCatalogResourceOpened(id);
            SharedProfilePayload snapshot = profile.Snapshot();
            var payload = new SharedProfilePayload(
                snapshot.CatalogCompatibilityValues, new Dictionary<int, uint> { [0x20] = cell, [0x30] = 7 },
                new Dictionary<int, string> { [0x40] = text }, snapshot.ExtendedSelectorCounts,
                snapshot.ExtendedValues, [0, residue, 0, 0, 0, 0, 0, 0, 0]);
            return NativeSaveContainerCodec.Decode(NativeSaveContainerCodec.Encode(
                SharedProfilePayloadCodec.Encode(payload, Metadata), Metadata));
        }

        NativeSaveComparison same = NativeSaveDiff.Compare(Shared(1, "a", [2, 5], 0), Shared(1, "a", [2, 5], 9));
        Assert.True(same.SharedProfile);
        Assert.Empty(same.Differences);

        NativeSaveComparison comparison =
            NativeSaveDiff.Compare(Shared(1, "a", [2, 5], 0), Shared(3, "b", [2, 6], 0));
        Assert.True(comparison.SharedProfile);
        Assert.False(comparison.Numbered);
        Assert.Equal(
            new[]
            {
                new NativeSaveDifference(NativeSaveDiff.SharedIntegers, 0x20, "", "1", "3"),
                new NativeSaveDifference(NativeSaveDiff.SharedStrings, 0x40, "", "\"a\"", "\"b\""),
                new NativeSaveDifference(NativeSaveDiff.Unlocks, 5, "seen", "yes", "no"),
                new NativeSaveDifference(NativeSaveDiff.Unlocks, 6, "seen", "no", "yes"),
            },
            comparison.Differences);
    }

    [Fact]
    public void SavesOfTheBanksAloneCompareByBankWithoutTheirPointers()
    {
        static NativeSaveDocument Banks(int cell, float number, string text, int pointer)
            => NativeSaveContainerCodec.Decode(NativeSaveContainerCodec.Encode(
                NativeBanksSaveCodec.Encode(new NativeBanks([7, cell, 9], [BitConverter.SingleToInt32Bits(number)], [text],
                                                            [pointer], [pointer], [pointer])),
                Metadata with { Magic = NativeSaveMagic.S3SD }));

        // Native writes a pointer as an address of the running process, and the port the cell it points at.
        NativeSaveComparison equal = NativeSaveDiff.Compare(
            Banks(8, 1.5f, "a", 0x01ab2340), Banks(8, 1.5f, "a", 3), soundEffects: 0);
        Assert.True(equal.Banks);
        Assert.False(equal.Numbered);
        Assert.Empty(equal.Differences);

        NativeSaveComparison changed = NativeSaveDiff.Compare(
            Banks(8, 1.5f, "a", 0), Banks(-1, 2.5f, "b", 0), soundEffects: 0);
        Assert.Equal([(NativeSaveDiff.IntegerGlobals, 1L), (NativeSaveDiff.FloatGlobals, 0L), (NativeSaveDiff.StringGlobals, 0L)],
                     changed.Differences.Select(difference => (difference.Section, difference.Key)));
    }

    [Fact]
    public void PayloadsThatAreNotNumberedSavesCompareByDword()
    {
        byte[] a = new byte[16], b = new byte[16];
        BinaryPrimitives.WriteInt32LittleEndian(b.AsSpan(8), -2);
        NativeSaveDocument left = NativeSaveContainerCodec.Decode(NativeSaveContainerCodec.Encode(a, Metadata));
        NativeSaveDocument right = NativeSaveContainerCodec.Decode(NativeSaveContainerCodec.Encode(b, Metadata));

        NativeSaveComparison comparison = NativeSaveDiff.Compare(left, right);

        Assert.False(comparison.Numbered);
        Assert.NotNull(comparison.NumberedDecodeError);
        Assert.Equal(
            new[] { new NativeSaveDifference(NativeSaveDiff.Payload, 0, "+0x8", "0", "-2") },
            comparison.Differences);
    }
}
