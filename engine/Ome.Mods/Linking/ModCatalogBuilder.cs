using System.Text.RegularExpressions;
using Ome.Engine.Model;
using Ome.Engine.Sys4;
using Ome.Mods.Packages;
using Ome.Script.Compile;
using Ome.Script.Ir;
using Ome.Script.Modules;
using Ome.Script.Syntax;

namespace Ome.Mods.Linking;

/// <summary>One new file of a mod: the number the game's scripts use for it (<see cref="NewFileNumbers"/>), its record's
/// name, the manifest name scripts reach it by, and its bytes. <see cref="Stub"/> marks the generated record 0 of an append
/// catalog without scripts.</summary>
public sealed record LinkedRecord(uint Number, string CatalogName, string Name, bool IsScript, bool Stub, byte[] Bytes);

/// <summary>A file that holds new files of the <paramref name="Mods"/>, as the game's folder has it, and what is in it in
/// words.</summary>
public sealed record WrittenCatalogFile(string Name, byte[] Bytes, IReadOnlyList<string> Mods, string Detail);

/// <summary>A mod's new files (spec §6.2): its selector, its records in the order its archive holds them, and that archive,
/// <c>APPENDnn.ALF</c>. The game finds them through the mod's append catalog, <c>APPENDnn.AAI</c>, or through its own list
/// made longer (SYS3 mods design §5).</summary>
public sealed record LinkedCatalog(string ModId, int Selector, IReadOnlyList<LinkedRecord> Records)
{
    public string CatalogFile => $"APPEND{Selector:00}.AAI";
    public string ArchiveFile => $"APPEND{Selector:00}.ALF";

    /// <param name="appendMagic"><see cref="ModLinkBase.AppendMagic"/>.</param>
    public (byte[] Catalog, byte[] Archive) Write(string appendMagic, string title)
        => Sys4AppendCatalogWriter.Write(appendMagic, title, Selector, ArchiveFile,
            Records.Select(record => new Sys4AppendCatalogWriter.File(record.CatalogName, record.Bytes)).ToList());
}

/// <summary>
/// Builds a mod's new files: its new scripts in <c>[scripts].names</c> order, then its new assets in <c>[assets].names</c>
/// order. In an append catalog, record 0 is what op 0x143 runs at the game's start, so a mod without scripts gets a
/// generated stub there; a game with one longer list runs none of them by itself. Records are named <c>$selector$NAME</c>
/// (as <c>oms-append</c> names them), which keeps their basenames apart from the base's and from other mods' for loose
/// lookup.
/// </summary>
public static partial class ModCatalogBuilder
{
    public const string StubName = "OMPSTUB";

    /// <summary>Ops that mark a script as a scene: text display and the waits for the player (input, hotspot menus,
    /// the choice table, the ADV coroutine yield). Record 0 runs at the game's start (native op 0x143), before the title
    /// screen, and native AGE hangs at boot on any of them.</summary>
    private static readonly HashSet<string> SceneOps = new(StringComparer.Ordinal)
    {
        "show-text", "wait-for-input", "arm-hotspot-wait", "wait-hotspot-menu", "wait-hotspot-menu-with-poll-callback",
        "wait-choice-table", "yield-adv-coroutine",
    };

    /// <summary>The scene ops <paramref name="script"/> uses, by name, in first-use order.</summary>
    public static IReadOnlyList<string> SceneOpsUsed(IrScript script, OpcodeTable table)
        => script.Code
            .Select(instruction => table.TryGetDefinition(instruction.Opcode, out OpcodeDefinition definition)
                ? definition.CanonicalLabel : "")
            .Where(SceneOps.Contains)
            .Distinct()
            .ToList();

    /// <summary>The files that hold a link's new files, which the link cache mounts and an export copies into the game: each
    /// mod's archive, <c>APPENDnn.ALF</c>, and what the game's engine finds them through. That is an <c>APPENDnn.AAI</c>
    /// beside each, or the game's one list made longer (SYS3 mods design §5.2).</summary>
    public static IReadOnlyList<WrittenCatalogFile> Write(IReadOnlyList<LinkedCatalog> catalogs, ModLinkBase linkBase)
        => catalogs.Count == 0 ? [] : linkBase.FileList is { } list ? WriteLongerList(catalogs, list)
            : catalogs.SelectMany(catalog =>
            {
                var (aai, alf) = catalog.Write(linkBase.AppendMagic, linkBase.CatalogTitle);
                string detail = $"selector {catalog.Selector}, {catalog.Records.Count} records";
                return new[]
                {
                    new WrittenCatalogFile(catalog.CatalogFile, aai, [catalog.ModId], detail),
                    new WrittenCatalogFile(catalog.ArchiveFile, alf, [catalog.ModId], detail),
                };
            }).ToList();

