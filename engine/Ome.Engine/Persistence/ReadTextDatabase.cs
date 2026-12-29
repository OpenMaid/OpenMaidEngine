using System.Buffers.Binary;
using System.Collections.ObjectModel;
using Ome.Engine.Sys4;

namespace Ome.Engine.Persistence;

/// <summary>One native RT.DAT script record and its per-message read flags.</summary>
public sealed record ReadTextScriptRecord(uint ScriptId, IReadOnlyList<uint> Flags);

/// <summary>
/// Logical contents of AGE's shared RT.DAT. Records are keyed by the raw packed SYS4/AAI script id.
/// </summary>
public sealed class ReadTextDatabaseSnapshot
{
    public IReadOnlyDictionary<uint, IReadOnlyList<uint>> Records { get; }

    public ReadTextDatabaseSnapshot(IEnumerable<ReadTextScriptRecord>? records = null)
    {
        var values = new Dictionary<uint, IReadOnlyList<uint>>();
        foreach (ReadTextScriptRecord record in records ?? Array.Empty<ReadTextScriptRecord>())
        {
            if (!values.TryAdd(record.ScriptId, Array.AsReadOnly(record.Flags.ToArray())))
                throw new ArgumentException(
                    $"ReadTextDB repeats script id 0x{record.ScriptId:x8}.", nameof(records));
        }
        Records = new ReadOnlyDictionary<uint, IReadOnlyList<uint>>(values);
    }
}

/// <summary>
/// Codec for AGE's native S3RT file: a fixed identity header (0x114 bytes; 0x21c in SYS5, whose magic and game id are
/// UTF-16), all 12-byte script
/// records, then each record's DWORD flag array. The record's third word is an ignored serialized
/// process pointer; portable writers emit zero and native AGE replaces it while loading.
/// </summary>
public static class ReadTextDatabaseCodec
{
    private const int GameIdCharacters = 0x100;
    /// <summary>The header holds the magic, the writing engine's version, the game id in 0x100 characters and three
    /// DWORDs.</summary>
    public static int HeaderSize(FileText text) => VersionAt(text) + 12;
    private static int VersionAt(FileText text) => text.MagicSize + GameIdCharacters * text.CharacterSize;
    public const int RecordSize = 0x0c;
    public const int VersionMajor = 1;
    public const int VersionMinor = 0;
    private const string Magic = "S3RT"; // of every generation, SYS5 included

    public static byte[] Encode(ReadTextDatabaseSnapshot snapshot, NativeSaveIdentity identity)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        ArgumentNullException.ThrowIfNull(identity);

        KeyValuePair<uint, IReadOnlyList<uint>>[] records =
            snapshot.Records.OrderBy(record => record.Key).ToArray();
        FileText text = identity.Text;
        int headerSize = HeaderSize(text), versionAt = VersionAt(text);
        long length = headerSize + checked((long)records.Length * RecordSize);
        foreach (var record in records)
            length = checked(length + (long)record.Value.Count * sizeof(uint));
        if (length > int.MaxValue)
            throw new InvalidDataException("RT.DAT is too large.");

        byte[] result = new byte[(int)length];
        text.MagicBytes(Magic).AsSpan(0, Magic.Length * text.CharacterSize).CopyTo(result);
        // AGE copies one DWORD of its version in either text, so SYS5's file holds two of the four characters ("50") and
        // two NULs.
        for (int i = 0; i < 4 / text.CharacterSize; i++)
            result[(Magic.Length + i) * text.CharacterSize] = (byte)(identity.CompatibilityId >> i * 8);
        WriteGameId(result.AsSpan(text.MagicSize, versionAt - text.MagicSize), identity.GameId, text);
        BinaryPrimitives.WriteUInt32LittleEndian(result.AsSpan(versionAt, 4), VersionMajor);
        BinaryPrimitives.WriteUInt32LittleEndian(result.AsSpan(versionAt + 4, 4), VersionMinor);
        BinaryPrimitives.WriteUInt32LittleEndian(result.AsSpan(versionAt + 8, 4), checked((uint)records.Length));

