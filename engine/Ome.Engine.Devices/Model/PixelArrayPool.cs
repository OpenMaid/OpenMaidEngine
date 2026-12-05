namespace Ome.Engine.Model;

/// <summary>What a <see cref="PixelArrayPool"/> has done and holds: the arrays asked of it (<see cref="Rents"/>) and
/// how many of them it had (<see cref="Hits"/>), the arrays given back (<see cref="Returns"/>) and how many of those
/// it let go to stay within its capacity (<see cref="Dropped"/>), and the arrays it holds now.</summary>
public readonly record struct PixelArrayPoolUse(long Rents, long Hits, long Returns, long Dropped, int Arrays,
                                                long Bytes, long CapacityBytes);

/// <summary>
/// The engine's pool of large pixel arrays (memory check notes §2.9). An <see cref="RgbaImage"/> of the screen's size is
/// megabytes on the large-object heap, which only a full collection frees, so an array nothing can read any more is
/// kept here for the next image of exactly its length instead of becoming garbage.
/// </summary>
/// <remarks>
/// <para>Arrays are told by their exact length: a rent gets an array of the length it asks for, the one given back
/// last, or a new one. Lengths under <see cref="MinimumLength"/> are not pooled: they are ordinary allocations.</para>
/// <para>Giving an array back says that nothing reads or writes it again. The pool cannot check that for a read, so
/// only a holder that can show it gives one back; one that cannot leaves the array to the collector, which costs the
/// reuse and nothing else. An array given back twice is refused with an exception. With <see cref="Checked"/> (the
/// default in a Debug build) a returned array is filled with <see cref="Poison"/>, which shows in any picture read from
/// it, and a rent throws when the fill has been written over.</para>
/// <para>The pool holds at most its capacity in bytes; past it the arrays given back longest ago go. Any thread may
/// rent and give back.</para>
/// </remarks>
public sealed class PixelArrayPool
{
    /// <summary>The shortest array pooled: the large-object heap's threshold.</summary>
    public const int MinimumLength = 85_000;

    /// <summary>The bytes the pool holds by default: a dozen images of 1600 × 900.</summary>
    public const long DefaultCapacityBytes = 72L << 20;

    /// <summary>What a checked pool fills a returned array with.</summary>
    public const byte Poison = 0xcd;

#if DEBUG
    private const bool CheckedByDefault = true;
#else
    private const bool CheckedByDefault = false;
#endif

    private readonly object _lock = new();
    private readonly List<byte[]> _arrays = new();   // oldest first
    private long _bytes, _rents, _hits, _returns, _dropped;

    /// <param name="capacityBytes">The bytes the pool may hold; <see cref="DefaultCapacityBytes"/> by default.</param>
    /// <param name="checked">Whether returned arrays are poisoned and checked at the next rent; a Debug build's
    /// default.</param>
    public PixelArrayPool(long capacityBytes = DefaultCapacityBytes, bool? @checked = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(capacityBytes);
        CapacityBytes = capacityBytes;
        Checked = @checked ?? CheckedByDefault;
    }

    public long CapacityBytes { get; }

    public bool Checked { get; }

    /// <summary>An array of exactly <paramref name="length"/> bytes that only the caller holds. With
    /// <paramref name="cleared"/> it is all zero, as a new array is; without, its contents are whatever its last holder
    /// left (the poison, in a checked pool), for a caller that writes every byte.</summary>
    public byte[] Rent(int length, bool cleared = true)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(length);
        if (length < MinimumLength) return new byte[length];
        byte[]? array = null;
        lock (_lock)
        {
            _rents++;
            for (int index = _arrays.Count - 1; index >= 0; index--)
            {
                if (_arrays[index].Length != length) continue;
                array = _arrays[index];
                _arrays.RemoveAt(index);
                _bytes -= length;
                _hits++;
                break;
            }
        }
        if (array == null) return new byte[length];
        if (Checked && array.AsSpan().IndexOfAnyExcept(Poison) >= 0)
            throw new InvalidOperationException(
                $"A pixel array of {length} bytes was written after it was given back to the pool.");
        if (cleared) Array.Clear(array);
        return array;
    }

    /// <summary>Give <paramref name="array"/> back: nothing reads or writes it from here on. One too short to pool is
    /// left to the collector.</summary>
    /// <exception cref="InvalidOperationException">The pool already holds this array.</exception>
    public void Return(byte[] array)
    {
        ArgumentNullException.ThrowIfNull(array);
        if (array.Length < MinimumLength) return;
        lock (_lock)
        {
            foreach (byte[] held in _arrays)
                if (ReferenceEquals(held, array))
                    throw new InvalidOperationException(
                        $"A pixel array of {array.Length} bytes was given back to the pool twice.");
            _returns++;
            if (array.Length > CapacityBytes)
            {
                _dropped++;
                return;
            }
            // Under the lock, so no rent takes it before the fill is whole.
            if (Checked) Array.Fill(array, Poison);
            _arrays.Add(array);
            _bytes += array.Length;
            while (_bytes > CapacityBytes)
            {
                _bytes -= _arrays[0].Length;
                _arrays.RemoveAt(0);
                _dropped++;
            }
        }
    }

    /// <summary>Let every array go: before a collection that is to give memory back (the collection at a load).</summary>
    public void Clear()
    {
        lock (_lock)
        {
            _dropped += _arrays.Count;
            _arrays.Clear();
            _bytes = 0;
        }
    }

    /// <summary>The pool's counts and what it holds now.</summary>
    public PixelArrayPoolUse Use
    {
        get
        {
            lock (_lock) return new PixelArrayPoolUse(_rents, _hits, _returns, _dropped, _arrays.Count, _bytes,
                                                      CapacityBytes);
        }
    }
}
