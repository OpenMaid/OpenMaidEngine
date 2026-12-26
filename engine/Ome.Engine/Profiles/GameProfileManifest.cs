using System.Collections.Immutable;
using System.Text;
using Ome.Engine.Sys4;

namespace Ome.Engine.Profiles;

/// <summary>The minimal install identity available before a game frontend or VM is constructed.</summary>
public sealed record GameCatalogIdentity
{
    public GameCatalogIdentity(string catalogRevision, string title)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(catalogRevision);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        CatalogRevision = catalogRevision.TrimEnd('\0', ' ');
        Title = title.TrimEnd('\0');
    }

    public string CatalogRevision { get; }
    public string Title { get; }

    public string Display => $"{CatalogRevision} / {Title}";

    public bool Matches(GameCatalogIdentity other)
        => string.Equals(CatalogRevision, other.CatalogRevision, StringComparison.Ordinal)
           && string.Equals(Title, other.Title, StringComparison.Ordinal);

    /// <summary>Read only the fixed identity header of a catalog, SYS4INI's or SYS3INI's; no directory decompression
    /// occurs.</summary>
    public static GameCatalogIdentity ReadSys4IniHeader(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        const int magicSize = 8;
        const int titleSize = 256;
        var header = new byte[magicSize + titleSize];
        using (var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read))
        {
            int total = 0;
            while (total < header.Length)
            {
                int read = stream.Read(header, total, header.Length - total);
                if (read == 0) break;
                total += read;
            }
            if (total < header.Length)
                throw new InvalidDataException(
                    $"{Path.GetFileName(path)}: catalog identity header is truncated");
        }

        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        Encoding cp932 = Encoding.GetEncoding(932);
        return new GameCatalogIdentity(
            DecodeFixed(header.AsSpan(0, magicSize), Encoding.ASCII),
            DecodeFixed(header.AsSpan(magicSize, titleSize), cp932));
    }

    private static string DecodeFixed(ReadOnlySpan<byte> bytes, Encoding encoding)
    {
        int zero = bytes.IndexOf((byte)0);
        if (zero >= 0) bytes = bytes[..zero];
        return encoding.GetString(bytes);
    }
}

