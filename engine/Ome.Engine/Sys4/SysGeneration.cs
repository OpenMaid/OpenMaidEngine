using Ome.Engine.Persistence;

namespace Ome.Engine.Sys4;

/// <summary>
/// How one SYS generation's files are named and marked (SYS3 design, §4): what a reader needs to recognize an install,
/// its catalog and its scripts. A game's profile names its generation, and the files say it too. Which opcodes a script
/// has is its ABI's question and how the engine behaves is its build's, so nothing below the point where the engine is
/// put together reads a generation (<c>EngineBuildTests</c>).
/// </summary>
/// <param name="Id">The profile manifest's <c>sysGenerationId</c>.</param>
/// <param name="CatalogFile">The catalog in the install's root, which marks the root.</param>
/// <param name="CatalogMagic">The first four bytes of the catalog; a revision follows them.</param>
/// <param name="AppendMagic">The same of an append catalog (<c>*.AAI</c>), or null for a generation whose appends the
/// port does not mount. SYS3's is <c>S3AC</c>, but AGE 0.87D has no code for one (docs/backlog.md, the bg2 item).</param>
/// <param name="ScriptFamily">The first four bytes of a script; a revision follows them.</param>
/// <param name="SettingsFile">The file a profile keeps the engine's settings in. AGE 0.87D, a SYS3 build, has none and
/// keeps them in the registry, which the port does not write.</param>
public sealed record SysGeneration(
    string Id, string CatalogFile, string CatalogMagic, string? AppendMagic, string ScriptFamily,
    string SettingsFile)
{
    public static SysGeneration Sys3 { get; } = new("SYS3", "SYS3INI.BIN", "S3IC", null, "SYS3", "SYS3REG.INI");
    public static SysGeneration Sys4 { get; } = new(
        "SYS4", "SYS4INI.BIN", "S4IC", "S4AC", "SYS4", Sys4RegIniStore.FileName);

    /// <summary>Every generation, in the order a root's catalog is looked for: SYS4's before SYS3's, as AGE 4.38D
    /// does.</summary>
    public static IReadOnlyList<SysGeneration> All { get; } = [Sys4, Sys3];

    /// <summary>The catalogs' names as a message lists them.</summary>
    public static string CatalogFiles { get; } = string.Join(" or ", All.Select(generation => generation.CatalogFile));

    public static SysGeneration? Find(string id) => All.FirstOrDefault(generation => generation.Id == id);

    /// <summary>The generation of a base catalog that starts with <paramref name="magic"/>, or null.</summary>
    public static SysGeneration? OfCatalog(ReadOnlySpan<byte> magic) => Of(magic, generation => generation.CatalogMagic);

    /// <summary>The generation of an append catalog that starts with <paramref name="magic"/>, or null.</summary>
    public static SysGeneration? OfAppendCatalog(ReadOnlySpan<byte> magic) => Of(magic, generation => generation.AppendMagic);

    /// <summary>The generation of a script that starts with <paramref name="magic"/>, or null.</summary>
    public static SysGeneration? OfScript(ReadOnlySpan<byte> magic) => Of(magic, generation => generation.ScriptFamily);

    private static SysGeneration? Of(ReadOnlySpan<byte> data, Func<SysGeneration, string?> magicOf)
    {
        foreach (SysGeneration generation in All)
            if (magicOf(generation) is { } magic && StartsWith(data, magic)) return generation;
        return null;
    }

    private static bool StartsWith(ReadOnlySpan<byte> data, string ascii)
    {
        if (data.Length < ascii.Length) return false;
        for (int k = 0; k < ascii.Length; k++)
            if (data[k] != ascii[k]) return false;
        return true;
    }
}
