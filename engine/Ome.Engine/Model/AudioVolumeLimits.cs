namespace Ome.Engine.Model;

/// <summary>
/// AGE 4.85Q's ceilings on a source voice's level, a percent for each kind of channel: SYS4INI's VOLUMELIMITSE,
/// VOLUMELIMITBGM and VOLUMELIMITVOICE (set:VolumeLimitSe, set:VolumeLimitBgm and set:VolumeLimitVoice, registered 100
/// by engine_settings_register_defaults). The channel load (0x5035e0) keeps the kind's percent × 0.01 on the channel's
/// record (+0x518 sound effects, +0x51c BGM, +0x520 voices), and the volume set (0x505bb0) and the fade's step
/// (0x501b10) multiply the source voice's level by it (docs/engine-re.md, "天冥のコンキスタ against
/// 天結いラビリンスマイスター, triaged").
/// </summary>
public sealed record AudioVolumeLimits(int SoundEffect, int Bgm, int Voice)
{
    /// <summary>The registered 100 for every kind: no limit.</summary>
    public static AudioVolumeLimits None { get; } = new(100, 100, 100);

    /// <summary>The limit a mixer category's source voices take, in decibels: 0 for a category without one (the
    /// master and movies, which Media Foundation plays). A percent multiplies XAudio2's linear amplitude, so a negative
    /// one inverts the phase at its size, and 0 is silence.</summary>
    public float DecibelsOf(AudioMixerCategory category) => category switch
    {
        AudioMixerCategory.SoundEffect => Decibels(SoundEffect),
        AudioMixerCategory.Music => Decibels(Bgm),
        AudioMixerCategory.Voice => Decibels(Voice),
        _ => 0f,
    };

    private static float Decibels(int percent)
        => percent == 0
            ? NativeAudioVolume.SilentMillibels / 100.0f
            : (float)(20.0 * Math.Log10(Math.Abs((double)percent) / 100.0));
}