/// <summary>
/// Authored, content-free description of one supported game. Opcode semantics belong to the selected
/// engine ABI snapshot/layers, and engine behaviour to the engine build the profile names
/// (Ome.Engine.Vm/EngineBuilds.cs), not to this game manifest.
/// </summary>
public sealed record GameProfileManifest
{
    public GameProfileManifest(
        string id,
        string displayTitle,
        IEnumerable<GameCatalogIdentity> catalogIdentities,
        IEnumerable<string> scriptRevisions,
        string sysGenerationId,
        string engineBuildId,
        string engineAbiId,
        string naturalBootScript,
        IReadOnlyDictionary<string, string>? metadataReferences,
        GamePersistencePolicy persistence,
        DirectSceneDiagnosticPolicy? directSceneDiagnostics = null,
        DebugSceneLaunchPolicy? debugSceneLaunch = null,
        GameLauncherArt? launcher = null,
        GameSupport? support = null,
        GameTextEntry? textEntry = null,
        IEnumerable<string>? installerKeys = null,
        int? highestFileNumber = null)
    {
        RequireStableId(id, nameof(id));
        ArgumentException.ThrowIfNullOrWhiteSpace(displayTitle);
        ArgumentException.ThrowIfNullOrWhiteSpace(sysGenerationId);
        ArgumentException.ThrowIfNullOrWhiteSpace(engineBuildId);
        ArgumentException.ThrowIfNullOrWhiteSpace(engineAbiId);
        ArgumentException.ThrowIfNullOrWhiteSpace(naturalBootScript);
        ArgumentNullException.ThrowIfNull(catalogIdentities);
        ArgumentNullException.ThrowIfNull(scriptRevisions);
        ArgumentNullException.ThrowIfNull(persistence);

        ImmutableArray<GameCatalogIdentity> identities = catalogIdentities.ToImmutableArray();
        ImmutableArray<string> revisions = scriptRevisions.ToImmutableArray();
        if (identities.IsDefaultOrEmpty)
            throw new ArgumentException("a profile requires at least one catalog identity", nameof(catalogIdentities));
        if (revisions.IsDefaultOrEmpty || revisions.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("a profile requires at least one script revision", nameof(scriptRevisions));
        if (Path.GetFileName(naturalBootScript) != naturalBootScript
            || !naturalBootScript.EndsWith(".BIN", StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("natural boot script must be a .BIN file name", nameof(naturalBootScript));

        SysGeneration generation = SysGeneration.Find(sysGenerationId)
            ?? throw new ArgumentException(
                $"unknown SYS generation '{sysGenerationId}'; known: "
                + string.Join(", ", SysGeneration.All.Select(known => known.Id)), nameof(sysGenerationId));
        if (identities.FirstOrDefault(identity => !identity.CatalogRevision.StartsWith(
                generation.CatalogMagic, StringComparison.Ordinal)) is { } foreign)
            throw new ArgumentException(
                $"catalog revision '{foreign.CatalogRevision}' is not of generation {generation.Id} "
                + $"({generation.CatalogMagic})", nameof(catalogIdentities));

        Id = id;
        DisplayTitle = displayTitle;
        CatalogIdentities = identities;
        ScriptRevisions = revisions;
        SysGenerationId = sysGenerationId;
        EngineBuildId = engineBuildId;
        EngineAbiId = engineAbiId;
        NaturalBootScript = naturalBootScript;
        MetadataReferences = (metadataReferences ?? new Dictionary<string, string>())
            .ToImmutableDictionary(StringComparer.Ordinal);
        Persistence = persistence;
        DirectSceneDiagnostics = directSceneDiagnostics;
        DebugSceneLaunch = debugSceneLaunch;
        Launcher = launcher;
        Support = support ?? GameSupport.Supported;
        TextEntry = textEntry ?? GameTextEntry.NameEntry;
        InstallerKeys = (installerKeys ?? []).ToImmutableArray();
        if (InstallerKeys.FirstOrDefault(key => !Guid.TryParseExact(key, "D", out _)) is { } malformed)
            throw new ArgumentException($"installerKeys: '{malformed}' is not a GUID", nameof(installerKeys));
        HighestFileNumber = highestFileNumber is null or > 0 and < 0x1000000 ? highestFileNumber
            : throw new ArgumentException($"highestFileNumber is {highestFileNumber}, not 1 to {0xffffff}", nameof(highestFileNumber));
    }

    public string Id { get; }
    public string DisplayTitle { get; }
    public ImmutableArray<GameCatalogIdentity> CatalogIdentities { get; }
    public ImmutableArray<string> ScriptRevisions { get; }
    /// <summary>The game's SYS generation (<see cref="SysGeneration"/>): how its files are named and marked.</summary>
    public string SysGenerationId { get; }
    /// <summary>The engine build the profile runs (<c>EngineBuilds.ForProfile</c>), one per profile.</summary>
    public string EngineBuildId { get; }
    /// <summary>The build's script ABI, kept in the manifest for the tools that read manifests; composition checks
    /// that it agrees with the build.</summary>
    public string EngineAbiId { get; }
    public string NaturalBootScript { get; }
    public ImmutableDictionary<string, string> MetadataReferences { get; }
    public GamePersistencePolicy Persistence { get; }
    public DirectSceneDiagnosticPolicy? DirectSceneDiagnostics { get; }
    public DebugSceneLaunchPolicy? DebugSceneLaunch { get; }
    /// <summary>The <c>launcher</c> entry, which only the launcher reads (launcher spec §8.7).</summary>
    public GameLauncherArt? Launcher { get; }
    /// <summary>How far the game has come (docs/adding-a-game.md §1). A manifest file must state it; a manifest
    /// built in code without one is a supported game's.</summary>
    public GameSupport Support { get; }
    /// <summary>The <c>textEntry</c> entry: the rule and words of the game's dialog 10, which op 0x144 opens;
    /// Himegari's when the manifest has none.</summary>
    public GameTextEntry TextEntry { get; }
    /// <summary>The <c>installerKeys</c> entry: the GUIDs of installers the catalog's <c>VERREGPOS</c> does not name, a
    /// reissue's for one, whose version 情報 and the launcher show (<c>GameVersionRule</c>).</summary>
    public ImmutableArray<string> InstallerKeys { get; }
    /// <summary>The <c>highestFileNumber</c> entry: the highest number the game's scripts can use for one of its files, where
    /// they keep such numbers in less than a whole cell. めいどいんばに～'s keep a script's in 16 bits
    /// (docs/maidinbunny-data-tables.md). Null for a game nobody found a limit in.</summary>
    public int? HighestFileNumber { get; }
    public string PersistenceNamespace => Persistence.StorageNamespace;
    public bool PersistenceWritesEnabled => Persistence.WritesEnabled;

    public bool Matches(GameCatalogIdentity identity)
        => CatalogIdentities.Any(expected => expected.Matches(identity));

    internal static void RequireStableId(string value, string parameterName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(value, parameterName);
        if (!value.All(character => character is >= 'a' and <= 'z'
                                   or >= '0' and <= '9' or '-'))
            throw new ArgumentException(
                "profile ids and persistence namespaces use lowercase ASCII letters, digits, and '-'",
                parameterName);
    }
}
