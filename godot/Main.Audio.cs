using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using Godot;
using Ome.Engine.Devices;
using Ome.Engine.Model;
using Ome.Engine.Persistence;

/// <summary>
/// The Godot audio device (engine layering spec §6.1, milestone 6): one stream player per channel of the audio native
/// (sound effects 0..9, BGM 11, voices from 12; AGE 4.72's 0..31, 33 and from 34), as many as the largest build's
/// sound manager has, and Godot's buses. It only plays what it is told: the BGM envelope, the voice
/// duck, delayed starts and whether a channel plays are the native's (<c>Ome.Engine.Natives.Audio</c>).
/// <para>The contract of spec §6.2. Each command is deferred to the main thread, in the order sent, as the host's
/// audio calls were before. Once a frame, before the engine thread is woken, a channel whose play ran out is reported
/// ended.</para>
/// <para>A stream is a Godot resource that Godot frees when nothing refers to it, and this code's reference lasts
/// until the stream is disposed: left to the garbage collector, a BGM track's whole decoded sound waited in Godot's
/// heap for a finalizer (memory check notes §2.7). So a stream is disposed here as soon as no channel holds it and the
/// native keeps it no longer; a play that is still fading out in Godot's mixer holds it until it ends.</para>
/// </summary>
public partial class Main : IAudioDevice
{
    private const int AudioChannelCount = Ome.Engine.Natives.Audio.MaxChannelCount;
    private readonly AudioStreamPlayer[] _audioChannels = new AudioStreamPlayer[AudioChannelCount];
    private readonly int[] _audioChannelPlayIds = new int[AudioChannelCount];   // main thread: the play each runs, 0 none
    private readonly string[] _audioChannelBuses = new string[AudioChannelCount];   // main thread: the bus of its load
    // Main thread: the stream each channel's load gave its player, which the channel's next load or unload drops.
    private readonly AudioStream?[] _audioChannelStreams = new AudioStream?[AudioChannelCount];
    // Main thread: the sounds the native has the device keep (IAudioDevice.LoadAndKeep), by its number.
    private readonly Dictionary<int, KeptAudioSound> _keptAudioSounds = new();
    private readonly ConcurrentQueue<AudioChannelEnded> _audioEnded = new();

    /// <summary>A kept sound: the stream made of its clip (null for a clip that did not decode), the bytes it holds
    /// (AudioStreamBytes), and a wave's loop points as the decode left them, which a play over a range changes on the
    /// stream (ApplyPlayRange).</summary>
    private sealed class KeptAudioSound(AudioStream? stream, long bytes)
    {
        public AudioStream? Stream { get; } = stream;
        public long Bytes { get; } = bytes;
        public int LoopBegin { get; } = (stream as AudioStreamWav)?.LoopBegin ?? 0;
        public int LoopEnd { get; } = (stream as AudioStreamWav)?.LoopEnd ?? 0;
    }
    private AudioMixerSettings _audioMixerSettings = null!;
    /// <summary>SYS4REG.INI, the save and settings native's (null without one: a self-test, read-only persistence).
    /// </summary>
    private Sys4RegIniStore? SettingsStore => _saves?.Settings;

    private void CreateAudioChannels()
    {
        EnsureAudioBuses();
        for (int channel = 0; channel < AudioChannelCount; channel++)
        {
            _audioChannels[channel] = new AudioStreamPlayer();
            AddChild(_audioChannels[channel]);
        }
    }

    void IAudioDevice.Load(int channel, AudioBus bus, AudioClip clip)
        => Callable.From(() => LoadAudioChannel(channel, bus, clip)).CallDeferred();

    void IAudioDevice.LoadAndKeep(int channel, AudioBus bus, AudioClip clip, int sound)
        => Callable.From(() => LoadAndKeepAudioChannel(channel, bus, clip, sound)).CallDeferred();

    void IAudioDevice.LoadKept(int channel, AudioBus bus, int sound)
        => Callable.From(() => LoadKeptAudioChannel(channel, bus, sound)).CallDeferred();

    void IAudioDevice.Forget(int sound) => Callable.From(() => ForgetAudioSound(sound)).CallDeferred();

