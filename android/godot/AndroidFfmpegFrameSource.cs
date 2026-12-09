using Ome.Engine.Devices;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Sys4;

/// <summary>Sequential, unpaced access to the project-owned FFmpeg C ABI for isolated probes and playback.</summary>
internal sealed class AndroidFfmpegFrameSource : IFfmpegFrameSource
{
    private readonly AndroidFfmpegMovieHandle _handle;
    private readonly object _decodeLock = new();
    public FfmpegMovieInfo Info { get; }

    public AndroidFfmpegFrameSource(MoviePayload movie)
    {
        ArgumentNullException.ThrowIfNull(movie);
        byte[] error = new byte[1024];
        int result = AndroidFfmpegNative.Open(movie.Bytes, (nuint)movie.Bytes.Length,
            out _handle, out var nativeInfo, error, (nuint)error.Length);
        if (result != 0 || _handle.IsInvalid)
        {
            _handle?.Dispose();
            throw new InvalidDataException(
                $"FFmpeg movie open failed for {movie.Name}: {AndroidFfmpegNative.DecodeUtf8(error)}");
        }
        Info = new FfmpegMovieInfo(nativeInfo.Width, nativeInfo.Height, nativeInfo.StopTimeMs,
            nativeInfo.FrameRateNumerator, nativeInfo.FrameRateDenominator, nativeInfo.HasAudio != 0,
            nativeInfo.AudioSampleRate, nativeInfo.AudioChannels, nativeInfo.AudioFrameSamples);
        if (Info.Width <= 0 || Info.Height <= 0 || Info.StopTimeMs <= 0)
        {
            _handle.Dispose();
            throw new InvalidDataException(
                $"FFmpeg returned invalid metadata for {movie.Name}: {Info.Width}x{Info.Height}, {Info.StopTimeMs} ms");
        }
        if (Info.HasAudio && (Info.AudioSampleRate <= 0 || Info.AudioChannels != 2
                              || Info.AudioFrameSamples <= 0))
        {
            _handle.Dispose();
            throw new InvalidDataException(
                $"FFmpeg returned invalid audio metadata for {movie.Name}: " +
                $"{Info.AudioSampleRate} Hz, {Info.AudioChannels} channels, {Info.AudioFrameSamples} frames");
        }
    }

    public void Seek(long positionMs)
    {
        int result;
        string? error = null;
        lock (_decodeLock)
        {
            ObjectDisposedException.ThrowIf(_handle.IsClosed, this);
            result = AndroidFfmpegNative.Seek(_handle, Math.Max(0, positionMs));
            if (result != 0) error = AndroidFfmpegNative.LastError(_handle);
        }
        if (result != 0)
            throw new InvalidDataException($"FFmpeg movie seek failed: {error}");
    }

    public bool TryDecodeNextVideoFrame(out FfmpegVideoFrame frame)
    {
        byte[] pixels = new byte[checked(Info.Width * Info.Height * 4)];
        int result;
        long ptsMs;
        string? error = null;
        lock (_decodeLock)
        {
            ObjectDisposedException.ThrowIf(_handle.IsClosed, this);
            result = AndroidFfmpegNative.DecodeVideo(
                _handle, pixels, (nuint)pixels.Length, out ptsMs);
            if (result != AndroidFfmpegNative.EndOfFile && result != AndroidFfmpegNative.Frame)
                error = AndroidFfmpegNative.LastError(_handle);
        }
        if (result == AndroidFfmpegNative.EndOfFile)
        {
            frame = default!;
            return false;
        }
        if (result != AndroidFfmpegNative.Frame)
            throw new InvalidDataException($"FFmpeg movie decode failed: {error}");
        frame = new FfmpegVideoFrame(new RgbaImage(Info.Width, Info.Height, pixels), ptsMs);
        return true;
    }

    public bool TryDecodeNextAudioChunk(out FfmpegAudioChunk chunk)
    {
        if (!Info.HasAudio)
        {
            chunk = default!;
            return false;
        }

        int capacity = Math.Max(Info.AudioFrameSamples, 1);
        while (true)
        {
            float[] samples = new float[checked(capacity * 2)];
            int result;
            int frameCount;
            long ptsMs;
            string? error = null;
            lock (_decodeLock)
            {
                ObjectDisposedException.ThrowIf(_handle.IsClosed, this);
                result = AndroidFfmpegNative.DecodeAudio(
                    _handle, samples, (nuint)capacity, out frameCount, out ptsMs);
                if (result != AndroidFfmpegNative.EndOfFile
                    && result != AndroidFfmpegNative.Frame
                    && result != AndroidFfmpegNative.BufferTooSmall)
                    error = AndroidFfmpegNative.LastError(_handle);
            }
            if (result == AndroidFfmpegNative.EndOfFile)
            {
                chunk = default!;
                return false;
            }
            if (result == AndroidFfmpegNative.BufferTooSmall)
            {
                if (frameCount <= capacity)
                    throw new InvalidDataException("FFmpeg audio decode reported an invalid required buffer size");
                capacity = frameCount;
                continue;
            }
            if (result != AndroidFfmpegNative.Frame)
                throw new InvalidDataException($"FFmpeg movie audio decode failed: {error}");
            if (frameCount <= 0 || frameCount > capacity)
                throw new InvalidDataException($"FFmpeg returned invalid audio frame count {frameCount}");
            if (frameCount != capacity) Array.Resize(ref samples, checked(frameCount * 2));
            chunk = new FfmpegAudioChunk(samples, frameCount, ptsMs);
            return true;
        }
    }

    public void Dispose()
    {
        lock (_decodeLock) _handle.Dispose();
    }
}

internal sealed class AndroidFfmpegDecoderFactory(FrameClock clock) : IMovieDecoderFactory
{
    public IMovieDecoder Open(string name, byte[] bytes, long initialPositionMs = 0, long? presentationDurationMs = null)
    {
        var source = new AndroidFfmpegFrameSource(new MoviePayload(name, bytes));
        return new FfmpegMovieDecoder(source, source.Info.HasAudio ? null : new AndroidMoviePacingClock(clock),
                                      initialPositionMs, presentationDurationMs);
    }

    // Video without audio follows the same pausable time as the engine.
    private sealed class AndroidMoviePacingClock(FrameClock clock) : IMoviePacingClock
    {
        private long _started = -1;

        public void StartPresentation()
        {
            Interlocked.CompareExchange(ref _started, clock.NowMs, -1);
        }

        public bool WaitUntil(long elapsedMilliseconds, WaitHandle cancellation)
        {
            StartPresentation();
            while (true)
            {
                long remaining = elapsedMilliseconds - (clock.NowMs - Interlocked.Read(ref _started));
                if (remaining <= 0) return true;
                if (cancellation.WaitOne((int)Math.Min(remaining, 25))) return false;
            }
        }
    }
}
