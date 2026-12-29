using Ome.Engine.Sys4;
using Xunit;

public class FileTextTests
{
    [Fact]
    public void DecodesXorFfCp932Ascii()
    {
        // "AB\0\0" little-endian = 0x00004241, stored XOR 0xFFFFFFFF
        uint[] dw = { 0x00004241u ^ 0xFFFFFFFFu };
        var (text, nd) = FileText.Cp932.DecodeScriptString(dw, 0);
        Assert.Equal("AB", text);
        Assert.Equal(1, nd);
    }

    [Fact]
    public void DecodesHalfWidthKatakanaBetweenFullWidthCharacters()
    {
        // Kamidori ITMES "ぐろｰぶ": a single-byte half-width prolonged mark (0xB0) between full-width kana.
        byte[] raw = [0x82, 0xAE, 0x82, 0xEB, 0xB0, 0x82, 0xD4, 0x00];
        uint[] dw = Enumerable.Range(0, raw.Length / 4)
            .Select(k => BitConverter.ToUInt32(raw, k * 4) ^ 0xFFFFFFFFu).ToArray();
        var (text, nd) = FileText.Cp932.DecodeScriptString(dw, 0);
        Assert.Equal("ぐろｰぶ", text);
        Assert.Equal(2, nd);
    }

    [Fact]
    public void DecodesControlCharactersAsNativeLaysThemOut()
    {
        // The translated Kamidori install's SC2310@0x1232: a tab, a space, then the text. Native draws the tab as a
        // single-byte glyph, so the string decodes whole and encodes back to the same bytes.
        byte[] raw = [0x09, 0x20, 0x81, 0x5C, 0x54, 0x68, 0x65, 0x00];
        uint[] dw = Enumerable.Range(0, raw.Length / 4)
            .Select(k => BitConverter.ToUInt32(raw, k * 4) ^ 0xFFFFFFFFu).ToArray();
        var (text, nd) = FileText.Cp932.DecodeScriptString(dw, 0);
        Assert.Equal("\u0009 ―The", text);
        Assert.Equal(2, nd);
        System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
        Assert.Equal(raw[..^1], System.Text.Encoding.GetEncoding(932).GetBytes(text!));
    }

    [Fact]
    public void KeepsBytesOutsideJisX0208ByteForByte()
    {
        // Native reads every byte before the NUL and checks none. Each character unit below decodes to one character
        // and the string encodes back to the same bytes: NEC row 13, IBM, NEC-selected IBM, user-defined, an unused
        // lead, a 0x80 lead, the single byte 0xA0, a 0xFD lead and a bad trail.
        byte[] raw =
        [
            0x87, 0x40, 0xFA, 0x40, 0xED, 0x40, 0xF0, 0x40, 0xEB, 0x40, 0x80, 0x41, 0xA0, 0x42, 0xFD, 0x43,
            0x81, 0x20, 0x00,
        ];
        byte[] padded = [.. raw, .. new byte[(4 - raw.Length % 4) % 4]];
        uint[] dw = Enumerable.Range(0, padded.Length / 4)
            .Select(k => BitConverter.ToUInt32(padded, k * 4) ^ 0xFFFFFFFFu).ToArray();
        var (text, nd) = FileText.Cp932.DecodeScriptString(dw, 0);
        int R(int code) => Sys4TextEncoding.RawBase + code;
        Assert.Equal(
            [0x2460, 0x2170, R(0xED40), 0xE000, R(0xEB40), R(0x8041), 0xF8F0, 0x42, R(0xFD43), R(0x8120)],
            text!.EnumerateRunes().Select(rune => rune.Value));
        Assert.Equal(5, nd);
        Assert.Equal(raw[..^1], Sys4TextEncoding.Strict.GetBytes(text));
    }

    [Fact]
    public void RejectsNonString()
    {
        // 0x00000000 XOR-decodes to bytes 0xFF,0xFF,0xFF,0xFF -> no NUL, invalid
        uint[] dw = { 0x00000000u };
        var (text, _) = FileText.Cp932.DecodeScriptString(dw, 0);
        Assert.Null(text);
    }

