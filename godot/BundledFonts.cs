using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Godot;

/// <summary>
/// The fonts a package ships in a <c>fonts</c> folder beside its program: the Linux package's BIZ UDGothic and BIZ
/// UDMincho, Regular and Bold (docs/platform-portability.md, "Bundled fonts"; tools/fonts-linux-x64.json pins them).
/// They join the installed fonts (<see cref="Main"/>'s installed-font scan), so the portable text backend finds them by
/// name as it finds an installed face. The policy names them first among the stand-ins for ＭＳ ゴシック and ＭＳ 明朝
/// (godot/config/japanese-text-rendering.json): behind the requested face itself when the system has it, and ahead
/// of the system's fonts, which stay behind them for a character they lack. An editor run and the Windows package have
/// no such folder.
/// </summary>
public static class BundledFonts
{
    public const string FolderName = "fonts";

    private static readonly string[] Extensions = [".ttf", ".otf", ".ttc"];

    /// <summary>The folder beside the running program.</summary>
    public static string Folder => Path.Combine(Path.GetDirectoryName(OS.GetExecutablePath()) ?? "", FolderName);

    /// <summary>The font files in <see cref="Folder"/>, in name order; none when there is no such folder.</summary>
    public static IReadOnlyList<string> Files()
    {
        string folder = Folder;
        if (!Directory.Exists(folder)) return [];
        return Directory.EnumerateFiles(folder)
            .Where(path => Extensions.Contains(Path.GetExtension(path), StringComparer.OrdinalIgnoreCase))
            .Order(StringComparer.Ordinal)
            .ToArray();
    }
}
