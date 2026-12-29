using System.Buffers.Binary;

namespace Ome.Engine.Persistence;

/// <summary>One differing value between two saves. <see cref="Key"/> is the slot, index, frame or handle within the
/// section, and <see cref="Field"/> names the value inside it (a record field or a byte offset).</summary>
public sealed record NativeSaveDifference(string Section, long Key, string Field, string A, string B);

/// <summary>The differences between two decoded saves. <see cref="Numbered"/> is false when either payload is not a
/// numbered save (layout 3), and <see cref="NumberedDecodeError"/> says why. Two shared profiles (SAVE.DAT) are then
/// compared by their cells and unlocks (<see cref="SharedProfile"/> true), and two saves of the banks alone bank by bank
/// (<see cref="Banks"/> true); other payloads dword by dword in the section "payload".</summary>
public sealed record NativeSaveComparison(
    bool Numbered,
    string? NumberedDecodeError,
    IReadOnlyList<NativeSaveDifference> Differences,
    bool SharedProfile = false,
    bool Banks = false);

/// <summary>
/// Compares two native save containers by their decoded payloads. Files cannot be compared directly: the reversible
/// transform's seed is random and the LZSS encoders choose different matches. Numbered saves are compared section by
/// section, so a difference reads as "surface 0x20 created" or "int-global 0x320a" rather than a payload offset.
/// </summary>
public static class NativeSaveDiff
{
    public const string Metadata = "metadata";
    public const string Header = "header";
    public const string SoundEffects = "sfx";
    public const string ResourceRecords = "resource";
    public const string SurfaceRecords = "surface";
    public const string Frames = "frame";
    public const string IntegerGlobals = "int-global";
    public const string FloatGlobals = "float-global";
    public const string StringGlobals = "string-global";
    public const string PointerGlobals = "pointer-global";
    public const string FloatPointers = "float-pointer";
    public const string StringPointers = "string-pointer";
    public const string GfxObjects = "gfx";
    public const string RangeTransform = "range-transform";
    public const string SharedIntegers = "shared-int";
    public const string SharedStrings = "shared-string";
    public const string Unlocks = "unlock";
    public const string Payload = "payload";

    /// <summary>Every section, in report order.</summary>
    public static readonly IReadOnlyList<string> Sections =
    [
        Metadata, Header, SoundEffects, ResourceRecords, SurfaceRecords, Frames, IntegerGlobals, FloatGlobals,
        StringGlobals, PointerGlobals, FloatPointers, StringPointers, GfxObjects, RangeTransform, SharedIntegers,
        SharedStrings, Unlocks, Payload,
    ];

    /// <summary>
    /// The bank sections a build's layout 3 leaves unwritten in a save of <paramref name="minorVersion"/>: the string
    /// pointers always, and the float globals and float pointers unless the build keeps them
    /// (<see cref="SaveRules.KeepsFloatSections"/>). Native allocates its save buffer without clearing it, so such a
    /// section holds whatever the heap held, and a difference in it says nothing about the game's state.
    /// </summary>
    public static IReadOnlyList<string> UnwrittenSections(SaveRules rules, int minorVersion)
    {
        ArgumentNullException.ThrowIfNull(rules);
        return rules.KeepsFloatSections(minorVersion)
            ? [StringPointers]
            : [FloatGlobals, FloatPointers, StringPointers];
    }

    // The 20-byte surface record (docs/sys4-format-notes.md, "Surface-record bookkeeping").
    private static readonly string[] SurfaceFields = ["id", "key", "reload", "lifecycle", "created"];
    private const int SurfaceRecordSize = 20;
    // The 12-byte picture record of the builds before retained graphics, which SYS4's saves still hold.
    private static readonly string[] PictureFields = ["id", "reload", "written"];
    private const int ResourceRecordSize = 12;