    private static IReadOnlyList<WrittenCatalogFile> WriteLongerList(IReadOnlyList<LinkedCatalog> catalogs, GameFileList list)
    {
        var (bytes, archives) = Sys4LongerListWriter.Write(list.Bytes, catalogs.Select(catalog =>
            new Sys4LongerListWriter.Archive(catalog.ArchiveFile, catalog.Records.Select(record =>
                new Sys4LongerListWriter.File((int)record.Number, record.CatalogName, record.Bytes)).ToList())).ToList(), list.FileName);
        return
        [
            new WrittenCatalogFile(list.FileName, bytes, catalogs.Select(catalog => catalog.ModId).ToList(),
                $"the game's list of {list.Count} files with {catalogs.Sum(catalog => catalog.Records.Count)} new ones"),
            .. catalogs.Zip(archives, (catalog, archive) => new WrittenCatalogFile(catalog.ArchiveFile, archive, [catalog.ModId],
                $"{catalog.Records.Count} new files")),
        ];
    }

    /// <summary>Whether an archive in a game's list is one a mod's new files were exported in (<see cref="LinkedCatalog.ArchiveFile"/>).</summary>
    public static bool IsModArchive(string name) => ModArchive().IsMatch(name);

    [GeneratedRegex(@"^APPEND[0-9]{2,3}\.ALF$", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex ModArchive();

    public static string CatalogName(int selector, string name, bool isScript)
        => $"${selector}${NewFileNumbers.FileNameOf(name, isScript)}";

    /// <summary>Compiles the mod's scripts with <paramref name="numbers"/> binding every resource reference, and
    /// gathers its new assets. Errors go to <paramref name="report"/>; the result is null when any file failed.</summary>
    public static LinkedCatalog? Build(ModPackage mod, NewFileNumbers numbers, OmsResourceScope scope, ModLinkBase linkBase,
                                       ModLinkReport report)
    {
        int selector = numbers.Selectors[mod.Id];
        bool startsAtBoot = linkBase.FileList == null;   // an append catalog's record 0
        IReadOnlyList<NewFile> files = numbers.FilesOf(mod.Id);
        var records = new List<LinkedRecord>();
        // The records are added in the files' order. Once one failed the rest are only checked, and the catalog is null.
        void Add(string catalogName, byte[] bytes)
        {
            NewFile file = files[records.Count];
            records.Add(new LinkedRecord(file.Number, catalogName, file.Name, file.IsScript, file.Stub, bytes));
        }
        bool failed = false;
        GameModule? Module(string name) => linkBase.Modules.FirstOrDefault(module => module.Name == name);

        foreach (ModScriptFile script in mod.Layout.Scripts)
        {
            string catalogName = CatalogName(selector, script.Name, true);
            try
            {
                ScriptUnit unit = Parser.ParseScript(mod.ReadText(script.Source), $"{mod.Id}/{script.Source.Path}");
                if (unit.IsPatch)
                {
                    report.Add(ModReportClass.Error, mod.Id, catalogName,
                        $"{script.Source.Path} is a patch unit; fragments go in patches/");
                    failed = true;
                    continue;
                }
                linkBase.RequireToolchain();
                var warnings = new List<OmsWarning>();
                IrScript compiled = OmsCompiler.Compile(unit, linkBase.Table.AbiId, linkBase.Table, null, linkBase.Intrinsics,
                    Module, warnings, scope);
                compiled = compiled.ResolveResources(numbers.Of);
                foreach (OmsWarning warning in warnings) report.Add(ModReportClass.Note, mod.Id, catalogName, warning.ToString());
                if (startsAtBoot && ReferenceEquals(script, mod.Layout.Scripts[0]) && SceneOpsUsed(compiled, linkBase.Table) is { Count: > 0 } sceneOps)
                    report.Add(ModReportClass.Note, mod.Id, catalogName,
                        $"warning: record 0 runs at boot, before the title, but scripts/{script.Name}.oms uses "
                        + $"{string.Join(", ", sceneOps)}; native AGE hangs at boot on a record 0 that shows text or "
                        + "waits for the player. Put a short boot script that ends with exit first in [scripts].names "
                        + "(docs/modding/packages.md, \"Record 0 runs at boot\")");
                Add(catalogName, IrEncoder.Encode(compiled));
            }
            catch (Exception error) when (error is OmsSyntaxException or OmsCompileException or InvalidDataException
                                              or KeyNotFoundException or ModPackageException)
            {
                report.Add(ModReportClass.Error, mod.Id, catalogName, $"scripts/{script.Name}.oms: {error.Message}");
                failed = true;
            }
        }
        if (startsAtBoot && mod.Manifest.ScriptNames.Count == 0)
        {
            string stubName = CatalogName(selector, StubName, true);
            ScriptUnit stub = Parser.ParseScript($"oms 1\nscript \"{stubName}\"\n\n    exit\n", "(generated record 0)");
            Add(stubName, IrEncoder.Encode(OmsCompiler.Compile(stub, linkBase.Table.AbiId, linkBase.Table, null,
                                                               linkBase.Intrinsics)));
        }
        foreach (NewFile file in files)
            if (CatalogName(selector, file.Name, file.IsScript).Length >= 64)
            {
                report.Add(ModReportClass.Error, mod.Id, file.Name,
                    $"the record name {CatalogName(selector, file.Name, file.IsScript)} does not fit a record's 63 bytes");
                failed = true;
            }
        if (failed) return null;
        foreach (string name in mod.Manifest.AssetNames)
        {
            ModAssetFile file = mod.Layout.Assets.First(asset => asset.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
            Add(CatalogName(selector, name, false), mod.ReadAll(file.File));
        }
        return failed ? null : new LinkedCatalog(mod.Id, selector, records);
    }
}
