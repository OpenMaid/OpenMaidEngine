using Ome.Mods.Packages;

namespace Ome.Mods.Linking;

/// <summary>The outcome of preparing a stack: the mounted layer when it linked (or came from the cache), and the
/// report either way.</summary>
public sealed record ModStackResult(MountedModLayer? Layer, ModLinkReport Report, bool FromCache)
{
    public bool Succeeded => Layer != null;
}

/// <summary>
/// The loader's transaction (spec §6.1): resolve the stack and number its new files, reuse the cache entry of the
/// resulting key or link and write one, and only then save the numbers. Nothing is written when the link fails.
/// </summary>
public static class ModStack
{
    /// <param name="modsDirectory">The profile's <c>mods/</c> folder: it holds the numbers' store and <c>.cache/</c>.</param>
    public static ModStackResult Prepare(ModLinkBase linkBase, IReadOnlyList<ModPackage> mods, IReadOnlyList<string> userOrder,
                                         string modsDirectory, bool skipFailedMods = false)
    {
        string cacheRoot = Path.Combine(modsDirectory, ModLinkCache.FolderName);
        NumberStore kept = NumberStore.Load(modsDirectory);

        // A link that skipped failed mods is cached under a key of the launch's inputs (the installed mods, the user's
        // order and the saved numbers), marked, so the same launch with the same flag hits it instead of linking
        // again, even when a mod fails before an order exists; a launch that does not skip failures never mounts it.
        // An entry that is there but cannot be used (a base script it read is not the install's, or its data files do
        // not read) is linked again, with a note saying why (plan §12.6).
        string? unusable = null;
        if (skipFailedMods && ModLinkCache.TryOpen(cacheRoot, SkipFailedKey(linkBase, mods, userOrder, kept),
                                                   linkBase.ReadInstalledScript, out unusable) is { } skipped)
        {
            var report = new ModLinkReport { Order = skipped.Manifest.Order.Select(entry => entry.Id).ToList() };
            report.Add(ModReportClass.Note, [], null,
                $"link cache hit {skipped.Key[..16]} (failed mods skipped; see the cached report)");
            return new ModStackResult(skipped, report, true);
        }

        // The key needs the order and the numbers, both cheap to compute without compiling anything.
        var probe = new ModLinkReport();
        IReadOnlyList<ModPackage> order = StackResolver.Resolve(mods, linkBase, userOrder, probe);
        NewFileNumbers numbers = NewFileNumbers.Allocate(order, kept, linkBase, probe);
        if (!probe.Stops)
        {
            string stackKey = ModLinkCache.ComputeKey(linkBase, order, numbers.KeyText);
            if (ModLinkCache.TryOpen(cacheRoot, stackKey, linkBase.ReadInstalledScript, out string? stackUnusable) is { } cached)
            {
                numbers.Store.Save(modsDirectory);
                var report = new ModLinkReport { Order = order.Select(mod => mod.Id).ToList() };
                report.Add(ModReportClass.Note, [], null, $"link cache hit {stackKey[..16]}");
                return new ModStackResult(cached, report, true);
            }
            unusable ??= stackUnusable;
        }

        var scriptsRead = new Dictionary<string, string>(StringComparer.Ordinal);
        ModLinkResult result = ModLinker.Link(ModLinkCache.Recording(linkBase, scriptsRead), mods, userOrder, kept,
                                              skipFailedMods);
        if (unusable != null)
            result.Report.Add(ModReportClass.Note, [], null, $"{ModLinkCache.UnreadNote} cannot be used, so the stack was "
                                                             + $"linked again: {unusable}");
        if (!result.Succeeded) return new ModStackResult(null, result.Report, false);
        // A dropped mod's numbers are not kept, so the key uses the store saved below: the one the next launch loads.
        string linkedKey = skipFailedMods && result.Report.Dropped.Count > 0
            ? SkipFailedKey(linkBase, mods, userOrder, result.Numbers.Store)
            : ModLinkCache.ComputeKey(linkBase, result.Order, result.Numbers.KeyText);
        MountedModLayer layer = ModLinkCache.Write(cacheRoot, linkedKey, linkBase, result, scriptsRead);
        result.Numbers.Store.Save(modsDirectory);
        return new ModStackResult(layer, result.Report, false);
    }

    /// <summary>The cache key of a link that dropped its failed mods: every discovered mod by id (with a profile's
    /// <c>[mods]</c> table, the enabled ones), the user's order, the saved numbers and a profile's mode, which together
    /// decide the order, the numbers and which mods fail.</summary>
    private static string SkipFailedKey(ModLinkBase linkBase, IReadOnlyList<ModPackage> mods, IReadOnlyList<string> userOrder,
                                        NumberStore kept)
    {
        var installed = mods.OrderBy(mod => mod.Id, StringComparer.Ordinal).ToList();
        string text = "skip-failed-mods\n" + ModLinkCache.ComputeKey(linkBase, installed, kept.KeyText) + "\n"
                      + string.Concat(userOrder.Select(line => "order " + line + "\n"))
                      + (linkBase.ProfileMode is { } mode ? "mode " + mode + "\n" : "");
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(
            System.Text.Encoding.UTF8.GetBytes(text))).ToLowerInvariant();
    }
}
