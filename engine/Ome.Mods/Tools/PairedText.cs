using System.Text;
using Ome.Engine.Localization;
using Ome.Engine.Model;
using Ome.Engine.Modding;
using Ome.Engine.Sys4;
using Ome.Mods.Linking;

namespace Ome.Mods.Tools;

/// <summary>
/// The texts of an export that the original engine draws wrongly and the port does not. An engine that draws a text into a
/// surface (<see cref="EngineModding.DrawsTextInPairs"/>; AGE 0.87D's <c>run_prepare@0x41bce0</c>) takes two bytes of it at a
/// time and looks for the end only between them, so half-width letters need care there. No text of a game is one of these.
/// </summary>
internal static class PairedText
{
    /// <summary>What such an engine makes of <paramref name="text"/>, and the remedy; null when it draws it right. A text in
    /// a script is filled up with zeros to a multiple of four.</summary>
    internal static string? Fault(string text)
    {
        int bytes = 0;
        foreach (Rune character in text.EnumerateRunes())
        {
            int size = Sys4TextEncoding.Replacing.GetByteCount(character.ToString());
            if (size == 2 && bytes % 2 != 0)
                return $"tears \"{character}\" in two, with an odd number of half-width characters before it: add a "
                       + "half-width space there";
            bytes += size;
        }
        return bytes % 4 == 3 ? "shows a piece of an earlier text at its end: add a half-width space there" : null;
    }

    /// <summary>A line for each such text of <paramref name="scripts"/>, with its script and offset.</summary>
    internal static IReadOnlyList<string> Lines(ModLinkBase linkBase, IEnumerable<(string Name, byte[] Bytes)> scripts)
    {
        var lines = new List<string>();
        if (!linkBase.Engine.DrawsTextInPairs) return lines;
        int? showText = linkBase.Table.ByLabel("show-text");
        foreach (var (name, bytes) in scripts)
        {
            Ome.Engine.Model.Script code = Sys4Loader.Parse(bytes, linkBase.Table, name);
            foreach (Instruction instruction in code.Instructions)
                if (instruction.Opcode == showText && instruction.Args.Count >= 2
                    && MessageSegmenter.TryGetLiteral(code, instruction.Args[1], out string text) && Fault(text) is { } fault)
                    lines.Add($"{name} 0x{instruction.Offset:x}: \"{text}\" {fault}");
        }
        return lines;
    }
}
