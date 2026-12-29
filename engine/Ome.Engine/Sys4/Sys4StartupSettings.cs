using System.Buffers.Binary;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using Ome.Engine.Persistence;

namespace Ome.Engine.Sys4;

/// <summary>
/// Ordered per-game key/value pairs stored after the base SYS4INI directory and its BGM track lists.
/// Unknown keys are retained so newer AGE profiles remain inspectable before they have consumers.
/// </summary>
public sealed class Sys4StartupSettings
{
    private readonly IReadOnlyList<KeyValuePair<string, string>> _pairs;
    private readonly IReadOnlyDictionary<string, string> _values;

    public static Sys4StartupSettings Empty { get; } = new([]);

    public IReadOnlyList<KeyValuePair<string, string>> Pairs => _pairs;
    public int Count => _pairs.Count;

    /// <summary>The file a profile of this game keeps the engine's settings in: its catalog's generation's
    /// (<see cref="SysGeneration.SettingsFile"/>), and SYS4's for settings that come from no catalog.</summary>
    public string SettingsFile { get; private init; } = Sys4RegIniStore.FileName;

    /// <summary>How that file holds its text, the generation's (<see cref="SysGeneration.Text"/>).</summary>
    public FileText SettingsText { get; private init; } = FileText.Cp932;

    /// <summary>The settings file beside the program, which native AGE reads: some discs bring one with the game's own
    /// volumes and message speed, and a profile without a file of its own starts from it. Null for settings that come
    /// from no install, and where the game keeps the file in the user's folder (USEAPPDATAFOLDER).</summary>
    public string? InstalledSettingsPath { get; private init; }

