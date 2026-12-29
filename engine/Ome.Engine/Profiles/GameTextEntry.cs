using System.Collections.Immutable;
using Ome.Engine.Sys4;

namespace Ome.Engine.Profiles;

/// <summary>How a game's dialog 10 accepts what was typed (<see cref="GameTextEntry"/>).</summary>
public enum TextEntryLimit
{
    /// <summary>At most <see cref="GameTextEntry.MaxBytes"/> CP932 bytes, every character double-byte; two errors
    /// (Himegari's name entry, AGERC.DLL <c>agerc_fullwidth_text_dialog_proc@0x10002140</c>).</summary>
    FullwidthBytes,

    /// <summary>At most <see cref="GameTextEntry.MaxBytes"/> CP932 bytes of any characters; one error.</summary>
    Bytes,

    /// <summary>The longest prefix whose width fits <see cref="GameTextEntry.MaxWidth"/>, kept without an error.</summary>
    Width,

    /// <summary><see cref="Width"/> over UTF-16 text (AGE 5.02's AGERC.DLL, <c>+0xa380</c>): an ASCII character counts
    /// <see cref="GameTextEntry.SingleByteWidth"/> and any other <see cref="GameTextEntry.DoubleByteWidth"/>, half-width
    /// katakana too; a surrogate pair is one character.</summary>
    Utf16Width,

    /// <summary>Two strings of at most <see cref="GameTextEntry.MaxBytes"/> CP932 bytes each, which the editor shows as one
    /// text: the first gets as many whole characters as fit, the second the rest; one error (峰深き瀬にたゆたう唄's save
    /// comment, AGERC.DLL <c>0x100016d0</c>).</summary>
    TwoStrings,
}

/// <summary>What the accept made of the text: an error to show with the dialog kept open, or the text to return, with
/// <see cref="TextEntryLimit.TwoStrings"/> its two parts.</summary>
public readonly record struct TextEntryCheck(FullwidthTextValidationError Error, string Text, string? SecondText = null);

/// <summary>
/// The profile's <c>textEntry</c> entry: AGERC command 10's dialog, which op 0x144 opens. Each game's AGERC.DLL has its
/// own dialog resource 10 and its own procedure (docs/engine-re.md, "AGERC's dialog 10 in each game"), so the rule and
/// the dialog's words are the game's. <see cref="Text"/> holds the words by language, keyed by the shell's
/// <c>name-entry.*</c> keys; the shell puts them above its own table for that language and below a package's entries.
/// A profile without the entry has Himegari's.
/// </summary>
public sealed record GameTextEntry
{
    public GameTextEntry(TextEntryLimit limit, int maxBytes = 0, int doubleByteWidth = 0, int singleByteWidth = 0,
                         int maxWidth = 0, IReadOnlyDictionary<string, IReadOnlyDictionary<string, string>>? text = null)
    {
        if (limit is TextEntryLimit.FullwidthBytes or TextEntryLimit.Bytes or TextEntryLimit.TwoStrings && maxBytes < 1)
            throw new ArgumentException($"textEntry: limit {limit} needs maxBytes of 1 or more", nameof(maxBytes));
        if (IsWidth(limit) && (doubleByteWidth < 1 || singleByteWidth < 1 || maxWidth < 1))
            throw new ArgumentException("textEntry: a width limit needs doubleByteWidth, singleByteWidth and maxWidth of 1 or more",
                                        nameof(maxWidth));
        Limit = limit;
        MaxBytes = maxBytes;
        DoubleByteWidth = doubleByteWidth;
        SingleByteWidth = singleByteWidth;
        MaxWidth = maxWidth;
        Text = (text ?? new Dictionary<string, IReadOnlyDictionary<string, string>>())
            .ToImmutableDictionary(pair => pair.Key, pair => pair.Value.ToImmutableDictionary(StringComparer.Ordinal),
                                   StringComparer.Ordinal);
    }

    /// <summary>Himegari's: 16 bytes of double-byte characters, in the shell's own words.</summary>
    public static GameTextEntry NameEntry { get; } = new(TextEntryLimit.FullwidthBytes, maxBytes: Cp932Text.NativeNameByteLimit);