    /// <param name="unwritten">Sections of a numbered save to leave out of the comparison
    /// (<see cref="UnwrittenSections"/>); null compares every section.</param>
    /// <param name="soundEffects">The sound-effect ids the engine build's numbered save holds
    /// (<see cref="SaveRules.NumberedSoundEffects"/>); 0 for a build whose saves hold no scene.</param>
    public static NativeSaveComparison Compare(NativeSaveDocument a, NativeSaveDocument b,
                                               IReadOnlyCollection<string>? unwritten = null,
                                               int soundEffects = NativeNumberedSaveState.ClassicSoundEffectCount)
    {
        ArgumentNullException.ThrowIfNull(a);
        ArgumentNullException.ThrowIfNull(b);
        var differences = new List<NativeSaveDifference>();
        CompareMetadata(a.Metadata, b.Metadata, differences);
        NativeNumberedSaveState? left = null, right = null;
        string? error = null;
        try
        {
            if (soundEffects == 0) throw new InvalidDataException("the build's saves hold no scene");
            left = NativeNumberedSaveCodec.Decode(a.Payload, soundEffects: soundEffects, saveLayout: a.Metadata.SaveVersion1,
                                                  text: a.Metadata.Text);
            right = NativeNumberedSaveCodec.Decode(b.Payload, soundEffects: soundEffects, saveLayout: b.Metadata.SaveVersion1,
                                                   text: b.Metadata.Text);
        }
        catch (InvalidDataException exception)
        {
            error = exception.Message;
        }
        if (left is null || right is null)
        {
            if (CompareShared(a, b, differences)) return new NativeSaveComparison(false, error, differences, true);
            if (TryDecodeBanks(a.Payload) is { } x && TryDecodeBanks(b.Payload) is { } y)
            {
                CompareBanks(x, y, differences);
                return new NativeSaveComparison(false, error, differences, Banks: true);
            }
            CompareDwords(Payload, 0, a.Payload, b.Payload, differences);
            return new NativeSaveComparison(false, error, differences);
        }
        CompareNumbered(left, right, differences);
        if (unwritten is { Count: > 0 })
            differences.RemoveAll(difference => unwritten.Contains(difference.Section));
        return new NativeSaveComparison(true, null, differences);
    }

    /// <summary>A payload as the six banks alone (<see cref="NativeBanksSaveCodec"/>), or null when it is not one.
    /// </summary>
    internal static NativeBanks? TryDecodeBanks(byte[] payload)
    {
        try
        {
            return NativeBanksSaveCodec.Decode(payload);
        }
        catch (InvalidDataException)
        {
            return null;
        }
    }

    // The three pointer banks are left out: native writes the running process's addresses, and the port cell indices.
    private static void CompareBanks(NativeBanks a, NativeBanks b, List<NativeSaveDifference> d)
    {
        CompareInts(IntegerGlobals, a.Integers, b.Integers, d);
        CompareBank(FloatGlobals, a.Floats, b.Floats, bits => BitConverter.Int32BitsToSingle(bits).ToString("R"), d);
        CompareBank(StringGlobals, a.Strings, b.Strings, text => Quote(text), d);
    }

    private static void CompareMetadata(NativeSaveMetadata a, NativeSaveMetadata b, List<NativeSaveDifference> d)
    {
        Add(d, Metadata, 0, "magic", a.Magic.ToString(), b.Magic.ToString());
        Add(d, Metadata, 0, "compatibility-id", Hex(a.CompatibilityId), Hex(b.CompatibilityId));
        Add(d, Metadata, 0, "game-id", a.GameId, b.GameId);
        Add(d, Metadata, 0, "timestamp", Timestamp(a.Timestamp), Timestamp(b.Timestamp));
        Add(d, Metadata, 0, "play-seconds", a.AccumulatedPlaySeconds.ToString(), b.AccumulatedPlaySeconds.ToString());
        Add(d, Metadata, 0, "save-version-1", a.SaveVersion1.ToString(), b.SaveVersion1.ToString());
        Add(d, Metadata, 0, "save-version-2", a.SaveVersion2.ToString(), b.SaveVersion2.ToString());
    }

