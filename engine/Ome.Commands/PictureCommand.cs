using Ome.Engine.Model;
using Ome.Engine.Sys4;

namespace Ome.Commands;

/// <summary><c>picture NAME... | --all [--output-dir DIR]</c>: decode the game's pictures as the port draws them
/// (<see cref="ResourceMap.DecodeTexture"/>: a loose file first, then the archives, and a language package's PNG) and
/// write each as <c>NAME.png</c>. A name is the catalog record's, with an append's <c>$n$</c> prefix; <c>--all</c>
/// writes every AGF record of the catalog and its appends. Without <c>--output-dir</c>, the program's folder
/// (<see cref="CommandDefaults.PictureFolder"/>).
/// <para><c>picture --encode FILE.png... [--output-dir DIR]</c> goes the other way, with no game: each PNG becomes
/// <c>FILE.AGF</c> (<see cref="AgfEncoder"/>), beside it or in the folder given, for a package's <c>assets/</c>.</para>
/// </summary>
internal static class PictureCommand
{
    /// <summary>The options that take a value, whose values are no picture's name.</summary>
    private static readonly string[] Valued =
        ["--output-dir", "--game", "--game-root", "--overlay-root", "--data-root", "--mod", "--home"];

    public static bool IsEncode(string[] args) => args.Length > 0 && args[0] == "picture" && args.Contains("--encode");

    /// <summary><c>picture --encode</c>: write each PNG as an AGF. A file that is no PNG, or that does not decode,
    /// fails the command after the rest are written.</summary>
    public static int RunEncode(string[] args)
    {
        string? outputDir = null;
        var files = new List<string>();
        for (int k = 1; k < args.Length; k++)
        {
            if (args[k] == "--encode") continue;
            if (args[k] == "--output-dir")
            {
                if (k + 1 >= args.Length) throw new CommandUsageException("--output-dir needs a folder");
                outputDir = Path.GetFullPath(args[++k]);
                continue;
            }
            if (args[k].StartsWith("--", StringComparison.Ordinal))
                throw new CommandUsageException($"picture --encode takes PNG files and --output-dir, not {args[k]}");
            files.Add(args[k]);
        }
        if (files.Count == 0)
        {
            Console.Error.WriteLine("usage: picture --encode <FILE.png...> [--output-dir DIR]");
            return 2;
        }
        if (outputDir is not null) Directory.CreateDirectory(outputDir);
        int written = 0, failed = 0;
        foreach (string file in files)
        {
            try
            {
                byte[] png = File.ReadAllBytes(file);
                if (!PngDecoder.IsPng(png)) throw new InvalidDataException("not a PNG");
                RgbaImage image = PngDecoder.Decode(png, file);
                string target = Path.Combine(outputDir ?? Path.GetDirectoryName(Path.GetFullPath(file))!,
                                             Path.GetFileNameWithoutExtension(file) + ".AGF");
                File.WriteAllBytes(target, AgfEncoder.Encode(image));
                written++;
                Console.WriteLine($"{file}: {image.Width}x{image.Height} -> {target}");
            }
            catch (Exception error) when (error is InvalidDataException or IOException or ArgumentException)
            {
                failed++;
                Console.Error.WriteLine($"picture: {file}: {error.Message}");
            }
        }
        Console.WriteLine($"picture: {written} encoded" + (failed > 0 ? $", {failed} failed" : ""));
        return failed > 0 ? 1 : 0;
    }

    public static int Run(CommandInputs inputs)
    {
        string[] args = inputs.Args;
        Sys4AssetCatalog catalog = inputs.Catalog;
        string outputDir = Path.GetFullPath(inputs.Option("--output-dir") ?? inputs.Defaults.PictureFolder(inputs.GameId));
        var pictures = new ResourceMap(catalog, inputs.AssetStore, Console.Error.WriteLine, inputs.AssetOptions.AllowBmpAsAgf);
        var names = new List<string>();
        for (int k = 1; k < args.Length; k++)
        {
            if (Valued.Contains(args[k])) { k++; continue; }
            if (!args[k].StartsWith("--", StringComparison.Ordinal)) names.Add(args[k]);
        }
        bool all = inputs.Has("--all");
        List<AssetEntry> entries;
        if (all)
            entries = catalog.Files.Concat(catalog.AppendPacks.OrderBy(pair => pair.Key).SelectMany(pair => pair.Value.Files))
                .Where(entry => entry.Name.EndsWith(".AGF", StringComparison.OrdinalIgnoreCase)).ToList();
        else
        {
            if (names.Count == 0)
            {
                Console.Error.WriteLine("usage: picture <NAME...> | --all [--output-dir DIR]");
                return 2;
            }
            entries = [];
            foreach (string name in names)
            {
                if (catalog.ResolveMountedName(name) is { IsPlaceholder: false } entry) entries.Add(entry);
                else { Console.Error.WriteLine($"picture: no record {name} in the catalog or its appends"); return 1; }
            }
        }
        Directory.CreateDirectory(outputDir);
        int written = 0, failed = 0, movies = 0;
        foreach (AssetEntry entry in entries)
        {
            try
            {
                RgbaImage image = pictures.DecodeTexture(entry);
                string file = Path.Combine(outputDir, Path.GetFileNameWithoutExtension(entry.Name) + ".png");
                File.WriteAllBytes(file, PngWriter.Write(image));
                written++;
                if (!all) Console.WriteLine($"{entry.Name}: {image.Width}x{image.Height} -> {file}");
            }
            // A movie is an MPEG stream under an AGF name (ResourceMap.ReadMovie): --all passes over it.
            catch (InvalidDataException) when (IsMoviePayload(entry))
            {
                movies++;
                if (all) continue;
                failed++;
                Console.Error.WriteLine($"picture: {entry.Name} is a movie (an MPEG stream), not a picture");
            }
            catch (Exception error) when (error is InvalidDataException or IOException)
            {
                failed++;
                Console.Error.WriteLine($"picture: {entry.Name}: {error.Message}");
            }
        }
        Console.WriteLine($"picture: {written} written to {outputDir}" + (all && movies > 0 ? $", {movies} movies passed over" : "")
                          + (failed > 0 ? $", {failed} failed" : ""));
        return failed > 0 ? 1 : 0;

        bool IsMoviePayload(AssetEntry entry)
        {
            try { pictures.ReadMovie(entry); return true; }
            catch (InvalidDataException) { return false; }
        }
    }
}