    public TextEntryLimit Limit { get; }
    private static bool IsWidth(TextEntryLimit limit) => limit is TextEntryLimit.Width or TextEntryLimit.Utf16Width;

    public int MaxBytes { get; }
    public int DoubleByteWidth { get; }
    public int SingleByteWidth { get; }
    public int MaxWidth { get; }
    public ImmutableDictionary<string, ImmutableDictionary<string, string>> Text { get; }

    /// <summary>The rule with AGERC's <c>_SetNameLenMax@20</c> applied (<c>ShellRules.NameLengthExport</c>): a width
    /// limit becomes <paramref name="maxCharacters"/> full-width characters, as AGE 4.60B's dialog 10 multiplies the value
    /// by 18 in 32 bits; nothing fits under a value of 0 or less. The other limits do not change.</summary>
    public GameTextEntry WithMaxCharacters(int? maxCharacters)
    {
        if (maxCharacters is not int characters || !IsWidth(Limit)) return this;
        return new GameTextEntry(this, characters);
    }

    private GameTextEntry(GameTextEntry rule, int maxCharacters)
    {
        Limit = rule.Limit;
        MaxBytes = rule.MaxBytes;
        DoubleByteWidth = rule.DoubleByteWidth;
        SingleByteWidth = rule.SingleByteWidth;
        MaxWidth = unchecked(maxCharacters * rule.DoubleByteWidth);
        Text = rule.Text;
        _maxCharacters = maxCharacters;
    }

    private readonly int? _maxCharacters;

    /// <summary>The characters a width limit holds, which the dialog's prompt names where its words have
    /// <c>{max}</c>: what <see cref="WithMaxCharacters"/> was given, else <see cref="MaxWidth"/> over
    /// <see cref="DoubleByteWidth"/>; 0 for another limit.</summary>
    public int MaxCharacters => !IsWidth(Limit) ? 0 : _maxCharacters ?? MaxWidth / DoubleByteWidth;

    /// <summary>The dialog's prompt with <c>{max}</c> replaced by <see cref="MaxCharacters"/>.</summary>
    public string Prompt(string words)
        => words.Replace("{max}", MaxCharacters.ToString(System.Globalization.CultureInfo.InvariantCulture),
                         StringComparison.Ordinal);

    /// <summary>The text the editor opens with: the op's second string, or both of <see cref="TextEntryLimit.TwoStrings"/>
    /// one after the other.</summary>
    public string InitialText(string first, string second) => Limit == TextEntryLimit.TwoStrings ? first + second : second;

    /// <summary>What the dialog's accept does with <paramref name="text"/>.</summary>
    public TextEntryCheck Check(string text) => Limit switch
    {
        TextEntryLimit.FullwidthBytes => new(Cp932Text.ValidateFullwidthName(text, MaxBytes), text),
        TextEntryLimit.Bytes => new(Cp932Text.ValidateByteLength(text, MaxBytes), text),
        TextEntryLimit.TwoStrings => CheckTwoStrings(text),
        TextEntryLimit.Utf16Width => new(FullwidthTextValidationError.None, Utf16Prefix(text)),
        _ => new(FullwidthTextValidationError.None, Cp932Text.WidthPrefix(text, DoubleByteWidth, SingleByteWidth, MaxWidth)),
    };

    private string Utf16Prefix(string text)
    {
        int width = 0, length = 0;
        while (length < text.Length)
        {
            width += text[length] < 0x80 ? SingleByteWidth : DoubleByteWidth;
            if (width > MaxWidth) break;
            length += char.IsSurrogatePair(text, length) ? 2 : 1;
        }
        return text[..length];
    }

    private TextEntryCheck CheckTwoStrings(string text)
    {
        // A width of 2 and 1 counts bytes.
        string first = Cp932Text.WidthPrefix(text, 2, 1, MaxBytes), rest = text[first.Length..];
        return new(Cp932Text.ValidateByteLength(rest, MaxBytes), first, rest);
    }
}