    void IAudioDevice.SetEffect(int channel, Ome.Engine.Devices.AudioEffect effect)
        => Callable.From(() => SetAudioChannelEffect(channel, effect)).CallDeferred();

    void IAudioDevice.Play(int channel, bool loop, float volumeDb, int playId)
        => Callable.From(() => PlayAudioChannel(channel, loop, volumeDb, playId)).CallDeferred();

    void IAudioDevice.Play(int channel, bool loop, float volumeDb, int playId, AudioPlayRange range)
        => Callable.From(() => PlayAudioChannel(channel, loop, volumeDb, playId, range)).CallDeferred();

    void IAudioDevice.Stop(int channel) => Callable.From(() => StopAudioChannel(channel, unload: false)).CallDeferred();

    void IAudioDevice.Unload(int channel) => Callable.From(() => StopAudioChannel(channel, unload: true)).CallDeferred();

    void IAudioDevice.SetPaused(int channel, bool paused)
        => Callable.From(() => SetAudioChannelPaused(channel, paused)).CallDeferred();

    void IAudioDevice.SetVolume(int channel, float volumeDb)
        => Callable.From(() => SetAudioChannelVolume(channel, volumeDb)).CallDeferred();

    void IAudioDevice.SetBusVolume(AudioBus bus, float volumeDb)
        => Callable.From(() => SetAudioBusVolume(bus, volumeDb)).CallDeferred();

    void IAudioDevice.SetBusMuted(AudioBus bus, bool muted)
        => Callable.From(() => SetAudioBusMuted(bus, muted)).CallDeferred();

    bool IAudioDevice.TryTakeEnded(out AudioChannelEnded ended) => _audioEnded.TryDequeue(out ended);

    private AudioStreamPlayer? AudioChannel(int channel)
        => (uint)channel < AudioChannelCount ? _audioChannels[channel] : null;

    // Decode the VFS-owned bytes. A wave goes through RiffWaveSanitizer, a Godot-only compatibility boundary: the VFS
    // and the engine keep the original bytes, and Godot sees an AGE-compatible first-RIFF copy without CP932 INFO
    // metadata.
    private void LoadAudioChannel(int channel, AudioBus bus, AudioClip clip)
    {
        if (AudioChannel(channel) == null) return;
        PutOnAudioChannel(channel, bus, DecodeAudioClip(clip));
    }

    // The clip is decoded once, here, and the native's later loads of the sound name it by its number.
    private void LoadAndKeepAudioChannel(int channel, AudioBus bus, AudioClip clip, int sound)
    {
        ForgetAudioSound(sound);   // the native gives a number to one sound; a number given twice keeps the later one
        AudioStream? stream = DecodeAudioClip(clip);
        var kept = new KeptAudioSound(stream, AudioStreamBytes(stream, clip));
        _keptAudioSounds[sound] = kept;
        PutOnAudioChannel(channel, bus, kept.Stream);
    }

    // The kept stream as its decode left it: a play over a range moved a wave's loop points, and a fresh decode would
    // have the file's. A number that is not kept puts nothing on the channel, whose play then ends at once.
    private void LoadKeptAudioChannel(int channel, AudioBus bus, int sound)
    {
        _keptAudioSounds.TryGetValue(sound, out KeptAudioSound? kept);
        if (kept?.Stream is AudioStreamWav wav)
        {
            wav.LoopBegin = kept.LoopBegin;
            wav.LoopEnd = kept.LoopEnd;
        }
        PutOnAudioChannel(channel, bus, kept?.Stream);
    }

    // The native keeps the sound no longer: its stream goes now, or when the channel that holds it drops it.
    private void ForgetAudioSound(int sound)
    {
        if (_keptAudioSounds.Remove(sound, out KeptAudioSound? kept)) FreeUnusedAudioStream(kept.Stream);
    }

    private void PutOnAudioChannel(int channel, AudioBus bus, AudioStream? stream)
    {
        if (AudioChannel(channel) is not { } player) return;
        _audioChannelPlayIds[channel] = 0;
        player.Stop();
        DropAudioChannelStream(channel);
        player.Bus = _audioChannelBuses[channel] = AudioBusName(bus);
        player.Stream = stream;
        _audioChannelStreams[channel] = stream;
    }

