namespace Ome.Engine.Text;

/// <summary>
/// The character a build asks GDI for, in the form its text has: a cp932 code, a single byte as its value and a double byte
/// as lead × 256 + trail, or a Unicode character (docs/engine-re.md, "Glyphs in 5.02"). Native tests this number for a blank,
/// a half-width character, a dash or the extended face, and the two forms have different numbers for each.
/// </summary>
public readonly record struct GlyphCode(int Value, bool IsUnicode)
{
    /// <summary>A Unicode character, a surrogate pair as the one it stands for.</summary>
    public static GlyphCode Unicode(int scalar) => new(scalar, true);

    public static implicit operator GlyphCode(ushort cp932) => new(cp932, false);

    /// <summary>The code as cp932, or null for a Unicode character.</summary>
    public ushort? Cp932 => IsUnicode ? null : (ushort)Value;

    public override string ToString() => IsUnicode ? $"U+{Value:X4}" : $"CP932 0x{Value:x4}";
}
