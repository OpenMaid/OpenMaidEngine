namespace Ome.Engine.Persistence;

/// <summary>
/// Keeps a text sidecar beside each save of a player's place: the stack stamp (mod loader spec §8: <c>SAVEnn.mods.toml</c>)
/// and the mods' state (Lua scripting spec §11: <c>SAVEnn.modstate.json</c>), one store for each suffix. Saving a slot
/// writes the text the save gave for this suffix, or else <paramref name="currentSidecar"/>, and deletes a stale sidecar
/// when there is none, so a save made without mods carries no stamp. Delete and copy carry the sidecar with the pair.
/// Loading a slot hands its sidecar (or null) to <paramref name="loaded"/> and adds it to the file's
/// <see cref="NativeNumberedSaveFile.Sidecars"/>. Each file is written by its own replace, after the save: there is no
/// transaction. Native AGE never reads a sidecar, and the save files themselves are unchanged.
/// <para>A save the game's scripts name (AGE 0.87D, <c>SAVEA.DAT</c>) has one too, <c>SAVEA.mods.toml</c>
/// (SYS3 mods design §7). Its sidecar is handed over once the game goes on from the save
/// (<see cref="INativeDatStore.NamedTaken"/>), not at each read of it. The save every play shares holds no play's place and
/// has none.</para>
/// </summary>
public sealed class SidecarNativeDatStore : INativeDatStore
{
    private readonly INativeDatStore _inner;
    private readonly string _root;
    private readonly string _suffix;
    private readonly string? _current;
    private readonly Action<string, string?>? _loaded;
    private readonly string? _sharedSave;

    /// <param name="loaded">Gets the save that was loaded, named for a message (<c>save slot 3</c>, <c>SAVEA.DAT</c>), and
    /// its sidecar's text or null.</param>
    /// <param name="sharedSave">The name of the save every play shares, among those the game's scripts name
    /// (<see cref="Profiles.GamePersistencePolicy.SharedSave"/>).</param>
    public SidecarNativeDatStore(INativeDatStore inner, string saveDirectory, string suffix, string? currentSidecar,
                                 Action<string, string?>? loaded = null, string? sharedSave = null)
    {
        _inner = inner ?? throw new ArgumentNullException(nameof(inner));
        ArgumentException.ThrowIfNullOrWhiteSpace(saveDirectory);
        ArgumentException.ThrowIfNullOrWhiteSpace(suffix);
        _root = Path.GetFullPath(saveDirectory);
        _suffix = suffix;
        _current = currentSidecar;
        _loaded = loaded;
        _sharedSave = sharedSave;
    }

    /// <summary><c>SAVEnn</c> plus the suffix, such as <c>SAVE03.mods.toml</c>.</summary>
    public string SidecarFileName(int slot) => Path.ChangeExtension(DirectoryNativeDatStore.NumberedFileName(slot), null) + _suffix;

    private string SidecarPath(int slot) => Path.Combine(_root, SidecarFileName(slot));

    /// <summary>The same for a save the game's scripts name, <c>SAVEA.mods.toml</c>, or null for the shared one.</summary>
    private string? SidecarPath(string name)
        => name.Equals(_sharedSave, StringComparison.OrdinalIgnoreCase) ? null
            : Path.Combine(_root, Path.GetFileNameWithoutExtension(name) + _suffix);

    public NativeSaveIdentity Identity => _inner.Identity;
    public NativeSaveDocument? LoadShared() => _inner.LoadShared();
    public void SaveShared(ReadOnlySpan<byte> payload, NativeSystemTime timestamp, uint accumulatedPlaySeconds)
        => _inner.SaveShared(payload, timestamp, accumulatedPlaySeconds);
    public ReadTextDatabaseSnapshot? LoadReadText() => _inner.LoadReadText();
    public void SaveReadText(ReadTextDatabaseSnapshot snapshot) => _inner.SaveReadText(snapshot);
    public NativeSaveMetadata? QueryNumberedMetadata(int slot) => _inner.QueryNumberedMetadata(slot);
    public byte[]? LoadNumberedThumbnail(int slot) => _inner.LoadNumberedThumbnail(slot);
    public bool HasNumberedThumbnail(int slot) => _inner.HasNumberedThumbnail(slot);
    public bool HasNumberedSave(int slot) => _inner.HasNumberedSave(slot);
    public void SaveNumberedThumbnail(int slot, ReadOnlySpan<byte> data) => _inner.SaveNumberedThumbnail(slot, data);
    public IReadOnlyList<string> SetAsideUnreadable(NativeProfileFile file) => _inner.SetAsideUnreadable(file);
    public NativeSaveMetadata? QueryNamedMetadata(string name) => _inner.QueryNamedMetadata(name);
    public NativeSaveDocument? LoadNamed(string name) => _inner.LoadNamed(name);
    public void SaveNamed(string name, ReadOnlySpan<byte> payload, NativeSystemTime timestamp, uint accumulatedPlaySeconds)
    {
        _inner.SaveNamed(name, payload, timestamp, accumulatedPlaySeconds);
        if (SidecarPath(name) is { } path) WriteSidecar(path, _current);
    }

