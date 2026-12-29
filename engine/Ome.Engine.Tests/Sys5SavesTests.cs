using System.Buffers.Binary;
using System.Text;
using Ome.Engine.Model;
using Ome.Engine.Persistence;
using Ome.Engine.Sys4;
using Ome.Engine.Text;

/// <summary>
/// SYS5's save files (docs/sys4-format-notes.md, "SYS5's save files"): SYS4's with every character two bytes wide, so
/// that what follows a name lies further on, and strings a cp932 save could not hold.
/// </summary>
public class Sys5SavesTests
{
    // 鷗 (U+9DD7) and é are not in cp932.
    private const string Beyond = "森鷗外é";
    private static readonly NativeSystemTime Timestamp = new(2026, 12, 2, 29, 0, 27, 25, 437);
    private static readonly NativeSaveIdentity Identity = new(NativeSaveMagic.S5SD, 0x20323035, "百千", 3, 30);
    private static readonly NativeSaveMetadata Metadata = Identity.CreateMetadata(Timestamp, 180);

    private static int Int(ReadOnlySpan<byte> data, int at) => BinaryPrimitives.ReadInt32LittleEndian(data[at..]);
    private static string Text(ReadOnlySpan<byte> data) => Encoding.Unicode.GetString(data);

    [Fact]
    public void TheHeaderIsSys4sWithTwoBytesACharacter()
    {
        byte[] file = NativeSaveContainerCodec.Encode(new byte[16], Metadata);

        Assert.Equal("S5SD502 百千\0", Text(file.AsSpan(0, 0x16)));
        Assert.Equal(24, Int(file, 0x1e0));                                             // the payload and its two checksums
        Assert.Equal(2026, BinaryPrimitives.ReadUInt16LittleEndian(file.AsSpan(0x1f8)));
        Assert.Equal((180, 3, 30), (Int(file, 0x208), Int(file, 0x20c), Int(file, 0x210)));
        Assert.Equal(file.Length, 0x228 + Int(file, 0x214) * 4);                        // the frame, then the payload

        Assert.Equal(Metadata, NativeSaveContainerCodec.ReadMetadata(file.AsSpan(0, 0x214)));
        NativeSaveDocument read = NativeSaveContainerCodec.Decode(file);
        Assert.Equal((Metadata, file.Length), (read.Metadata, read.BytesConsumed));
        Assert.Equal(new byte[16], read.Payload);
        Assert.Throws<InvalidDataException>(() => NativeSaveContainerCodec.ReadMetadata(file.AsSpan(0, 0x213)));
    }

    [Fact]
    public void AMagicIsReadInItsGenerationsText()
    {
        Assert.Equal(NativeSaveMagic.S5SD, NativeSaveMagics.Of(Encoding.Unicode.GetBytes("S5SD502 ")));
        Assert.Equal(NativeSaveMagic.S4SD, NativeSaveMagics.Of("S4SD485Q"u8));
        Assert.Null(NativeSaveMagics.Of("S5SD502 "u8));
        Assert.Null(NativeSaveMagics.Of(Encoding.Unicode.GetBytes("S4SD485Q")));
        Assert.Null(NativeSaveMagics.Of("S5"u8));
    }

    /// <summary>AGE appends four NUL characters to the joined strings and keeps the whole dwords.</summary>
    [Theory]
    [InlineData("abc", 4)]                              // 4 characters with the NUL, and 4: 8, in 4 dwords
    [InlineData("ab", 3)]                               // 3 and 4: 7, in 3 and a half
    [InlineData(Beyond, 4)]
    public void ANumberedSaveHoldsItsStringsInUtf16(string text, int dwords)
    {
        NativeNumberedSaveState state = NativeNumberedSaveCodec.Empty([new NativeSavedScriptFrame(-1, 0, [], 1, -1)]) with
        {
            StringGlobals = [text], IntegerGlobals = [7], PointerGlobals = [8], Text = FileText.Utf16,
        };
        byte[] payload = NativeNumberedSaveCodec.Encode(state);
        int strings = 0x5718 + 24 + 4;

        Assert.Equal(dwords, Int(payload, strings));
        Assert.Equal(text + "\0", Text(payload.AsSpan(strings + 4, (text.Length + 1) * 2)));
        Assert.Equal(8, Int(payload, strings + 4 + dwords * 4));
        NativeNumberedSaveState read = NativeNumberedSaveCodec.Decode(payload, text: FileText.Utf16);
        Assert.Equal([text], read.StringGlobals);
        Assert.Equal(payload, NativeNumberedSaveCodec.Encode(read));
    }

