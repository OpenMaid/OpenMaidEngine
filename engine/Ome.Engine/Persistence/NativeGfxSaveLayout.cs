using Ome.Engine.Sys4;

namespace Ome.Engine.Persistence;

/// <summary>Native layout-3 graphics framing, selected by the persistence profile or file header. The record's size tells the
/// SYS4 layouts apart. AGE 5.02's record has 4.82J's size and one field more, so a layout is asked for with the save's
/// text too, which the file's magic gives.</summary>
public sealed record NativeGfxSaveLayout
{
    public const int BaseRecordSize = 0x2d4;
    public const int RotationCacheRecordSize = 0x2e4;

    /// <summary>AGE 4.82J's record: 4.33G's fields with its matrices aligned to 16 bytes for DirectXMath, 0xc0 dwords
    /// (gfx_object_init_default@0x4caed0, context_state_serialize@0x439cf0 and
    /// save_data_deserialize_and_begin_restore@0x4353d0; docs/engine-re.md, "封緘のグラセスタ against 天冥のコンキスタ,
    /// triaged"). <see cref="FieldOffset"/> places each field.</summary>
    public const int AlignedMatrixRecordSize = 0x300;

    // In the aligned record, 4.33G's bytes from 0x6c (the first matrix) lie 4 on and those from 0x250 (the cyclic
    // scale's matrix) 0x10 on; 4.82J's dwords 0x1b, 0x95 to 0x97 and 0xbd to 0xbf are padding.
    private const int FirstMatrixAt = 0x6c, CyclicMatricesAt = 0x250, AnimationControlAt = 0x2d0;

    private NativeGfxSaveLayout(int recordSize, bool hasOneWayCycle) => (RecordSize, HasOneWayCycle) = (recordSize, hasOneWayCycle);

    public int RecordSize { get; }
    public bool HasRotationCache => RecordSize is RotationCacheRecordSize or AlignedMatrixRecordSize;
    /// <summary>The record aligns its matrices (<see cref="AlignedMatrixRecordSize"/>).</summary>
    public bool AlignsMatrices => RecordSize == AlignedMatrixRecordSize;
    /// <summary>AGE 5.02 puts op 0x264's one-way flag between the cyclic translation's matrix and the fields after it, which
    /// lie 4 bytes further on (gfx_object_init_default@0x4ddc20).</summary>
    public bool HasOneWayCycle { get; }
    /// <summary>Where <see cref="HasOneWayCycle"/>'s flag lies.</summary>
    public const int OneWayCycleAt = AnimationControlAt + 0x10;
    // Native copies RecordSize bytes, then advances a DWORD pointer by RecordSize.
    public int EntryStrideBytes => (RecordSize + 1) * 4;
    public int AllocationDwordsPerObject => RecordSize + 4;
    public int AllocationConstantDwords => RecordSize + 13;

    /// <summary>Where this layout keeps the field that a 4.33G record (<see cref="RotationCacheRecordSize"/>) keeps at
    /// <paramref name="rotationCacheOffset"/>: the same place in the older records, and 4 or 0x10 bytes on in the
    /// aligned one.</summary>
    public int FieldOffset(int rotationCacheOffset)
    {
        if ((uint)rotationCacheOffset >= RotationCacheRecordSize)
            throw new ArgumentOutOfRangeException(nameof(rotationCacheOffset));
        if (!AlignsMatrices || rotationCacheOffset < FirstMatrixAt) return rotationCacheOffset;
        if (rotationCacheOffset < CyclicMatricesAt) return rotationCacheOffset + 4;
        return rotationCacheOffset + (HasOneWayCycle && rotationCacheOffset >= AnimationControlAt ? 0x14 : 0x10);
    }

    /// <summary>Whether the record's dword at <paramref name="offset"/> is padding: the aligned record's dwords 0x1b,
    /// 0x95 to 0x97 and 0xbd to 0xbf, which gfx_object_init_default@0x4caed0 never writes, so a native save holds what
    /// the object's memory held there. 5.02's flag takes the place of the first of the last three. The other records have
    /// none.</summary>
    public bool IsPadding(int offset)
        => AlignsMatrices && offset is FirstMatrixAt or >= CyclicMatricesAt + 4 and < CyclicMatricesAt + 0x10
                                     or >= RotationCacheRecordSize + 0x10 and < AlignedMatrixRecordSize
           && !(HasOneWayCycle && offset == RotationCacheRecordSize + 0x10);

    public static bool IsSupported(int recordSize)
        => recordSize is BaseRecordSize or RotationCacheRecordSize or AlignedMatrixRecordSize;

    public static NativeGfxSaveLayout FromRecordSize(int recordSize, FileText? text = null)
        => IsSupported(recordSize) ? new(recordSize, ReferenceEquals(text, FileText.Utf16) && recordSize == AlignedMatrixRecordSize)
            : throw new InvalidDataException($"Unsupported native gfx record size 0x{recordSize:x}.");
}
