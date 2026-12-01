using System.Collections.Generic;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Xunit;

/// <summary>
/// AGE 4.85Q's volume limits: SYS4INI's VOLUMELIMITSE, VOLUMELIMITBGM and VOLUMELIMITVOICE scale every source voice of
/// their kind, and no movie (docs/engine-re.md, "天冥のコンキスタ against 天結いラビリンスマイスター, triaged").
/// </summary>
public class Age485QVolumeLimitTests
{
    // 天結いラビリンスマイスター's.
    private static readonly AudioVolumeLimits Labyrinths = new(70, 80, 100);

    [Fact]
    public void TheCatalogsKeysAreTheLimitsAndAMissingOneIsAHundred()
    {
        var settings = Sys4StartupSettings.FromPairs(
        [
            new KeyValuePair<string, string>("VOLUMELIMITSE", "70"),
            new KeyValuePair<string, string>("VOLUMELIMITBGM", "80"),
        ]);

        Assert.Equal(new AudioVolumeLimits(70, 80, 100), settings.VolumeLimits);
        Assert.Equal(AudioVolumeLimits.None, Sys4StartupSettings.Empty.VolumeLimits);
    }

    [Fact]
    public void EachKindsBusCarriesItsLimit()
    {
        var rig = new AudioRig(rules: EngineBuilds.Age485Q.Rules.Audio, volumeLimits: Labyrinths);

        Assert.True(rig.Audio.TrySetVolume((int)AudioMixerCategory.SoundEffect, 10_000));
        Assert.True(rig.Audio.TrySetVolume((int)AudioMixerCategory.Music, 5000));
        Assert.True(rig.Audio.TrySetVolume((int)AudioMixerCategory.Voice, 10_000));

        // 0.7 is -3.1 dB; 0.5 × 0.8 is -6.0 - 1.9 dB.
        Assert.Equal(["bus-volume SoundEffect -3.1dB", "bus-volume Music -8.0dB", "bus-volume Voice 0.0dB"],
                     rig.Device.Commands);
    }

    [Fact]
    public void AMovieTakesNoLimit()
    {
        var rig = new AudioRig(rules: EngineBuilds.Age485Q.Rules.Audio, volumeLimits: Labyrinths);

        Assert.True(rig.Audio.TrySetVolume((int)AudioMixerCategory.SoundEffect, 10_000));

        // The sound-effect bus carries 0.7, which a movie through it gives back.
        Assert.Equal(3.10f, rig.Audio.MovieStreamVolumeDb((int)AudioMixerCategory.SoundEffect), 0.01f);
        Assert.Equal(0f, rig.Audio.MovieStreamVolumeDb((int)AudioMixerCategory.Voice), 0.01f);
    }

    [Fact]
    public void ABuildWithoutTheRuleTakesNone()
    {
        var rig = new AudioRig(rules: EngineBuilds.Age482J.Rules.Audio, volumeLimits: Labyrinths);

        Assert.True(rig.Audio.TrySetVolume((int)AudioMixerCategory.SoundEffect, 10_000));

        Assert.Equal(["bus-volume SoundEffect 0.0dB"], rig.Device.Commands);
        Assert.Equal(0f, rig.Audio.MovieStreamVolumeDb((int)AudioMixerCategory.SoundEffect), 0.01f);
    }

    [Fact]
    public void ALimitOfZeroIsSilenceAndANegativeOneItsSize()
    {
        Assert.Equal(NativeAudioVolume.SilentMillibels / 100.0f,
                     new AudioVolumeLimits(0, 100, 100).DecibelsOf(AudioMixerCategory.SoundEffect));
        Assert.Equal(-6.02f, new AudioVolumeLimits(100, -50, 100).DecibelsOf(AudioMixerCategory.Music), 0.01f);
        Assert.Equal(0f, Labyrinths.DecibelsOf(AudioMixerCategory.Movie));
        Assert.Equal(0f, Labyrinths.DecibelsOf(AudioMixerCategory.Master));
    }
}
