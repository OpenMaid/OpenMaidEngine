using System.Buffers.Binary;
using Ome.Engine.Sys4;

namespace Ome.Engine.Persistence;

public sealed record NativeSavedScriptFrame(
    int ParentContext,
    uint ScriptId,
    IReadOnlyList<int> ReturnIndices,
    int ResumeIndex,
    int CallTargetIndex)
{
    /// <summary>
    /// The live return stack went on past <see cref="ReturnIndices"/> with a return address that is not a
    /// T3 site. context_state_serialize@0x40d320 writes -1 into each slot before looking its address up,
    /// then stops at the first miss, so that slot keeps the -1 and the count ends before it.
    /// </summary>
    public bool StoppedAtUnmatchedReturn { get; init; }
}

public sealed record NativeSavedGfxObject(long Handle, byte[] Record);

public sealed record NativeNumberedSaveState(
    int SavedFrameOwner,
    int BgmTrackId,
    IReadOnlyList<int> SoundEffectResourceIds,
    byte[] ResourceRecords,
    byte[] SurfaceRecords,
    IReadOnlyList<NativeSavedScriptFrame> Frames,
    IReadOnlyList<int> IntegerGlobals,
    IReadOnlyList<int> FloatGlobals,
    IReadOnlyList<string> StringGlobals,
    IReadOnlyList<int> PointerGlobals,
    IReadOnlyList<int> FloatPointers,
    IReadOnlyList<int> StringPointers,
    IReadOnlyList<NativeSavedGfxObject> GfxObjects,
    long RangeTransformFirst,
    int RangeTransformCount,
    byte[] RangeTransformRecord,
    bool LegacyTightGfxLayout = false,
    int GraphicsRecordSize = NativeGfxSaveLayout.BaseRecordSize)
{
    /// <summary>The sound-effect ids of the builds through 4.60B; AGE 4.72's save holds 32
    /// (<see cref="SaveRules.NumberedSoundEffects"/>).</summary>
    public const int ClassicSoundEffectCount = 10;

    /// <summary>Whether the save holds the surface table, the retained objects and the range transform. AGE 3.37C's does
    /// not, and its record size is 0 (<see cref="NativeNumberedSaveCodec.PictureLayout"/>).</summary>
    public bool HoldsRetainedGraphics => GraphicsRecordSize != 0;

    /// <summary>How the save holds its strings, which its magic says (<see cref="NativeSaveMetadata.Text"/>). It also tells AGE
    /// 5.02's graphics records from 4.82J's (<see cref="NativeGfxSaveLayout.HasOneWayCycle"/>).</summary>
    public FileText Text { get; init; } = FileText.Cp932;

    public const int ResourceRecordsSize = 300 * 4;
    public const int SurfaceRecordsSize = 20_000;
    public const int GfxRecordSize = NativeGfxSaveLayout.BaseRecordSize;
}

/// <summary>
/// The logical payload of a numbered save, whose layout is the save's SaveVersion1. Layout 3 is the SYS4 games'. Layout 2
/// (AGE 3.37C, whose scene is its picture surfaces) is the same payload without the parts about retained graphics: no
/// table of 1,000 surfaces, so the frames follow the 100 picture records, and nothing after the six banks. Its state has
/// a <see cref="NativeNumberedSaveState.GraphicsRecordSize"/> of 0 and none of those parts
/// (docs/sys4-format-notes.md, "Numbered saves, logical layout 2").
/// <para>The sound-effect block's size is the build's: ten ids through 4.60B, 32 in AGE 4.72, and everything after it lies
/// four bytes on for each further id (4.72's
/// context_state_serialize@0x445840: the resource records at +0x8c, the frames from 0x535c, the counts at 0x5770; docs/engine-re.md,
/// "天結いキャッスルマイスター against 封緘のグラセスタ, triaged").</para>
/// </summary>
public static class NativeNumberedSaveCodec
{
    /// <summary>The layouts read and written: a save with retained graphics, and one whose surfaces are pictures.</summary>
    public const int RetainedGraphicsLayout = 3, PictureLayout = 2;

