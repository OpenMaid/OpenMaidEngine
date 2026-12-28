using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Persistence;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using static Sys3TextPlayer;
using Player = Sys3TextPlayer;

/// <summary>
/// Where AGE 3.30D, a build of 2005, goes its own way or its predecessors' rather than 3.37C's (docs/engine-re.md, "AGE
/// 3.30D"): the wrap, the records, the wait indicator that its catalog lets stay through a callback, the pages Auto turns,
/// and the settings file's keys.
/// </summary>
public class Age330DRulesTests
{
    private const int Exit = 0x2, Return = 0x5, Create = 0xd, Fill = 0x20, Show = 0x6e, EndLine = 0x6f, Define = 0x70,
                      Reset = 0x71, Wait = 0x72, Indicator = 0x73, Delay = 0x74, Size = 0x75, Colour = 0x76, Mode = 0x78,
                      ResetCursor = 0x79, Hotspot = 0x90, ArmHotspots = 0x94, ShowRuby = 0x196, RubySize = 0x197;
    private const int Red = 0xff0000, Blue = 0x0000ff, White = 0xffffff, Window = 0x304050;
    private const int Width = 40, Height = 30;

    // The catalog's table: the game's scripts have no op 0x74, which the tests stop the reveal with.
    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson);
    private static readonly EngineBuild Build = EngineBuilds.Age330D with { AbiId = Table.AbiId };

    private static Operand I(long value) => new(0, value);
    private static (int, Operand[]) Op(int op, params long[] values) => (op, values.Select(I).ToArray());
    private static (int, Operand[]) Text(int text) => (Show, [I(Layout), new Operand(2, text)]);

    private static readonly (int, Operand[])[] Opening =
    [
        Op(Fill, 0, 0, 0, Width, Height, Ground), Op(Size, 4), Op(Mode, 0), Op(Delay, 0), Op(Colour, Red),
        Op(Define, Layout, 30, 22, LayoutX, LayoutY), Op(Fill, LayoutSurface, 0, 0, 30, 22, Window),
        Op(ResetCursor, Layout, 0, 0), Op(Reset, Layout),
    ];

    private static Player Play(Player player, string[] texts, params (int, Operand[])[] ops)
        => Play(Build, player, texts, ops);

    private static Player Play(EngineBuild build, Player player, string[] texts, params (int, Operand[])[] ops)
        => player.Play(build, Table, Width, Height, [.. Opening, .. ops, (Exit, [])], texts);

    // ---- text ----

    [Fact]
    public void ALineBreakLeavesNoRecordAndARubyHasNoEffect()
    {
        Player played = Play(new Player(), ["あ", "い", "う"], Op(RubySize, 2), Op(Mode, 1),
                             (ShowRuby, [I(Layout), new Operand(2, 0), new Operand(2, 2)]), Op(EndLine, Layout), Text(1));
        // 3.09H, which also leaves the break out, gives the ruby its text's mode.
        Assert.Equal([("あ", 1), ("う", 0), ("い", 1)],
                     played.Vm.TextHistory.Records.Select(record => (record.Text, record.Style.RenderMode)));
    }

    [Theory]
    [InlineData("あいうえおかきく", 7)]     // seven cells of 4 pixels in 30, and the eighth wraps
    [InlineData("abcdefghijklmnopqrstu", 21)]
    public void ASingleByteCharacterNeverWraps(string text, int inTheFirstRow)
        => Assert.Equal(inTheFirstRow, Play(new Player(), [text], Text(0)).Vm.TextHistory.Records[0].Text.Length);

    // ---- the wait indicator while a callback runs ----

    /// <summary>What a callback of the wait finds in the indicator's place, and whether the indicator goes on at its next
    /// picture's time or starts over.</summary>
    [Theory]
    [InlineData("3.30D", false, false, Ground, Ground)] // taken off, and a period passes before the first picture is back
    [InlineData("3.30D", true, false, Red, Blue)]       // it stays, and goes on with its second picture
    [InlineData("3.30D", false, true, Ground, Ground)]
    [InlineData("3.30D", true, true, Red, Blue)]
    [InlineData("3.32I", true, false, Red, Blue)]
    [InlineData("3.32I", true, true, Ground, Ground)]   // a click takes it off whatever the catalog says
    [InlineData("3.35E", true, true, Ground, Ground)]
    public void TheCatalogLetsTheIndicatorStayThroughACallback(string build, bool keeps, bool click, int atTheCallback,
                                                               int afterIt)
    {
        int seen = 0, after = 0;
        (int, Operand[])[] page =
        [
            Op(Create, 12, 4, 2, 0), Op(Fill, 12, 0, 0, 2, 2, Red), Op(Fill, 12, 2, 0, 2, 2, Blue),
            Op(Indicator, Layout, 3, 2, 12, 0, 0, 2, 2, 2, 16),
            Op(Hotspot, 20, 20, 5, 5, 0, 0, 0), Op(ArmHotspots), Op(Wait, Layout), (Exit, []),
        ];
        int callback = Opening.Concat(page).Sum(op => 1 + 2 * op.Item2.Length);
        page[4] = Op(Hotspot, 20, 20, 5, 5, click ? -1 : callback, -1, click ? callback : -1);
        Play(EngineBuilds.Find(build)! with { AbiId = Table.AbiId }, new Player
        {
            KeepsIndicatorForCallbacks = keeps,
            AtWait = (player, service) =>
            {
                int Mark() => player.Screen(LayoutX + 3, LayoutY + 2);
                player.Turn(17);
                Assert.Equal(Red, Mark());
                player.Turn(8);
                player.Vm.UpdatePointer(21, 21);
                Assert.Equal(click, click && player.Vm.TryActivatePointer(21, 21));
                while (service()) { }
                seen = Mark();
                player.Text.RestoreWaitIndicator(true);
                player.Turn(9);
                after = Mark();
            },
        }, [], [.. page, (Return, [])]);
        Assert.Equal((atTheCallback, afterIt), (seen, after));
    }

    /// <summary>In the text view the indicator holds still, and a control's callback takes it off, whatever the catalog says
    /// (adv_text_view_service_tick, 3.32A's 0x409360): it does not turn while the callback sleeps, as 魔法が世界を救います！'s
    /// arrows do. The wait that the view returns to has it on again.</summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ACallbackOfTheTextViewTakesTheIndicatorOff(bool keeps)
    {
        const int Step = 0x84, Sleep = 0xc8, Click = 1 << 4;
        var seen = new List<int>();
        int Mark(Player player) => player.Screen(LayoutX + 3, LayoutY + 2);
        (int, Operand[])[] Page(int older) =>
        [
            Op(Create, 12, 4, 2, 0), Op(Fill, 12, 0, 0, 2, 2, Red), Op(Fill, 12, 2, 0, 2, 2, Blue),
            Op(Indicator, Layout, 3, 2, 12, 0, 0, 2, 2, 2, 16), Text(0), Op(Wait, Layout), Op(Reset, Layout), Text(1),
            Op(Hotspot, 20, 20, 5, 5, -1, -1, older), Op(ArmHotspots), Op(Wait, Layout), (Exit, []),
        ];
        int callback = Opening.Concat(Page(0)).Sum(op => 1 + 2 * op.Item2.Length);
        var played = new Player
        {
            KeepsIndicatorForCallbacks = keeps,
            AtSleep = (player, duration) =>
            {
                for (int turn = 0; turn < 5; turn++) player.Turn((int)duration / 5);
                seen.Add(Mark(player));
            },
            AtWait = (player, service) =>
            {
                if (player.Waits != 2) return;
                player.Turn(17);
                Assert.Equal(Red, Mark(player));
                player.Vm.UpdatePointer(21, 21);
                Assert.True(player.Vm.TryActivatePointer(21, 21));
                while (service()) { }
                player.Text.RestoreWaitIndicator(true);
                player.Turn(17);
                Assert.NotEqual(Ground, Mark(player));
            },
        };
        played.InTextView.Enqueue(player => player.Vm.HoldTriggers(Click));     // the control under the pointer again
        played.InTextView.Enqueue(player =>
        {
            player.Turn(17);        // the view holds it still
            seen.Add(Mark(player));
            player.Vm.UpdatePointer(1, 1);
            player.Vm.HoldTriggers(Click);
        });
        Play(played, ["", ""], [.. Page(callback), Op(Step, -1), Op(Sleep, 100), (Return, [])]);
        Assert.Empty(played.InTextView);
        // The inner callback, the view after it, and the outer callback, which goes on once the view is over.
        Assert.Equal([Ground, Ground, keeps ? Blue : Ground], seen);
    }

    [Theory]
    [InlineData(null, false)]       // native's registered default
    [InlineData("0", false)]
    [InlineData("1", true)]
    public void TheIndicatorsSettingIsTheCatalogs(string? value, bool keeps)
    {
        KeyValuePair<string, string>[] settings = value == null ? [] : [new("CONTROLDISIBLECURSOR", value)];
        Assert.Equal(keeps, Sys4StartupSettings.FromPairs(settings).KeepsIndicatorForCallbacks);
    }

    // ---- Auto ----

    private sealed class AutoTurns(bool auto) : RecordingWaits, IInputAndWaits
    {
        bool IInputAndWaits.AutoEndedWait => auto;
    }

    /// <summary>adv_input_service_poll (0x409580; 3.21F's 0x40ab20) marks a page as read where a click ends its wait, and
    /// 3.37C's (0x408f70) where Auto does too.</summary>
    [Theory]
    [InlineData("3.37C", true, true)]
    [InlineData("3.21F", true, false)]
    [InlineData("3.30D", true, false)]
    [InlineData("3.30D", false, true)]
    public void APageThatAutoTurnsIsNotMarkedAsRead(string build, bool auto, bool marked)
    {
        Script script = ScriptAssembler.Assemble(Table, "AUTO",
            [Op(Reset, Layout), Text(0), Op(Wait, Layout), Op(Reset, Layout), (Exit, [])], ["あ"]);
        var profile = new SharedProfile();
        var vm = new VirtualMachine(script, Table, new AutoTurns(auto), saves: new SavesAndSettings(profile: profile),
                                    build: EngineBuilds.Find(build)! with { AbiId = Table.AbiId });
        vm.Run();
        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal(marked, profile.ReadText.IsMessageRead(script.PackedId, 0));
    }

    // ---- the rules taken over ----

    [Fact]
    public void InputAndSkipAreTheBuildsBeforeIt()
    {
        EngineRules rules = EngineBuilds.Age330D.Rules;
        Assert.Equal(EngineBuilds.Age309H.Rules.Input, rules.Input);
        Assert.Equal(EngineBuilds.Age321F.Rules.Auto, rules.Auto);
        Assert.Equal(EngineBuilds.Age309H.Rules.Gfx.Pictures! with { MoviesByName = false }, rules.Gfx.Pictures);
        Assert.Equal(EngineBuilds.Age321F.Rules.Shell, rules.Shell);   // its AGERC.DLL's commands are 3.21F's
    }

    [Fact]
    public void TheSettingsFileHasTheKeysThatNativeWrites()
    {
        // As the SYS3REG.INI of the install has them, which native 3.30D wrote.
        Assert.Equal(
            "display: UseDirectDrawEmuration UseWideSurface ScreenMode FullScreenBit; "
            + "sound: Sound Music SE Voice UseDirectSound UseDirectSoundEmuration DirectSoundCooperativeLevel "
            + "Volume0 Volume1 Volume2 Volume3 MusicFadeOnVoicePlaying MusicFadeOnVoicePlayingVolume; "
            + "message: Font RMouseEvent MessageSpeed MesWinAlpha UseAntiFont AutoMessageTime0 AutoMessageTime1 ReadTextSkip; "
            + "system: SaveBMPPath UseMMX EffectSkipOnClick OutErrorLog",
            string.Join("; ", EngineBuilds.Age330D.Rules.Settings.BoundKeys.GroupBy(key => key.Section)
                .Select(section => $"{section.Key}: {string.Join(" ", section.Select(key => key.Key))}")));
        SaveRules saves = EngineBuilds.Age330D.Rules.Saves;
        Assert.Equal(("330D", true), (saves.VersionStamp, saves.KeepsReadText));
    }
}
