using System.Globalization;
using Ome.Engine.Devices;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Persistence;
using Ome.Engine.Sys4;
using Ome.Engine.Text;
using Ome.Engine.Vm;

/// <summary>An audio device that plays nothing and keeps every command, in order. A play runs until the test ends it
/// (<see cref="End"/>).</summary>
internal sealed class RecordingAudioDevice : IAudioDevice
{
    private readonly object _lock = new();
    private readonly Queue<AudioChannelEnded> _ended = new();
    private readonly Dictionary<int, string> _loaded = new();
    private readonly Dictionary<int, int> _playing = new();
    private readonly SortedDictionary<int, string> _kept = new();

    /// <summary>Every command as text: <c>load 11 Music bgm:24</c>, <c>play 11 bgm:24 loop 0.0dB</c>,
    /// <c>stop 12</c>, <c>unload 11</c>, <c>volume 11 -10.0dB</c>, <c>bus-volume Music -3.0dB</c>,
    /// <c>bus-mute Music True</c>, <c>effect 34 echo 0.50 0.50 500</c>, <c>forget bgm:24</c>. A load reads the same
    /// whether it brought a clip to decode or named a kept sound, as the channel hears the same: <see cref="Decoded"/>
    /// tells them apart.</summary>
    public List<string> Commands { get; } = [];

    /// <summary>Every play: the channel, the clip it held (null for none), loop, volume.</summary>
    public List<(int Channel, string? Clip, bool Loop, float VolumeDb)> Plays { get; } = [];

    /// <summary>The clips the device was handed, which a device decodes, in order: every <see cref="Load"/>'s and
    /// every <see cref="LoadAndKeep"/>'s. A <see cref="LoadKept"/> hands it none.</summary>
    public List<string> Decoded { get; } = [];

    /// <summary>The sounds the device keeps now, in the order of their numbers.</summary>
    public List<string> Kept
    {
        get
        {
            lock (_lock) return _kept.Values.ToList();
        }
    }

    public void Load(int channel, AudioBus bus, AudioClip clip)
    {
        lock (_lock)
        {
            Decoded.Add(clip.Name);
            PutOn(channel, bus, clip.Name);
        }
    }

    public void LoadAndKeep(int channel, AudioBus bus, AudioClip clip, int sound)
    {
        lock (_lock)
        {
            if (sound <= 0 || !_kept.TryAdd(sound, clip.Name))
                throw new InvalidOperationException($"sound {sound} is no free number above 0");
            Decoded.Add(clip.Name);
            PutOn(channel, bus, clip.Name);
        }
    }

    public void LoadKept(int channel, AudioBus bus, int sound)
    {
        lock (_lock)
        {
            if (!_kept.TryGetValue(sound, out string? name))
                throw new InvalidOperationException($"sound {sound} is not kept");
            PutOn(channel, bus, name);
        }
    }

    public void Forget(int sound)
    {
        lock (_lock)
        {
            if (!_kept.Remove(sound, out string? name))
                throw new InvalidOperationException($"sound {sound} is not kept");
            Commands.Add($"forget {name}");
        }
    }

    private void PutOn(int channel, AudioBus bus, string name)
    {
        _loaded[channel] = name;
        _playing.Remove(channel);
        Commands.Add($"load {channel} {bus} {name}");
    }

    public void SetEffect(int channel, AudioEffect effect)
    {
        lock (_lock)
            Commands.Add(effect switch
            {
                AudioEcho echo => FormattableString.Invariant(
                    $"effect {channel} echo {echo.WetDryMix:0.00} {echo.Feedback:0.00} {echo.DelayMs:0}"),
                AudioReverb reverb => FormattableString.Invariant(
                    $"effect {channel} reverb {reverb.WetDryMix:0} {reverb.Diffusion} {reverb.RoomSizeMeters:0}"),
                _ => $"effect {channel} {effect}",
            });
    }

    public void Play(int channel, bool loop, float volumeDb, int playId, AudioPlayRange range)
    {
        lock (_lock)
            Commands.Add($"range {channel} {range.StartMs} {range.LengthMs} {range.LoopStartMs} {range.LoopLengthMs}");
        Play(channel, loop, volumeDb, playId);
    }

