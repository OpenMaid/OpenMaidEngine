namespace Ome.Engine.Sys4;

/// <summary>
/// Where the fields of a catalog's header are, in bytes (docs/sys4-format-notes.md). Both kinds start with the magic and the
/// game's title, and every later offset follows from how wide a character of those is (<see cref="FileText"/>). The title has
/// 232 characters in a game's own list and 256 in an append catalog.
/// </summary>
public readonly record struct CatalogHeaderLayout
{
    private const int BaseTitleLength = 232, AppendTitleLength = 256;

    private CatalogHeaderLayout(FileText text, int titleLength)
    {
        TitleAt = text.MagicSize;
        TitleSize = titleLength * text.CharacterSize;
    }

    /// <summary>The header of a game's own list, <c>SYSnINI.BIN</c>.</summary>
    public static CatalogHeaderLayout OfList(FileText text)
    {
        var layout = new CatalogHeaderLayout(text, BaseTitleLength);
        int after = layout.TitleAt + layout.TitleSize;
        return layout with { SavedPrefixAt = after, CanvasAt = after + 0x18, BankSizesAt = after + 0x24, SizesAt = after + 0x3c };
    }

    /// <summary>The header of an append catalog, <c>*.AAI</c>.</summary>
    public static CatalogHeaderLayout OfAppend(FileText text)
    {
        var layout = new CatalogHeaderLayout(text, AppendTitleLength);
        int after = layout.TitleAt + layout.TitleSize;
        return layout with { SelectorAt = after, SizesAt = after + 4 };
    }

    public int TitleAt { get; }
    public int TitleSize { get; }

    /// <summary>A list's six counts of the cells a save keeps, by bank. 0 in an append, as the next two are.</summary>
    public int SavedPrefixAt { get; private init; }
    /// <summary>A list's default screen, width and height.</summary>
    public int CanvasAt { get; private init; }
    /// <summary>A list's six bank sizes.</summary>
    public int BankSizesAt { get; private init; }

    /// <summary>An append's selector, the high byte of its files' ids. 0 in a list.</summary>
    public int SelectorAt { get; private init; }

    /// <summary>The directory's size once expanded, which the installed files have twice, and then its packed size.</summary>
    public int SizesAt { get; private init; }
    public int PackedSizeAt => SizesAt + 8;
    /// <summary>The packed directory, to the end of the file.</summary>
    public int StreamAt => SizesAt + 12;
}
