using System.Text;
using Ome.Engine.Sys4;

namespace Ome.Engine.Text;

/// <summary>
/// How an engine build chooses the characters a horizontal ADV layout keeps on the line they overflow
/// (docs/engine-re.md, "Kamidori against Arterial, triaged"): where they come from differs between builds, so the
/// build names the source (docs/superpowers/specs/2026-11-12-engine-layering-design.md §7.3, form 3).
/// </summary>
public abstract class LineEndRule
{
    private LineEndRule() { }

    /// <summary>The same three whatever the catalog says: 4.24J's and 4.33G's layout builders
    /// (adv_text_append_horizontal_glyph_records@0x45b710 in 4.33G) compare the glyph's bytes with <c>81 41</c>,
    /// <c>81 42</c> and <c>81 76</c>.</summary>
    public static LineEndRule FixedThree { get; } = new Fixed();

    /// <summary>The same three, and every single-byte character: 3.09H's line builder (0x43ccd0) asks for a lead byte
    /// before it wraps, so a Latin word or a number goes on past the right bound.</summary>
    public static LineEndRule FixedThreeAndSingleBytes { get; } = new FixedDoubleByte();

    /// <summary>The catalog trailer's <c>JUSTIFYCHAR</c> values and nothing else: 4.38D's builder calls
    /// text_is_justify_character@0x457950, which compares the glyph's bytes with each entry of a list
    /// engine_initialize@0x416c00 fills from those pairs. A catalog without the key keeps no character.</summary>
    public static LineEndRule CatalogList { get; } = new Catalog();

    /// <summary>The characters for an install's settings.</summary>
    /// <param name="characters">What the build's text counts (<see cref="TextRules.Characters"/>).</param>
    public abstract LineEndCharacters For(Sys4StartupSettings settings,
                                          TextCharacters characters = TextCharacters.Cp932Bytes);

    private sealed class Fixed : LineEndRule
    {
        public override LineEndCharacters For(Sys4StartupSettings settings, TextCharacters characters) => LineEndCharacters.FixedThree;
    }

    private sealed class FixedDoubleByte : LineEndRule
    {
        public override LineEndCharacters For(Sys4StartupSettings settings, TextCharacters characters) => LineEndCharacters.FixedThreeAndSingleBytes;
    }

    private sealed class Catalog : LineEndRule
    {
        public override LineEndCharacters For(Sys4StartupSettings settings, TextCharacters characters)
        {
            ArgumentNullException.ThrowIfNull(settings);
            return LineEndCharacters.Of(settings.JustifyCharacters, characters);
        }
    }
}

/// <summary>
/// The characters a horizontal ADV layout does not wrap before: one that crosses the right bound stays on its line
/// (<see cref="RetainedGlyphLayoutEngine"/>). A build picks them through its <see cref="LineEndRule"/>.
/// </summary>
public sealed class LineEndCharacters
{
    private readonly HashSet<GlyphCode> _codes;
    private readonly bool _singleBytes;

    private LineEndCharacters(IEnumerable<GlyphCode> codes, bool singleBytes = false)
        => (_codes, _singleBytes) = ([.. codes], singleBytes);

    private static GlyphCode[] ThreeCodes => [(ushort)0x8141, (ushort)0x8142, (ushort)0x8176];

    /// <summary>、 。 and 」 (<see cref="LineEndRule.FixedThree"/>).</summary>
    public static LineEndCharacters FixedThree { get; } = new(ThreeCodes);

    /// <summary>、 。 and 」, and every single-byte character
    /// (<see cref="LineEndRule.FixedThreeAndSingleBytes"/>).</summary>
    public static LineEndCharacters FixedThreeAndSingleBytes { get; } = new(ThreeCodes, singleBytes: true);

    /// <summary>No character: every glyph that crosses the bound wraps.</summary>
    public static LineEndCharacters None { get; } = new([]);

    /// <summary>
    /// The characters <paramref name="entries"/> name (<see cref="LineEndRule.CatalogList"/>). Native compares a
    /// glyph's one or two CP932 bytes with a whole entry, so an entry that is not exactly one character matches no
    /// glyph and is left out, as is a character CP932 lacks. 5.02 compares Unicode characters likewise (0x487280).
    /// </summary>
    public static LineEndCharacters Of(IEnumerable<string> entries, TextCharacters characters = TextCharacters.Cp932Bytes)
    {
        ArgumentNullException.ThrowIfNull(entries);
        if (characters == TextCharacters.Utf16Units)
            return new LineEndCharacters(entries.Where(entry => entry is { Length: > 0 })
                .Select(entry => entry.EnumerateRunes().ToArray()).Where(runes => runes.Length == 1)
                .Select(runes => GlyphCode.Unicode(runes[0].Value)));
        Encoding cp932 = Sys4TextEncoding.Strict;
        var codes = new List<GlyphCode>();
        foreach (string entry in entries)
        {
            byte[] bytes;
            try { bytes = cp932.GetBytes(entry ?? ""); }
            catch (EncoderFallbackException) { continue; }
            if (bytes.Length == 1) codes.Add((ushort)bytes[0]);
            else if (bytes.Length == 2 && bytes[0] is >= 0x81 and <= 0x9f or >= 0xe0 and <= 0xfc)
                codes.Add((ushort)(bytes[0] << 8 | bytes[1]));
        }
        return new LineEndCharacters(codes);
    }

    /// <summary>The codes, in the form of the build's text.</summary>
    public IReadOnlyCollection<GlyphCode> Codes => _codes;

    /// <summary>Whether a glyph with this code stays on the line it overflows.</summary>
    public bool Contains(GlyphCode code) => _singleBytes && code.Cp932 < 0x100 || _codes.Contains(code);
}
