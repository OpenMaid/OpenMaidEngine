using System;
using System.Runtime.InteropServices;

/// <summary>A whole sound file decoded through the project's FFmpeg library (<c>ome_sound_decode</c>, ABI 4): AGE 4.72's
/// xWMA voices and BGM tracks, which Godot cannot read. The PCM is interleaved signed 16-bit, little-endian, in one or
/// two channels at the file's own rate.</summary>
internal static class FfmpegSoundDecoder
{
    internal sealed record Pcm(byte[] Bytes, int SampleRate, int Channels);

    /// <summary>The file's PCM, or null with the reason in <paramref name="error"/>: the library is missing or older, or
    /// its FFmpeg cannot read the file (the release's has no xWMA yet; docs/backlog.md).</summary>
    public static Pcm? TryDecode(byte[] bytes, out string? error)
    {
        error = null;
        try
        {
            if (FfmpegMovieNative.AbiVersion() < FfmpegMovieNative.SupportedAbiVersion)
            {
                error = "ome_movie_ffmpeg has no sound decoder (ABI below 4)";
                return null;
            }
            byte[] message = new byte[1024];
            int result = FfmpegMovieNative.SoundDecode(bytes, (nuint)bytes.Length, out IntPtr pcm,
                                                       out FfmpegMovieNative.NativeSoundInfo info, message,
                                                       (nuint)message.Length);
            if (result != 0)
            {
                error = FfmpegMovieNative.DecodeUtf8(message);
                return null;
            }
            try
            {
                if (pcm == IntPtr.Zero || info.FrameCount <= 0 || info.Channels is not (1 or 2) || info.SampleRate <= 0)
                {
                    error = $"no samples ({info.SampleRate} Hz, {info.Channels} channels, {info.FrameCount} frames)";
                    return null;
                }
                long size = checked(info.FrameCount * info.Channels * sizeof(short));
                var data = new byte[size];
                Marshal.Copy(pcm, data, 0, data.Length);
                return new Pcm(data, info.SampleRate, info.Channels);
            }
            finally
            {
                if (pcm != IntPtr.Zero) FfmpegMovieNative.SoundFree(pcm);
            }
        }
        catch (Exception exception) when (exception is DllNotFoundException or EntryPointNotFoundException
                                              or BadImageFormatException)
        {
            error = exception.Message;
            return null;
        }
    }
}
