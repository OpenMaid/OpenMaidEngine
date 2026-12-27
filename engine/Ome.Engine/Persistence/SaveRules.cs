using System.Buffers.Binary;
using System.Text;

namespace Ome.Engine.Persistence;

/// <summary>
/// The save facts that belong to an engine build rather than to a game (docs/superpowers/specs/2026-11-12-engine-layering-design.md
/// §7.5). The builds are declared in <c>Ome.Engine.Vm/EngineBuilds.cs</c>; a profile keeps the game's facts (magic,
/// game id, SYS4INI SAVEVERSION, bank dimensions). A build whose saves hold a scene states the layout of its records, or
/// is a <see cref="PictureScene"/>; one whose saves hold the six banks and nothing else is <see cref="BanksOnly"/>.
/// </summary>
public sealed record SaveRules
{
    /// <param name="versionStamp">The four-character engine version the build keeps at <c>ctx+0x53b74</c> and writes
    /// at header +0x04 of every save file (docs/engine-re.md, "The compatibility id is the engine version").</param>
    /// <param name="numberedGfxRecordSize">The size of one graphics record in a numbered save, a constant in the
    /// build's save handlers (docs/sys4-format-notes.md; <see cref="NativeGfxSaveLayout"/>).</param>
    /// <param name="numberedSoundEffects">The sound-effect ids a numbered save holds, one per channel of the build's
    /// sound manager: ten through 4.60B, 32 in AGE 4.72 (<see cref="NativeNumberedSaveCodec"/>).</param>
    /// <param name="floatSectionsFromMinor">The save's minor version from which the build's layout 3 writes and
    /// restores the float globals and the float pointers, the second and fifth of a numbered save's six bank
    /// sections; null when it steps over both whatever the version (<see cref="KeepsFloatSections"/>).</param>
    /// <param name="thumbnailBitsPerPixel">The bits a pixel of the BMPs op 0x1ae's writer makes, a save's thumbnail
    /// and the screenshot: 24 through 4.72, 32 in AGE 4.82J (<see cref="NumberedThumbnailCodec"/>).</param>
    public SaveRules(string versionStamp, int numberedGfxRecordSize, int? floatSectionsFromMinor = null,
                     int numberedSoundEffects = NativeNumberedSaveState.ClassicSoundEffectCount,
                     int thumbnailBitsPerPixel = 24)
        : this(versionStamp, holdsScene: true)
    {
        if (!NativeGfxSaveLayout.IsSupported(numberedGfxRecordSize))
            throw new ArgumentException(
                $"unsupported numbered-save gfx record size 0x{numberedGfxRecordSize:x}", nameof(numberedGfxRecordSize));
        if (!NativeNumberedSaveCodec.IsSupportedSoundEffectCount(numberedSoundEffects))
            throw new ArgumentException(
                $"unsupported numbered-save sound-effect count {numberedSoundEffects}", nameof(numberedSoundEffects));
        if (thumbnailBitsPerPixel is not (24 or 32))
            throw new ArgumentException(
                $"a thumbnail has 24 or 32 bits a pixel, not {thumbnailBitsPerPixel}", nameof(thumbnailBitsPerPixel));
        NumberedGfxRecordSize = numberedGfxRecordSize;
        ThumbnailBitsPerPixel = thumbnailBitsPerPixel;
        FloatSectionsFromMinor = floatSectionsFromMinor;
        NumberedSoundEffects = numberedSoundEffects;
    }

    private SaveRules(string versionStamp, bool holdsScene)
    {
        ArgumentNullException.ThrowIfNull(versionStamp);
        if (versionStamp.Length != 4 || versionStamp.Any(character => character is < ' ' or > '~'))
            throw new ArgumentException(
                $"an engine version stamp is four printable ASCII characters, not '{versionStamp}'", nameof(versionStamp));
        VersionStamp = versionStamp;
        HoldsScene = holdsScene;
    }

    /// <summary>
    /// The rules of a build whose saves are the six banks, whole, floats and pointers of every kind among them, and hold
    /// no script frames, graphics, sound effects or thumbnail (AGE 0.87D's op 0xaa; docs/engine-re.md, "ARCGameEngine
    /// 0.87D"). Its scripts put the scene back themselves after a load.
    /// </summary>
    public static SaveRules BanksOnly(string versionStamp)
        => new(versionStamp, holdsScene: false) { FloatSectionsFromMinor = 0, ThumbnailBitsPerPixel = 24 };

    /// <summary>
    /// The rules of a build whose scene is its picture surfaces (<c>GfxRules.Pictures</c>; AGE 3.37C): a numbered save holds
    /// the script frames, the sound effects and which picture each surface had, and no retained graphics
    /// (<see cref="NativeNumberedSaveCodec.PictureLayout"/>, the games' SAVEVERSION 200). Its writer and its reader step over
    /// the floats and the pointers other than the integers'.
    /// </summary>
    /// <param name="keepsReadText">Whether the build keeps which messages were read in <c>RT.DAT</c>: 3.37C and every
    /// build after it does, and 3.09H has neither the file nor the skip that goes by it.</param>
    public static SaveRules PictureScene(string versionStamp, bool keepsReadText = true)
        => new(versionStamp, holdsScene: true)
        {
            NumberedSoundEffects = NativeNumberedSaveState.ClassicSoundEffectCount, ThumbnailBitsPerPixel = 24,
            KeepsReadText = keepsReadText,
        };

    public string VersionStamp { get; }

    /// <summary>Whether a save holds the scene it was made in beside the banks. Without it
    /// <see cref="NumberedGfxRecordSize"/> and <see cref="NumberedSoundEffects"/> are 0.</summary>
    public bool HoldsScene { get; }

    /// <summary>Whether <c>RT.DAT</c> stands beside <c>SAVE.DAT</c> with the messages the player has read. It says
    /// nothing for a build whose saves hold no scene, which has neither file.</summary>
    public bool KeepsReadText { get; private init; } = true;

    /// <summary>The size of a retained object's record, 0 for a build whose saves hold none.</summary>
    public int NumberedGfxRecordSize { get; }

    public int? FloatSectionsFromMinor { get; private init; }

    public int NumberedSoundEffects { get; private init; }

    /// <summary>The bits a pixel of a save's thumbnail and of the screenshot has. A banks-only build has no thumbnail,
    /// and this is its screenshot's.</summary>
    public int ThumbnailBitsPerPixel { get; private init; }

    /// <summary>
    /// Whether a numbered save of <paramref name="minorVersion"/> (SYS4INI SAVEVERSION modulo 100) holds its float
    /// globals and float pointers. Layout 3 always writes and restores the integers, the strings and the integer
    /// pointers, and never the string pointers. 4.24J steps over the floats and the float pointers too; 4.33G and
    /// 4.38D copy both when the minor version is above 0x13 (docs/sys4-format-notes.md, the six counts). A section
    /// native steps over holds what its buffer held, which it never clears, and a load leaves that bank zero.
    /// </summary>
    public bool KeepsFloatSections(int minorVersion)
        => FloatSectionsFromMinor is { } from && minorVersion >= from;

    /// <summary>The stamp as the header's little-endian dword (<see cref="NativeSaveIdentity.CompatibilityId"/>):
    /// "424J" is 0x4a343234.</summary>
    public uint CompatibilityId => BinaryPrimitives.ReadUInt32LittleEndian(Encoding.ASCII.GetBytes(VersionStamp));
}