    // The channel lets go of its stream, which is freed unless something else still has it.
    private void DropAudioChannelStream(int channel)
    {
        AudioStream? dropped = _audioChannelStreams[channel];
        _audioChannelStreams[channel] = null;
        _audioChannels[channel].Stream = null;
        FreeUnusedAudioStream(dropped);
    }

    // Dispose a stream that no channel holds and that is no kept sound's, so that Godot frees its data once its last
    // play has left the mixer, instead of when the garbage collector finds the wrapper.
    private void FreeUnusedAudioStream(AudioStream? stream)
    {
        if (stream == null) return;
        foreach (AudioStream? held in _audioChannelStreams)
            if (ReferenceEquals(held, stream)) return;
        foreach (KeptAudioSound kept in _keptAudioSounds.Values)
            if (ReferenceEquals(kept.Stream, stream)) return;
        stream.Dispose();
    }

    // A wave's load options, none. Godot's binding makes a new dictionary for a load that leaves them out, and nothing
    // holds it across the call: a collection during the decode finalizes it, Godot's loader then reads its options out
    // of freed memory, and the process dies of an access violation (about one release start in fifty, at the title's
    // first sounds). This one lives as long as the process. Every wave load passes it.
    private static readonly Godot.Collections.Dictionary NoWaveOptions = new();

    private static AudioStreamWav? LoadWave(byte[] riff) => AudioStreamWav.LoadFromBuffer(riff, NoWaveOptions);

    private static AudioStream? DecodeAudioClip(AudioClip clip)
    {
        AudioStream? stream = clip.Encoding switch
        {
            AudioEncoding.OggVorbis => AudioStreamOggVorbis.LoadFromBuffer(clip.Bytes),
            AudioEncoding.Wma => DecodedWma(clip),
            AudioEncoding.DiscAudio => SamplesOf(clip.Bytes, sampleRate: 44100, stereo: true),
            _ => LoadWave(RiffWaveSanitizer.PrepareForGodot(clip.Bytes)),
        };
        if (stream == null) GD.Print($"{clip.Encoding} load failed {clip.Name}");
        return stream;
    }

    // The bytes a decoded stream holds: a wave's samples as Godot keeps them, PCM of 8 or 16 bits whatever the file
    // had, and otherwise the file's own bytes, which a Vorbis stream keeps as its packets.
    private static long AudioStreamBytes(AudioStream? stream, AudioClip clip) => stream switch
    {
        null => 0,
        AudioStreamWav { Format: AudioStreamWav.FormatEnum.Format8Bits or AudioStreamWav.FormatEnum.Format16Bits } wav
            => (long)Math.Round(wav.GetLength() * wav.MixRate) * (wav.Stereo ? 2 : 1)
               * (wav.Format == AudioStreamWav.FormatEnum.Format16Bits ? 2 : 1),
        _ => clip.Bytes.Length,
    };

    /// <summary>The sounds the device keeps and the bytes their streams hold (diagnostics: the memory step). Main
    /// thread.</summary>
    private (int Sounds, long Bytes) KeptAudioSoundUse
    {
        get
        {
            long bytes = 0;
            foreach (KeptAudioSound kept in _keptAudioSounds.Values) bytes += kept.Bytes;
            return (_keptAudioSounds.Count, bytes);
        }
    }

    // Godot reads no WMA: the project's FFmpeg library decodes the file whole to 16-bit PCM (AGE 4.72's xWMA voices and
    // BGM tracks, which native submits whole too).
    private static AudioStreamWav? DecodedWma(AudioClip clip)
    {
        if (FfmpegSoundDecoder.TryDecode(clip.Bytes, out string? error) is not { } pcm)
        {
            GD.Print($"WMA decode failed {clip.Name}: {error}");
            return null;
        }
        return SamplesOf(pcm.Bytes, pcm.SampleRate, stereo: pcm.Channels == 2);
    }

    // A stream of 16-bit samples as they are. Godot's wave loader would take them through a buffer of floats, twice
    // their size, which a disc's track of 58 MB can do without.
    private static AudioStreamWav SamplesOf(byte[] samples, int sampleRate, bool stereo) => new()
    {
        Format = AudioStreamWav.FormatEnum.Format16Bits,
        MixRate = sampleRate,
        Stereo = stereo,
        Data = samples,
    };