    private Sys4StartupSettings(IReadOnlyList<KeyValuePair<string, string>> pairs)
    {
        _pairs = new ReadOnlyCollection<KeyValuePair<string, string>>([.. pairs]);
        var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in pairs)
            values[pair.Key] = pair.Value;
        _values = new ReadOnlyDictionary<string, string>(values);
    }

    /// <summary>Settings from explicit ordered pairs (tests and tools; games read them from SYS4INI).</summary>
    public static Sys4StartupSettings FromPairs(IEnumerable<KeyValuePair<string, string>> pairs)
        => new(pairs.ToList());

    /// <summary>These settings as a catalog of <paramref name="generation"/> holds them.</summary>
    public Sys4StartupSettings Of(SysGeneration generation) => new(_pairs)
    {
        SettingsFile = generation.SettingsFile,
        SettingsText = generation.Text,
    };

    /// <summary>These settings as those of the install in <paramref name="gameRoot"/>.</summary>
    public Sys4StartupSettings InstalledIn(string gameRoot) => new(_pairs)
    {
        SettingsFile = SettingsFile,
        SettingsText = SettingsText,
        InstalledSettingsPath = Sys4PersistencePaths.InstalledSettings(this, gameRoot),
    };

    public bool TryGetValue(string key, out string value)
        => _values.TryGetValue(key, out value!);

    public string? GetValueOrDefault(string key)
        => _values.GetValueOrDefault(key);

    /// <summary>CLICKONUP: native AGE latches a mouse click, the trigger behind page advance, hotspot clicks, bound
    /// actions (right-click -> MENU) and movie/transition skips, on button release instead of press
    /// (g_dwClickOnUp@0x5c6030, input_latch_mouse_click@0x485e20). Missing or non-numeric means press, AGE's
    /// registered default. Polled button state, which menus read, follows the hardware either way.</summary>
    public bool ClickOnUp
        => int.TryParse(GetValueOrDefault("CLICKONUP")?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture,
               out int value) && value != 0;

    /// <summary>CANCELMESSKIPONCLICK (set:CancelMesSkipOnClick, registered default 0). Nonzero runs
    /// adv_interpreter_tick's press/release state machine: while ADV fast-forward is active, a completed action-4
    /// click cancels all-message Skip and the ReadTextSkip setting; value 2 then launches CALLBACK_SETTING.BIN.
    /// Missing or non-numeric means 0.</summary>
    public int CancelMessageSkipOnClick
        => int.TryParse(GetValueOrDefault("CANCELMESSKIPONCLICK")?.Trim(), NumberStyles.Integer,
               CultureInfo.InvariantCulture, out int value) ? value : 0;

    /// <summary>WHEELKEYUP (set:WheelKeyUp, registered default 3): the logical action a wheel-up raises while an ADV
    /// text wait polls (age_main_window_proc@0x486320 WM_MOUSEWHEEL under run-state 0x90100000). Both games use 8,
    /// which every scene binds to its History record with op 0x97. Missing or non-numeric means 3.</summary>
    public int WheelKeyUpAction => ReadInt("WHEELKEYUP", 3);

    /// <summary>HWHEELKEYUP (set:HWheelKeyUp, registered default -1; AGE 4.38D): the logical action a turn of the
    /// horizontal wheel to the right raises while an ADV text wait polls (age_main_window_proc@0x49f9a0,
    /// WM_MOUSEHWHEEL). A negative value raises none. 創刻のアテリアル's catalog has no such key.</summary>
    public int HWheelKeyUpAction => ReadInt("HWHEELKEYUP", -1);

    /// <summary>HWHEELKEYDOWN (set:HWheelKeyDown, registered default -1; AGE 4.38D): the action a turn to the left
    /// raises.</summary>
    public int HWheelKeyDownAction => ReadInt("HWHEELKEYDOWN", -1);

    /// <summary>SAVEWINPOS (set:SaveWinPos, registered default 0; AGE 4.38D) is 1: the game keeps where its window
    /// was left and opens it there again (docs/engine-re.md, "The kept window position"). Native's loader and writer
    /// test for 1; its window creation takes any nonzero value, which with neither of the other two opens the window
    /// at the settings' registered 0, 0, and the port reads such a value as 0. 創刻のアテリアル's catalog sets 1.</summary>
    public bool SaveWindowPosition => ReadInt("SAVEWINPOS", 0) == 1;

    /// <summary>ANTIFONTVERSION (set:AntiFontVersion, registered default 1): how the SYS3 builds that copy their text to
    /// the screen treat what stands behind it (docs/engine-re.md, "Text in 3.09H"). 戦女神2's catalog sets 2, and
    /// 幻燐の姫将軍2's, 空帝戦騎's and 冥色の隷姫's set 3. The SYS4 catalogs set 3, and no SYS4 build's drawing by objects was seen to read it.</summary>
    public int AntiFontVersion => ReadInt("ANTIFONTVERSION", 1);

    /// <summary>CONTROLDISIBLECURSOR (set:ControlDisibleCursor, native's spelling, registered default 0) is not 0: the
    /// wait indicator stays while a callback of the text wait runs. Of the builds that copy it to the screen
    /// (docs/engine-re.md, "Text in 3.30D") 冥色の隷姫's catalog is the first to set it. The SYS4 catalogs set 1, and
    /// their indicators are objects that a callback leaves alone.</summary>
    public bool KeepsIndicatorForCallbacks => ReadInt("CONTROLDISIBLECURSOR", 0) != 0;

    /// <summary>NOSETMUSIC (set:NoSetMusic, registered default 0). Nonzero gives AGERC's 設定 dialog the ｻｳﾝﾄﾞ page
    /// without sound:Music's radio buttons (dialog 102 instead of 101); Himegari's 3 also starts sound:Music at 2
    /// (<see cref="Persistence.Sys4RegIniStore.ForPath"/>). Missing or non-numeric means 0.</summary>
    public int NoSetMusic => ReadInt("NOSETMUSIC", 0);

    /// <summary>WHEELKEYDOWN (set:WheelKeyDown, registered default 1): the logical action a wheel-down raises in the
    /// same mode. Both games use 9, which no script binds. Missing or non-numeric means 1.</summary>
    public int WheelKeyDownAction => ReadInt("WHEELKEYDOWN", 1);

    /// <summary>REDRAWTEXTONKEY (set:ReDrawTextOnKey, registered default 1) is 1: actions 3 and 1 at a text wait page
    /// through the messages shown before (docs/engine-re.md, "The text view of 3.37C"). Every SYS4 catalog sets
    /// 0.</summary>
    public bool RedrawTextOnKey => ReadInt("REDRAWTEXTONKEY", 1) == 1;

    /// <summary>COEXISTMESSKIP (set:CoexistMesSkip, registered default 0). Nonzero lets the native menu's Skip and
    /// Auto toggles stay on together (adv_toggle_skip_mode@0x406c20, adv_toggle_auto_mode@0x406b70); with zero,
    /// enabling one clears the other. Both shipped games set 1. Missing or non-numeric means 0.</summary>
    public bool CoexistMessageSkip => ReadInt("COEXISTMESSKIP", 0) != 0;

    /// <summary>DRAWMODE (set:DrawMode, registered default 0). Both shipped games set 1, under which ADV text draws
    /// into each layout's blank surface (slot layout + 0x14) that sprites then publish. SYS4433's ruby placement also
    /// reads it (<see cref="Text.RubyLayoutRules"/>). Missing or non-numeric means 0.</summary>
    public int DrawMode => ReadInt("DRAWMODE", 0);

    /// <summary>CREATEOBJECT (set:CreateObject, registered default 1): the renderer backends AGE creates, bit n for
    /// DrawMode n. Both shipped games set 2, the object backend their DrawMode 1 draws with. Startup replaces a mask
    /// that lacks DrawMode's bit with 3 (sys4_read_startup_settings@0x415a20). Missing or non-numeric means 1.</summary>
    public int CreateObject
    {
        get
        {
            int value = ReadInt("CREATEOBJECT", 1);
            int drawModeBit = 1 << (DrawMode & 31);
            return (value & drawModeBit) == drawModeBit ? value : 3;
        }
    }

    /// <summary>DEPENDMOVIESOUND (set:DependMovieSound, registered default 1): the mixer category a movie without a
    /// route flag follows (<see cref="Model.MovieSoundRoute"/>). Himegari sets 1 (music), Kamidori 2 (SFX). Missing or
    /// non-numeric means 1.</summary>
    public int DependMovieSound => ReadInt("DEPENDMOVIESOUND", 1);

    /// <summary>AUTOFREETEX (set:AutoFreeTex, registered default 0): under CreateObject bit 1, bit 1 releases every
    /// surface before a numbered load and bit 0 at op 0x9 (the VM's <c>VmOptions</c>). Kamidori sets 3; Himegari has
    /// none. Missing or non-numeric means 0.</summary>
    public int AutoFreeTex => ReadInt("AUTOFREETEX", 0);

    /// <summary>TRANSFERMUSICVOLUME (set:TransferMusicVolume, registered default 0; AGE 4.43B, whose SYS4INI reader
    /// 0x4847e0 stores it through atoi): where a BGM fade starts while another runs, 1 starts it from the level mixed so
    /// far and 2 from the old target (<c>Audio.FadeBgm</c>). 魔導巧殻 sets 1. Missing or non-numeric means 0.</summary>
    public int TransferMusicVolume => ReadInt("TRANSFERMUSICVOLUME", 0);

    /// <summary>KEEPMUSICVOLUME (set:KeepMusicVolume, registered default 0): with 1, op 0xbf plays its track at the level
    /// under a voice while a voice has the music down (<c>Audio.PlayBgm</c>). みんな大好き子づくりばんちょう sets 1.</summary>
    public bool KeepMusicVolume => ReadInt("KEEPMUSICVOLUME", 0) == 1;

    /// <summary>FONTLINESPACE (set:FontLineSpacePer, registered default 0 by 0x4a95c6; AGE 4.82J, whose SYS4INI reader
    /// stores it through atoi at 0x4abe0e): where op 0x387's uniform line spacing puts the baseline, that percent of the
    /// line's height, or 80% when it is 0 (d2d_create_text_format@0x4bda70). 天冥のコンキスタ sets 80. Missing or
    /// non-numeric means 0.</summary>
    public int FontLineSpacePer => ReadInt("FONTLINESPACE", 0);

    /// <summary>BLANKEXTENTMODE (set:BlankExtentMode; SYS4433). With 1, a blank in aspect-mode text (a space or 0x8140)
    /// advances by its own extent in the reference ＭＳ ゴシック (text_measure_blank_extent@0x404da0) rather than by the
    /// reference cell, halved for one byte (<see cref="Text.ImmediateSurfaceTextRenderer"/>). Kamidori sets 1. Missing
    /// or non-numeric means 0.</summary>
    public int BlankExtentMode => ReadInt("BLANKEXTENTMODE", 0);

    /// <summary>USEPROPORTIONALFONT (set:UseProportionalFont, registered default 0; SYS4433). Zero removes IPA
    /// Pゴシック, IPA P明朝 and every family that is not FIXED_PITCH from the installed-font list that ops
    /// 0x2dc-0x2de read (<see cref="Text.FontFamilyCatalog"/>). Kamidori sets 1. Missing or non-numeric means 0.</summary>
    public bool UseProportionalFont => ReadInt("USEPROPORTIONALFONT", 0) != 0;

    /// <summary>VALIDFONTCHECKER (SYS4433), one character per pair; the key repeats, and each pair adds to the list in
    /// file order. A family that lacks any of these characters leaves the installed-font list
    /// (<see cref="Text.FontFamilyCatalog"/>). Kamidori lists 悪, ｱ and 洒.</summary>
    public IReadOnlyList<string> ValidFontCheckers
        => _pairs.Where(pair => string.Equals(pair.Key, "VALIDFONTCHECKER", StringComparison.OrdinalIgnoreCase))
                 .Select(pair => pair.Value).ToArray();

    /// <summary>RUBYSHIFTMODE (message:RubyShiftMode, registered default 0; SYS4433). Nonzero drops the furigana's
    /// one-pixel drop and its mode-3 raise by the effect offset, in live text and History
    /// (<see cref="Text.RubyLayoutRules"/>). Kamidori sets 1. Missing or non-numeric means 0.</summary>
    public int RubyShiftMode => ReadInt("RUBYSHIFTMODE", 0);

    /// <summary>JUSTIFYCHAR (AGE 4.38D), one character per pair; the key repeats, and each pair adds to the list in
    /// file order. A horizontal ADV layout keeps a listed character on the line it overflows
    /// (<see cref="Text.LineEndRule.CatalogList"/>). 創刻のアテリアル lists 、 。 」 and ）.</summary>
    public IReadOnlyList<string> JustifyCharacters
        => _pairs.Where(pair => string.Equals(pair.Key, "JUSTIFYCHAR", StringComparison.OrdinalIgnoreCase))
                 .Select(pair => pair.Value).ToArray();

    /// <summary>VOLUMELIMITSE, VOLUMELIMITBGM and VOLUMELIMITVOICE (set:VolumeLimitSe, set:VolumeLimitBgm and
    /// set:VolumeLimitVoice, registered 100 each; AGE 4.85Q, whose SYS4INI reader 0x4be150 stores them through atoi):
    /// the percent of its level each kind's source voice plays at (<see cref="Model.AudioVolumeLimits"/>), which the
    /// build applies under its audio rule <c>VolumeLimits</c>. 天結いラビリンスマイスター sets 70, 80 and 100. Missing or
    /// non-numeric means 100.</summary>
    public Model.AudioVolumeLimits VolumeLimits
        => new(ReadInt("VOLUMELIMITSE", 100), ReadInt("VOLUMELIMITBGM", 100), ReadInt("VOLUMELIMITVOICE", 100));

    private int ReadInt(string key, int fallback)
        => int.TryParse(GetValueOrDefault(key)?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture,
               out int value) ? value : fallback;

    /// <summary>The catalog's trailer: the BGM track lists, the settings pairs and, since AGE 4.38D, the font list
    /// (docs/sys4-format-notes.md, "SYS4INI trailer"). Anything after the last block the reader knows is refused, so
    /// no game runs past bytes nobody has reversed.</summary>
    internal static Sys4StartupSettings ParseTrailer(
        byte[] blob, ref int offset, string source, FileText text, out IReadOnlyList<Sys4CatalogFont> fonts,
        out IReadOnlyList<int> bgmTracks)
    {
        Sys4StartupSettings settings = ReadSettings(blob, ref offset, source, text, out bgmTracks);
        fonts = offset == blob.Length ? [] : ReadFonts(blob, ref offset, source, text);
        if (offset != blob.Length)
            throw new InvalidDataException($"{source}: the catalog trailer has {blob.Length - offset} trailing bytes");
        return settings;
    }

    /// <summary>
    /// As <see cref="ParseTrailer"/>, for a first look at an install the engine has no profile for
    /// (<see cref="InstallIntake"/>): bytes the reader does not know come back in <paramref name="unread"/> instead of
    /// being refused, with the reason in <paramref name="problem"/>. Settings that do not parse leave all of the
    /// trailer unread; a font list that does not parse leaves itself and what follows it. A game is never run from
    /// this reading.
    /// </summary>
    internal static Sys4StartupSettings ParseTrailerLeniently(
        byte[] blob, ref int offset, string source, FileText text, out IReadOnlyList<Sys4CatalogFont> fonts,
        out IReadOnlyList<int> bgmTracks, out byte[] unread, out string? problem)
    {
        int start = offset;
        fonts = [];
        bgmTracks = [];
        Sys4StartupSettings settings;
        try
        {
            settings = ReadSettings(blob, ref offset, source, text, out bgmTracks);
        }
        catch (InvalidDataException error)
        {
            unread = blob.AsSpan(start).ToArray();
            problem = error.Message;
            offset = blob.Length;
            return Empty;
        }

        int afterSettings = offset;
        problem = null;
        if (offset != blob.Length)
        {
            try
            {
                fonts = ReadFonts(blob, ref offset, source, text);
                if (offset != blob.Length) problem = $"{blob.Length - offset} bytes follow the font list";
            }
            catch (InvalidDataException error)
            {
                fonts = [];
                offset = afterSettings;
                problem = $"{blob.Length - offset} bytes follow the settings pairs and are no font list ({error.Message})";
            }
        }
        unread = blob.AsSpan(offset).ToArray();
        offset = blob.Length;
        return settings;
    }

    /// <summary>Reads the BGM track lists and the settings pairs, and leaves <paramref name="offset"/> after them. A
    /// catalog may end before either (an append catalog's has neither).</summary>
    private static Sys4StartupSettings ReadSettings(byte[] blob, ref int offset, string source, FileText text,
                                                    out IReadOnlyList<int> bgmTracks)
    {
        bgmTracks = [];
        if (offset == blob.Length) return Empty;

        uint trackListBytes = ReadU32(blob, ref offset, source, "BGM track lists length");
        if (trackListBytes > blob.Length - offset)
            throw new InvalidDataException(
                $"{source}: BGM track lists length {trackListBytes} exceeds {blob.Length - offset} remaining bytes");
        int listsEnd = offset + checked((int)trackListBytes);
        bgmTracks = ReadBgmTrackLists(blob, offset, listsEnd, source);
        offset = listsEnd;
        if (offset == blob.Length) return Empty;

        // In characters, where the font list's length below is in bytes.
        uint characters = ReadU32(blob, ref offset, source, "settings string length");
        if (characters == 0) return Empty;
        if (offset > blob.Length - 4)
            throw new InvalidDataException($"{source}: settings pair count is truncated");
        long stringBytes = (long)characters * text.CharacterSize;
        if (stringBytes > blob.Length - offset - 4)
            throw new InvalidDataException(
                $"{source}: settings string length {characters} exceeds the remaining block");

        uint pairCount = ReadU32(blob, ref offset, source, "settings pair count");
        if (pairCount > characters / 2)
            throw new InvalidDataException(
                $"{source}: settings pair count {pairCount} cannot fit in {characters} characters");

        int end = checked(offset + (int)stringBytes);
        var pairs = new List<KeyValuePair<string, string>>(checked((int)pairCount));
        for (int i = 0; i < pairCount; i++)
        {
            string key = ReadCString(blob, ref offset, end, source, text, $"settings key {i}");
            string value = ReadCString(blob, ref offset, end, source, text, $"settings value {i}");
            pairs.Add(new KeyValuePair<string, string>(key, value));
        }
        if (offset != end)
            throw new InvalidDataException(
                $"{source}: settings pair count consumed {offset} bytes through the blob, expected {end}");
        return new Sys4StartupSettings(pairs);
    }

    /// <summary>
    /// The block engine_load_sys4ini_catalog (AGE 4.72 0x443ed0) reads after the directory: two lists, each a count
    /// and that many packed resource ids, which it gives the two music routes (<c>ctx+0xb7678</c> and
    /// <c>ctx+0xb767c</c>). Native reads them when the length is above 0 and reads nothing by it; in every game the
    /// two lists fill it. The first list is empty in every game, and its route is not known, so a catalog whose first
    /// list holds an id is refused; the second is the BGM files by track (<see cref="Sys4AssetCatalog.BgmTrackFiles"/>).
    /// </summary>
    private static IReadOnlyList<int> ReadBgmTrackLists(byte[] blob, int offset, int end, string source)
    {
        if (offset == end) return [];
        int start = offset;
        int first = ReadListCount(blob, ref offset, end, source, "first");
        if (first != 0)
            throw new InvalidDataException($"{source}: the first BGM track list holds {first} ids; no game's does");
        int count = ReadListCount(blob, ref offset, end, source, "second");
        var tracks = new int[count];
        for (int i = 0; i < count; i++)
            tracks[i] = unchecked((int)ReadU32(blob, ref offset, source, $"BGM track {i + 2}"));
        if (offset != end)
            throw new InvalidDataException(
                $"{source}: the BGM track lists end {end - offset} bytes before their {end - start}-byte block does");
        return tracks;
    }

    private static int ReadListCount(byte[] blob, ref int offset, int end, string source, string which)
    {
        if (end - offset < 4)
            throw new InvalidDataException($"{source}: the {which} BGM track list's count is truncated");
        uint count = ReadU32(blob, ref offset, source, $"{which} BGM track list count");
        if (count > (end - offset) / 4)
            throw new InvalidDataException(
                $"{source}: the {which} BGM track list's {count} ids exceed its {end - offset} remaining bytes");
        return (int)count;
    }

    /// <summary>
    /// Reads the font list that follows the settings pairs since AGE 4.38D (engine_load_sys4ini_catalog@0x414290 of
    /// 創刻のアテリアル's build): a byte count, then records of a catalog file id and a NUL-terminated face name until
    /// that many bytes are read. A count below 1 means no fonts, as native reads it.
    /// </summary>
    private static IReadOnlyList<Sys4CatalogFont> ReadFonts(byte[] blob, ref int offset, string source, FileText text)
    {
        int listBytes = unchecked((int)ReadU32(blob, ref offset, source, "font list length"));
        if (listBytes < 1) return [];
        if (listBytes > blob.Length - offset)
            throw new InvalidDataException(
                $"{source}: font list length {listBytes} exceeds {blob.Length - offset} remaining bytes");

        int end = offset + listBytes;
        var fonts = new List<Sys4CatalogFont>();
        while (offset < end)
        {
            if (offset > end - 4)
                throw new InvalidDataException($"{source}: font record {fonts.Count} is truncated");
            int fileId = unchecked((int)ReadU32(blob, ref offset, source, $"font {fonts.Count} file id"));
            string faceName = ReadCString(blob, ref offset, end, source, text, $"font {fonts.Count} face name");
            fonts.Add(new Sys4CatalogFont(fileId, faceName));
        }
        return fonts;
    }

    private static uint ReadU32(byte[] blob, ref int offset, string source, string field)
    {
        if (offset > blob.Length - 4)
            throw new InvalidDataException($"{source}: {field} is truncated");
        uint value = BinaryPrimitives.ReadUInt32LittleEndian(blob.AsSpan(offset, 4));
        offset += 4;
        return value;
    }

    private static string ReadCString(
        byte[] blob, ref int offset, int end, string source, FileText text, string field)
    {
        if (offset >= end)
            throw new InvalidDataException($"{source}: {field} is missing");
        int zero = text.IndexOfNul(blob.AsSpan(offset, end - offset));
        if (zero < 0)
            throw new InvalidDataException($"{source}: {field} is not NUL-terminated");
        string value = text.ReadField(blob.AsSpan(offset, zero));
        offset += zero + text.CharacterSize;
        return value;
    }
}