    private static void CompareNumbered(NativeNumberedSaveState a, NativeNumberedSaveState b,
                                        List<NativeSaveDifference> d)
    {
        Add(d, Header, 0, "frame-cutoff", (a.Frames.Count - 1).ToString(), (b.Frames.Count - 1).ToString());
        Add(d, Header, 0, "saved-frame-owner", a.SavedFrameOwner.ToString(), b.SavedFrameOwner.ToString());
        Add(d, Header, 0, "bgm", Value(a.BgmTrackId), Value(b.BgmTrackId));
        Add(d, Header, 0, "gfx-record-size", Hex(a.GraphicsRecordSize), Hex(b.GraphicsRecordSize));
        CompareInts(SoundEffects, a.SoundEffectResourceIds, b.SoundEffectResourceIds, d);
        CompareRecords(ResourceRecords, a.ResourceRecords, b.ResourceRecords, ResourceRecordSize, PictureFields, d);
        CompareRecords(SurfaceRecords, a.SurfaceRecords, b.SurfaceRecords, SurfaceRecordSize, SurfaceFields, d);
        CompareFrames(a.Frames, b.Frames, d);
        CompareInts(IntegerGlobals, a.IntegerGlobals, b.IntegerGlobals, d);
        CompareBank(FloatGlobals, a.FloatGlobals, b.FloatGlobals,
                    bits => BitConverter.Int32BitsToSingle(bits).ToString("R"), d);
        CompareBank(StringGlobals, a.StringGlobals, b.StringGlobals, text => Quote(text), d);
        CompareInts(PointerGlobals, a.PointerGlobals, b.PointerGlobals, d);
        CompareInts(FloatPointers, a.FloatPointers, b.FloatPointers, d);
        CompareInts(StringPointers, a.StringPointers, b.StringPointers, d);
        CompareGfx(a, b, d);
        Add(d, RangeTransform, 0, "first", Hex(a.RangeTransformFirst), Hex(b.RangeTransformFirst));
        Add(d, RangeTransform, 0, "count", a.RangeTransformCount.ToString(), b.RangeTransformCount.ToString());
        CompareDwords(RangeTransform, 0, a.RangeTransformRecord, b.RangeTransformRecord, d, GfxPadding(a, b));
    }

    /// <summary>
    /// Two shared profiles (SAVE.DAT, docs/sys4-format-notes.md, "Shared SAVE.DAT logical payload"), by what they
    /// hold: the integer and string cells, and the resources the unlock tables mark seen. Their words cannot be
    /// compared: each session encrypts the unlock tables under a key of its own, and the tail after the last section
    /// is heap residue native's reader ignores. False, with nothing added, when either payload is not one.
    /// </summary>
    private static bool CompareShared(NativeSaveDocument a, NativeSaveDocument b, List<NativeSaveDifference> d)
    {
        SharedProfile left = new(), right = new();
        try
        {
            left.Replace(SharedProfilePayloadCodec.Decode(a.Payload, a.Metadata));
            right.Replace(SharedProfilePayloadCodec.Decode(b.Payload, b.Metadata));
        }
        catch (InvalidDataException)
        {
            return false;
        }
        foreach (int address in left.IntegerCells.Keys.Union(right.IntegerCells.Keys).Order())
            Add(d, SharedIntegers, address, "",
                left.IntegerCells.TryGetValue(address, out uint x) ? Value(unchecked((int)x)) : "absent",
                right.IntegerCells.TryGetValue(address, out uint y) ? Value(unchecked((int)y)) : "absent");
        foreach (int address in left.StringCells.Keys.Union(right.StringCells.Keys).Order())
            Add(d, SharedStrings, address, "",
                left.StringCells.TryGetValue(address, out string? x) ? Quote(x) : "absent",
                right.StringCells.TryGetValue(address, out string? y) ? Quote(y) : "absent");
        var seenA = left.UnlockedCatalogResources().ToHashSet();
        var seenB = right.UnlockedCatalogResources().ToHashSet();
        foreach (uint id in seenA.Union(seenB).Order())
            Add(d, Unlocks, id, "seen", seenA.Contains(id) ? "yes" : "no", seenB.Contains(id) ? "yes" : "no");
        return true;
    }

    private static void CompareFrames(IReadOnlyList<NativeSavedScriptFrame> a, IReadOnlyList<NativeSavedScriptFrame> b,
                                      List<NativeSaveDifference> d)
    {
        int common = Math.Min(a.Count, b.Count);
        for (int i = 0; i < common; i++)
        {
            NativeSavedScriptFrame x = a[i], y = b[i];
            Add(d, Frames, i, "parent", x.ParentContext.ToString(), y.ParentContext.ToString());
            Add(d, Frames, i, "script", Hex(x.ScriptId), Hex(y.ScriptId));
            Add(d, Frames, i, "resume", Hex(x.ResumeIndex), Hex(y.ResumeIndex));
            Add(d, Frames, i, "call-target", Value(x.CallTargetIndex), Value(y.CallTargetIndex));
            Add(d, Frames, i, "returns", Returns(x), Returns(y));
        }
        for (int i = common; i < a.Count; i++) Add(d, Frames, i, "present", "yes", "no");
        for (int i = common; i < b.Count; i++) Add(d, Frames, i, "present", "no", "yes");
    }

    private static string Returns(NativeSavedScriptFrame frame)
        => "[" + string.Join(",", frame.ReturnIndices.Select(index => Hex(index)))
           + (frame.StoppedAtUnmatchedReturn ? ",-1" : "") + "]";

