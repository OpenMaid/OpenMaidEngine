namespace Ome.Engine.Hosting;

/// <summary>
/// A working copy of the pad layout while the player edits it: move, resize, add, remove and remap controls, then
/// save or cancel. Nothing reaches the saved layout before <see cref="Result"/> is taken.
/// </summary>
internal sealed class AndroidPadEditor
{
    public const double ResizeStep = 1.12;
    private readonly List<AndroidPadItem> _items;
    private readonly AndroidPadItem[] _defaults;

    public AndroidPadEditor(IReadOnlyList<AndroidPadItem>? saved, IReadOnlyList<AndroidPadItem> defaults)
    {
        _defaults = [.. defaults];
        _items = [.. (saved ?? defaults).Select(AndroidPadLayout.Normalize)];
        Selected = _items.Count == 0 ? -1 : 0;
        IsDefault = saved == null;
    }

    public IReadOnlyList<AndroidPadItem> Items => _items;
    public int Selected { get; private set; }
    public bool Changed { get; private set; }
    /// <summary>Whether the layout equals the default, so saving stores none and the pad keeps following the screen.
    /// </summary>
    public bool IsDefault { get; private set; }
    public bool CanAdd => _items.Count < AndroidPadLayout.MaximumItems;

    public void Select(int index) => Selected = index >= 0 && index < _items.Count ? index : -1;

    /// <summary>Moves the selected control's centre to (<paramref name="x"/>, <paramref name="y"/>), in fractions of
    /// the screen.</summary>
    public void MoveTo(double x, double y) => Update(item => item with { X = x, Y = y });

    public void Grow() => Update(item => item with { Size = item.Size * ResizeStep });

    public void Shrink() => Update(item => item with { Size = item.Size / ResizeStep });

    public void Remap(AndroidPadKey key)
    {
        if (Array.IndexOf(AndroidPadKeys.Mappable, key) < 0) return;
        Update(item => item.Kind == AndroidPadItemKind.Key ? item with { Key = key } : item);
    }

    /// <summary>Adds a button for <paramref name="key"/>, or a d-pad, near the screen's centre and selects it.
    /// </summary>
    public bool Add(AndroidPadItemKind kind, AndroidPadKey key = AndroidPadKey.Confirm)
    {
        if (!CanAdd || (kind == AndroidPadItemKind.Key && Array.IndexOf(AndroidPadKeys.Mappable, key) < 0)) return false;
        // Offset each new control a little so several added in a row do not stack exactly.
        double offset = (_items.Count % 5) * 0.04;
        _items.Add(AndroidPadLayout.Normalize(new(kind, kind == AndroidPadItemKind.DPad ? AndroidPadKey.Up : key,
            0.42 + offset, 0.42 + offset, kind == AndroidPadItemKind.DPad ? 0.25 : 0.1)));
        Selected = _items.Count - 1;
        Touch(false);
        return true;
    }

    public void RemoveSelected()
    {
        if (Selected < 0) return;
        _items.RemoveAt(Selected);
        Selected = Math.Min(Selected, _items.Count - 1);
        Touch(false);
    }

    public void ResetToDefault()
    {
        _items.Clear();
        _items.AddRange(_defaults);
        Selected = _items.Count == 0 ? -1 : 0;
        Touch(true);
    }

    /// <summary>The layout to save: null for the default one.</summary>
    public IReadOnlyList<AndroidPadItem>? Result => IsDefault ? null : _items.ToArray();

    private void Update(Func<AndroidPadItem, AndroidPadItem> change)
    {
        if (Selected < 0) return;
        _items[Selected] = AndroidPadLayout.Normalize(change(_items[Selected]));
        Touch(false);
    }

    private void Touch(bool isDefault)
    {
        Changed = true;
        IsDefault = isDefault;
    }
}