    // The offsets of a layout-3 save with ten sound-effect ids; Shift gives a build's. In layout 2 what lies past the
    // surface records comes that much earlier.
    private const int FixedPrefixSize = 0x5304;
    private const int ResourceRecordsAt = 0x34;
    private const int SurfaceRecordsAt = 0x4e4;
    private const int CountsAt = 0x5718;
    private const int AllocationConstantDwords = 0x53ea, PictureAllocationConstantDwords = 0x5ca;
    private const int FrameSize = 0x414;
    private const int FixedSuffixSize = 0x414;
    private const int FrameReturnCapacity = 256;
    public static byte[] Encode(NativeNumberedSaveState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        ValidateState(state);
        NativeGfxSaveLayout? layout = state.HoldsRetainedGraphics
            ? NativeGfxSaveLayout.FromRecordSize(state.GraphicsRecordSize)
            : null;

        int cutoff = state.Frames.Count - 1;
        byte[] strings = EncodeStrings(state.StringGlobals, state.Text);
        int stringDwords = strings.Length / 4;
        int bankDwords = checked(
            state.IntegerGlobals.Count + state.FloatGlobals.Count + state.StringGlobals.Count
            + state.PointerGlobals.Count + state.FloatPointers.Count + state.StringPointers.Count);
        int shift = Shift(state.SoundEffectResourceIds.Count, layout != null);
        int constantDwords = layout == null
            ? PictureAllocationConstantDwords + 1   // 0x40d8c0 counts the string section's length apart
            : AllocationConstantDwords + shift / 4 + layout.AllocationConstantDwords;
        int totalDwords = checked(cutoff * 0x105 + constantDwords + bankDwords + stringDwords
                                  + state.GfxObjects.Count * (layout?.AllocationDwordsPerObject ?? 0));
        byte[] payload = new byte[checked((totalDwords - 2) * 4)];

        WriteInt(payload, 0, cutoff);
        WriteInt(payload, 4, state.SavedFrameOwner);
        WriteInt(payload, 8, state.BgmTrackId);
        WriteIntList(payload, 0x0c, state.SoundEffectResourceIds);
        int recordsShift = Shift(state.SoundEffectResourceIds.Count);
        state.ResourceRecords.CopyTo(payload, ResourceRecordsAt + recordsShift);
        if (layout != null) state.SurfaceRecords.CopyTo(payload, SurfaceRecordsAt + recordsShift);

        for (int i = 0; i < state.Frames.Count; i++)
            WriteFrame(payload, FixedPrefixSize + shift + i * FrameSize, state.Frames[i], i == cutoff);

        int at = checked(CountsAt + shift + cutoff * FrameSize);
        int[] counts =
        [
            state.IntegerGlobals.Count, state.FloatGlobals.Count, state.StringGlobals.Count,
            state.PointerGlobals.Count, state.FloatPointers.Count, state.StringPointers.Count,
        ];
        WriteIntList(payload, at, counts);
        at += 24;
        WriteIntList(payload, at, state.IntegerGlobals);
        at += state.IntegerGlobals.Count * 4;
        WriteIntList(payload, at, state.FloatGlobals);
        at += state.FloatGlobals.Count * 4;
        WriteInt(payload, at, stringDwords);
        at += 4;
        strings.CopyTo(payload, at);
        at += strings.Length;
        WriteIntList(payload, at, state.PointerGlobals);
        at += state.PointerGlobals.Count * 4;
        WriteIntList(payload, at, state.FloatPointers);
        at += state.FloatPointers.Count * 4;
        WriteIntList(payload, at, state.StringPointers);
        at += state.StringPointers.Count * 4;
        if (layout == null) return payload;

        WriteInt(payload, at, layout.RecordSize);
        WriteInt(payload, at + 4, state.GfxObjects.Count);
        at += 8;
        foreach (NativeSavedGfxObject gfx in state.GfxObjects)
        {
            WriteInt(payload, at, unchecked((int)gfx.Handle));
            gfx.Record.CopyTo(payload, at + 4);
            at += layout.EntryStrideBytes;
        }
        WriteInt(payload, at, unchecked((int)state.RangeTransformFirst));
        WriteInt(payload, at + 4, state.RangeTransformCount);
        state.RangeTransformRecord.CopyTo(payload, at + 8);
        return payload;
    }

