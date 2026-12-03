using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Godot;
using Ome.Engine.Frontend.Shell;
using Ome.Engine.Modding;
using Ome.Engine.Profiles;
using Ome.Engine.Text;
using Ome.Engine.Vm;
using Ome.Mods.Packages;
using Ome.Scripting.Lua;

public partial class Main
{
    private void RunPackageSmoke()
    {
        try
        {
            if (!OS.HasFeature("linux") && !OS.HasFeature("windows"))
                throw new PlatformNotSupportedException(
                    "the packaged-runtime smoke gate supports Linux and Windows x64");
            // The registry's opcode count (tools/age_opcodes.py's OPCODES; test_package_linux_x64.py keeps this, the
            // Linux build's marker and the packager's equal to it).
            var table = OmeRuntimeMetadata.LoadOpcodeTable();
            if (table.Count != 558)
                throw new InvalidOperationException(
                    $"embedded opcode table has {table.Count} entries; expected 558");
            if (!table.TryGet(0x55, out string label, out int argc)
                || label != "mov" || argc != 2)
                throw new InvalidOperationException("embedded opcode 0x55 metadata is invalid");
            uint ffmpegAbi = FfmpegMovieNative.AbiVersion();
            if (ffmpegAbi != FfmpegMovieNative.SupportedAbiVersion)
                throw new InvalidOperationException(
                    $"native FFmpeg shim ABI is {ffmpegAbi}; expected {FfmpegMovieNative.SupportedAbiVersion}");
            CheckCompiledPaths();
            // A package that ships fonts (the Linux one) prints their line first; the release checks both
            // (tools/package_linux_x64.py's SMOKE_MARKERS).
            if (CheckBundledFonts() is { } fonts) GD.Print(fonts);
            GD.Print($"PACKAGE SMOKE OK: opcodes={table.Count} ffmpeg-abi={ffmpegAbi}");
            // --hold keeps the engine running until its standard input closes, so the release smoke can check that the
            // line reached its pipe while the engine ran (launcher plan §4.12: project.godot's flush_stdout_on_print).
            if (Array.IndexOf(OS.GetCmdlineUserArgs(), "--hold") >= 0) Console.In.ReadToEnd();
            GetTree().Quit(0);
        }
        catch (Exception error)
        {
            GD.PushError($"[package-smoke] {error}");
            GetTree().Quit(1);
        }
    }

    /// <summary>
    /// Code a release compiles with NativeAOT differently from the JIT the tests run under, reached without a game: the
    /// JSON and TOML read through source-generated metadata, and the Lua runtime. A package that breaks one fails here,
    /// in the release build, instead of in a player's game (docs/platform-portability.md, "Fewer files in a package").
    /// </summary>
    private static void CheckCompiledPaths()
    {
        if (GameProfileRegistry.BuiltIn.Profiles.Length < 2)
            throw new InvalidOperationException("the embedded game manifests did not read");
        if (ShellStrings.Embedded("en") is not { Count: > 0 })
            throw new InvalidOperationException("the shell's English strings did not read");
        foreach (string id in ShippedPackages.Ids)
        {
            using ModPackage? package = ShippedPackages.Open(id);
            if (package?.Id != id) throw new InvalidOperationException($"the shipped package {id} did not open");
        }
        if (ShippedPackages.Ids.Count == 0) throw new InvalidOperationException("the engine ships no packages");
        string snapshot = GameSession.FromJson(new GameSession().ToJson()).ToJson();
        if (!snapshot.StartsWith('{')) throw new InvalidOperationException("a session snapshot did not round-trip");
        using var lua = new LuaModRuntime();
        ModSourceCheck check = lua.Check(new ModSource("smoke", "smoke.lua",
            "local t = {} for i = 1, 3 do t[i] = i * i end return t[3]"));
        if (check.Errors.Count != 0) throw new InvalidOperationException($"Lua did not compile: {check.Errors[0].Message}");
    }

    /// <summary>The faces the policy's stand-ins name for the MS faces the scripts ask for, with the bundled files that
    /// answer them (tools/fonts-linux-x64.json).</summary>
    private static readonly (string Requested, string Bundled)[] BundledStandIns =
    [
        ("ＭＳ ゴシック", "BIZ UDGothic"),
        ("ＭＳ 明朝", "BIZ UDMincho"),
    ];

