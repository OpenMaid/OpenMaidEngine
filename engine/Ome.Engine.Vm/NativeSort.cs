namespace Ome.Engine.Vm;

/// <summary>The <c>std::sort</c> of AGE 3.37C's compiler (MSVC 7.1), which op 0xd5 sorts its entries with (0x41ccf0). It
/// is not stable, and entries of one deadline and priority run in the order it leaves them, so a sequence with such
/// entries wants the same steps: insertion up to 32 entries (0x41c660), else a partition round the median (0x41bd00,
/// 0x41b550), and a heap (0x41c240, 0x41caa0) once a bad input has used up the partitions.</summary>
internal static class NativeSort
{
    private const int InsertionMaximum = 32;

    public static void Sort<T>(List<T> items, Func<T, T, bool> less) => Sort(items, less, 0, items.Count, items.Count);

    /// <summary>Sorts <paramref name="first"/> to <paramref name="last"/>, <paramref name="ideal"/> being what is left of
    /// the entries it may partition.</summary>
    internal static void Sort<T>(List<T> items, Func<T, T, bool> less, int first, int last, int ideal)
    {
        while (last - first > InsertionMaximum && ideal > 0)
        {
            (int low, int high) = Partition(items, less, first, last);
            ideal = ideal / 2 + ideal / 2 / 2;
            if (low - first < last - high)
            {
                Sort(items, less, first, low, ideal);
                first = high;
            }
            else
            {
                Sort(items, less, high, last, ideal);
                last = low;
            }
        }
        if (last - first > InsertionMaximum) HeapSort(items, less, first, last - first);
        else InsertionSort(items, less, first, last);
    }

    private static void InsertionSort<T>(List<T> items, Func<T, T, bool> less, int first, int last)
    {
        for (int next = first + 1; next < last; next++)
        {
            T item = items[next];
            int at = next;
            for (; at > first && less(item, items[at - 1]); at--) items[at] = items[at - 1];
            items[at] = item;
        }
    }

    // The entries equal to the median end up in [low, high), the smaller ones before and the larger ones after.
    private static (int Low, int High) Partition<T>(List<T> items, Func<T, T, bool> less, int first, int last)
    {
        bool Same(int a, int b) => !less(items[a], items[b]) && !less(items[b], items[a]);
        void Swap(int a, int b) => (items[a], items[b]) = (items[b], items[a]);

        int low = first + (last - first) / 2;
        Median(items, less, first, low, last - 1);
        int high = low + 1;
        while (first < low && Same(low - 1, low)) low--;
        while (high < last && Same(high, low)) high++;
        int up = high, down = low;
        while (true)
        {
            for (; up < last; up++)
            {
                if (less(items[low], items[up])) continue;
                if (less(items[up], items[low])) break;
                Swap(high++, up);
            }
            for (; first < down; down--)
            {
                if (less(items[down - 1], items[low])) continue;
                if (less(items[low], items[down - 1])) break;
                Swap(--low, down - 1);
            }
            if (down == first && up == last) return (low, high);
            if (down == first)
            {
                // No room below: the median's run moves up.
                if (high != up) Swap(low, high);
                high++;
                Swap(low++, up++);
            }
            else if (up == last)
            {
                // No room above: it moves down.
                if (--down != --low) Swap(down, low);
                Swap(low, --high);
            }
            else Swap(up++, --down);
        }
    }

    private static void Median<T>(List<T> items, Func<T, T, bool> less, int first, int middle, int last)
    {
        void OfThree(int a, int b, int c)
        {
            if (less(items[b], items[a])) (items[a], items[b]) = (items[b], items[a]);
            if (less(items[c], items[b])) (items[b], items[c]) = (items[c], items[b]);
            if (less(items[b], items[a])) (items[a], items[b]) = (items[b], items[a]);
        }
        if (last - first > 40)
        {
            int step = (last - first + 1) / 8;
            OfThree(first, first + step, first + 2 * step);
            OfThree(middle - step, middle, middle + step);
            OfThree(last - 2 * step, last - step, last);
            OfThree(first + step, middle, last - step);
        }
        else OfThree(first, middle, last);
    }

    private static void HeapSort<T>(List<T> items, Func<T, T, bool> less, int first, int count)
    {
        // 0x41b5e0: the hole sinks to the bottom, then the item climbs from there (0x4122f0).
        void Sift(int hole, int bottom, T item)
        {
            int top = hole, child = 2 * hole + 2;
            for (; child < bottom; child = 2 * child + 2)
            {
                if (less(items[first + child], items[first + child - 1])) child--;
                items[first + hole] = items[first + child];
                hole = child;
            }
            if (child == bottom)
            {
                items[first + hole] = items[first + bottom - 1];
                hole = bottom - 1;
            }
            for (int parent = (hole - 1) / 2; top < hole && less(items[first + parent], item); parent = (hole - 1) / 2)
            {
                items[first + hole] = items[first + parent];
                hole = parent;
            }
            items[first + hole] = item;
        }
        for (int hole = count / 2; hole-- > 0;) Sift(hole, count, items[first + hole]);
        for (int left = count; left > 1; left--)
        {
            T item = items[first + left - 1];
            items[first + left - 1] = items[first];
            Sift(0, left - 1, item);
        }
    }
}