    /// <param name="soundEffects">The build's sound-effect ids (<see cref="SaveRules.NumberedSoundEffects"/>).</param>
    /// <param name="saveLayout">The save's SaveVersion1.</param>
    /// <param name="text">How the save holds its strings, cp932 by default (<see cref="NativeSaveMetadata.Text"/>).</param>
    public static NativeNumberedSaveState Decode(ReadOnlySpan<byte> payload, int? expectedGfxRecordSize = null,
                                                 int soundEffects = NativeNumberedSaveState.ClassicSoundEffectCount,
                                                 int saveLayout = RetainedGraphicsLayout,
                                                 FileText? text = null)
    {
        if (saveLayout is not (RetainedGraphicsLayout or PictureLayout))
            throw new InvalidDataException($"A numbered save of layout {saveLayout} cannot be read.");
        text ??= FileText.Cp932;
        bool retained = saveLayout == RetainedGraphicsLayout;
        int recordsShift = Shift(soundEffects), shift = Shift(soundEffects, retained);
        if (payload.Length < CountsAt + shift)
            throw new InvalidDataException($"Numbered-save layout {saveLayout} payload is truncated.");
        int cutoff = ReadNonNegative(payload, 0, "saved frame cutoff");
        int fixedBytes = checked(CountsAt + shift + cutoff * FrameSize);
        Require(payload, 0, fixedBytes, "numbered-save fixed state");

        int[] soundEffectIds = ReadInts(payload, 0x0c, soundEffects);
        byte[] resources = payload.Slice(ResourceRecordsAt + recordsShift, NativeNumberedSaveState.ResourceRecordsSize).ToArray();
        byte[] surfaces = retained
            ? payload.Slice(SurfaceRecordsAt + recordsShift, NativeNumberedSaveState.SurfaceRecordsSize).ToArray()
            : [];
        var frames = new NativeSavedScriptFrame[cutoff + 1];
        for (int i = 0; i < frames.Length; i++)
            frames[i] = ReadFrame(payload, FixedPrefixSize + shift + i * FrameSize);

        int at = fixedBytes;
        int[] counts = ReadInts(payload, at, 6);
        if (counts.Any(count => count < 0))
            throw new InvalidDataException($"Numbered-save layout {saveLayout} contains a negative bank count.");
        at += 24;
        int[] integers = ReadInts(payload, at, counts[0]);
        at = checked(at + counts[0] * 4);
        int[] floats = ReadInts(payload, at, counts[1]);
        at = checked(at + counts[1] * 4);
        int stringDwords = ReadNonNegative(payload, at, "string blob length");
        at += 4;
        int stringBytes = checked(stringDwords * 4);
        Require(payload, at, stringBytes, "numbered-save string blob");
        string[] strings = DecodeStrings(payload.Slice(at, stringBytes), counts[2], text);
        at += stringBytes;
        int[] pointers = ReadInts(payload, at, counts[3]);
        at = checked(at + counts[3] * 4);
        int[] floatPointers = ReadInts(payload, at, counts[4]);
        at = checked(at + counts[4] * 4);
        int[] stringPointers = ReadInts(payload, at, counts[5]);
        at = checked(at + counts[5] * 4);
        if (!retained)
        {
            if (expectedGfxRecordSize is > 0)
                throw new InvalidDataException("A numbered save of layout 2 holds no retained graphics.");
            return new NativeNumberedSaveState(
                ReadInt(payload, 4), ReadInt(payload, 8), soundEffectIds, resources, surfaces, frames,
                integers, floats, strings, pointers, floatPointers, stringPointers, [], 0, 0, [], GraphicsRecordSize: 0) { Text = text };
        }

        int gfxRecordSize = ReadNonNegative(payload, at, "gfx record size");
        int gfxCount = ReadNonNegative(payload, at + 4, "gfx object count");
        NativeGfxSaveLayout layout = NativeGfxSaveLayout.FromRecordSize(gfxRecordSize);
        if (expectedGfxRecordSize is { } expected && gfxRecordSize != expected)
            throw new InvalidDataException(
                $"Native gfx record size mismatch: expected 0x{expected:x}, got 0x{gfxRecordSize:x}.");
        at += 8;
        int objectsAt = at;
        (NativeSavedGfxObject[] objects, int afterObjects) =
            ReadGfxObjects(payload, objectsAt, gfxCount, layout.EntryStrideBytes, gfxRecordSize);
        bool legacyTightGfxLayout = false;
        // Compatibility for experimental files written by the port before the native DWORD stride was
        // understood. A native retained-object map cannot contain duplicate handles.
        if (gfxRecordSize == NativeGfxSaveLayout.BaseRecordSize
            && objects.Select(item => item.Handle).Distinct().Count() != objects.Length)
        {
            (objects, afterObjects) =
                ReadGfxObjects(payload, objectsAt, gfxCount, 4 + gfxRecordSize, gfxRecordSize);
            legacyTightGfxLayout = true;
        }
        if (objects.Select(item => item.Handle).Distinct().Count() != objects.Length)
            throw new InvalidDataException("Numbered-save graphics contains duplicate handles.");
        at = afterObjects;
        Require(payload, at, 8 + gfxRecordSize, "numbered-save range transform");
        long rangeFirst = ReadInt(payload, at);
        int rangeCount = ReadInt(payload, at + 4);
        byte[] rangeRecord = payload.Slice(at + 8, gfxRecordSize).ToArray();

        return new NativeNumberedSaveState(
            ReadInt(payload, 4), ReadInt(payload, 8), soundEffectIds, resources, surfaces, frames,
            integers, floats, strings, pointers, floatPointers, stringPointers, objects,
            rangeFirst, rangeCount, rangeRecord, legacyTightGfxLayout, gfxRecordSize) { Text = text };
    }

