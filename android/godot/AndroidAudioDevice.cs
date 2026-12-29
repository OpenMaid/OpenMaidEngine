using System;
using System.Collections.Concurrent;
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
/// </summary>
public partial class AndroidMain : IAudioDevice
{
    private const int AudioChannelCount = Ome.Engine.Natives.Audio.MaxChannelCount;
    private readonly AudioStreamPlayer[] _audioChannels = new AudioStreamPlayer[AudioChannelCount];
    private readonly bool[] _audioEnginePaused = new bool[AudioChannelCount];
    private readonly int[] _audioChannelPlayIds = new int[AudioChannelCount];   // main thread: the play each runs, 0 none
    private readonly string[] _audioChannelBuses = new string[AudioChannelCount];   // main thread: the bus of its load
    private readonly ConcurrentQueue<AudioChannelEnded> _audioEnded = new();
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
        => PostAudio(() => LoadAudioChannel(channel, bus, clip));

    void IAudioDevice.SetEffect(int channel, Ome.Engine.Devices.AudioEffect effect)
        => PostAudio(() => SetAudioChannelEffect(channel, effect));

    void IAudioDevice.Play(int channel, bool loop, float volumeDb, int playId)
        => PostAudio(() => PlayAudioChannel(channel, loop, volumeDb, playId));

    void IAudioDevice.Play(int channel, bool loop, float volumeDb, int playId, AudioPlayRange range)
        => PostAudio(() => PlayAudioChannel(channel, loop, volumeDb, playId, range));

    void IAudioDevice.Stop(int channel) => PostAudio(() => StopAudioChannel(channel, unload: false));

    void IAudioDevice.Unload(int channel) => PostAudio(() => StopAudioChannel(channel, unload: true));

    void IAudioDevice.SetPaused(int channel, bool paused)
        => PostAudio(() => SetAudioChannelPaused(channel, paused));

    void IAudioDevice.SetVolume(int channel, float volumeDb)
        => PostAudio(() => SetAudioChannelVolume(channel, volumeDb));

    void IAudioDevice.SetBusVolume(AudioBus bus, float volumeDb)
        => PostAudio(() => SetAudioBusVolume(bus, volumeDb));

    void IAudioDevice.SetBusMuted(AudioBus bus, bool muted)
        => PostAudio(() => SetAudioBusMuted(bus, muted));

    bool IAudioDevice.TryTakeEnded(out AudioChannelEnded ended) => _audioEnded.TryDequeue(out ended);

    private AudioStreamPlayer? AudioChannel(int channel)
        => (uint)channel < AudioChannelCount ? _audioChannels[channel] : null;

    // Decode the VFS-owned bytes. A wave goes through RiffWaveSanitizer, a Godot-only compatibility boundary: the VFS
    // and the engine keep the original bytes, and Godot sees an AGE-compatible first-RIFF copy without CP932 INFO
    // metadata.
    private void LoadAudioChannel(int channel, AudioBus bus, AudioClip clip)
    {
        if (AudioChannel(channel) is not { } player) return;
        _audioChannelPlayIds[channel] = 0;
        player.Stop();
        player.Stream = null;
        player.Bus = _audioChannelBuses[channel] = AudioBusName(bus);
        AudioStream? stream = clip.Encoding switch
        {
            AudioEncoding.OggVorbis => AudioStreamOggVorbis.LoadFromBuffer(clip.Bytes),
            AudioEncoding.Wma => DecodedWma(clip),
            _ => AudioStreamWav.LoadFromBuffer(RiffWaveSanitizer.PrepareForGodot(clip.Bytes)),
        };
        if (stream == null) GD.Print($"{clip.Encoding} load failed {clip.Name}");
        player.Stream = stream;
    }

    // Godot reads no WMA: the project's FFmpeg library decodes the file whole to 16-bit PCM (AGE 4.72's xWMA voices and
    // BGM tracks, which native submits whole too).
    private AudioStreamWav? DecodedWma(AudioClip clip)
    {
        if (AndroidFfmpegNative.TryDecodeSound(clip.Bytes, _ffmpeg, out string? error) is not { } pcm)
        {
            GD.Print($"WMA decode failed {clip.Name}: {error}");
            return null;
        }
        return new AudioStreamWav
        {
            Format = AudioStreamWav.FormatEnum.Format16Bits,
            MixRate = pcm.SampleRate,
            Stereo = pcm.Channels == 2,
            Data = pcm.Bytes,
        };
    }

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
                break;
        }
        player.VolumeDb = volumeDb;
        player.StreamPaused = false;
        player.Play(fromSeconds);
        _audioEnginePaused[channel] = false;
        player.StreamPaused = _paused;
        _audioChannelPlayIds[channel] = playId;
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
        long loopBegin = Frames(range.LoopStartMs);
        long loopLength = Frames(range.LoopLengthMs);
        long loopEnd = loopLength == 0 ? frames : Math.Min(frames, loopBegin + loopLength);
        if (loopEnd <= loopBegin) (loopBegin, loopEnd) = (0, frames);
        wav.LoopBegin = (int)loopBegin;
        wav.LoopEnd = (int)loopEnd;
        return (float)(Frames(range.StartMs) / rate);
    }

    // A held player keeps its position; a player that does not play has nothing to hold.
    private void SetAudioChannelPaused(int channel, bool paused)
    {
        if (AudioChannel(channel) is not { } player || _audioChannelPlayIds[channel] == 0) return;
        _audioEnginePaused[channel] = paused;
        player.StreamPaused = paused || _paused;
    }

    private void StopAudioChannel(int channel, bool unload)
    {
        if (AudioChannel(channel) is not { } player) return;
        _audioChannelPlayIds[channel] = 0;
        player.Stop();
        player.StreamPaused = false;
        if (!unload) return;
        player.Stream = null;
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
            System.Console.Error.WriteLine(
                $"[settings] audio mixer save failed; runtime setting remains active: {error.Message}");
        }
    }

    private readonly ConcurrentQueue<Action> _audioCommands = new();

    private void PostAudio(Action command) => _audioCommands.Enqueue(command);

    private void ServiceAudio()
    {
        while (_audioCommands.TryDequeue(out Action? command)) command();
        ReportEndedAudioChannels();
    }

    private void PauseAudioPlayers(bool paused)
    {
        for (int i = 0; i < AudioChannelCount; i++)
            if (_audioChannelPlayIds[i] != 0 && _audioChannels[i] is { } player)
                player.StreamPaused = paused || _audioEnginePaused[i];
    }

    private void CloseAudioPlayers()
    {
        _audioCommands.Clear();
        _audioEnded.Clear();
        for (int i = 0; i < AudioChannelCount; i++)
        {
            if (_audioChannels[i] is not { } player) continue;
            StopAudioChannel(i, unload: true);
            RemoveChild(player);
            player.QueueFree();
            _audioChannels[i] = null!;
        }
        for (int i = AudioServer.BusCount - 1; i >= 1; i--)
            if (AudioServer.GetBusName(i).ToString().StartsWith("Fx", StringComparison.Ordinal))
                AudioServer.RemoveBus(i);
    }
}