    /// <summary>SYS5: two bytes a character, so a string's NUL is a whole zero unit, not a zero byte.</summary>
    [Theory]
    [InlineData("", 1)]
    [InlineData("A", 1)]
    [InlineData("「あ", 2)]
    [InlineData("𠮷Ā", 2)]           // U+0100's low byte is zero
    public void AScriptStringOfEitherTextTakesItsOwnBytes(string text, int dwords)
    {
        uint[] held = FileText.Utf16.EncodeScriptString(text);
        Assert.Equal(dwords, held.Length);
        Assert.Equal((text, dwords), FileText.Utf16.DecodeScriptString([7, .. held, 7], 1));
        string lone = text + '\ud842';   // half a pair, which stays as it is
        Assert.Equal(lone, FileText.Utf16.DecodeScriptString(FileText.Utf16.EncodeScriptString(lone), 0).Text);
        Assert.Equal((null, 0), FileText.Utf16.DecodeScriptString([0xFFFF0000u ^ 0xFF00FF00u], 0));
    }

    [Fact]
    public void ACharacterTheTextLacksIsRefusedOrReplaced()
    {
        Assert.Throws<System.Text.EncoderFallbackException>(() => FileText.Cp932.EncodeScriptString("é한"));
        Assert.Contains("?", FileText.Cp932.DecodeScriptString(FileText.Cp932.EncodeScriptString("한", replace: true), 0).Text);
        Assert.Equal("한", FileText.Utf16.DecodeScriptString(FileText.Utf16.EncodeScriptString("한"), 0).Text);
    }

    [Fact]
    public void AFieldEndsAtItsNulAndLeavesRoomForOne()
    {
        foreach (FileText text in new[] { FileText.Cp932, FileText.Utf16 })
        {
            var field = new byte[8 * text.CharacterSize];
            Array.Fill(field, (byte)0x41);
            text.WriteField(field.AsSpan(0, 4 * text.CharacterSize), "AB", "name");
            field.AsSpan(2 * text.CharacterSize, text.CharacterSize).Clear();
            Assert.Equal("AB", text.ReadField(field));   // the bytes after the NUL are no text
            Assert.Throws<ArgumentException>(() => text.WriteField(field, "12345678", "name"));
            Assert.True(text.StartsWith(text.MagicBytes("SYS5502"), "SYS5"));
            Assert.Equal("SYS5502 ", text.ReadMagic(text.MagicBytes("SYS5502")));
        }
        Assert.False(FileText.Utf16.StartsWith("SYS5502 "u8, "SYS5"));
    }

    [Fact]
    public void TheCatalogHeadersOffsetsAreTheInstalledFiles()
    {
        static int[] List(FileText text) => CatalogHeaderLayout.OfList(text) is var h
            ? [h.SavedPrefixAt, h.CanvasAt, h.BankSizesAt, h.SizesAt, h.PackedSizeAt, h.StreamAt] : [];
        static int[] Append(FileText text) => CatalogHeaderLayout.OfAppend(text) is var h
            ? [h.SelectorAt, h.SizesAt, h.PackedSizeAt, h.StreamAt] : [];
        Assert.Equal([0xf0, 0x108, 0x114, 0x12c, 0x134, 0x138], List(FileText.Cp932));
        Assert.Equal([0x1e0, 0x1f8, 0x204, 0x21c, 0x224, 0x228], List(FileText.Utf16));
        Assert.Equal([0x108, 0x10c, 0x114, 0x118], Append(FileText.Cp932));
        Assert.Equal([0x210, 0x214, 0x21c, 0x220], Append(FileText.Utf16));
        Assert.Equal((0x20, 0x3c), (ScriptHeaderLayout.LengthFieldAt(FileText.Cp932), ScriptHeaderLayout.BodyAt(FileText.Cp932, 0x1c)));
        Assert.Equal((0x28, 0x44), (ScriptHeaderLayout.LengthFieldAt(FileText.Utf16), ScriptHeaderLayout.BodyAt(FileText.Utf16, 0x1c)));
    }
}
