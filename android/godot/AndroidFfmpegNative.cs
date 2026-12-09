using Microsoft.Win32.SafeHandles;
using System.Runtime.InteropServices;

internal static class AndroidFfmpegNative
{
    internal const int EndOfFile = 0;
    internal const int Frame = 1;
    internal const int BufferTooSmall = -3;
    private const string LibraryName = "libome_movie_ffmpeg.so";

    [StructLayout(LayoutKind.Sequential)]
    internal struct NativeInfo
    {
        public int Width;
        public int Height;
        public long StopTimeMs;
        public int FrameRateNumerator;
        public int FrameRateDenominator;
        public int HasAudio;
        public int AudioSampleRate;
        public int AudioChannels;
        public int AudioFrameSamples;
    }

    internal static string DecodeUtf8(byte[] buffer)
    {
        int length = Array.IndexOf(buffer, (byte)0);
        if (length < 0) length = buffer.Length;
        return System.Text.Encoding.UTF8.GetString(buffer, 0, length);
    }

    internal static string LastError(AndroidFfmpegMovieHandle handle)
    {
        IntPtr text = LastErrorNative(handle);
        return text == IntPtr.Zero ? "unknown decoder error" : Marshal.PtrToStringUTF8(text) ?? "unknown decoder error";
    }

    internal static uint AbiVersion() => AbiVersionNative();

    /// <summary>The ABI this binding speaks: 4 adds <see cref="SoundDecode"/>.</summary>
    internal const uint SupportedAbiVersion = 4;

    internal static bool TryGetAvailability(out string? reason) => TryGetAvailability(AbiVersion, out reason);

    internal static bool TryGetAvailability(Func<uint> readAbi, out string? reason)
    {
        try
        {
            uint abi = readAbi();
            reason = abi == SupportedAbiVersion ? null : $"{LibraryName} reports ABI {abi}; expected {SupportedAbiVersion}.";
        }
        catch (Exception error) when (IsLinkError(error))
        {
            reason = $"{LibraryName}: {error.Message}";
        }
        return reason == null;
    }

    private static bool IsLinkError(Exception error) =>
        error is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException
            or PlatformNotSupportedException;

    internal sealed record Pcm(byte[] Bytes, int SampleRate, int Channels);

    internal static Pcm? TryDecodeSound(byte[] bytes, bool available, out string? error)
    {
        if (!available)
        {
            error = $"{LibraryName} ABI {SupportedAbiVersion} is unavailable.";
            return null;
        }

        var message = new byte[1024];
        IntPtr pcm = IntPtr.Zero;
        try
        {
            int result = SoundDecode(bytes, (nuint)bytes.Length, out pcm, out NativeSoundInfo info,
                                     message, (nuint)message.Length);
            if (result != 0)
            {
                error = DecodeUtf8(message);
                return null;
            }
            if (pcm == IntPtr.Zero || info.FrameCount <= 0 || info.Channels is not (1 or 2)
                || info.SampleRate <= 0 || info.FrameCount > Array.MaxLength / (info.Channels * sizeof(short)))
            {
                error = $"Invalid PCM metadata ({info.SampleRate} Hz, {info.Channels} channels, {info.FrameCount} frames).";
                return null;
            }
            int size = (int)(info.FrameCount * info.Channels * sizeof(short));
            var data = new byte[size];
            Marshal.Copy(pcm, data, 0, size);
            error = null;
            return new Pcm(data, info.SampleRate, info.Channels);
        }
        catch (Exception exception) when (IsLinkError(exception))
        {
            error = exception.Message;
            return null;
        }
        finally
        {
            if (pcm != IntPtr.Zero) SoundFree(pcm);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    internal struct NativeSoundInfo
    {
        public int SampleRate;
        public int Channels;
        public long FrameCount;
    }

    [DllImport(LibraryName, EntryPoint = "ome_sound_decode", CallingConvention = CallingConvention.Cdecl)]
    internal static extern int SoundDecode(
        [In] byte[] bytes,
        nuint length,
        out IntPtr pcm,
        out NativeSoundInfo info,
        [Out] byte[] errorBuffer,
        nuint errorBufferSize);

    [DllImport(LibraryName, EntryPoint = "ome_sound_free", CallingConvention = CallingConvention.Cdecl)]
    internal static extern void SoundFree(IntPtr pcm);

    [DllImport(LibraryName, EntryPoint = "ome_movie_abi_version", CallingConvention = CallingConvention.Cdecl)]
    private static extern uint AbiVersionNative();

    [DllImport(LibraryName, EntryPoint = "ome_movie_open", CallingConvention = CallingConvention.Cdecl)]
    internal static extern int Open(
        [In] byte[] bytes,
        nuint length,
        out AndroidFfmpegMovieHandle movie,
        out NativeInfo info,
        [Out] byte[] errorBuffer,
        nuint errorBufferSize);

    [DllImport(LibraryName, EntryPoint = "ome_movie_decode_video", CallingConvention = CallingConvention.Cdecl)]
    internal static extern int DecodeVideo(
        AndroidFfmpegMovieHandle movie,
        [Out] byte[] rgba,
        nuint rgbaSize,
        out long presentationTimeMs);

    [DllImport(LibraryName, EntryPoint = "ome_movie_seek", CallingConvention = CallingConvention.Cdecl)]
    internal static extern int Seek(
        AndroidFfmpegMovieHandle movie,
        long positionMs);

    [DllImport(LibraryName, EntryPoint = "ome_movie_decode_audio", CallingConvention = CallingConvention.Cdecl)]
    internal static extern int DecodeAudio(
        AndroidFfmpegMovieHandle movie,
        [Out] float[] stereo,
        nuint frameCapacity,
        out int frameCount,
        out long presentationTimeMs);

    [DllImport(LibraryName, EntryPoint = "ome_movie_last_error", CallingConvention = CallingConvention.Cdecl)]
    private static extern IntPtr LastErrorNative(AndroidFfmpegMovieHandle movie);

    [DllImport(LibraryName, EntryPoint = "ome_movie_close", CallingConvention = CallingConvention.Cdecl)]
    internal static extern void Close(IntPtr movie);
}

internal sealed class AndroidFfmpegMovieHandle : SafeHandleZeroOrMinusOneIsInvalid
{
    private AndroidFfmpegMovieHandle() : base(ownsHandle: true) { }
    protected override bool ReleaseHandle()
    {
        AndroidFfmpegNative.Close(handle);
        return true;
    }
}
