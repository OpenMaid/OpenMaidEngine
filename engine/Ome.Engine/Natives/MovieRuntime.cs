using Ome.Engine.Sys4;

namespace Ome.Engine.Natives;

/// <summary>One playback's decoder as the movie native runs it (<see cref="Movies"/>): when it started, how long it
/// waits before its first frame, and when it should end, from which <see cref="WatchdogMs"/> follows.</summary>
/// <param name="EndsAfterMs">How long after the open the playback ends at its rate, its start delay included; null when
/// the decoder gives no length.</param>
internal sealed record MovieRuntime(string Name, int AssetId, long ResourceId, IMovieDecoder Decoder,
                                    long MovieFlags, long InitialPositionMs,
                                    long StartedAtTimestamp, long StartDelayMs,
                                    long? PresentationDurationMs, long? EndsAfterMs)
{
    /// <summary>The fail-safe: how long after the open the playback counts as complete though its decoder has not ended,
    /// so a decoder that never ends cannot hold a script's wait. Two seconds after the end it should have, whatever the
    /// movie's length, and never under five; 30 s when the length is not known.</summary>
    public long WatchdogMs => EndsAfterMs is { } end ? Math.Max(checked(end + 2000), 5000) : 30000;

    /// <summary>The playback rate (op 0x246), 1 until one is set.</summary>
    public double Rate { get; init; } = 1;

    /// <summary>The playback at <paramref name="rate"/> from <paramref name="elapsedMs"/> after its open on: what is left
    /// of it takes that much longer or shorter, and the watchdog's deadline moves with its end.</summary>
    public MovieRuntime AtRate(double rate, long elapsedMs)
    {
        if (EndsAfterMs is not { } end) return this with { Rate = rate };
        long played = Math.Clamp(elapsedMs, StartDelayMs, Math.Max(StartDelayMs, end));
        return this with { Rate = rate, EndsAfterMs = played + (long)Math.Ceiling((end - played) * Rate / rate) };
    }

    /// <summary>A looping movie opened again at its end (<see cref="Model.MovieFlagBits.Loops"/>): the frame service
    /// adopts it without a log line.</summary>
    public bool Restarted { get; init; }

    /// <summary>Open the decoder now, on the caller's thread, so its stop time is known at once (op 0x23f).
    /// <see cref="StartedAtTimestamp"/> is <paramref name="time"/>'s timestamp at the open.</summary>
    public static MovieRuntime Open(string name, int assetId, long resourceId, MoviePayload payload,
                                    IMovieDecoderFactory factory, long movieFlags = 0,
                                    long initialPositionMs = 0, long startDelayMs = 0,
                                    long? presentationDurationMs = null, TimeProvider? time = null)
    {
        ArgumentNullException.ThrowIfNull(factory);
        long safeDelayMs = Math.Max(0, startDelayMs);
        long? safeDurationMs = presentationDurationMs is >= 0
            ? Math.Max(0, presentationDurationMs.Value)
            : null;
        IMovieDecoder decoder = factory.Open(
            payload.Name, payload.Bytes, Math.Max(0, initialPositionMs), safeDurationMs);
        long remainingMs = decoder.StopTimeMs is >= 0 and var stopTime
            ? Math.Max(0, stopTime - decoder.InitialPositionMs)
            : -1;
        long lengthMs = safeDurationMs ?? remainingMs;
        return new MovieRuntime(name, assetId, resourceId, decoder, movieFlags,
            decoder.InitialPositionMs, (time ?? TimeProvider.System).GetTimestamp(),
            safeDelayMs, safeDurationMs, lengthMs >= 0 ? checked(lengthMs + safeDelayMs) : null);
    }
}