    private static (NativeSavedGfxObject[] Objects, int After) ReadGfxObjects(
        ReadOnlySpan<byte> payload, int offset, int count, int strideBytes, int recordSize)
    {
        Require(payload, offset, checked(count * strideBytes), "numbered-save gfx entries");
        var objects = new NativeSavedGfxObject[count];
        int at = offset;
        for (int i = 0; i < objects.Length; i++)
        {
            Require(payload, at, 4 + recordSize,
                "numbered-save gfx object");
            long handle = ReadInt(payload, at);
            objects[i] = new NativeSavedGfxObject(
                handle,
                payload.Slice(at + 4, recordSize).ToArray());
            at = checked(at + strideBytes);
        }
        return (objects, at);
    }

    /// <param name="gfxRecordSize">0 for a save of layout 2.</param>
    public static NativeNumberedSaveState Empty(IReadOnlyList<NativeSavedScriptFrame> frames,
        int gfxRecordSize = NativeGfxSaveLayout.BaseRecordSize,
        int soundEffects = NativeNumberedSaveState.ClassicSoundEffectCount)
        => new(
            0, 0, new int[soundEffects],
            EmptyResourceRecords(),
            gfxRecordSize == 0 ? [] : EmptySurfaceRecords(),
            frames, Array.Empty<int>(), Array.Empty<int>(), Array.Empty<string>(),
            Array.Empty<int>(), Array.Empty<int>(), Array.Empty<int>(),
            Array.Empty<NativeSavedGfxObject>(), 0, 0,
            gfxRecordSize == 0 ? [] : new byte[NativeGfxSaveLayout.FromRecordSize(gfxRecordSize).RecordSize],
            GraphicsRecordSize: gfxRecordSize);

    /// <summary>100 three-DWORD records; AGE writes an unused one as resource id -1, 0, 0.</summary>
    private static byte[] EmptyResourceRecords()
    {
        byte[] result = new byte[NativeNumberedSaveState.ResourceRecordsSize];
        for (int slot = 0; slot < 100; slot++)
            WriteInt(result, slot * 12, -1);
        return result;
    }

    private static byte[] EmptySurfaceRecords()
    {
        byte[] result = new byte[NativeNumberedSaveState.SurfaceRecordsSize];
        for (int slot = 0; slot < 1000; slot++)
            WriteInt(result, slot * 20, -1);
        return result;
    }

    private static void WriteFrame(Span<byte> payload, int offset, NativeSavedScriptFrame frame, bool terminal)
    {
        if (frame.ReturnIndices.Count > FrameReturnCapacity)
            throw new InvalidDataException("A native saved frame cannot hold more than 256 return entries.");
        WriteInt(payload, offset, frame.ParentContext);
        WriteInt(payload, offset + 4, unchecked((int)frame.ScriptId));
        WriteInt(payload, offset + 8, frame.ReturnIndices.Count);
        for (int i = 0; i < frame.ReturnIndices.Count; i++)
            WriteInt(payload, offset + 12 + i * 4, frame.ReturnIndices[i]);
        if (frame.StoppedAtUnmatchedReturn && frame.ReturnIndices.Count < FrameReturnCapacity)
            WriteInt(payload, offset + 12 + frame.ReturnIndices.Count * 4, -1);
        WriteInt(payload, offset + 0x40c, frame.ResumeIndex);
        WriteInt(payload, offset + 0x410, terminal ? -1 : frame.CallTargetIndex);
    }

    private static NativeSavedScriptFrame ReadFrame(ReadOnlySpan<byte> payload, int offset)
    {
        int count = ReadNonNegative(payload, offset + 8, "frame return count");
        if (count > FrameReturnCapacity)
            throw new InvalidDataException("Numbered-save frame return count exceeds 256.");
        return new NativeSavedScriptFrame(
            ReadInt(payload, offset), unchecked((uint)ReadInt(payload, offset + 4)),
            ReadInts(payload, offset + 12, count),
            ReadInt(payload, offset + 0x40c), ReadInt(payload, offset + 0x410))
        {
            StoppedAtUnmatchedReturn = count < FrameReturnCapacity
                && ReadInt(payload, offset + 12 + count * 4) == -1,
        };
    }

