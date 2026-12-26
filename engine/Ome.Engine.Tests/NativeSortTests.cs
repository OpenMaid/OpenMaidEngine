using Ome.Engine.Vm;

/// <summary>The sort op 0xd5 starts with (<see cref="NativeSort"/>): the orders here are the ones AGE 3.37C's own code
/// (0x41ccf0) left when it was run on the same entries, 2026-12-26. Most entries equal others, so a sort that treats
/// equal ones otherwise leaves another order.</summary>
public class NativeSortTests
{
    private readonly record struct Entry(int Deadline, int Priority, int Index);

    private static bool Less(Entry one, Entry other)
        => one.Deadline < other.Deadline || one.Deadline == other.Deadline && one.Priority < other.Priority;

    private const uint Offset = 2166136261, Prime = 16777619;

    private static uint OrderOf(IEnumerable<Entry> entries)
        => entries.Aggregate(Offset, (hash, entry) => unchecked((hash ^ (uint)entry.Index) * Prime));

    private static uint Next(uint x) => unchecked(x * 1664525 + 1013904223);

    // Random deadlines, runs laid over each other, and a V; two priorities.
    private static List<Entry> Entries(int count, int kinds, int shape)
    {
        var entries = new List<Entry>(count);
        uint x = (uint)(count * 31 + kinds * 7 + shape);
        for (int i = 0; i < count; i++)
        {
            x = Next(x);
            int deadline = shape switch
            {
                0 => (int)((x >> 16) % (uint)kinds),
                1 => i % kinds,
                _ => Math.Abs(count / 2 - i) / Math.Max(1, count / kinds),
            };
            x = Next(x);
            entries.Add(new Entry(deadline, (x >> 16 & 1) == 0 ? 0 : 100, i));
        }
        return entries;
    }

    [Theory]
    [InlineData(2, 0xd87c9ca5u)]
    [InlineData(5, 0x647f78dbu)]
    [InlineData(12, 0x74308631u)]
    [InlineData(32, 0x4dd33b89u)]
    [InlineData(33, 0x798381a9u)]
    [InlineData(40, 0x81d22ca3u)]
    [InlineData(41, 0x203f8e1du)]
    [InlineData(60, 0x1324f44bu)]
    [InlineData(100, 0xc7bf3afbu)]
    [InlineData(333, 0x87ec6123u)]
    [InlineData(1000, 0xe0cd08bfu)]
    [InlineData(4000, 0xcf93c397u)]
    public void EntriesEndInTheOrderNativesSortLeaves(int count, uint orders)
    {
        uint all = Offset;
        foreach (int kinds in new[] { 1, 3, 20, 500 })
            for (int shape = 0; shape < 3; shape++)
            {
                List<Entry> entries = Entries(count, kinds, shape);
                NativeSort.Sort(entries, Less);
                all = unchecked((all ^ OrderOf(entries)) * Prime);
            }
        Assert.Equal(orders, all);
    }

    [Theory]
    [InlineData(33, 0xa4ce419du)]
    [InlineData(100, 0xc093f3a5u)]
    [InlineData(1001, 0x528bb2a1u)]
    public void TheHeapLeavesNativesOrderToo(int count, uint order)
    {
        // Native's third argument is how many entries it may still partition; at 0 it goes to the heap.
        var entries = new List<Entry>();
        uint x = (uint)count;
        for (int i = 0; i < count; i++)
        {
            x = Next(x);
            entries.Add(new Entry((int)((x >> 16) % 9), 0, i));
        }
        NativeSort.Sort(entries, Less, 0, count, ideal: 0);
        Assert.Equal(order, OrderOf(entries));
    }
}
