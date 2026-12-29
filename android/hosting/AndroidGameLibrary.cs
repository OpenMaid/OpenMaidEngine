using System.Text;
using Ome.Engine.Hosting;
using Ome.Engine.Profiles;
using Ome.Engine.Sys4;
using static Ome.Android.Hosting.AndroidUiText;

namespace Ome.Android.Hosting;

/// <summary>How a game's script text is read. Auto looks for a translation in another encoding than the game's own.
/// </summary>
public enum AndroidTextEncoding { Auto, ShiftJis, Gbk }

public sealed record AndroidLibraryGame(string Id, string Title, string Root, bool Managed);
public sealed record AndroidUnsupportedGame(string Root, string CatalogRevision, string Title, string Reason);
public sealed record AndroidLibrarySnapshot(IReadOnlyList<AndroidLibraryGame> Games, AndroidLibraryGame? Active,
                                            IReadOnlyList<string> Warnings)
{
    /// <summary>Installs that read as AGE/SYS4 games but have no engine profile.</summary>
    public IReadOnlyList<AndroidUnsupportedGame> Unsupported { get; init; } = [];
}

/// <summary>One managed installation per engine game id, and any number of installs found elsewhere. All staging and
/// publication happen on one volume.</summary>
public sealed class AndroidGameLibrary
{
    public const long ReserveBytes = 16 * 1024 * 1024;
    private readonly object _gate = new();
    private readonly Func<IEnumerable<string>> _discoverRoots;
    private readonly string _incoming;
    private readonly string _selection;
    public string GamesDirectory { get; }
    public string ArchivesDirectory { get; }

    public AndroidGameLibrary(string externalFilesDirectory, IEnumerable<string>? discoveryRoots = null,
                              Func<IEnumerable<string>>? discoverRoots = null)
    {
        string external = Path.GetFullPath(externalFilesDirectory);
        GamesDirectory = Path.Combine(external, "games");
        ArchivesDirectory = Path.Combine(external, ".saf-archives");
        _incoming = Path.Combine(GamesDirectory, ".incoming");
        _selection = Path.Combine(GamesDirectory, ".active-game");
        string[] fixedRoots = (discoveryRoots ?? []).Select(Path.GetFullPath).ToArray();
        _discoverRoots = discoverRoots == null ? () => fixedRoots : () => fixedRoots.Concat(discoverRoots());
    }

    public string NewImportPath() => Path.Combine(_incoming, Guid.NewGuid().ToString("N"));
    public string NewArchivePath() => Path.Combine(ArchivesDirectory, Guid.NewGuid().ToString("N") + ".zip");

