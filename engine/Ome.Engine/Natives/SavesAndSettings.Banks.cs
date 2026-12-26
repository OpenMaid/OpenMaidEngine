using Ome.Engine.Persistence;

namespace Ome.Engine.Natives;

/// <summary>
/// The saves of a build that writes its global banks whole under the names of catalog records
/// (<see cref="SaveRules.BanksOnly"/>; AGE 0.87D's ops 0xaa to 0xac, docs/engine-re.md, "ARCGameEngine 0.87D"). The
/// shared save and every numbered one are such files, and the scripts know them by resource id.
/// </summary>
public sealed partial class SavesAndSettings
{
    private readonly Func<long, string?>? _saveFileNames;

    /// <summary>Op 0xaa: write the live banks to save <paramref name="resourceId"/>. 0 when written, 1 when the file
    /// cannot be opened (there is no save store, or no record has the id), 4 when writing it failed.</summary>
    public int SaveBanks(long resourceId, ScriptMemory memory)
    {
        if (_store is not { Identity.BankDimensions: { } dimensions } store || SaveFileName(resourceId) is not { } name)
            return 1;
        try
        {
            store.SaveNamed(name, NativeBanksSaveCodec.Encode(memory.WriteBanks(dimensions)),
                            NativeSystemTime.FromLocalDateTime(DateTime.Now), AccumulatedPlaySeconds);
            return 0;
        }
        catch (UnauthorizedAccessException) { return 1; }
        catch (IOException) { return 4; }
    }

    /// <summary>Op 0xab: save <paramref name="resourceId"/>'s banks in place of the live ones, and its playtime pending
    /// until op 0xad, which also tells the store that the game goes on from it. 0 when loaded, 1 when there is no such file,
    /// 6 when it cannot be read as this game's save, which changes nothing.</summary>
    public int LoadBanks(long resourceId, ScriptMemory memory)
    {
        if (_store is not { Identity.BankDimensions: { } dimensions } store || SaveFileName(resourceId) is not { } name)
            return 1;
        try
        {
            if (store.LoadNamed(name) is not { } document) return 1;
            memory.ReadBanks(NativeBanksSaveCodec.Decode(document.Payload, dimensions));
            _scene.PendingPlaySeconds = document.Metadata.AccumulatedPlaySeconds;
            _scene.PendingNamedSave = name;
            return 0;
        }
        catch (Exception error) when (error is InvalidDataException or EndOfStreamException) { return 6; }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { return 1; }
    }

    /// <summary>Op 0xac: save <paramref name="resourceId"/>'s header. 0 with the metadata, 1 when there is no such file,
    /// 2 when its header is not this game's.</summary>
    public int QueryBanksSave(long resourceId, out NativeSaveMetadata? metadata)
    {
        metadata = null;
        if (_store is not { } store || SaveFileName(resourceId) is not { } name) return 1;
        try
        {
            metadata = store.QueryNamedMetadata(name);
            return metadata == null ? 1 : 0;
        }
        catch (Exception error) when (error is InvalidDataException or EndOfStreamException) { return 2; }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { return 1; }
    }

    // A record's name is a plain file name in every catalog read so far. One with a folder in it would leave the save
    // folder, so it names no save.
    private string? SaveFileName(long resourceId)
        => _saveFileNames?.Invoke(resourceId) is { Length: > 0 } name && name == Path.GetFileName(name) && name is not ("." or "..")
            ? name
            : null;
}