    private static byte[] EncodeStrings(IReadOnlyList<string> strings, FileText fileText)
    {
        using var stream = new MemoryStream();
        foreach (string text in strings)
            stream.Write(fileText.TerminatedBytes(text ?? ""));
        // AGE appends four NUL characters and keeps the whole DWORDs, so there is always padding: one DWORD of it with
        // cp932 text when the strings end on a DWORD boundary, and with UTF-16 one or two.
        stream.SetLength(checked((stream.Length + 4 * fileText.CharacterSize) / 4 * 4));
        return stream.ToArray();
    }

    private static string[] DecodeStrings(ReadOnlySpan<byte> blob, int count, FileText text)
    {
        var result = new string[count];
        int at = 0;
        for (int i = 0; i < count; i++)
            result[i] = text.ReadTerminated(blob, ref at)
                ?? throw new InvalidDataException("Numbered-save string blob ended before its declared string count.");
        return result;
    }

    private static void ValidateState(NativeNumberedSaveState state)
    {
        if (state.Frames.Count == 0) throw new InvalidDataException("A numbered save requires at least one frame.");
        if (!IsSupportedSoundEffectCount(state.SoundEffectResourceIds.Count))
            throw new InvalidDataException("Numbered-save sound-effect channel count must be 10 or 32.");
        if (state.ResourceRecords.Length != NativeNumberedSaveState.ResourceRecordsSize)
            throw new InvalidDataException("Numbered-save resource table must be 1,200 bytes.");
        if (!state.HoldsRetainedGraphics)
        {
            if (state.SurfaceRecords.Length != 0 || state.GfxObjects.Count != 0 || state.RangeTransformRecord.Length != 0)
                throw new InvalidDataException("A numbered save of layout 2 holds no surface table, objects or transform.");
            return;
        }
        if (state.SurfaceRecords.Length != NativeNumberedSaveState.SurfaceRecordsSize)
            throw new InvalidDataException("Numbered-save surface table must be 20,000 bytes.");
        int recordSize = NativeGfxSaveLayout.FromRecordSize(state.GraphicsRecordSize).RecordSize;
        if (state.RangeTransformRecord.Length != recordSize
            || state.GfxObjects.Any(item => item.Record.Length != recordSize))
            throw new InvalidDataException($"Numbered-save gfx records must be 0x{recordSize:x} bytes.");
    }

    /// <summary>The sound-effect block sizes a build is known to write: 10 through 4.60B, 32 in AGE 4.72.</summary>
    public static bool IsSupportedSoundEffectCount(int soundEffects)
        => soundEffects is NativeNumberedSaveState.ClassicSoundEffectCount or 32;

    // How far a build's sound-effect block moves what follows it, and, for the frames and the banks of a save without the
    // surface table, how far that moves them back.
    private static int Shift(int soundEffects, bool surfaceTable = true)
    {
        if (!IsSupportedSoundEffectCount(soundEffects))
            throw new ArgumentOutOfRangeException(nameof(soundEffects), soundEffects,
                "a numbered save holds 10 or 32 sound-effect ids");
        return (soundEffects - NativeNumberedSaveState.ClassicSoundEffectCount) * 4
               - (surfaceTable ? 0 : NativeNumberedSaveState.SurfaceRecordsSize);
    }

    private static int[] ReadInts(ReadOnlySpan<byte> source, int offset, int count)
    {
        int bytes = checked(count * 4);
        Require(source, offset, bytes, "numbered-save integer array");
        var values = new int[count];
        for (int i = 0; i < count; i++) values[i] = ReadInt(source, offset + i * 4);
        return values;
    }

    private static void WriteIntList(Span<byte> destination, int offset, IReadOnlyList<int> values)
    {
        for (int i = 0; i < values.Count; i++) WriteInt(destination, offset + i * 4, values[i]);
    }

    private static int ReadNonNegative(ReadOnlySpan<byte> source, int offset, string name)
    {
        int value = ReadInt(source, offset);
        if (value < 0) throw new InvalidDataException($"Numbered-save {name} is negative.");
        return value;
    }

    private static int ReadInt(ReadOnlySpan<byte> source, int offset)
    {
        Require(source, offset, 4, "numbered-save dword");
        return BinaryPrimitives.ReadInt32LittleEndian(source.Slice(offset, 4));
    }

    private static void WriteInt(Span<byte> destination, int offset, int value)
        => BinaryPrimitives.WriteInt32LittleEndian(destination.Slice(offset, 4), value);

    private static void Require(ReadOnlySpan<byte> source, int offset, int count, string name)
    {
        if (offset < 0 || count < 0 || offset > source.Length - count)
            throw new InvalidDataException($"{name} is truncated.");
    }
}