    private void PlayAudioChannel(int channel, bool loop, float volumeDb, int playId, AudioPlayRange? range = null)
    {
        if (AudioChannel(channel) is not { } player) return;
        if (player.Stream == null)
        {
            _audioChannelPlayIds[channel] = 0;
            _audioEnded.Enqueue(new AudioChannelEnded(channel, playId));
            return;
        }
        float fromSeconds = 0;
        switch (player.Stream)
        {
            case AudioStreamOggVorbis ogg: ogg.Loop = loop; break;
            case AudioStreamWav wav:
                wav.LoopMode = loop ? AudioStreamWav.LoopModeEnum.Forward : AudioStreamWav.LoopModeEnum.Disabled;
                if (range is { } over) fromSeconds = ApplyPlayRange(wav, over);
                else if (loop) LoopWholeWave(wav);
                break;
        }
        player.VolumeDb = volumeDb;
        player.StreamPaused = false;
        player.Play(fromSeconds);
        _audioChannelPlayIds[channel] = playId;
    }

    // A wave that loops with no play range loops its whole data, as native's looping plays do (DirectSound's looping
    // buffer, XAudio2's whole buffer). Godot loops a wave between its loop points, and neither a file without loop
    // points nor a decoded xWMA track has any: both stay at 0, and Godot ends a looping play between 0 and 0 at once,
    // in silence (封緘のグラセスタ's title track, an xWMA file). A wave whose file gave it loop points keeps them, its
    // end no later than its last frame.
    private static void LoopWholeWave(AudioStreamWav wav)
    {
        SetWaveLoop(wav, (long)Math.Round(wav.GetLength() * wav.MixRate), wav.LoopBegin,
            Math.Max(0, wav.LoopEnd - wav.LoopBegin));
    }

    // Godot decodes the loop end itself. A forward loop needs two distinct frames.
    private static void SetWaveLoop(AudioStreamWav wav, long frames, long begin, long length)
    {
        long last = Math.Max(0, frames - 1);
        long end = length == 0 ? last : Math.Min(last, begin + length);
        if (end <= begin) (begin, end) = (0, last);
        wav.LoopBegin = (int)begin;
        wav.LoopEnd = (int)end;
        if (frames < 2) wav.LoopMode = AudioStreamWav.LoopModeEnum.Disabled;
    }

    // AGE 4.72's play range (xa2info_stream_begin_with_loop_points@0x53dbb0): the first pass starts at its start, and a
    // loop runs from the loop's start to its end, a length of 0 at the data's end. Native counts in bytes,
    // ms × nAvgBytesPerSec / 1000, and zeroes a position past the data; the port counts in frames. The first pass ends
    // where the loop does, as every 封緘のグラセスタ track's does.
    private static float ApplyPlayRange(AudioStreamWav wav, AudioPlayRange range)
    {
        double rate = wav.MixRate;
        long frames = (long)Math.Round(wav.GetLength() * rate);
        long Frames(int ms)
        {
            long at = (long)Math.Max(ms, 0) * (long)rate / 1000;
            return at <= frames ? at : 0;
        }
        SetWaveLoop(wav, frames, Frames(range.LoopStartMs), Frames(range.LoopLengthMs));
        return (float)(Frames(range.StartMs) / rate);
    }

    // A held player keeps its position; a player that does not play has nothing to hold.
    private void SetAudioChannelPaused(int channel, bool paused)
    {
        if (AudioChannel(channel) is not { } player || _audioChannelPlayIds[channel] == 0) return;
        player.StreamPaused = paused;
    }

    private void StopAudioChannel(int channel, bool unload)
    {
        if (AudioChannel(channel) is not { } player) return;
        _audioChannelPlayIds[channel] = 0;
        player.Stop();
        player.StreamPaused = false;
        if (!unload) return;
        DropAudioChannelStream(channel);
        if (_audioChannelBuses[channel] is { } bus) player.Bus = bus;
    }

