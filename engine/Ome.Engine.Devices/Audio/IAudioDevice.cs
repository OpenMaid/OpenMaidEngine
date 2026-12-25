namespace Ome.Engine.Devices;

/// <summary>The mixer bus a channel plays through. Each has a volume and a mute of its own.</summary>
public enum AudioBus { Master, Music, SoundEffect, Voice, Movie }

/// <summary>How a clip's bytes are encoded. <see cref="Wave"/> is a RIFF wave of PCM; <see cref="Wma"/> is xWMA (WMA
/// version 2), in an XWMA RIFF or a wave whose format is WMA (AGE 4.72's <c>.XWM</c> files); <see cref="DiscAudio"/> is
/// a compact disc's samples with no header: 44.1 kHz stereo, 16-bit and little-endian.</summary>
public enum AudioEncoding { OggVorbis, Wave, Wma, DiscAudio }

/// <summary>Where a play of a PCM wave runs (AGE 4.72's ops 0x35c and 0x35d, in milliseconds): its first pass from
/// <see cref="StartMs"/> for <see cref="LengthMs"/>, then, looping, from <see cref="LoopStartMs"/> for
/// <see cref="LoopLengthMs"/>. A length of 0 runs to the data's end.</summary>
public readonly record struct AudioPlayRange(int StartMs, int LengthMs, int LoopStartMs, int LoopLengthMs);

/// <summary>An effect on a channel's clip (AGE 4.85Q's ops 0x358 and 0x35a, XAudio2's effects on a source voice).</summary>
public abstract record AudioEffect;

/// <summary>XAudio2's FXEcho: <see cref="WetDryMix"/> and <see cref="Feedback"/> from 0 to 1, the echo's
/// <see cref="DelayMs"/> from 1 to 2000 milliseconds.</summary>
public sealed record AudioEcho(float WetDryMix, float Feedback, float DelayMs) : AudioEffect;

/// <summary>XAudio2's reverb with its default parameters but for these: <see cref="WetDryMix"/> from 0 to 100 (100 all
/// reverb), both diffusions (early and late) <see cref="Diffusion"/> from 0 to 15, and <see cref="RoomSizeMeters"/>
/// from 1 to 100.</summary>
public sealed record AudioReverb(float WetDryMix, int Diffusion, float RoomSizeMeters) : AudioEffect;

/// <summary>One sound as the game stores it: the file's name and bytes. The device decodes it.</summary>
public sealed record AudioClip(string Name, byte[] Bytes, AudioEncoding Encoding);

/// <summary>A device's report that a channel's playback ended: it ran to its end, or its clip could not be decoded.
/// <see cref="PlayId"/> is the id of the <see cref="IAudioDevice.Play"/> call that started it.</summary>
public readonly record struct AudioChannelEnded(int Channel, int PlayId);

/// <summary>
/// Sound output: numbered channels that each hold one clip and play it through a bus (engine layering spec §6.1).
/// <para>The contract of spec §6.2. The engine calls the device from its own thread. Every call except
/// <see cref="TryTakeEnded"/> is a command: the device applies it when it can, in the order sent, and the caller does
/// not depend on when. The device reports by queuing <see cref="AudioChannelEnded"/> events, which the caller takes
/// with <see cref="TryTakeEnded"/>. The device holds no state the caller reads back: levels, fades and whether a
/// channel plays are the caller's.</para>
/// <para>A kept sound is what the device made of a clip (its decoded sound), under a number the caller chose: the
/// caller keeps the list of them, and the device decodes each once. A sound a channel drops is freed at once unless it
/// is kept; a kept one is freed when the caller forgets it, or, if a channel holds it then, when that channel drops
/// it.</para>
/// </summary>
public interface IAudioDevice
{
    /// <summary>Put <paramref name="clip"/> on a channel that plays through <paramref name="bus"/>, stopping and
    /// replacing what the channel held, its effect too.</summary>
    void Load(int channel, AudioBus bus, AudioClip clip);

    /// <summary>As <see cref="Load"/>, and keep the sound made of the clip as <paramref name="sound"/> (above 0, and
    /// no number kept now) for <see cref="LoadKept"/>, until <see cref="Forget"/>.</summary>
    void LoadAndKeep(int channel, AudioBus bus, AudioClip clip, int sound);

    /// <summary>As <see cref="Load"/>, with the sound kept as <paramref name="sound"/>, as it was when it was made:
    /// nothing is read or decoded. A number that is not kept, or one whose clip could not be decoded, leaves the
    /// channel with nothing to play.</summary>
    void LoadKept(int channel, AudioBus bus, int sound);

    /// <summary>Keep <paramref name="sound"/> no longer. A channel that holds it goes on with it, playing or not, until
    /// its next <see cref="Load"/> or <see cref="Unload"/>.</summary>
    void Forget(int sound);

    /// <summary>Put an effect on the clip the channel holds, until its next <see cref="Load"/> or
    /// <see cref="Unload"/>. A device that has no such effect plays the channel without it.</summary>
    void SetEffect(int channel, AudioEffect effect)
    {
    }

    /// <summary>Play the channel's clip from its start, at <paramref name="volumeDb"/>, looping or once. A channel
    /// already playing starts again. If the channel holds no clip, or its clip cannot be decoded, the device reports
    /// the play ended at once.</summary>
    void Play(int channel, bool loop, float volumeDb, int playId);

    /// <summary>As <see cref="Play"/>, over <paramref name="range"/>, for a clip of <see cref="AudioEncoding.Wave"/>. A
    /// device that cannot keep a range plays as <see cref="Play"/> does.</summary>
    void Play(int channel, bool loop, float volumeDb, int playId, AudioPlayRange range)
        => Play(channel, loop, volumeDb, playId);

    /// <summary>Stop the channel and keep its clip. A stopped play is not reported as ended.</summary>
    void Stop(int channel);

    /// <summary>Stop the channel and drop its clip. A kept sound stays kept.</summary>
    void Unload(int channel);

    /// <summary>Hold a playing channel where it is, or let a held one go on from there. A channel that does not play
    /// ignores it. <see cref="Play"/>, <see cref="Stop"/>, <see cref="Load"/> and <see cref="Unload"/> end a hold, and
    /// a held play is not reported as ended.</summary>
    void SetPaused(int channel, bool paused);

    /// <summary>Set the channel's volume; it lasts until the next <see cref="Play"/>, which sets its own.</summary>
    void SetVolume(int channel, float volumeDb);

    void SetBusVolume(AudioBus bus, float volumeDb);

    void SetBusMuted(AudioBus bus, bool muted);

    /// <summary>Take the oldest queued report, if any. Answers at once and changes nothing else.</summary>
    bool TryTakeEnded(out AudioChannelEnded ended);
}