    private static void CompareGfx(NativeNumberedSaveState a, NativeNumberedSaveState b, List<NativeSaveDifference> d)
    {
        Func<int, bool>? padding = GfxPadding(a, b);
        var left = a.GfxObjects.ToDictionary(item => item.Handle);
        var right = b.GfxObjects.ToDictionary(item => item.Handle);
        foreach (long handle in left.Keys.Union(right.Keys).Order())
        {
            bool inA = left.TryGetValue(handle, out NativeSavedGfxObject? x);
            bool inB = right.TryGetValue(handle, out NativeSavedGfxObject? y);
            if (!inA || !inB)
            {
                Add(d, GfxObjects, handle, "present", inA ? "yes" : "no", inB ? "yes" : "no");
                continue;
            }
            CompareDwords(GfxObjects, handle, x!.Record, y!.Record, d, padding);
        }
    }

    // The aligned record's padding is whatever native's memory held (NativeGfxSaveLayout.IsPadding): never compared.
    private static Func<int, bool>? GfxPadding(NativeNumberedSaveState a, NativeNumberedSaveState b)
        => a.GraphicsRecordSize == b.GraphicsRecordSize && NativeGfxSaveLayout.IsSupported(a.GraphicsRecordSize)
            ? NativeGfxSaveLayout.FromRecordSize(a.GraphicsRecordSize, a.Text).IsPadding
            : null;

    private static void CompareRecords(string section, byte[] a, byte[] b, int recordSize, string[]? fields,
                                       List<NativeSaveDifference> d)
    {
        int length = Math.Min(a.Length, b.Length);
        for (int at = 0; at + 4 <= length; at += 4)
        {
            int x = BinaryPrimitives.ReadInt32LittleEndian(a.AsSpan(at));
            int y = BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(at));
            if (x == y) continue;
            int field = at % recordSize / 4;
            string name = fields is not null && field < fields.Length ? fields[field] : $"+0x{at % recordSize:x}";
            d.Add(new NativeSaveDifference(section, at / recordSize, name, Value(x), Value(y)));
        }
    }

    private static void CompareInts(string section, IReadOnlyList<int> a, IReadOnlyList<int> b,
                                    List<NativeSaveDifference> d)
        => CompareBank(section, a, b, Value, d);

    private static void CompareBank<T>(string section, IReadOnlyList<T> a, IReadOnlyList<T> b, Func<T, string> format,
                                       List<NativeSaveDifference> d)
    {
        if (a.Count != b.Count) Add(d, section, -1, "count", a.Count.ToString(), b.Count.ToString());
        int common = Math.Min(a.Count, b.Count);
        var comparer = EqualityComparer<T>.Default;
        for (int i = 0; i < common; i++)
            if (!comparer.Equals(a[i], b[i]))
                d.Add(new NativeSaveDifference(section, i, "", format(a[i]), format(b[i])));
    }

    private static void CompareDwords(string section, long key, byte[] a, byte[] b, List<NativeSaveDifference> d,
                                      Func<int, bool>? padding = null)
    {
        if (a.Length != b.Length) Add(d, section, key, "length", Hex(a.Length), Hex(b.Length));
        int length = Math.Min(a.Length, b.Length) & ~3;
        for (int at = 0; at < length; at += 4)
        {
            if (padding?.Invoke(at) == true) continue;
            int x = BinaryPrimitives.ReadInt32LittleEndian(a.AsSpan(at));
            int y = BinaryPrimitives.ReadInt32LittleEndian(b.AsSpan(at));
            if (x != y) d.Add(new NativeSaveDifference(section, key, $"+0x{at:x}", Value(x), Value(y)));
        }
    }

    private static void Add(List<NativeSaveDifference> d, string section, long key, string field, string a, string b)
    {
        if (a != b) d.Add(new NativeSaveDifference(section, key, field, a, b));
    }

    /// <summary>Decimal, with the dword's bits in hex for values whose bits may matter (handles, ids, flags).</summary>
    private static string Value(int value)
        => value is > -10 and < 10 ? value.ToString() : $"{value} (0x{unchecked((uint)value):x})";

    private static string Hex(long value) => value < 0 ? $"-0x{-value:x}" : $"0x{value:x}";

    private static string Hex(uint value) => $"0x{value:x}";

    private static string Quote(string text) => "\"" + text.Replace("\"", "\\\"") + "\"";

    private static string Timestamp(NativeSystemTime t)
        => $"{t.Year:0000}-{t.Month:00}-{t.Day:00} {t.Hour:00}:{t.Minute:00}:{t.Second:00}.{t.Milliseconds:000}";
}