    public void Play(int channel, bool loop, float volumeDb, int playId)
    {
        lock (_lock)
        {
            string? clip = _loaded.GetValueOrDefault(channel);
            Plays.Add((channel, clip, loop, volumeDb));
            Commands.Add($"play {channel} {clip ?? "-"} {(loop ? "loop" : "once")} {Db(volumeDb)}");
            if (clip == null) _ended.Enqueue(new AudioChannelEnded(channel, playId));
            else _playing[channel] = playId;
        }
    }

    public void Stop(int channel)
    {
        lock (_lock)
        {
            _playing.Remove(channel);
            Commands.Add($"stop {channel}");
        }
    }

    public void Unload(int channel)
    {
        lock (_lock)
        {
            _playing.Remove(channel);
            _loaded.Remove(channel);
            Commands.Add($"unload {channel}");
        }
    }

    public void SetPaused(int channel, bool paused)
    {
        lock (_lock) Commands.Add($"{(paused ? "pause" : "resume")} {channel}");
    }

    public void SetVolume(int channel, float volumeDb)
    {
        lock (_lock) Commands.Add($"volume {channel} {Db(volumeDb)}");
    }

    public void SetBusVolume(AudioBus bus, float volumeDb)
    {
        lock (_lock) Commands.Add($"bus-volume {bus} {Db(volumeDb)}");
    }

    public void SetBusMuted(AudioBus bus, bool muted)
    {
        lock (_lock) Commands.Add($"bus-mute {bus} {muted}");
    }

    public bool TryTakeEnded(out AudioChannelEnded ended)
    {
        lock (_lock) return _ended.TryDequeue(out ended);
    }

    /// <summary>Report that the channel's play ran out, as a device does.</summary>
    public void End(int channel)
    {
        lock (_lock)
            if (_playing.Remove(channel, out int playId)) _ended.Enqueue(new AudioChannelEnded(channel, playId));
    }

    public bool IsLoaded(int channel)
    {
        lock (_lock) return _loaded.ContainsKey(channel);
    }

    /// <summary>The clips played on a channel, in order.</summary>
    public List<string?> PlayedOn(int channel)
    {
        lock (_lock) return Plays.Where(play => play.Channel == channel).Select(play => play.Clip).ToList();
    }

    /// <summary>The ids of the BGM tracks played (from <see cref="TestAudioAssets"/>' names).</summary>
    public List<long> BgmTracks => PlayedOn(ClassicChannels.Bgm).Select(TestAudioAssets.IdOf).ToList();

    /// <summary>The voices played: id and whether at volume 0.</summary>
    public List<(long Id, bool Muted)> Voices
    {
        get
        {
            lock (_lock)
                return Plays.Where(play => play.Channel == ClassicChannels.Voice)
                    .Select(play => (TestAudioAssets.IdOf(play.Clip), play.VolumeDb <= NativeAudioVolume.ToDecibels(0)))
                    .ToList();
        }
    }

    /// <summary>The commands that start with <paramref name="prefix"/>.</summary>
    public List<string> CommandsStartingWith(string prefix)
    {
        lock (_lock) return Commands.Where(command => command.StartsWith(prefix, StringComparison.Ordinal)).ToList();
    }

    public static string Db(float volumeDb) => volumeDb.ToString("0.0", CultureInfo.InvariantCulture) + "dB";
}

/// <summary>Every sound exists, named for its kind and id (<c>bgm:24</c>, <c>voice:10</c>, <c>sfx:40</c>), except the
/// ids listed as missing. A BGM file is found without being read, as a game's is, and has a version, which
/// <see cref="Replace"/> changes.</summary>
internal sealed class TestAudioAssets(params long[] missing) : IAudioAssets
{
    private readonly Dictionary<string, int> _replacements = new();

    public AudioSource? Bgm(long trackId) => Source("bgm", trackId, AudioEncoding.OggVorbis);
    /// <summary>A track of the game's disc (<see cref="AudioRules.MusicFromDisc"/>), <c>disc:5</c>.</summary>
    public AudioSource? DiscTrack(long trackId) => Source("disc", trackId, AudioEncoding.DiscAudio);
    public AudioClip? Voice(long voiceId) => Clip("voice", voiceId, AudioEncoding.OggVorbis);
    public AudioClip? SoundEffect(long resourceId) => Clip("sfx", resourceId, AudioEncoding.Wave);

    /// <summary>The catalog's BGM files by track (AGE 4.72's music route).</summary>
    public IReadOnlyList<int> BgmTrackFiles { get; init; } = [];