    public static void CheckFreeSpace(long availableBytes, long requiredBytes = 0)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(requiredBytes);
        if (availableBytes < 0) throw new IOException(T("The free space of app storage could not be read.", "无法读取应用存储的可用空间。"));
        if (availableBytes < ReserveBytes || requiredBytes > availableBytes - ReserveBytes)
            throw new IOException(T("App storage is low. 16 MiB must stay free.", "应用存储空间不足，需预留 16 MiB。"));
    }

    // Call once at application startup before handing any staging path to the native singleton.
    public IReadOnlyList<string> RemoveAbandonedWork()
    {
        lock (_gate)
        {
            var warnings = new List<string>();
            if (Directory.Exists(_incoming))
            {
                RequirePlainDirectory(_incoming);
                foreach (string path in Directory.EnumerateDirectories(_incoming))
                {
                    if (!IsOperationName(Path.GetFileName(path))) continue;
                    try { DeleteStagingPath(path); }
                    catch (Exception error) when (IsFileError(error)) { warnings.Add(error.Message); }
                }
            }
            if (Directory.Exists(ArchivesDirectory))
            {
                RequirePlainDirectory(ArchivesDirectory);
                foreach (string path in Directory.EnumerateFiles(ArchivesDirectory))
                {
                    string name = Path.GetFileName(path);
                    if (name.EndsWith(".part", StringComparison.Ordinal)) name = name[..^5];
                    if (!name.EndsWith(".zip", StringComparison.Ordinal) || !IsOperationName(name[..^4])) continue;
                    try { File.Delete(path); }
                    catch (Exception error) when (IsFileError(error)) { warnings.Add(error.Message); }
                }
            }
            if (Directory.Exists(GamesDirectory))
            {
                foreach (string path in Directory.EnumerateFiles(GamesDirectory, ".active-*.tmp"))
                {
                    if (!IsOperationName(Path.GetFileName(path)[8..^4])) continue;
                    try { File.Delete(path); }
                    catch (Exception error) when (IsFileError(error)) { warnings.Add(error.Message); }
                }
            }
            return warnings;
        }
    }

    public AndroidLibrarySnapshot Rescan(CancellationToken cancellation = default)
    {
        lock (_gate)
        {
            // Keyed by what the install holds, so that one folder seen through two mount points is listed once.
            var entries = new Dictionary<string, AndroidLibraryGame>(StringComparer.Ordinal);
            var unsupported = new Dictionary<string, AndroidUnsupportedGame>(StringComparer.Ordinal);
            var warnings = new List<string>();
            if (Directory.Exists(GamesDirectory))
            {
                RequirePlainDirectory(GamesDirectory);
                foreach (string root in Directory.EnumerateDirectories(GamesDirectory).Order(StringComparer.Ordinal))
                {
                    string id = Path.GetFileName(root);
                    if (IsGameId(id)) Register(root, id);
                }
            }
            var managed = entries.Values.Select(game => game.Root).ToHashSet(StringComparer.Ordinal);
            foreach (string root in _discoverRoots())
            {
                if (Directory.Exists(root) && !managed.Contains(Path.GetFullPath(root))) Register(root, null);
            }
            AndroidLibraryGame[] games = entries.Values.OrderBy(game => game.Id, StringComparer.Ordinal)
                .ThenByDescending(game => game.Managed).ThenBy(game => game.Root, StringComparer.Ordinal).ToArray();
            (string? activeId, string? activeRoot) = ReadActive();
            AndroidLibraryGame? active = activeId == null ? null
                : games.FirstOrDefault(game => game.Id == activeId && game.Root == activeRoot)
                  ?? games.FirstOrDefault(game => game.Id == activeId);
            if (activeId != null && active == null) warnings.Add(T($"The current game {activeId} could not be read.", $"无法读取当前游戏 {activeId}。"));
            return new AndroidLibrarySnapshot(games, active, warnings)
            {
                Unsupported = unsupported.Values.OrderBy(game => game.Root, StringComparer.Ordinal).ToArray(),
            };

            void Register(string root, string? expectedId)
            {
                cancellation.ThrowIfCancellationRequested();
                try
                {
                    var game = Validate(root, expectedId != null, cancellation);
                    if (expectedId != null && game.Id != expectedId)
                        throw new InvalidDataException(T($"The install folder {expectedId} holds {game.Id}.", $"安装目录 {expectedId} 的目录标识为 {game.Id}。"));
                    entries.TryAdd(expectedId ?? Fingerprint(game.Root), game);
                }
                catch (UnsupportedGameException error)
                {
                    unsupported.TryAdd(Fingerprint(root), new AndroidUnsupportedGame(root,
                        error.Identity.CatalogRevision, error.Identity.Title, error.Message));
                }
                catch (Exception error) when (IsFileError(error))
                {
                    warnings.Add($"{root}: {error.Message}");
                }
            }
        }
    }

    private static string Fingerprint(string root)
    {
        var catalog = new FileInfo(InstallFileNames.CatalogPath(root));
        return catalog.Exists
            ? $"{Path.GetFileName(root)}|{catalog.Length}|{catalog.LastWriteTimeUtc.Ticks}"
            : root;
    }

    public AndroidLibraryGame Select(string id, CancellationToken cancellation = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return Select(candidate => candidate.Id == id, id, cancellation);
    }

    /// <summary>Selects one install, which matters when several folders hold the same game.</summary>
    public AndroidLibraryGame Select(AndroidLibraryGame install, CancellationToken cancellation = default)
    {
        ArgumentNullException.ThrowIfNull(install);
        return Select(candidate => candidate.Id == install.Id && candidate.Root == install.Root, install.Id,
                      cancellation);
    }

    private AndroidLibraryGame Select(Func<AndroidLibraryGame, bool> wanted, string id,
                                      CancellationToken cancellation)
    {
        lock (_gate)
        {
            var game = Rescan(cancellation).Games.FirstOrDefault(wanted)
                ?? throw new InvalidDataException(T($"No usable install of {id} was found.", $"未找到可用安装 {id}。"));
            cancellation.ThrowIfCancellationRequested();
            WriteActive(game);
            return game;
        }
    }

    /// <summary>The encoding the player chose for this game's script text.</summary>
    public AndroidTextEncoding TextEncoding(string id)
    {
        if (!IsGameId(id)) return AndroidTextEncoding.Auto;
        try
        {
            string saved = File.ReadAllText(TextEncodingFile(id)).Trim();
            return Enum.GetValues<AndroidTextEncoding>().FirstOrDefault(encoding => encoding.ToString() == saved);
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            return AndroidTextEncoding.Auto;
        }
    }

    public void SetTextEncoding(string id, AndroidTextEncoding encoding)
    {
        if (!IsGameId(id)) throw new ArgumentException(T("The game ID is invalid.", "游戏 ID 无效。"), nameof(id));
        lock (_gate)
        {
            Directory.CreateDirectory(GamesDirectory);
            RequirePlainDirectory(GamesDirectory);
            if (encoding == AndroidTextEncoding.Auto) File.Delete(TextEncodingFile(id));
            else File.WriteAllText(TextEncodingFile(id), encoding.ToString());
        }
    }

    private string TextEncodingFile(string id) => Path.Combine(GamesDirectory, $".text-encoding-{id}");

    public AndroidLibraryGame CommitImport(string stagingPath, CancellationToken cancellation = default)
    {
        lock (_gate)
        {
            string stage = CheckStagingPath(stagingPath);
            RequirePlainDirectory(_incoming);
            var game = Validate(stage, managed: true, cancellation);
            string destination = Path.Combine(GamesDirectory, game.Id);
            if (Path.Exists(destination))
                throw new IOException(T(
                    $"{game.Id} is already installed. Select it, or remove it before importing again.", $"{game.Id} 已安装。请先选择现有安装，或移除后重新导入。"));
            cancellation.ThrowIfCancellationRequested();
            Directory.Move(stage, destination);
            try
            {
                WriteActive(game with { Root = destination });
            }
            catch (Exception error) when (IsFileError(error))
            {
                try { Directory.Move(destination, stage); }
                catch (Exception rollback) when (IsFileError(rollback))
                {
                    throw new IOException(T($"{destination} could not be rolled back. Rescan to check that install.", $"无法回收 {destination}，下次重扫可检查该安装。"),
                                          new AggregateException(error, rollback));
                }
                throw;
            }
            return game with { Root = destination };
        }
    }

    public void DiscardImport(string stagingPath)
    {
        lock (_gate) DeleteStagingPath(CheckStagingPath(stagingPath));
    }

    // The host must stop any running session using this installation before calling Remove.
    public string? Remove(string id)
    {
        if (!IsGameId(id)) throw new ArgumentException(T("The game ID is invalid.", "游戏 ID 无效。"), nameof(id));
        lock (_gate)
        {
            string target = Path.Combine(GamesDirectory, id);
            RequirePlainDirectory(GamesDirectory);
            RequirePlainDirectory(target);
            Directory.CreateDirectory(_incoming);
            RequirePlainDirectory(_incoming);
            string tombstone = NewImportPath();
            (string? activeId, string? activeRoot) = ReadActive();
            bool active = activeId == id && (activeRoot == null || activeRoot == target);
            Directory.Move(target, tombstone);
            try
            {
                if (active) File.Delete(_selection);
            }
            catch (Exception error) when (IsFileError(error))
            {
                try { Directory.Move(tombstone, target); }
                catch (Exception rollback) when (IsFileError(rollback)) { throw new AggregateException(error, rollback); }
                throw;
            }
            try { DeleteStagingPath(tombstone); }
            catch (Exception error) when (IsFileError(error)) { return T($"The install was removed. Cleanup will be retried at the next start. {error.Message}", $"安装已移除，暂存清理将在下次启动重试。{error.Message}"); }
            return null;
        }
    }

    private static AndroidLibraryGame Validate(string path, bool managed, CancellationToken cancellation)
    {
        if (managed) RequirePlainDirectory(path);
        string? reason = null;
        UnsupportedGameException? unknown = null;
        // Reuse the host's catalog, natural boot script and live base/append ALF range checks.
        var install = AndroidGameLaunch.FindInstall([], new AndroidLaunchConfig(), [path],
                                                   (_, status) => reason = status, cancellation,
                                                   error => unknown = error);
        if (install == null)
            throw (Exception?)unknown ?? new InvalidDataException(reason ?? T("No valid SYS4INI.BIN was found.", "未找到有效的 SYS4INI.BIN。"));
        var identity = new GameCatalogIdentity(install.Catalog.Magic, install.Catalog.Title);
        var selected = GameProfileSelection.Resolve(install.Arguments, identity);
        if (!selected.IdentityMatched || !IsGameId(selected.Profile.Id))
            throw new InvalidDataException(T("The game folder has an invalid identity.", "游戏目录的标识无效。"));
        return new AndroidLibraryGame(selected.Profile.Id, install.Catalog.Title, install.Root, managed);
    }

    // The first line is the game id; the second, when present, the chosen install's folder.
    private (string? Id, string? Root) ReadActive()
    {
        if (!File.Exists(_selection)) return (null, null);
        string[] lines = File.ReadAllText(_selection).Split('\n', StringSplitOptions.TrimEntries);
        if (!IsGameId(lines[0])) throw new InvalidDataException(T("The library's record of the current game is invalid.", "游戏库的活动游戏记录无效。"));
        return (lines[0], lines.Length > 1 && lines[1].Length > 0 ? lines[1] : null);
    }

    private void WriteActive(AndroidLibraryGame game)
    {
        Directory.CreateDirectory(GamesDirectory);
        RequirePlainDirectory(GamesDirectory);
        string local = Path.Combine(GamesDirectory, $".active-{Guid.NewGuid():N}.tmp");
        try
        {
            using (var output = new FileStream(local, FileMode.CreateNew, FileAccess.Write, FileShare.None))
            {
                output.Write(Encoding.UTF8.GetBytes($"{game.Id}\n{game.Root}\n"));
                output.Flush(flushToDisk: true);
            }
            File.Move(local, _selection, overwrite: true);
        }
        finally
        {
            try { File.Delete(local); }
            catch (Exception error) when (IsFileError(error)) { }
        }
    }

    private string CheckStagingPath(string path)
    {
        string full = Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
        var comparison = OperatingSystem.IsWindows() ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
        if (!string.Equals(Path.GetDirectoryName(full), _incoming, comparison) || !IsOperationName(Path.GetFileName(full)))
            throw new ArgumentException(T("The staging path is outside the library.", "暂存路径不属于游戏库。"), nameof(path));
        return full;
    }

    private void DeleteStagingPath(string path)
    {
        if (!Directory.Exists(path)) return;
        RequirePlainDirectory(_incoming);
        RequirePlainDirectory(path);
        Directory.Delete(path, recursive: true);
    }

    private static void RequirePlainDirectory(string path)
    {
        if ((File.GetAttributes(path) & (FileAttributes.Directory | FileAttributes.ReparsePoint)) != FileAttributes.Directory)
            throw new IOException(T($"The folder is unavailable or is a link: {path}", $"目录不可用或为链接：{path}"));
    }

    private static bool IsOperationName(string text) => text.Length == 32 && Guid.TryParseExact(text, "N", out _);
    private static bool IsGameId(string text) => text.Length is > 0 and <= 64
        && text.All(c => c is >= 'a' and <= 'z' or >= '0' and <= '9' or '-' or '_');

    private static bool IsFileError(Exception error) =>
        error is IOException or InvalidDataException or UnauthorizedAccessException or ArgumentException
              or OverflowException or FormatException or IndexOutOfRangeException;
}
