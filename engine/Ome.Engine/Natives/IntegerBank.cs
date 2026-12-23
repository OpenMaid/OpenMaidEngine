using System.Collections;
using System.Diagnostics.CodeAnalysis;

namespace Ome.Engine.Natives;

/// <summary>
/// The cells of an integer bank: the global one (<see cref="ScriptMemory"/>). Native's bank is one array of int32; a
/// game sizes it in millions and writes scattered stretches of it, so the port allocates it in pages as cells are
/// written, and a read is two array reads.
/// </summary>
/// <remarks>
/// <para>A cell never written reads 0 and is not in the bank: the save sections, the deliveries' journal, the tools'
/// snapshots and the exporter tell it from a cell written 0, so each page keeps a bit per cell.</para>
/// <para>The cells enumerate by address. An address no bank reaches (negative, or past <see cref="PagedCells"/>), which
/// a script can make with an index or a pointer, keeps its cell in a dictionary instead of allocating up to it.</para>
/// </remarks>
public sealed class IntegerBank : IReadOnlyDictionary<int, long>
{
    private const int PageBits = 10, PageCells = 1 << PageBits, CellMask = PageCells - 1, MaxPages = 1 << 14;

    /// <summary>The addresses pages hold, from 0: five times the largest bank of the games read so far (珊海王's
    /// numbered saves hold 3.5 million cells).</summary>
    public const int PagedCells = MaxPages * PageCells;

    private int[]?[] _pages = [];
    private ulong[]?[] _written = [];
    private readonly Dictionary<int, int> _far = new();
    private int _count;

    /// <summary>The cell at <paramref name="address"/>, 0 when it was never written.</summary>
    public int Get(int address)
    {
        int[]?[] pages = _pages;
        uint page = (uint)address >> PageBits;
        if (page < (uint)pages.Length) return pages[page] is { } cells ? cells[address & CellMask] : 0;
        return page < MaxPages ? 0 : _far.GetValueOrDefault(address);
    }

    public void Set(int address, int value)
    {
        uint page = (uint)address >> PageBits;
        if (page >= MaxPages)
        {
            _far[address] = value;
            return;
        }
        if (page >= (uint)_pages.Length || _pages[page] is not { } cells) cells = AddPage((int)page);
        int cell = address & CellMask;
        cells[cell] = value;
        ref ulong word = ref _written[page]![cell >> 6];
        ulong bit = 1UL << (cell & 63);
        if ((word & bit) != 0) return;
        word |= bit;
        _count++;
    }

    private int[] AddPage(int page)
    {
        if (page >= _pages.Length)
        {
            int length = Math.Max(page + 1, _pages.Length * 2);
            Array.Resize(ref _pages, length);
            Array.Resize(ref _written, length);
        }
        _written[page] = new ulong[PageCells / 64];
        return _pages[page] = new int[PageCells];
    }

    /// <summary>Whether the cell was written.</summary>
    public bool ContainsKey(int address)
    {
        uint page = (uint)address >> PageBits;
        if (page >= MaxPages) return _far.ContainsKey(address);
        int cell = address & CellMask;
        return page < (uint)_written.Length && _written[page] is { } written && (written[cell >> 6] >> (cell & 63) & 1) != 0;
    }

    public bool TryGetValue(int address, [MaybeNullWhen(false)] out long value)
    {
        value = Get(address);
        return ContainsKey(address);
    }

    /// <summary>Take a cell out of the bank, as if it was never written.</summary>
    public bool Remove(int address)
    {
        if (!ContainsKey(address)) return false;
        uint page = (uint)address >> PageBits;
        if (page >= MaxPages) return _far.Remove(address);
        int cell = address & CellMask;
        _pages[page]![cell] = 0;
        _written[page]![cell >> 6] &= ~(1UL << (cell & 63));
        _count--;
        return true;
    }

    public void Clear()
    {
        _pages = [];
        _written = [];
        _far.Clear();
        _count = 0;
    }

    /// <summary>The first <paramref name="count"/> cells, a cell never written as 0: a numbered save's section.</summary>
    public int[] Prefix(int count)
    {
        var cells = new int[count];
        for (int page = 0; page < _pages.Length && page << PageBits < count; page++)
        {
            int start = page << PageBits;
            _pages[page]?.AsSpan(0, Math.Min(PageCells, count - start)).CopyTo(cells.AsSpan(start));
        }
        foreach ((int address, int value) in _far)
            if ((uint)address < (uint)count) cells[address] = value;
        return cells;
    }

    public int Count => _count + _far.Count;

    public long this[int address] => TryGetValue(address, out long value)
        ? value
        : throw new KeyNotFoundException($"integer cell 0x{address:x} was never written");

    public IEnumerable<int> Keys => this.Select(pair => pair.Key);
    public IEnumerable<long> Values => this.Select(pair => pair.Value);

    public IEnumerator<KeyValuePair<int, long>> GetEnumerator()
    {
        for (int page = 0; page < _pages.Length; page++)
        {
            if (_pages[page] is not { } cells || _written[page] is not { } written) continue;
            for (int cell = 0; cell < PageCells; cell++)
                if ((written[cell >> 6] >> (cell & 63) & 1) != 0) yield return new(page << PageBits | cell, cells[cell]);
        }
        foreach ((int address, int value) in _far.OrderBy(pair => pair.Key)) yield return new(address, value);
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
