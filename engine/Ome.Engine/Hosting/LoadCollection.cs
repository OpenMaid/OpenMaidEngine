using System;
using System.Diagnostics;

namespace Ome.Engine.Hosting;

/// <summary>
/// The collection at a load (memory check notes §2.6). A load freezes the picture: the engine thread runs the
/// interpreter for hundreds of milliseconds without reaching a wait (a save's load and the restored scene's images, a
/// field rebuilt after a battle). When it reaches its next wait after such a stretch, before that wait presents the new
/// picture, this runs one full, blocking collection that compacts the large-object heap too and gives the freed memory
/// back to the system (<see cref="GCCollectionMode.Aggressive"/>; a forced compacting collection leaves the large-object
/// heap's holes, and with them its committed memory). The pause lengthens a freeze the player already sees, where the
/// runtime's own compacting collections in play cost a frame, and the managed heap starts each stretch of play from
/// what is live.
/// </summary>
/// <remarks>
/// Only the engine thread calls <see cref="AtWait"/> and <see cref="LeftWait"/> (the input and waits native, at the
/// start and the end of each wait). A load that waits partway, a presentation between its parts, collects once: a later
/// stretch collects only when <see cref="Interval"/> has passed since the last collection ended. Every time it reads
/// is its own clock's, so a test that gives it one decides every stretch.
/// </remarks>
public sealed class LoadCollection
{
    /// <summary>A stretch at least this long without a wait is a load. A frame is 10 to 17 ms, a battle's start took
    /// 75 ms on labyrinth's route and its loads 230 to 570 ms.</summary>
    public static readonly TimeSpan DefaultLoadStretch = TimeSpan.FromMilliseconds(150);

    /// <summary>The time from one collection's end before another stretch collects.</summary>
    public static readonly TimeSpan DefaultInterval = TimeSpan.FromSeconds(5);

    private readonly long _stretchTicks;
    private readonly long _intervalTicks;
    private readonly Action _collect;
    private readonly Func<long> _timestamp;
    private long _leftWaitAt;   // when the engine thread last left a wait, or was made
    private long _lastCollectionEnd;
    private bool _collected;

    /// <param name="collected">Told of each collection, on the engine thread (<c>--perf-log</c>'s column).</param>
    /// <param name="loadStretch">A stretch this long is a load; <see cref="DefaultLoadStretch"/> by default.</param>
    /// <param name="interval">The time between collections; <see cref="DefaultInterval"/> by default.</param>
    /// <param name="collect">The collection; <see cref="Collect"/> by default (tests count calls instead).</param>
    /// <param name="timestamp">The clock, in <see cref="Stopwatch"/> ticks; <see cref="Stopwatch.GetTimestamp"/> by
    /// default.</param>
    public LoadCollection(Action<LoadCollectionRecord>? collected = null, TimeSpan? loadStretch = null,
                          TimeSpan? interval = null, Action? collect = null, Func<long>? timestamp = null)
    {
        Collected = collected;
        LoadStretch = loadStretch ?? DefaultLoadStretch;
        Interval = interval ?? DefaultInterval;
        _stretchTicks = ToTicks(LoadStretch);
        _intervalTicks = ToTicks(Interval);
        _collect = collect ?? Collect;
        _timestamp = timestamp ?? Stopwatch.GetTimestamp;
        _leftWaitAt = _timestamp();
    }

    public TimeSpan LoadStretch { get; }

    public TimeSpan Interval { get; }

    public Action<LoadCollectionRecord>? Collected { get; }

    /// <summary>How many collections this has run.</summary>
    public int Count { get; private set; }

    /// <summary>The engine thread as it leaves a wait: the stretch the next wait asks about starts here.</summary>
    public void LeftWait() => _leftWaitAt = _timestamp();

    /// <summary>The engine thread at the start of a wait, before it presents. True when the stretch since it last left
    /// a wait was a load and this collected.</summary>
    /// <param name="release">Run just before a collection, and only then: the engine lets go of what it keeps only to
    /// use again (the pool of pixel arrays), so the collection frees it too.</param>
    public bool AtWait(Action? release = null)
    {
        long start = _timestamp();
        long stretch = start - _leftWaitAt;
        if (stretch < _stretchTicks) return false;
        if (_collected && start - _lastCollectionEnd < _intervalTicks) return false;
        long heapBefore = GC.GetTotalMemory(forceFullCollection: false);
        release?.Invoke();
        _collect();
        long end = _timestamp();
        _collected = true;
        _lastCollectionEnd = end;
        Count++;
        if (Collected is { } collected)
        {
            GCMemoryInfo after = GC.GetGCMemoryInfo(GCKind.Any);
            collected(new LoadCollectionRecord(ToMilliseconds(stretch), ToMilliseconds(end - start), heapBefore,
                                               after.HeapSizeBytes, after.TotalCommittedBytes));
        }
        return true;
    }

    /// <summary>The collection: full and blocking, the large-object heap compacted, the freed memory given back.</summary>
    public static void Collect() =>
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Aggressive, blocking: true, compacting: true);

    private static long ToTicks(TimeSpan span) => (long)(span.TotalSeconds * Stopwatch.Frequency);

    private static double ToMilliseconds(long ticks) => ticks * 1000.0 / Stopwatch.Frequency;
}

/// <summary>One collection at a load: the stretch that made it a load, the collection's own time on the engine thread,
/// the heap's bytes before it (live and garbage), and the heap's size and committed memory after it.</summary>
public readonly record struct LoadCollectionRecord(double StretchMs, double CollectMs, long HeapBeforeBytes,
                                                   long HeapAfterBytes, long CommittedAfterBytes);