    /// <summary>
    /// The fonts the package ships beside its program (<see cref="BundledFonts"/>). On their own: each file reads as a
    /// face; each bundled family has its regular and its bold face; the first face the policy names for ＭＳ ゴシック
    /// and ＭＳ 明朝 is that family's; a kanji draws through both at both weights; and a character none of them has
    /// goes on to the system's fonts, the line reporting whether one drew it (<c>fallback=drawn</c>) or none had it
    /// (<c>fallback=none</c>, the missing glyph the game is told of). Among the installed fonts, as the game finds
    /// them: all the files are there, and the first face the policy names for each MS face that this system has is
    /// the face itself or the bundled family (the system's own copy of the family, where it has one, comes first).
    /// Null for a package without the folder (docs/platform-portability.md, "Bundled fonts").
    /// </summary>
    private static string? CheckBundledFonts()
    {
        IReadOnlyList<string> files = BundledFonts.Files();
        if (files.Count == 0) return null;
        var policy = PortableTextRenderingPolicy.Load(PortableTextRenderingPolicy.JapaneseFallbackResourcePath);
        int[] weights = [policy.Raster.RegularWeight, policy.Raster.BoldWeight];
        InstalledFace? FirstStandIn(InstalledFontIndex index, string requested, int weight)
            => policy.ResolveFamilies(requested).Select(name => index.Resolve(name, weight))
                     .FirstOrDefault(face => face != null);

        InstalledFontIndex own = InstalledFontIndex.Scan(files, message => throw new InvalidOperationException(
            $"a bundled font did not read: {message}"));
        int faces = own.Families.Sum(family => family.Faces.Count);
        if (faces < files.Count)
            throw new InvalidOperationException($"the {files.Count} bundled font files read as {faces} faces");
        foreach ((string requested, string family) in BundledStandIns)
        foreach (int weight in weights)
        {
            if (own.Resolve(family, weight) is not { } face || face.Face.WeightClass != weight)
                throw new InvalidOperationException($"{family} has no bundled face of weight {weight}");
            if (FirstStandIn(own, requested, weight) != face)
                throw new InvalidOperationException($"the policy does not stand {family} in for {requested}");
        }

        StringComparer paths = OperatingSystem.IsWindows() ? StringComparer.OrdinalIgnoreCase : StringComparer.Ordinal;
        var bundled = new HashSet<string>(files.Select(Path.GetFullPath), paths);
        InstalledFontIndex installed = ScanInstalledFonts();
        int found = installed.Families.SelectMany(family => family.Faces)
                             .Count(face => bundled.Contains(Path.GetFullPath(face.Face.Source)));
        if (found != faces)
            throw new InvalidOperationException($"{found} of the {faces} bundled faces are among the installed fonts");
        foreach ((string requested, string family) in BundledStandIns)
        foreach (int weight in weights)
        {
            InstalledFace? first = FirstStandIn(installed, requested, weight);
            if (first == null || first != installed.Resolve(requested, weight) && first != installed.Resolve(family, weight))
                throw new InvalidOperationException(
                    $"{requested} at weight {weight} resolves to {first?.Face.Source ?? "no face"}, not {family}");
        }

        using var rasterizer = new GodotTextServerGlyphMaskRasterizer(policy, () => own);
        GlyphMask Draw(string face, int weight, int scalar, ushort? code)
            => rasterizer.Rasterize(new GlyphRasterRequest(face, 24, 0, weight, scalar, code,
                                                           GlyphRasterPolicy.PortableUnicode));
        foreach ((string requested, _) in BundledStandIns)
        foreach (int weight in weights)
        {
            GlyphMask kanji = Draw(requested, weight, '漢', 0x8abf);
            if (kanji.Width == 0 || !kanji.Coverage.Span.ContainsAnyExcept((byte)0))
                throw new InvalidOperationException($"漢 drew nothing in {requested} at weight {weight}");
        }
        // U+0531 (Ա) is in none of the bundled fonts, nor in CP932.
        string fallback;
        try
        {
            fallback = Draw("ＭＳ ゴシック", weights[0], 0x0531, null).Width > 0 ? "drawn" : "blank";
        }
        catch (InvalidOperationException)
        {
            fallback = "none";
        }
        return $"BUNDLED FONTS OK: faces={faces} fallback={fallback}";
    }
}
