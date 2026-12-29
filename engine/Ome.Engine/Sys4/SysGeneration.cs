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
/// <param name="CatalogMagic">The first four characters of the catalog; a revision follows them.</param>
/// <param name="AppendMagic">The same of an append catalog (<c>*.AAI</c>). Whether an engine mounts one is its build's
/// question (<see cref="NewFiles"/>): AGE 0.87D, a SYS3 build, has no code for it.</param>
/// <param name="ScriptFamily">The first four characters of a script; a revision follows them.</param>
/// <param name="SettingsFile">The file a profile keeps the engine's settings in. AGE 0.87D, a SYS3 build, has none and
/// keeps them in the registry, which the port does not write.</param>
/// <param name="Text">How its files hold text, their magics included.</param>
public sealed record SysGeneration(
    string Id, string CatalogFile, string CatalogMagic, string AppendMagic, string ScriptFamily,
    string SettingsFile, FileText Text)
{
    public static SysGeneration Sys3 { get; } = new("SYS3", "SYS3INI.BIN", "S3IC", "S3AC", "SYS3", "SYS3REG.INI", FileText.Cp932);
    public static SysGeneration Sys4 { get; } = new(
        "SYS4", "SYS4INI.BIN", "S4IC", "S4AC", "SYS4", Sys4RegIniStore.FileName, FileText.Cp932);
    public static SysGeneration Sys5 { get; } = new(
        "SYS5", "SYS5INI.BIN", "S5IC", "S5AC", "SYS5", "SYS5REG.INI", FileText.Utf16);

    /// <summary>Every generation, in the order a root's catalog is looked for: a later one's first, as AGE
    /// 4.38D looks for SYS4's before SYS3's.</summary>
    public static IReadOnlyList<SysGeneration> All { get; } = [Sys5, Sys4, Sys3];

    /// <summary>The catalogs' names as a message lists them.</summary>
    public static string CatalogFiles { get; } = string.Join(" or ", All.Select(generation => generation.CatalogFile));

    public static SysGeneration? Find(string id) => All.FirstOrDefault(generation => generation.Id == id);

    /// <summary>The generation of a base catalog that starts with <paramref name="magic"/>, or null.</summary>
    public static SysGeneration? OfCatalog(ReadOnlySpan<byte> magic) => Of(magic, generation => generation.CatalogMagic);

    /// <summary>The generation of an append catalog that starts with <paramref name="magic"/>, or null.</summary>
    public static SysGeneration? OfAppendCatalog(ReadOnlySpan<byte> magic) => Of(magic, generation => generation.AppendMagic);

    /// <summary>The generation of a script that starts with <paramref name="magic"/>, or null.</summary>
    public static SysGeneration? OfScript(ReadOnlySpan<byte> magic) => Of(magic, generation => generation.ScriptFamily);

    /// <summary>The generation of a script whose magic, or whose ABI's id, reads <paramref name="revision"/>
    /// (<c>SYS4433</c>), or null.</summary>
    public static SysGeneration? OfScript(string revision)
        => All.FirstOrDefault(generation => revision.StartsWith(generation.ScriptFamily, StringComparison.Ordinal));

    private static SysGeneration? Of(ReadOnlySpan<byte> data, Func<SysGeneration, string> magicOf)
    {
        foreach (SysGeneration generation in All)
            if (generation.Text.StartsWith(data, magicOf(generation))) return generation;
        return null;
    }
}