    /// <summary>AGE 5.02's graphics record has op 0x264's flag at +0x2e0, before the fields 4.82J has there, and 4.82J's
    /// size (gfx_object_init_default@0x4ddc20). A padding dword keeps what was read.</summary>
    [Fact]
    public void AGraphicsRecordHasTheOneWayFlagBeforeItsLastFields()
    {
        NativeGfxSaveLayout sys4 = NativeGfxSaveLayout.FromRecordSize(0x300), sys5 = NativeGfxSaveLayout.FromRecordSize(0x300, FileText.Utf16);
        Assert.Equal((0x2dc, 0x2dc), (sys4.FieldOffset(0x2cc), sys5.FieldOffset(0x2cc)));
        Assert.Equal((0x2e0, 0x2e4), (sys4.FieldOffset(0x2d0), sys5.FieldOffset(0x2d0)));
        Assert.Equal((0x2f0, 0x2f4), (sys4.FieldOffset(0x2e0), sys5.FieldOffset(0x2e0)));
        Assert.Equal((true, false), (sys4.IsPadding(0x2f4), sys5.IsPadding(0x2f4)));
        Assert.True(sys5.IsPadding(0x2f8) && sys5.IsPadding(0x2fc));

        var gfx = new GfxState();
        gfx.SetSurface(1, 5, -1);
        gfx.BindDraw(0x100, 1, 0, 0, 10, 10, 0, 0);
        gfx.SetTranslationCycle(0x100, 1000, (12, -8, 4), oneWay: true);
        gfx.TryGet(0x100)!.OneShotAnimationControlFlags = 1;
        gfx.TryGet(0x100)!.EvaluatedRotationCache = (0, 0, 1, 0.75);
        byte[] record = NativeGfxPersistenceCodec.Capture(gfx, 0x300, text: FileText.Utf16).Objects.Single().Record;
        Assert.Equal((1000, 1, 1), (Int(record, 0x230), Int(record, 0x2e0), Int(record, 0x2e4)));
        Assert.Equal((12f, 1f, 0.75f), (BitConverter.ToSingle(record, 0x2d0), BitConverter.ToSingle(record, 0x2f0), BitConverter.ToSingle(record, 0x2f4)));

        record[0x2f8] = 0x5a;
        NativeNumberedSaveState state = NativeNumberedSaveCodec.Empty([new NativeSavedScriptFrame(-1, 0, [], 1, -1)], 0x300) with
        {
            GfxObjects = [new NativeSavedGfxObject(0x100, record)], RangeTransformRecord = record, Text = FileText.Utf16,
        };
        GfxPersistenceSnapshot snapshot = NativeGfxPersistenceCodec.Decode(
            NativeNumberedSaveCodec.Decode(NativeNumberedSaveCodec.Encode(state), 0x300, text: FileText.Utf16));
        GfxState.GfxObject restored = snapshot.Objects.Single().Object;
        Assert.True(restored.TranslationCycleOneWay && restored.TranslationCycleEnabled);
        Assert.Equal((1L, 0.75), (restored.OneShotAnimationControlFlags, restored.EvaluatedRotationCache!.Value.Radians));
        var again = new GfxState();
        again.RestorePersistenceSnapshot(snapshot);
        Assert.Equal(record, NativeGfxPersistenceCodec.Capture(again, 0x300, text: FileText.Utf16).Objects.Single().Record);
    }