    // AGE 4.85Q's XAudio2 effects on a source voice (ops 0x358, 0x35a and 0x363): the channel plays through a bus of its
    // own, Fx<channel>, which holds the effect and sends to the bus of its load, until the channel's next load or
    // unload. Godot's delay and reverb stand for FXEcho and XAudio2's reverb: the echo's tap and feedback run at its
    // delay, the tap at the wet share and the feedback at its share; the reverb's room is its size over 100 metres, its
    // spread the diffusion over 15, and its pre-delay XAudio2's default reflections and reverb delays (5 + 5 ms).
    private void SetAudioChannelEffect(int channel, Ome.Engine.Devices.AudioEffect effect)
    {
        if (AudioChannel(channel) is not { } player || _audioChannelBuses[channel] is not { } send) return;
        string name = $"Fx{channel}";
        int index = AudioServer.GetBusIndex(name);
        if (index < 0)
        {
            AudioServer.AddBus();
            index = AudioServer.BusCount - 1;
            AudioServer.SetBusName(index, name);
        }
        AudioServer.SetBusSend(index, send);
        while (AudioServer.GetBusEffectCount(index) > 0) AudioServer.RemoveBusEffect(index, 0);
        Godot.AudioEffect? godotEffect = effect switch
        {
            AudioEcho echo => new AudioEffectDelay
            {
                Dry = 1 - echo.WetDryMix,
                Tap1Active = true, Tap1DelayMs = echo.DelayMs, Tap1LevelDb = Mathf.LinearToDb(echo.WetDryMix),
                Tap2Active = false,
                FeedbackActive = echo.Feedback > 0, FeedbackDelayMs = echo.DelayMs,
                FeedbackLevelDb = Mathf.LinearToDb(Math.Max(echo.Feedback, 1e-4f)),
            },
            AudioReverb reverb => new AudioEffectReverb
            {
                RoomSize = reverb.RoomSizeMeters / 100f, Spread = reverb.Diffusion / 15f,
                Wet = reverb.WetDryMix / 100f, Dry = 1 - reverb.WetDryMix / 100f, PredelayMsec = 10,
            },
            _ => null,
        };
        if (godotEffect == null) return;
        AudioServer.AddBusEffect(index, godotEffect);
        player.Bus = name;
    }

    private void SetAudioChannelVolume(int channel, float volumeDb)
    {
        if (AudioChannel(channel) is { } player) player.VolumeDb = volumeDb;
    }

    // Main thread, once a frame before the frame turn: a play that ran out is reported, so the woken engine thread sees it.
    private void ReportEndedAudioChannels()
    {
        for (int channel = 0; channel < AudioChannelCount; channel++)
        {
            int playId = _audioChannelPlayIds[channel];
            if (playId == 0 || _audioChannels[channel].Playing || _audioChannels[channel].StreamPaused) continue;
            _audioChannelPlayIds[channel] = 0;
            _audioEnded.Enqueue(new AudioChannelEnded(channel, playId));
        }
    }

    private static void SetAudioBusVolume(AudioBus bus, float volumeDb)
    {
        int index = AudioServer.GetBusIndex(AudioBusName(bus));
        if (index >= 0) AudioServer.SetBusVolumeDb(index, volumeDb);
    }

    private static void SetAudioBusMuted(AudioBus bus, bool muted)
    {
        int index = AudioServer.GetBusIndex(AudioBusName(bus));
        if (index >= 0) AudioServer.SetBusMute(index, muted);
    }

    internal static string AudioBusName(AudioBus bus) => bus switch
    {
        AudioBus.Master => "Master",
        AudioBus.Music => "Music",
        AudioBus.SoundEffect => "SFX",
        AudioBus.Voice => "Voice",
        AudioBus.Movie => "Movie",
        _ => "Master",
    };

    private static void EnsureAudioBuses()
    {
        foreach (string name in new[] { "Music", "SFX", "Voice", "Movie" })
        {
            if (AudioServer.GetBusIndex(name) >= 0) continue;
            AudioServer.AddBus();
            AudioServer.SetBusName(AudioServer.BusCount - 1, name);
        }
    }

    private void PersistAudioMixerSettings(AudioMixerSettingsSnapshot snapshot)
    {
        try
        {
            SettingsStore?.Save(snapshot);
        }
        catch (Exception error) when (
            error is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            GD.PrintErr($"[settings] audio mixer save failed; runtime setting remains active: {error.Message}");
        }
    }
}
