using Ome.Engine.Devices;

namespace Ome.Engine.Natives;

/// <summary>
/// AGE 4.85Q's channel effects (docs/engine-re.md, "天冥のコンキスタ against 天結いラビリンスマイスター, triaged"): op 0x35a
/// gives a channel an echo and op 0x358 a reverb, which XAudio2's wrapper keeps on the channel's record; op 0x363 makes
/// the channel's next load apply it, and op 0x364 reads which effect the channel has. A load makes a new source voice,
/// so an applied effect lasts until the channel's next load, which applies it again only if op 0x363 asked. Native
/// keeps all of it on the channel's XAudio2 object, which a scene reset and a save leave alone; so does the port.
/// </summary>
public sealed partial class Audio
{
    /// <summary>An effect's kind as op 0x364 reads it (xa2_channel_effect_kind@0x5028c0): none, echo, reverb. Op 0x359's
    /// full reverb, kind 3, is one no script of the port's games sets.</summary>
    public const int NoEffect = 0, EchoEffect = 1, ReverbEffect = 2;

    private readonly AudioEffect?[] _effects = new AudioEffect?[MaxChannelCount];
    private readonly bool[] _effectAtNextLoad = new bool[MaxChannelCount];

    /// <summary>Op 0x35a (xa2info_add_effect_echo@0x500e50): the channel's effect becomes an echo. Each value is -1
    /// for FXEcho's default or in range (the wet share and the feedback in percent to 100, the delay from 1 to 2000
    /// milliseconds); a value out of range changes nothing. The channel's fade ends first, as op 0x35b ends it.</summary>
    public void SetChannelEcho(int kind, int number, int wetPercent, int feedbackPercent, int delayMs)
    {
        if (!_channelFades || FadeChannel(kind, number) is not int channel) return;
        if (wetPercent < -1 || feedbackPercent < -1 || delayMs < -1 || delayMs == 0
            || wetPercent > 100 || feedbackPercent > 100 || delayMs > 2000)
            return;
        ClearEffectAndFade(channel);
        _effects[channel] = new AudioEcho(wetPercent == -1 ? 0.5f : wetPercent * 0.01f,
                                          feedbackPercent == -1 ? 0.5f : feedbackPercent * 0.01f,
                                          delayMs == -1 ? 500f : delayMs);
    }

    /// <summary>Op 0x358 (xa2info_add_effect_reverb@0x5012b0): the channel's effect becomes a reverb. Each value is -1
    /// for the default or in range (the wet share in percent to 100, the diffusion to 15, the room size from 1 to 100
    /// metres); a value out of range changes nothing. The channel's fade ends first, as op 0x35b ends it.</summary>
    public void SetChannelReverb(int kind, int number, int wetPercent, int diffusion, int roomSize)
    {
        if (!_channelFades || FadeChannel(kind, number) is not int channel) return;
        if (wetPercent < -1 || diffusion < -1 || roomSize < -1 || roomSize == 0
            || wetPercent > 100 || diffusion > 15 || roomSize > 100)
            return;
        ClearEffectAndFade(channel);
        _effects[channel] = new AudioReverb(wetPercent == -1 ? 100f : wetPercent, diffusion == -1 ? 8 : diffusion,
                                            roomSize == -1 ? 100f : roomSize);
    }

    /// <summary>Op 0x363 (xa2_channel_set_effect_at_next_load@0x504d90): whether the channel's next load applies its
    /// effect, <paramref name="on"/> above 0.</summary>
    public void SetChannelEffectAtNextLoad(int kind, int number, int on)
    {
        if (!_channelFades || FadeChannel(kind, number) is not int channel) return;
        _effectAtNextLoad[channel] = on > 0;
    }

    /// <summary>Op 0x364 (xa2_channel_effect_kind@0x5028c0): the channel's effect kind, <see cref="NoEffect"/> for a
    /// channel the sound manager does not have; false for a number below 0 or another kind, for which the op writes
    /// nothing.</summary>
    public bool TryChannelEffectKind(int kind, int number, out int effectKind)
    {
        effectKind = NoEffect;
        if (number < 0 || kind is < 0 or > 2) return false;
        if (_channelFades && FadeChannel(kind, number) is int channel)
        {
            effectKind = _effects[channel] switch
            {
                AudioEcho => EchoEffect,
                AudioReverb => ReverbEffect,
                _ => NoEffect,
            };
        }
        return true;
    }

    // xa2info_clear_effect_and_fade@0x504700, which op 0x35b and each effect setter call: the effect goes, and a running
    // fade ends with the channel at its level. An effect already on the playing clip stays until the channel's next
    // load.
    private void ClearEffectAndFade(int channel)
    {
        _effects[channel] = null;
        if (_fades[channel] is null) return;
        EndFade(channel);
        _device.SetVolume(channel, ChannelDb(channel));
    }

    // Every load of a channel (xa2info_create_source_voice@0x5022b0): a new voice, which takes the channel's effect when
    // op 0x363 asked for it, once.
    private void LoadChannel(int channel, AudioBus bus, AudioClip clip)
    {
        _device.Load(channel, bus, clip);
        ApplyEffectAtLoad(channel);
    }

    // A load whose sound the device keeps under a number, and a load of a sound it keeps (Audio.Bgm.cs): each is a load
    // as any other, a new voice, whatever the sound comes from.
    private void LoadChannelAndKeep(int channel, AudioBus bus, AudioClip clip, int sound)
    {
        _device.LoadAndKeep(channel, bus, clip, sound);
        ApplyEffectAtLoad(channel);
    }

    private void LoadChannelWithKept(int channel, AudioBus bus, int sound)
    {
        _device.LoadKept(channel, bus, sound);
        ApplyEffectAtLoad(channel);
    }

    private void ApplyEffectAtLoad(int channel)
    {
        if (!_effectAtNextLoad[channel]) return;
        _effectAtNextLoad[channel] = false;
        if (_effects[channel] is not { } effect) return;
        _timeline?.Event("channel-effect", new()
        {
            ["channel"] = channel, ["effect"] = effect is AudioEcho ? "echo" : "reverb",
        });
        _device.SetEffect(channel, effect);
    }
}