/// <summary>A font file a game ships in its catalog and the face it provides: one record of the trailer's font list
/// (AGE 4.38D). <see cref="FileId"/> is the catalog's raw index of the font file.</summary>
public sealed record Sys4CatalogFont(int FileId, string FaceName);

/// <summary>The validated per-game logical canvas selected before presentation allocation.</summary>
public readonly record struct Sys4LogicalCanvas(int Width, int Height)
{
    public const int DefaultWidth = 640;
    public const int DefaultHeight = 480;
    public const int MaximumDimension = 16_384;
    public const int MaximumPixels = 67_108_864;

    public int PixelCount => checked(Width * Height);
    public int RgbaByteCount => checked(PixelCount * 4);

    /// <param name="headerWidth">The default screen of the catalog's header, which the settings override; 0 when there is
    /// none.</param>
    public static Sys4LogicalCanvas FromSettings(Sys4StartupSettings settings, int headerWidth = 0, int headerHeight = 0)
    {
        ArgumentNullException.ThrowIfNull(settings);
        int width = ReadDimension(settings, "SCREENX", headerWidth > 0 ? headerWidth : DefaultWidth);
        int height = ReadDimension(settings, "SCREENY", headerHeight > 0 ? headerHeight : DefaultHeight);
        if (width > MaximumDimension || height > MaximumDimension)
            throw new InvalidDataException(
                $"SYS4 logical canvas {width}x{height} exceeds maximum dimension {MaximumDimension}");
        long pixels = (long)width * height;
        if (pixels > MaximumPixels)
            throw new InvalidDataException(
                $"SYS4 logical canvas {width}x{height} exceeds maximum pixel count {MaximumPixels}");
        return new Sys4LogicalCanvas(width, height);
    }

    private static int ReadDimension(
        Sys4StartupSettings settings, string key, int fallback)
    {
        string? raw = settings.GetValueOrDefault(key);
        return int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out int value)
               && value > 0
            ? value
            : fallback;
    }
}