    /// <summary>A BGM file by its resource id, <c>file:id</c>: an xWMA file from id 1000 on, else a PCM wave.</summary>
    public AudioSource? BgmFile(long resourceId)
        => Source("file", resourceId, resourceId >= 1000 ? AudioEncoding.Wma : AudioEncoding.Wave);

    /// <summary>The BGM files read, in order: each read is a whole file's.</summary>
    public List<string> BgmReads { get; } = [];

    /// <summary>The BGM files that are found and cannot be read.</summary>
    public HashSet<string> Unreadable { get; } = [];

    /// <summary>Whether a BGM file has no version, as one from a store that cannot tell its files apart.</summary>
    public bool Unversioned { get; init; }

    /// <summary>How many bytes a BGM file has.</summary>
    public int BgmFileBytes { get; init; }

    /// <summary>Another file serves the BGM file <paramref name="name"/> from now on: a loose file changed, or
    /// another language's file took its place.</summary>
    public void Replace(string name) => _replacements[name] = _replacements.GetValueOrDefault(name) + 1;

    private AudioSource? Source(string kind, long id, AudioEncoding encoding)
    {
        if (missing.Contains(id)) return null;
        string name = $"{kind}:{id}";
        return new AudioSource(Unversioned ? null : $"{name}#{_replacements.GetValueOrDefault(name)}", () =>
        {
            BgmReads.Add(name);
            return Unreadable.Contains(name) ? null : new AudioClip(name, new byte[BgmFileBytes], encoding);
        });
    }

    private AudioClip? Clip(string kind, long id, AudioEncoding encoding)
        => missing.Contains(id) ? null : new AudioClip($"{kind}:{id}", [], encoding);

    public static long IdOf(string? clip)
        => clip == null ? -1 : long.Parse(clip[(clip.IndexOf(':') + 1)..], CultureInfo.InvariantCulture);
}

/// <summary>The audio native over a <see cref="RecordingAudioDevice"/> and a frame-stepped clock, with the skip native
/// and the tick that go with it, and a VM built over all of them.</summary>
internal sealed class AudioRig
{
    public AudioRig(AudioMixerSettings? mixer = null, Sys4RegIniStore? settings = null, IAudioAssets? assets = null,
                    SkipAndAuto? skip = null, AudioRules? rules = null, AudioVolumeLimits? volumeLimits = null)
    {
        Skip = skip ?? SkipAndAuto.WithSystemClock();
        Mixer = mixer ?? new AudioMixerSettings();
        Audio = new Audio(Device, assets ?? new TestAudioAssets(), Clock, Skip, Mixer, settings, rules: rules,
                          volumeLimits: volumeLimits);
        Tick = new EngineTick(Audio);
        Device.Commands.Clear();   // the mixer the native applied at construction
    }

    public RecordingAudioDevice Device { get; } = new();
    public FrameClock Clock { get; } = new();
    public SkipAndAuto Skip { get; }
    public AudioMixerSettings Mixer { get; }
    public Audio Audio { get; }
    public EngineTick Tick { get; }

    /// <summary>A VM over this rig. A <see cref="RecordingWaits"/>'s sleeps move the rig's clock.</summary>
    public VirtualMachine Vm(Script script, OpcodeTable table, IInputAndWaits host, VmOptions? options = null,
                             IScriptProvider? provider = null, AdvTextHistory? textHistory = null,
                             INativeDatStore? nativeDatStore = null)
    {
        if (host is RecordingWaits recording) recording.Clock = Clock;
        return new VirtualMachine(script, table, host, options, provider, textHistory: textHistory,
                                  saves: new SavesAndSettings(store: nativeDatStore), skipAndAuto: Skip, audio: Audio, tick: Tick);
    }

    /// <summary>Move the clock and run the tick, as a wait's wake does.</summary>
    public void Advance(long milliseconds)
    {
        Clock.Advance(milliseconds / 1000.0);
        Tick.Service();
    }
}

/// <summary>The channels a script names in a build with ten sound-effect channels (every build through 4.60B): the
/// BGM's 11 and voice 0's 12 (<see cref="Ome.Engine.Natives.Audio.BgmChannel"/>).</summary>
internal static class ClassicChannels
{
    public const int Bgm = 11;
    public const int Voice = 12;
}