    [Fact]
    public void TheSharedProfileHoldsItsKeysAndStringsInUtf16()
    {
        var payload = new SharedProfilePayload(
            [], new Dictionary<int, uint> { [0x1234] = 9 }, new Dictionary<int, string> { [0x5678] = Beyond });
        byte[] logical = SharedProfilePayloadCodec.Encode(payload, Metadata);

        // No catalog values; one integer entry of 12 characters and its value; the strings' count and dwords.
        Assert.Equal((0, 1), (Int(logical, 0), Int(logical, 4)));
        Assert.Equal("\u000300001234\0\0\0", Text(logical.AsSpan(8, 24)));
        Assert.Equal((9, 1), (Int(logical, 32), Int(logical, 36)));
        Assert.Equal((10 + Beyond.Length + 1) / 2 + 1, Int(logical, 40));
        Assert.Equal("\u000500005678\0" + Beyond + "\0", Text(logical.AsSpan(44, (11 + Beyond.Length) * 2)));

        SharedProfilePayload read = SharedProfilePayloadCodec.Decode(logical, Metadata);
        Assert.Equal((9u, Beyond), (read.IntegerCells[0x1234], read.StringCells[0x5678]));
    }

    [Fact]
    public void TheReadTextFileHoldsHalfTheEnginesVersion()
    {
        var snapshot = new ReadTextDatabaseSnapshot([new ReadTextScriptRecord(0x92, new uint[] { 1, 0 })]);
        byte[] file = ReadTextDatabaseCodec.Encode(snapshot, Identity);

        Assert.Equal("S3RT50\0\0百千\0", Text(file.AsSpan(0, 0x16)));
        Assert.Equal((1, 0, 1), (Int(file, 0x210), Int(file, 0x214), Int(file, 0x218)));
        Assert.Equal((0x92, 2), (Int(file, 0x21c), Int(file, 0x220)));
        Assert.Equal(0x21c + 12 + 8, file.Length);
        Assert.Equal(new uint[] { 1, 0 }, ReadTextDatabaseCodec.Decode(file, Identity).Records[0x92]);
    }

    [Fact]
    public void TheHistoryTailHoldsItsStringsInUtf16()
    {
        var history = new AdvTextHistory();
        var layout = new AdvTextLayoutSnapshot(0, 0, 0, 0, 0, 0, 0, 0, 0);
        history.RestorePersistenceSnapshot([new AdvTextHistoryEntry(0, 0)],
            [new AdvTextHistoryRecord(AdvTextHistoryRecordKind.Text, 0, layout, AdvTextStyle.Default, Beyond, 0, 0, -1)]);

        NativeTextHistoryCodec.Decoded read = NativeTextHistoryCodec.Decode(
            NativeTextHistoryCodec.Encode(history, text: FileText.Utf16), FileText.Utf16);

        Assert.Equal(Beyond, Assert.Single(read.Records).Text);
    }

    [Fact]
    public void AFolderKeepsTheThreeFilesOfASave()
    {
        string root = Path.Combine(Path.GetTempPath(), "ome-sys5-saves-" + Guid.NewGuid().ToString("N"));
        try
        {
            var store = new DirectoryNativeDatStore(root, Identity);
            store.SaveNumberedFile(1, new byte[8], [1, 2, 3], Timestamp, 180);
            Assert.Equal(Metadata, store.QueryNumberedMetadata(1));
            NativeNumberedSaveFile file = store.LoadNumberedFile(1)!;
            Assert.Equal([1, 2, 3], file.HistoryTail);
            Assert.Equal(Metadata, file.Document.Metadata);
            // A header alone is not a save of this game when the text is another generation's.
            var sys4 = new DirectoryNativeDatStore(root, Identity with { Magic = NativeSaveMagic.S4SD });
            Assert.Throws<InvalidDataException>(() => sys4.QueryNumberedMetadata(1));
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, recursive: true);
        }
    }
}