        int position = headerSize;
        foreach (var record in records)
        {
            BinaryPrimitives.WriteUInt32LittleEndian(result.AsSpan(position, 4), record.Key);
            BinaryPrimitives.WriteUInt32LittleEndian(
                result.AsSpan(position + 4, 4), checked((uint)record.Value.Count));
            BinaryPrimitives.WriteUInt32LittleEndian(result.AsSpan(position + 8, 4), 0);
            position += RecordSize;
        }
        foreach (var record in records)
            foreach (uint flag in record.Value)
            {
                BinaryPrimitives.WriteUInt32LittleEndian(result.AsSpan(position, 4), flag);
                position += sizeof(uint);
            }
        return result;
    }

    public static ReadTextDatabaseSnapshot Decode(
        ReadOnlySpan<byte> source,
        NativeSaveIdentity identity)
    {
        ArgumentNullException.ThrowIfNull(identity);
        FileText text = identity.Text;
        int headerSize = HeaderSize(text), versionAt = VersionAt(text);
        if (source.Length < headerSize)
            throw new InvalidDataException("RT.DAT header is truncated.");
        if (!text.StartsWith(source, Magic))
            throw new InvalidDataException("RT.DAT magic is not S3RT.");
        // +0x04 is the writing engine's version (NativeSaveIdentity.CompatibilityId); AGE does not check it
        // (read_text_db_read_file).
        if (!identity.AcceptsGameId(ReadGameId(source[text.MagicSize..versionAt], text)))
            throw new InvalidDataException("RT.DAT game id mismatch.");
        uint major = BinaryPrimitives.ReadUInt32LittleEndian(source[versionAt..]);
        uint minor = BinaryPrimitives.ReadUInt32LittleEndian(source[(versionAt + 4)..]);
        if (major != VersionMajor || minor != VersionMinor)
            throw new InvalidDataException(
                $"RT.DAT version mismatch: expected {VersionMajor}.{VersionMinor}, got {major}.{minor}.");

        uint rawCount = BinaryPrimitives.ReadUInt32LittleEndian(source[(versionAt + 8)..]);
        if (rawCount > int.MaxValue || rawCount > (uint)((source.Length - headerSize) / RecordSize))
            throw new InvalidDataException("RT.DAT script-record count is too large.");
        int count = (int)rawCount;
        int flagsPosition = checked(headerSize + count * RecordSize);
        var records = new List<ReadTextScriptRecord>(count);
        var seen = new HashSet<uint>();
        for (int i = 0; i < count; i++)
        {
            int recordPosition = headerSize + i * RecordSize;
            uint scriptId = BinaryPrimitives.ReadUInt32LittleEndian(source[recordPosition..]);
            uint rawMessageCount =
                BinaryPrimitives.ReadUInt32LittleEndian(source[(recordPosition + 4)..]);
            if (!seen.Add(scriptId))
                throw new InvalidDataException($"RT.DAT repeats script id 0x{scriptId:x8}.");
            if (rawMessageCount > int.MaxValue
                || rawMessageCount > (uint)((source.Length - flagsPosition) / sizeof(uint)))
                throw new InvalidDataException(
                    $"RT.DAT script 0x{scriptId:x8} flag array is truncated.");

            int messageCount = (int)rawMessageCount;
            var flags = new uint[messageCount];
            for (int message = 0; message < messageCount; message++)
            {
                flags[message] = BinaryPrimitives.ReadUInt32LittleEndian(source[flagsPosition..]);
                flagsPosition += sizeof(uint);
            }
            records.Add(new ReadTextScriptRecord(scriptId, flags));
        }
        if (flagsPosition != source.Length)
            throw new InvalidDataException(
                $"RT.DAT has {source.Length - flagsPosition} unexpected trailing byte(s).");
        return new ReadTextDatabaseSnapshot(records);
    }

    private static void WriteGameId(Span<byte> destination, string gameId, FileText text)
    {
        destination.Clear();
        byte[] encoded = text.TerminatedBytes(TruncateAtNul(gameId));
        if (encoded.Length > destination.Length)
            throw new InvalidDataException($"RT.DAT game id does not fit its {destination.Length}-byte field.");
        encoded.CopyTo(destination);
    }

    private static string ReadGameId(ReadOnlySpan<byte> source, FileText text)
    {
        int at = 0;
        return text.ReadTerminated(source, ref at)
               ?? throw new InvalidDataException("RT.DAT game id is not NUL-terminated.");
    }

    private static string TruncateAtNul(string value)
    {
        int nul = value.IndexOf('\0');
        return nul < 0 ? value : value[..nul];
    }
}

/// <summary>
/// Profile-lifetime ReadTextDB with AGE's queue-at-advance and commit-at-op-0x71 lifecycle.
/// </summary>
public sealed class ReadTextDatabase
{
    private readonly Dictionary<uint, uint[]> _records = new();
    private readonly List<(uint ScriptId, int MessageIndex, int MessageCount)> _pending = new();

    public int RecordCount => _records.Count;
    public int PendingCount => _pending.Count;

    public bool IsMessageRead(uint scriptId, int messageIndex)
        => messageIndex >= 0
           && _records.TryGetValue(scriptId, out uint[]? flags)
           && messageIndex < flags.Length
           && flags[messageIndex] != 0;

    public void QueueMessage(uint scriptId, int messageIndex, int messageCount)
        => _pending.Add((scriptId, messageIndex, messageCount));

    public void CommitPending()
    {
        foreach (var pending in _pending)
        {
            if (pending.MessageIndex < 0
                || pending.MessageCount <= 0
                || pending.MessageIndex >= pending.MessageCount)
                continue;

            if (!_records.TryGetValue(pending.ScriptId, out uint[]? flags))
            {
                flags = new uint[pending.MessageCount];
                _records.Add(pending.ScriptId, flags);
            }
            else if (pending.MessageIndex >= flags.Length)
            {
                var grown = new uint[pending.MessageCount];
                Array.Copy(flags, grown, Math.Min(flags.Length, grown.Length));
                flags = grown;
                _records[pending.ScriptId] = flags;
            }
            flags[pending.MessageIndex] = 1;
        }
        _pending.Clear();
    }

    public ReadTextDatabaseSnapshot Snapshot()
        => new(_records.Select(record =>
            new ReadTextScriptRecord(record.Key, Array.AsReadOnly(record.Value.ToArray()))));

    public void Replace(ReadTextDatabaseSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        _records.Clear();
        foreach (var record in snapshot.Records)
            _records.Add(record.Key, record.Value.ToArray());
        _pending.Clear();
    }

    public bool Load(INativeDatStore store)
    {
        ArgumentNullException.ThrowIfNull(store);
        ReadTextDatabaseSnapshot? snapshot = store.LoadReadText();
        if (snapshot is null)
        {
            Clear();
            return false;
        }
        Replace(snapshot);
        return true;
    }

    public void Save(INativeDatStore store)
    {
        ArgumentNullException.ThrowIfNull(store);
        store.SaveReadText(Snapshot());
    }

    public void Clear()
    {
        _records.Clear();
        _pending.Clear();
    }
}
