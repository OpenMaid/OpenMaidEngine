using System.Buffers.Binary;
using Ome.Engine.Devices;
using Ome.Engine.Sys4;

namespace Ome.Engine.Natives;

/// <summary>Where the audio native finds a sound: native's three resolvers (docs/asset-resolution-re.md). Each answers
/// null for a sound the game does not have or that cannot be read.</summary>
public interface IAudioAssets
{
    /// <summary>A BGM track by its direct-name number (op 0xbf: BGM005.OGG for 5).</summary>
    AudioClip? Bgm(long trackId);

    /// <summary>A voice by its packed catalog id (ops 0xc4, 0x1bd and 0x2c0).</summary>
    AudioClip? Voice(long voiceId);

    /// <summary>A sound effect by its packed resource id (op 0xb4).</summary>
    AudioClip? SoundEffect(long resourceId);

    /// <summary>The catalog's BGM files by track, for a build that names a track's file through it
    /// (<see cref="AudioRules.BgmTrackList"/>): track n is the packed resource id at n − 2.</summary>
    IReadOnlyList<int> BgmTrackFiles => [];

    /// <summary>A BGM file by its packed resource id: an entry of <see cref="BgmTrackFiles"/> or of a sound list.</summary>
    AudioClip? BgmFile(long resourceId) => null;
}

/// <summary>No sounds: every lookup answers null.</summary>
public sealed class NoAudioAssets : IAudioAssets
{
    public static readonly NoAudioAssets Instance = new();

    public AudioClip? Bgm(long trackId) => null;
    public AudioClip? Voice(long voiceId) => null;
    public AudioClip? SoundEffect(long resourceId) => null;
}

/// <summary>A game's sounds through its <see cref="ResourceMap"/>. A file that cannot be read is reported through
/// <paramref name="warn"/> and answers null.</summary>
public sealed class ResourceAudioAssets(ResourceMap resources, Action<string>? warn = null) : IAudioAssets
{
    public AudioClip? Bgm(long trackId) => Read(resources.ResolveBgm(trackId));

    public AudioClip? Voice(long voiceId) => Read(resources.ResolveVoice(voiceId));

    public AudioClip? SoundEffect(long resourceId) => Read(resources.ResolveSoundEffect(resourceId));

    public IReadOnlyList<int> BgmTrackFiles => resources.BgmTrackFiles;

    public AudioClip? BgmFile(long resourceId) => Read(resources.ResolveBgmFile(resourceId));

    private AudioClip? Read(AssetEntry? asset)
    {
        if (asset == null) return null;
        try
        {
            AudioPayload payload = resources.ReadAudio(asset);
            return new AudioClip(payload.Name, payload.Bytes, EncodingOf(payload.Name, payload.Bytes));
        }
        catch (Exception e)
        {
            warn?.Invoke($"audio read failed {asset.Name}: {e.Message}");
            return null;
        }
    }

    /// <summary>An Ogg file by its name; any other is a RIFF file (the resolvers filter to those), xWMA when it says
    /// so.</summary>
    public static AudioEncoding EncodingOf(string name, ReadOnlySpan<byte> bytes)
        => name.EndsWith(".OGG", StringComparison.OrdinalIgnoreCase) ? AudioEncoding.OggVorbis
            : IsWma(bytes) ? AudioEncoding.Wma : AudioEncoding.Wave;

    private const ushort WmaVersion2 = 0x161, Extensible = 0xfffe;

    // xa2info_open_riff_wave_or_xwma@0x53c0c0 of AGE 4.72 reads a RIFF XWMA or WAVE file; an XWMA is xWMA, and so is a
    // WAVE whose fmt chunk names format 0x161, itself or as a WAVE_FORMAT_EXTENSIBLE's subformat (BGM052 to BGM054).
    internal static bool IsWma(ReadOnlySpan<byte> bytes)
    {
        if (bytes.Length < 12 || !bytes[..4].SequenceEqual("RIFF"u8)) return false;
        if (bytes.Slice(8, 4).SequenceEqual("XWMA"u8)) return true;
        if (!bytes.Slice(8, 4).SequenceEqual("WAVE"u8)) return false;
        for (int at = 12; at + 8 <= bytes.Length;)
        {
            uint size = BinaryPrimitives.ReadUInt32LittleEndian(bytes.Slice(at + 4, 4));
            if (bytes.Slice(at, 4).SequenceEqual("fmt "u8))
            {
                if (size < 2 || at + 8 + 2 > bytes.Length) return false;
                ushort tag = BinaryPrimitives.ReadUInt16LittleEndian(bytes.Slice(at + 8, 2));
                if (tag == WmaVersion2) return true;
                return tag == Extensible && size >= 26 && at + 8 + 26 <= bytes.Length
                    && BinaryPrimitives.ReadUInt16LittleEndian(bytes.Slice(at + 8 + 24, 2)) == WmaVersion2;
            }
            long next = at + 8L + size + (size & 1);
            if (next > bytes.Length) return false;
            at = (int)next;
        }
        return false;
    }
}