    public void NamedTaken(string name)
    {
        _inner.NamedTaken(name);
        if (SidecarPath(name) is { } path) _loaded?.Invoke(name, ReadSidecar(path));
    }

    public NativeSaveDocument? LoadNumbered(int slot)
    {
        NativeSaveDocument? document = _inner.LoadNumbered(slot);
        if (document != null) _loaded?.Invoke(SlotName(slot), ReadSidecar(SidecarPath(slot)));
        return document;
    }

    public NativeNumberedSaveFile? LoadNumberedFile(int slot)
    {
        NativeNumberedSaveFile? file = _inner.LoadNumberedFile(slot);
        if (file == null) return null;
        string? text = ReadSidecar(SidecarPath(slot));
        _loaded?.Invoke(SlotName(slot), text);
        if (text == null) return file;
        var sidecars = new Dictionary<string, string>(file.Sidecars, StringComparer.Ordinal) { [_suffix] = text };
        return file with { Sidecars = sidecars };
    }

    public void SaveNumbered(int slot, ReadOnlySpan<byte> payload, NativeSystemTime timestamp, uint accumulatedPlaySeconds)
    {
        _inner.SaveNumbered(slot, payload, timestamp, accumulatedPlaySeconds);
        WriteSidecar(SidecarPath(slot), _current);
    }

    public void SaveNumberedFile(int slot, ReadOnlySpan<byte> payload, ReadOnlySpan<byte> historyTail,
                                 NativeSystemTime timestamp, uint accumulatedPlaySeconds)
        => SaveNumberedFile(slot, payload, historyTail, timestamp, accumulatedPlaySeconds, NoTexts);

    public void SaveNumberedFile(int slot, ReadOnlySpan<byte> payload, ReadOnlySpan<byte> historyTail,
                                 NativeSystemTime timestamp, uint accumulatedPlaySeconds,
                                 IReadOnlyDictionary<string, string?> sidecars)
    {
        _inner.SaveNumberedFile(slot, payload, historyTail, timestamp, accumulatedPlaySeconds, sidecars);
        WriteSidecar(SidecarPath(slot), sidecars.TryGetValue(_suffix, out string? given) ? given : _current);
    }

    private static readonly IReadOnlyDictionary<string, string?> NoTexts = new Dictionary<string, string?>();

    public int DeleteNumberedPair(int slot)
    {
        int result = _inner.DeleteNumberedPair(slot);
        if (File.Exists(SidecarPath(slot))) File.Delete(SidecarPath(slot));
        return result;
    }

    public int CopyNumberedPair(int sourceSlot, int destinationSlot)
    {
        int result = _inner.CopyNumberedPair(sourceSlot, destinationSlot);
        string source = SidecarPath(sourceSlot), destination = SidecarPath(destinationSlot);
        if (File.Exists(source)) File.Copy(source, destination, overwrite: true);
        else if (File.Exists(destination)) File.Delete(destination);
        return result;
    }

    private static string SlotName(int slot) => $"save slot {slot}";

    private static string? ReadSidecar(string path) => File.Exists(path) ? File.ReadAllText(path) : null;

    private void WriteSidecar(string path, string? text)
    {
        if (text == null)
        {
            if (File.Exists(path)) File.Delete(path);
            return;
        }
        Directory.CreateDirectory(_root);
        string temporary = path + ".tmp";
        File.WriteAllText(temporary, text, new System.Text.UTF8Encoding(false));
        File.Move(temporary, path, overwrite: true);
    }
}
