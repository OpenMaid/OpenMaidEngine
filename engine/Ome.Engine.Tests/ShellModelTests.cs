using System.Text.RegularExpressions;
using Ome.Engine.Frontend.Shell;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Ome.Engine.Natives;
using Ome.Engine.Devices;

/// <summary>
/// The engine shell's model (docs/superpowers/specs/2026-11-09-engine-shell-design.md, §4.2-§6): the command table,
/// menu 110's tree with AGERC's <c>Menu_*</c> pruning (agerc_prune_menu_by_settings@0x10002ca0) and refresh rules
/// (agerc_refresh_system_menu_state@0x10002e10), op 0x142's gate, the options and their apply order, the string tables
/// and the 終了 dialog's texts. Everything runs on synthetic SYS4INI keys; only the last two tests read the installed
/// games' SYS4INI.BIN.
/// </summary>
public class ShellModelTests
{
    private static readonly ShellStrings Ja = ShellStrings.Japanese;

    private static Func<string, int> Settings(params (string Key, string Value)[] pairs)
    {
        Sys4StartupSettings settings = Sys4StartupSettings.FromPairs(
            pairs.Select(p => new KeyValuePair<string, string>(p.Key, p.Value)));
        return key => ShellMenu.Setting(settings, key);
    }

    /// <summary>Both shipped games' Menu_* keys: every key 0 except Menu_Message.</summary>
    private static readonly (string, string)[] ShippedMenuKeys =
    [
        ("MENU_SAVE", "0"), ("MENU_RCLICK", "0"), ("MENU_USEANTIFONT", "0"), ("MENU_MESWINA", "0"),
        ("MENU_MESSPEED", "0"), ("MENU_SOUNDONOFF", "0"), ("MENU_MESSAGE", "1"),
    ];

    private static string[] Labels(IEnumerable<MenuItem> items)
        => items.Select(i => i.Kind == MenuItemKind.Separator ? "-" : i.Text).ToArray();

    private static readonly VmMenuState TextWaitWithHandler = new(
        MessageSkip: false, AutoMessage: false, ReadTextSkip: false, HiddenWindow: false, TextWait: true,
        YieldHandler: true, SystemMenuEnabled: true);

    // ---- the tree ----

    [Fact]
    public void TheTreeIsMenu110WithAgercsText()
    {
        // As Himegari's AGERC.DLL holds menu 110 (RT_MENU dump, 2026-11-09).
        List<MenuItem> bar = ShellMenu.Build(Ja);

        Assert.Equal(["ｹﾞｰﾑ(&G)", "画像の保存(&C)", "ﾒｯｾｰｼﾞ(&M)", "設定(&O)", "ﾍﾙﾌﾟ(&H)"], Labels(bar));
        Assert.Equal([false, false, false, false, true], bar.Select(i => i.RightJustified));
        Assert.Equal(["ｾｰﾌﾞ(&S)...", "ﾛｰﾄﾞ(&L)...", "-", "終了(&X)\tESC"], Labels(bar[0].Children));
        Assert.Equal(["表示画面を保存(&S)", "画像の保存場所(&P)..."], Labels(bar[1].Children));
        Assert.Equal(["ﾒｯｾｰｼﾞｽｷｯﾌﾟ(&S)", "既読ﾒｯｾｰｼﾞ ｽｷｯﾌﾟ(&R)", "ﾒｯｾｰｼﾞｳｲﾝﾄﾞｳを消す(&H)", "ｵｰﾄﾒｯｾｰｼﾞ(&A)", "-",
                      "ﾒｯｾｰｼﾞの設定(&M)..."], Labels(bar[2].Children));
        Assert.Equal(["画面表示(&W)", "ﾏｳｽの右ｸﾘｯｸ時の動作(&M)", "文字表示(&A)", "ﾒｯｾｰｼﾞｽﾋﾟｰﾄﾞ(&T)", "ﾒｯｾｰｼﾞｳｲﾝﾄﾞｳの透過(&A)",
                      "-", "BGMの設定(&B)", "SEの設定(&E)", "ｻｳﾝﾄﾞ設定(&S)...", "その他の設定(&X)..."],
                     Labels(bar[3].Children));
        List<MenuItem> settings = bar[3].Children;
        Assert.Equal(["ﾌﾙｽｸﾘｰﾝ(&F)", "ｳｲﾝﾄﾞｳ(&W)"], Labels(settings[0].Children));
        Assert.Equal(["ﾒｯｾｰｼﾞｳｲﾝﾄﾞｳの消去(&H)", "ﾒｯｾｰｼﾞｽｷｯﾌﾟ(&S)", "ﾒﾆｭｰの表示(&M)"], Labels(settings[1].Children));
        Assert.Equal(["ｱﾝﾁｴｲﾘｱｽを使用する(&U)", "ｱﾝﾁｴｲﾘｱｽを使用しない(&N)"], Labels(settings[2].Children));
        Assert.Equal(["ﾉｰｳｴｲﾄ(&W)", "速い(&F)", "普通(&N)", "遅い(&S)"], Labels(settings[3].Children));
        Assert.Equal(["なし(&N)", "&25%", "&50%", "&75%"], Labels(settings[4].Children));
        Assert.Equal(["&ON", "&OFF"], Labels(settings[6].Children));
        Assert.Equal(["&ON", "&OFF"], Labels(settings[7].Children));
        Assert.Equal(["このｺﾝﾋﾟｭｰﾀの動作環境(&S)...", "-", "ﾊﾞｰｼﾞｮﾝ情報(&V)..."], Labels(bar[4].Children));

        // Menu 110's command ids, depth first.
        static IEnumerable<int> Ids(IEnumerable<MenuItem> items) => items.SelectMany(i =>
            i.Kind == MenuItemKind.Popup ? Ids(i.Children) : i.Kind == MenuItemKind.Command ? [i.Id] : []);
        Assert.Equal([0x9c43, 0x9c44, 0x9c41, 0x9c46, 0x9c47, 0x9c63, 0x9c6f, 0x9c64, 0x9c65, 0x9c6c, 0x9c5a, 0x9c5b,
                      0x9c49, 0x9c4a, 0x9c4b, 0x9c5d, 0x9c5e, 0x9c4d, 0x9c4e, 0x9c4f, 0x9c50, 0x9c55, 0x9c52, 0x9c53,
                      0x9c54, 0x9c56, 0x9c57, 0x9c58, 0x9c59, 0x9c68, 0x9c6e, 0x9c6d, 0x9c45], Ids(bar));
    }

    [Fact]
    public void TheTreeWithTheAutoPageIsMenu110AsFourThirtyEightDHoldsIt()
    {
        // As 4.38D's AGERC.DLL holds menu 110 (loaded inside the running 創刻のアテリアル, 2026-11-19): ﾒｯｾｰｼﾞの設定
        // has left the ﾒｯｾｰｼﾞ popup, with its separator, for 設定, where ｵｰﾄﾒｯｾｰｼﾞの設定 follows it.
        List<MenuItem> bar = ShellMenu.Build(Ja, autoMessagePage: true);
        List<MenuItem> other = ShellMenu.Build(Ja);

        Assert.Equal(Labels(other), Labels(bar));
        foreach (int same in new[] { 0, 1, 4 }) Assert.Equal(Labels(other[same].Children), Labels(bar[same].Children));
        Assert.Equal(Labels(other[2].Children).Take(4), Labels(bar[2].Children));
        Assert.Equal(Labels(other[3].Children).Take(8), Labels(bar[3].Children).Take(8));
        Assert.Equal(["ﾒｯｾｰｼﾞの設定(&M)...", "ｵｰﾄﾒｯｾｰｼﾞの設定(&A)...", "ｻｳﾝﾄﾞ設定(&S)...", "その他の設定(&X)..."],
                     Labels(bar[3].Children).Skip(8));

        static IEnumerable<int> Ids(IEnumerable<MenuItem> items) => items.SelectMany(i =>
            i.Kind == MenuItemKind.Popup ? Ids(i.Children) : i.Kind == MenuItemKind.Command ? [i.Id] : []);
        Assert.Equal([0x9c43, 0x9c44, 0x9c41, 0x9c46, 0x9c47, 0x9c63, 0x9c6f, 0x9c64, 0x9c65, 0x9c5a, 0x9c5b, 0x9c49,
                      0x9c4a, 0x9c4b, 0x9c5d, 0x9c5e, 0x9c4d, 0x9c4e, 0x9c4f, 0x9c50, 0x9c55, 0x9c52, 0x9c53, 0x9c54,
                      0x9c56, 0x9c57, 0x9c58, 0x9c59, 0x9c6c, 0x9c70, 0x9c68, 0x9c6e, 0x9c6d, 0x9c45], Ids(bar));
    }

    [Fact]
    public void PruneWithArterialsKeysGivesTheBarItsWindowShows()
    {
        // 創刻のアテリアル's Menu_* keys are the other two games'. The bar read from its window (GetMenuString,
        // 2026-11-19): ｹﾞｰﾑ holds 終了 alone, ﾒｯｾｰｼﾞ its four commands, and 設定 画面表示, a separator and the
        // four dialog commands 40044, 40048, 40040 and 40046.
        List<MenuItem> bar = new ShellMenu(Ja, Settings(ShippedMenuKeys), autoMessagePage: true).CreateBar();

        Assert.Equal(["ｹﾞｰﾑ(&G)", "画像の保存(&C)", "ﾒｯｾｰｼﾞ(&M)", "設定(&O)", "ﾍﾙﾌﾟ(&H)"], Labels(bar));
        Assert.Equal(["終了(&X)\tESC"], Labels(bar[0].Children));
        Assert.Equal([40035, 40047, 40036, 40037], bar[2].Children.Select(i => i.Id));
        Assert.Equal(["画面表示(&W)", "-", "ﾒｯｾｰｼﾞの設定(&M)...", "ｵｰﾄﾒｯｾｰｼﾞの設定(&A)...", "ｻｳﾝﾄﾞ設定(&S)...",
                      "その他の設定(&X)..."], Labels(bar[3].Children));
        Assert.Equal([40044, 40048, 40040, 40046], bar[3].Children.Skip(2).Select(i => i.Id));
        Assert.Equal(ShellCommands.AutoSettings, 40048);
    }

    [Fact]
    public void TheMenuOfAnEngineWithoutAgercHoldsTheSettings()
    {
        // MAIN.EXE's menu 110 (AGE 0.87D, RT_MENU, read 2026-12-25).
        ShellRules rules = EngineBuilds.Age087D.Rules.Shell;
        ShellStrings ja = Ja.For(rules);
        Assert.Same(ShellStrings.JapaneseFor(rules), ja);
        List<MenuItem> whole = ShellMenu.Build(ja, rules);
        Assert.Equal(["ｹﾞｰﾑ(&G)", "画像の保存(&C)", "設定(&O)", "ﾍﾙﾌﾟ(&H)"], Labels(whole));
        Assert.Equal(["ｾｰﾌﾞ(&S)", "ﾛｰﾄﾞ(&L)", "-", "終了(&X)\tESC"], Labels(whole[0].Children));
        Assert.Equal(["表示画面を保存(&S) \tF1", "画像の保存場所(&P)..."], Labels(whole[1].Children));
        Assert.Equal(["画面表示(&W)", "ﾏｳｽの右ｸﾘｯｸ時の動作(&M)", "ﾒｯｾｰｼﾞｽﾋﾟｰﾄﾞ(&T)", "ﾒｯｾｰｼﾞｳｲﾝﾄﾞｳの透過(&A)", "BGMの設定(&B)",
                      "SEの設定(&S)"], Labels(whole[2].Children));
        Assert.Equal(["ﾊﾞｰｼﾞｮﾝ情報(&V)"], Labels(whole[3].Children));
        Assert.True(whole[3].RightJustified);
        static IEnumerable<int> Ids(IEnumerable<MenuItem> items) => items.SelectMany(i =>
            i.Kind == MenuItemKind.Popup ? Ids(i.Children) : i.Kind == MenuItemKind.Command ? [i.Id] : []);
        Assert.Equal([0x9c43, 0x9c44, 0x9c41, 0x9c46, 0x9c47, 0x9c5a, 0x9c5b, 0x9c49, 0x9c4a, 0x9c4b, 0x9c4d, 0x9c4e,
                      0x9c4f, 0x9c50, 0x9c55, 0x9c52, 0x9c53, 0x9c54, 0x9c56, 0x9c57, 0x9c58, 0x9c59, 0x9c45], Ids(whole));

        // めいどいんばに～'s SYS3INI.BIN has the three keys, all 0.
        List<MenuItem> bar = new ShellMenu(
            ja, Settings(("MENU_SAVE", "0"), ("MENU_RCLICK", "0"), ("MENU_MESWINA", "0")), rules).CreateBar();
        Assert.Equal(["終了(&X)\tESC"], Labels(bar[0].Children));
        Assert.Equal(["画面表示(&W)", "ﾒｯｾｰｼﾞｽﾋﾟｰﾄﾞ(&T)", "BGMの設定(&B)", "SEの設定(&S)"], Labels(bar[2].Children));
        // The opacity goes from its own place while the right click stays.
        bar = new ShellMenu(ja, Settings(("MENU_SAVE", "1"), ("MENU_MESWINA", "0")), rules).CreateBar();
        Assert.Equal(4, bar[0].Children.Count);
        Assert.Equal(["画面表示(&W)", "ﾏｳｽの右ｸﾘｯｸ時の動作(&M)", "ﾒｯｾｰｼﾞｽﾋﾟｰﾄﾞ(&T)", "BGMの設定(&B)", "SEの設定(&S)"],
                     Labels(bar[2].Children));

        // Another language keeps its words, and the key beside 表示画面を保存 shows in it too.
        Assert.Equal("&Save screenshot\tF1", ShellMenu.Build(ShellStrings.Load("en").For(rules), rules)[1].Children[0].Text);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0, ShellCommands.MessageSpeedNoWait)]
    [InlineData(1)]   // menu_bar_check_items@0x41e7f0's ranges leave it out
    [InlineData(2, ShellCommands.MessageSpeedFast)]
    [InlineData(10, ShellCommands.MessageSpeedFast)]
    [InlineData(11, ShellCommands.MessageSpeedNormal)]
    [InlineData(20, ShellCommands.MessageSpeedNormal)]
    [InlineData(21, ShellCommands.MessageSpeedSlow)]
    public void TheSettingsItemsCheckWhatTheEngineHolds(int speed, params int[] wanted)
    {
        ShellRules rules = EngineBuilds.Age087D.Rules.Shell;
        var menu = new ShellMenu(Ja.For(rules), Settings(), rules);
        List<MenuItem> bar = menu.CreateBar();
        var state = new ShellState(Windowed: true, new VmMenuState { MessageSpeed = speed, Music = true }, Rules: rules);
        int[] settings = SettingsItems.Select(c => c.Id).ToArray();

        menu.Refresh(bar, state);

        Assert.All(settings, id => Assert.True(MenuItem.Find(bar, id)!.Enabled));
        Assert.Equal([.. wanted, ShellCommands.BgmOn, ShellCommands.SeOff],
                     settings.Where(id => MenuItem.Find(bar, id)!.Checked));
        menu.Refresh(bar, state with { Vm = state.Vm with { Music = false, SoundEffects = true } });
        Assert.Equal([.. wanted, ShellCommands.BgmOff, ShellCommands.SeOn],
                     settings.Where(id => MenuItem.Find(bar, id)!.Checked));
    }

    /// <summary>The settings AGE 0.87D's menu holds, which are commands on its build alone.</summary>
    private static readonly ShellCommand[] SettingsItems = ShellCommands.All
        .Where(c => c.Kind == ShellCommandKind.Radio && c.Id is >= 0x9c4d and <= 0x9c59).ToArray();

    [Fact]
    public void SettingFallsBackToTheRegisteredDefaults()
    {
        Func<string, int> setting = Settings(("MENU_SAVE", "0"), ("MENU_MESSAGE", "1"));
        Assert.Equal(0, setting("MENU_SAVE"));
        Assert.Equal(1, setting("MENU_MESSAGE"));
        Func<string, int> defaults = Settings();
        Assert.Equal(1, defaults("MENU_SAVE"));
        Assert.Equal(1, defaults("MENU_RCLICK"));
        Assert.Equal(1, defaults("MENU_MESWINA"));
        Assert.Equal(1, defaults("MENU_SOUNDONOFF"));
        Assert.Equal(0, defaults("MENU_MESSAGE"));
        Assert.Equal(0, defaults("MENU_USEANTIFONT"));
    }

    [Fact]
    public void PruneWithTheDefaultsDropsTheMessageMenuAndTextDisplay()
    {
        List<MenuItem> bar = new ShellMenu(Ja, Settings()).CreateBar();

        Assert.Equal(["ｹﾞｰﾑ(&G)", "画像の保存(&C)", "設定(&O)", "ﾍﾙﾌﾟ(&H)"], Labels(bar));
        Assert.Equal(["ｾｰﾌﾞ(&S)...", "ﾛｰﾄﾞ(&L)...", "-", "終了(&X)\tESC"], Labels(bar[0].Children));
        Assert.Equal(["画面表示(&W)", "ﾏｳｽの右ｸﾘｯｸ時の動作(&M)", "ﾒｯｾｰｼﾞｽﾋﾟｰﾄﾞ(&T)", "ﾒｯｾｰｼﾞｳｲﾝﾄﾞｳの透過(&A)", "-",
                      "BGMの設定(&B)", "SEの設定(&E)", "ｻｳﾝﾄﾞ設定(&S)...", "その他の設定(&X)..."],
                     Labels(bar[2].Children));
    }

    [Fact]
    public void RelabelRetextsABarBuiltInAnotherLanguage()
    {
        static IEnumerable<string> All(IEnumerable<MenuItem> items) =>
            items.SelectMany(i => new[] { i.Text }.Concat(All(i.Children)));
        Func<string, int> setting = Settings(ShippedMenuKeys);
        List<MenuItem> bar = new ShellMenu(Ja, setting).CreateBar();
        var english = new ShellMenu(ShellStrings.Load("en"), setting);

        english.Relabel(bar);

        Assert.Equal(All(english.CreateBar()), All(bar));
        Assert.NotEqual(All(new ShellMenu(Ja, setting).CreateBar()), All(bar));
        // A bar another profile's keys pruned has another shape.
        Assert.Throws<InvalidOperationException>(() => english.Relabel(new ShellMenu(Ja, Settings()).CreateBar()));
    }

    [Fact]
    public void PruneFollowsAgercPositionsWhenEveryKeyButMessageIsZero()
    {
        // Both games' keys. The second ﾒｯｾｰｼﾞｳｲﾝﾄﾞｳの透過 test reads Menu_MesWinA again, so its first removal takes
        // ﾒｯｾｰｼﾞｽﾋﾟｰﾄﾞ (never governed by Menu_MesSpeed, which is 1 here) and the second takes 透過.
        (string, string)[] keys = ShippedMenuKeys.Select(k => k.Item1 == "MENU_MESSPEED" ? (k.Item1, "1") : k)
            .ToArray();
        List<MenuItem> bar = new ShellMenu(Ja, Settings(keys)).CreateBar();

        Assert.Equal(["ｹﾞｰﾑ(&G)", "画像の保存(&C)", "ﾒｯｾｰｼﾞ(&M)", "設定(&O)", "ﾍﾙﾌﾟ(&H)"], Labels(bar));
        Assert.Equal(["終了(&X)\tESC"], Labels(bar[0].Children));
        Assert.Equal(6, bar[2].Children.Count);
        Assert.Equal(["画面表示(&W)", "-", "ｻｳﾝﾄﾞ設定(&S)...", "その他の設定(&X)..."], Labels(bar[3].Children));
        Assert.Equal(["このｺﾝﾋﾟｭｰﾀの動作環境(&S)...", "-", "ﾊﾞｰｼﾞｮﾝ情報(&V)..."], Labels(bar[4].Children));
        Assert.Null(MenuItem.Find(bar, 0x9c43));
        Assert.Null(MenuItem.Find(bar, 0x9c44));
    }

    [Fact]
    public void EachBarIsItsOwnCopy()
    {
        var menu = new ShellMenu(Ja, Settings(ShippedMenuKeys));
        List<MenuItem> bar = menu.CreateBar(), strip = menu.CreateBar();

        MenuItem.Find(bar, ShellCommands.MessageSkip)!.Checked = true;

        Assert.False(MenuItem.Find(strip, ShellCommands.MessageSkip)!.Checked);
    }

    // ---- refresh ----

    [Fact]
    public void RefreshSetsChecksLabelsAndEnabledStates()
    {
        var menu = new ShellMenu(Ja, Settings());
        List<MenuItem> bar = ShellMenu.Build(Ja);
        var state = new ShellState(Windowed: true, TextWaitWithHandler with { MessageSkip = true, AutoMessage = true });

        menu.Refresh(bar, state);

        MenuItem Item(int id) => MenuItem.Find(bar, id)!;
        Assert.True(Item(ShellCommands.Windowed).Checked);
        Assert.False(Item(ShellCommands.FullScreen).Checked);
        Assert.True(Item(ShellCommands.MessageSkip).Checked);
        Assert.False(Item(ShellCommands.ReadMessageSkip).Checked);
        Assert.True(Item(ShellCommands.AutoMessage).Checked);
        Assert.Equal("ﾒｯｾｰｼﾞｳｲﾝﾄﾞｳを消す(&H)", Item(ShellCommands.HideWindow).Text);
        Assert.True(Item(ShellCommands.HideWindow).Enabled);
        Assert.Equal("終了(&X)\tESC", Item(ShellCommands.Exit).Text);

        // The items the shell does not model stay grayed: ｾｰﾌﾞ, ﾛｰﾄﾞ and the radio groups.
        foreach (int id in new[] { 0x9c43, 0x9c44, 0x9c49, 0x9c4d, 0x9c52, 0x9c56, 0x9c58, 0x9c5d })
            Assert.False(Item(id).Enabled);

        // Without an op-0x7b handler the hide command is grayed. While hidden it reads 表示する and stays enabled.
        menu.Refresh(bar, state with { Vm = state.Vm with { YieldHandler = false } });
        Assert.False(Item(ShellCommands.HideWindow).Enabled);
        menu.Refresh(bar, state with { Vm = state.Vm with { YieldHandler = false, TextWait = false, HiddenWindow = true } });
        Assert.Equal("ﾒｯｾｰｼﾞｳｲﾝﾄﾞｳを表示する(&O)", Item(ShellCommands.HideWindow).Text);
        Assert.Equal('O', Item(ShellCommands.HideWindow).Mnemonic);
        Assert.True(Item(ShellCommands.HideWindow).Enabled);
        // No text wait: grayed again.
        menu.Refresh(bar, state with { Vm = state.Vm with { TextWait = false } });
        Assert.False(Item(ShellCommands.HideWindow).Enabled);

        menu.Refresh(bar, state with { Windowed = false });
        Assert.True(Item(ShellCommands.FullScreen).Checked);
        Assert.False(Item(ShellCommands.Windowed).Checked);
    }

    [Fact]
    public void Age337CsMenuHasNoReadSkipAndGraysTheHiddenWindowItem()
    {
        ShellRules rules = EngineBuilds.Age337C.Rules.Shell;
        var menu = new ShellMenu(Ja, Settings(ShippedMenuKeys), rules);
        List<MenuItem> bar = menu.CreateBar();

        // 戦女神2's AGERC.DLL, menu 110, pruned by its catalog's keys, which are the other games' (2026-12-26).
        Assert.Equal(["ｹﾞｰﾑ(&G)", "画像の保存(&C)", "ﾒｯｾｰｼﾞ(&M)", "設定(&O)", "ﾍﾙﾌﾟ(&H)"], Labels(bar));
        Assert.Equal(["表示画面を保存(&S)\tF1", "画像の保存場所(&P)..."], Labels(bar[1].Children));
        Assert.Equal(["ﾒｯｾｰｼﾞｽｷｯﾌﾟ(&S)", "ﾒｯｾｰｼﾞｳｲﾝﾄﾞｳを消す(&H)", "ｵｰﾄﾒｯｾｰｼﾞ(&A)", "-", "ﾒｯｾｰｼﾞの設定(&M)..."],
                     Labels(bar[2].Children));
        Assert.Equal(["画面表示(&W)", "-", "ｻｳﾝﾄﾞ設定(&S)...", "その他の設定(&X)..."], Labels(bar[3].Children));

        MenuItem hide = MenuItem.Find(bar, ShellCommands.HideWindow)!;
        var hidden = new ShellState(Windowed: true, TextWaitWithHandler with { HiddenWindow = true }, Rules: rules);
        menu.Refresh(bar, hidden);   // Space hid it: the text wait's state stays
        Assert.Equal("ﾒｯｾｰｼﾞｳｲﾝﾄﾞｳを表示する(&O)", hide.Text);
        Assert.True(hide.Enabled);
        ShellState byControl = hidden with { Vm = hidden.Vm with { TextWait = false } };
        menu.Refresh(bar, byControl);   // op 0x199 hid it
        Assert.Equal("ﾒｯｾｰｼﾞｳｲﾝﾄﾞｳを表示する(&O)", hide.Text);
        Assert.False(hide.Enabled);
        menu.Refresh(bar, byControl with { Rules = EngineBuilds.Age415D.Rules.Shell });
        Assert.True(hide.Enabled);
    }

    [Fact]
    public void Age321FsMenuHasTheReadSkipAgain()
    {
        // 空帝戦騎's AGERC.DLL, menu 110 (2026-12-27): 3.09H's with the one item more.
        List<MenuItem> bar = new ShellMenu(Ja, Settings(ShippedMenuKeys), EngineBuilds.Age321F.Rules.Shell).CreateBar();
        Assert.Equal(["ﾒｯｾｰｼﾞｽｷｯﾌﾟ(&S)", "既読ﾒｯｾｰｼﾞ ｽｷｯﾌﾟ(&R)", "ﾒｯｾｰｼﾞｳｲﾝﾄﾞｳを消す(&H)", "ｵｰﾄﾒｯｾｰｼﾞ(&A)", "-",
                      "ﾒｯｾｰｼﾞの設定(&M)..."], Labels(bar[2].Children));
        Assert.Null(MenuItem.Find(new ShellMenu(Ja, Settings(ShippedMenuKeys), EngineBuilds.Age309H.Rules.Shell).CreateBar(),
                                  ShellCommands.ReadMessageSkip));
    }

    [Fact]
    public void Op142GraysTheNativeSetAndNothingElse()
    {
        // 4.38D's tree holds every command: the other builds' and ｵｰﾄﾒｯｾｰｼﾞの設定.
        var menu = new ShellMenu(Ja, Settings(), autoMessagePage: true);
        List<MenuItem> bar = ShellMenu.Build(Ja, autoMessagePage: true);
        var state = new ShellState(Windowed: true, TextWaitWithHandler);
        int[] gated = [ShellCommands.MessageSkip, ShellCommands.HideWindow, ShellCommands.AutoMessage,
                       ShellCommands.MessageSettings, ShellCommands.SoundSettings, ShellCommands.OtherSettings,
                       ShellCommands.ReadMessageSkip, ShellCommands.AutoSettings];

        menu.Refresh(bar, state with { Vm = state.Vm with { SystemMenuEnabled = false } });

        ShellCommand[] commands = ShellCommands.All.Except(SettingsItems).ToArray();
        ShellCommand[] held = commands.Where(c => MenuItem.Find(bar, c.Id) != null).ToArray();
        Assert.Equal([ShellCommands.WindowSizeReset, ShellCommands.WindowSizeFixed],
                     commands.Except(held).Select(c => c.Id));
        foreach (ShellCommand command in held)
            Assert.Equal(!gated.Contains(command.Id), MenuItem.Find(bar, command.Id)!.Enabled);
        Assert.Equal(gated.Order(), ShellCommands.All.Where(c => c.SystemMenuGated).Select(c => c.Id).Order());

        menu.Refresh(bar, state);
        Assert.All(held, c => Assert.True(MenuItem.Find(bar, c.Id)!.Enabled, c.Name));
    }

    // ---- commands ----

    private sealed class Recorder : IShellHost, IVmMenuServices
    {
        public readonly List<string> Calls = [];
        public VmMenuState MenuState => default;
        public void RequestClose() => Calls.Add("close");
        public void OpenPanel(ShellSection section, bool diagnostics) =>
            Calls.Add($"panel {section}{(diagnostics ? " diagnostics" : "")}");
        public void SaveScreenshot() => Calls.Add("screenshot");
        public void ChooseImageFolder() => Calls.Add("folder");
        public void ResetWindowSize() => Calls.Add("window size");
        public void Quit() => Calls.Add("quit");
        public void ReturnToTitle() => Calls.Add("title");
        public void HoldVm(bool hold) => Calls.Add($"hold {hold}");
        public bool RequestMenuHideWindow()
        {
            Calls.Add("hide");
            return true;
        }
    }

    /// <summary>The shell native's window: records each mode it is told to show.</summary>
    private sealed class RecordingWindow(List<string> calls) : IWindowDevice
    {
        public void ShowScreenMode(bool windowed) => calls.Add(windowed ? "window" : "fullscreen");
        public void ShowWindowSizeable(bool sizeable) => calls.Add(sizeable ? "sizeable" : "fixed");
    }

    [Theory]
    [InlineData("exit", "close")]
    [InlineData("save-screen", "screenshot")]
    [InlineData("image-folder", "folder")]
    [InlineData("skip", "skip")]
    [InlineData("read-skip", "read-skip")]
    [InlineData("hide", "hide")]
    [InlineData("auto", "auto")]
    [InlineData("message-settings", "panel Message")]
    [InlineData("fullscreen", "fullscreen")]
    [InlineData("windowed", "window")]
    [InlineData("sound-settings", "panel Sound")]
    [InlineData("other-settings", "panel Other")]
    [InlineData("system-info", "panel Info diagnostics")]
    [InlineData("version", "panel Info")]
    [InlineData("window-size-reset", "window size")]
    [InlineData("window-size-fixed", "sizeable")]
    [InlineData("message-speed-no-wait", "MessageSpeed 0")]
    [InlineData("message-speed-fast", "MessageSpeed 5")]
    [InlineData("message-speed-normal", "MessageSpeed 15")]
    [InlineData("message-speed-slow", "MessageSpeed 30")]
    [InlineData("bgm-on", "Music 1")]
    [InlineData("bgm-off", "Music 0")]
    [InlineData("se-on", "SoundEffects 1")]
    [InlineData("se-off", "SoundEffects 0")]
    public void EachCommandCallsItsService(string name, string call)
    {
        var recorder = new Recorder();
        var shell = new ShellServices(window: new RecordingWindow(recorder.Calls));
        if (name == "windowed")
        {
            shell.SwitchScreenMode(windowed: false, "the test");   // ｳｲﾝﾄﾞｳ switches from fullscreen
            recorder.Calls.Clear();
        }
        shell.TakeMenuRequests();

        ShellCommands.Find(name)!.Run(recorder, shell, recorder);

        // The message toggles are requests the shell native queues for the interpreter.
        recorder.Calls.AddRange(shell.TakeMenuRequests().Select(request => request.Kind switch
        {
            ShellMenuRequestKind.MessageSkipToggle => "skip",
            ShellMenuRequestKind.AutoMessageToggle => "auto",
            ShellMenuRequestKind.ReadMessageSkipToggle => "read-skip",
            _ => $"{request.Kind} {request.Value}",
        }));
        Assert.Equal([call], recorder.Calls);
    }

    [Fact]
    public void OptionNamesAndDomainsAreTheDriversOptions()
    {
        // tools/drive_core.py's OPTIONS and SECTION_COMMANDS: the option step takes the same names, domains and steps
        // on both targets and opens each through the same 設定 command (spec §8).
        string source = File.ReadAllText(Path.Combine(Paths.Repo, "tools", "drive_core.py"));
        string table = Regex.Match(source, @"^OPTIONS = \{(.*?)^\}", RegexOptions.Singleline | RegexOptions.Multiline)
            .Groups[1].Value;
        var driver = Regex.Matches(table, @"""([a-z-]+)"":\s*\(""([a-z]+)"",\s*(\d+),\s*(\d+),\s*(\d+),\s*(True|False)\)")
            .Select(m => (Name: m.Groups[1].Value, Section: m.Groups[2].Value, Min: int.Parse(m.Groups[3].Value),
                          Max: int.Parse(m.Groups[4].Value), Step: int.Parse(m.Groups[5].Value),
                          Live: m.Groups[6].Value == "True"))
            .ToList();

        Assert.Equal(ShellOptions.All.Select(o => o.Name), driver.Select(d => d.Name));
        foreach (ShellOption option in ShellOptions.All)
        {
            var entry = driver.Single(d => d.Name == option.Name);
            Assert.Equal((option.Section.ToString().ToLowerInvariant(), option.Min, option.Max, option.Step,
                          option.Apply == ShellOptionApply.Live),
                         (entry.Section, entry.Min, entry.Max, entry.Step, entry.Live));
        }

        // The two Auto delays are on 4.38D's ｵｰﾄﾒｯｾｰｼﾞ page, by the same list on both sides.
        string moved = Regex.Match(source, @"^AUTO_PAGE_MOVED = \((.*?)\)", RegexOptions.Multiline).Groups[1].Value;
        Assert.Equal(ShellOptions.All.Where(o => o.AutoPageSection == ShellSection.Auto).Select(o => o.Name),
                     Regex.Matches(moved, "[a-z-]+").Select(m => m.Value));
        Assert.Equal(ShellOptions.All.Where(o => o.AutoPageOnly).Select(o => o.Name),
                     ShellOptions.All.Where(o => o.Section == ShellSection.Auto).Select(o => o.Name));

        string sections = Regex.Match(source, @"^SECTION_COMMANDS = \{(.*?)\}",
                                      RegexOptions.Singleline | RegexOptions.Multiline).Groups[1].Value;
        Dictionary<string, string> commands = Regex.Matches(sections, @"""([a-z]+)"":\s*""([a-z-]+)""")
            .ToDictionary(m => m.Groups[1].Value, m => m.Groups[2].Value);
        foreach (ShellSection section in ShellOptions.All.Select(o => o.Section).Distinct())
        {
            ShellCommand opener = ShellCommands.OpenerOf(section)!;
            Assert.True(opener.SystemMenuGated);
            Assert.Equal(opener.Name, commands[section.ToString().ToLowerInvariant()]);
        }
        Assert.Equal("version", ShellCommands.OpenerOf(ShellSection.Info)!.Name);
    }

    [Fact]
    public void NoRuntimeSourceNamesAgercDll()
    {
        // Spec §9: the port opens no AGERC.DLL. Every string literal of the runtime projects, the Godot frontend and
        // the native shim is checked for the file's name; comments may still cite AGERC's functions, and the opcodes
        // named after it (load-agerc-module) are not the file. The one literal allowed is the module name op 0x14b's
        // catalog entry gives, which the port compares with the name and never opens (ShellServices.AgercModuleName).
        const string moduleNameSource = "engine/Ome.Engine/Natives/ShellServices.Agerc.cs";
        int moduleNames = 0;
        var literal = new Regex(@"@""(?:[^""]|"""")*""|""(?:[^""\\\n]|\\.)*""");
        string[] roots =
        [
            Path.Combine(Paths.Repo, "engine"), Path.Combine(Paths.Repo, "godot"), Path.Combine(Paths.Repo, "native"),
        ];
        string[] extensions = [".cs", ".c", ".cpp", ".h"];
        var offenders = new List<string>();
        int files = 0;
        foreach (string root in roots)
        foreach (string file in Directory.EnumerateFiles(root, "*.*", SearchOption.AllDirectories))
        {
            string relative = Path.GetRelativePath(Paths.Repo, file).Replace('\\', '/');
            if (!extensions.Contains(Path.GetExtension(file)) || relative.Contains("/bin/")
                || relative.Contains("/obj/") || relative.Contains("/.godot/")
                || relative.StartsWith("engine/Ome.Engine.Tests/", StringComparison.Ordinal))
                continue;
            files++;
            foreach (Match match in literal.Matches(File.ReadAllText(file)))
            {
                if (!match.Value.Contains("agerc.dll", StringComparison.OrdinalIgnoreCase)) continue;
                if (relative == moduleNameSource && match.Value == "\"AGERC.DLL\"") moduleNames++;
                else offenders.Add($"{relative}: {match.Value}");
            }
        }
        Assert.True(files > 100, $"only {files} runtime sources were found");
        Assert.Empty(offenders);
        Assert.Equal(1, moduleNames);
    }

    [Fact]
    public void CommandNamesAndIdsAreTheDriversMenuNames()
    {
        // tools/drive_core.py's MENU_COMMANDS: the same names on both targets (spec §8). Its ｾｰﾌﾞ and ﾛｰﾄﾞ are the
        // two menu-110 commands the shell does not model.
        string source = File.ReadAllText(Path.Combine(Paths.Repo, "tools", "drive_core.py"));
        string table = Regex.Match(source, @"^MENU_COMMANDS = \{(.*?)\}", RegexOptions.Singleline | RegexOptions.Multiline)
            .Groups[1].Value;
        Dictionary<string, int> driver = Regex.Matches(table, @"""([a-z-]+)"":\s*0x([0-9a-fA-F]+)")
            .ToDictionary(m => m.Groups[1].Value, m => Convert.ToInt32(m.Groups[2].Value, 16));

        Assert.Equal(ShellCommands.All.Count + 2, driver.Count);
        foreach (ShellCommand command in ShellCommands.All) Assert.Equal(command.Id, driver[command.Name]);
        Assert.Equal((0x9c43, 0x9c44), (driver["save"], driver["load"]));
        Assert.Same(ShellCommands.Find("read-skip"), ShellCommands.Find(ShellCommands.ReadMessageSkip));
        Assert.Null(ShellCommands.Find(0x9c43));
    }

    // ---- AGE 4.72's shell ----

    private static readonly ShellRules Rules472 = EngineBuilds.Age472.Rules.Shell;

    [Fact]
    public void FourSeventyTwosTreePrunedByFuukansKeysIsTheBarItsWindowShows()
    {
        // 封緘のグラセスタ's Menu_* keys are the shipped games' (every key 0 but Menu_Message). Its live bar: ゲーム holds
        // 終了 alone; 画面 the screen mode, the two window-size commands and 画像の保存; 設定 the four dialog commands.
        List<MenuItem> bar = new ShellMenu(ShellStrings.FullWidthJapanese, Settings(ShippedMenuKeys), Rules472)
            .CreateBar();

        Assert.Equal(["ゲーム(&G)", "画面(&S)", "メッセージ(&M)", "設定(&O)", "ヘルプ(&H)"], Labels(bar));
        Assert.Equal(["終了(&X)\tESC"], Labels(bar[0].Children));
        Assert.Equal(["画面表示(&W)", "ウインドウサイズ初期化(&S)", "ウインドウサイズ固定(&E)", "画像の保存(&C)"],
                     Labels(bar[1].Children));
        Assert.Equal(["フルスクリーン(&F)", "ウインドウ(&W)"], Labels(bar[1].Children[0].Children));
        Assert.Equal([40049, 40050], bar[1].Children.Skip(1).Take(2).Select(i => i.Id));
        Assert.Equal(["表示画面を保存(&S)", "画像の保存場所(&P)..."], Labels(bar[1].Children[3].Children));
        Assert.Equal(["メッセージスキップ(&S)", "既読メッセージスキップ(&R)", "メッセージウインドウを消す(&H)",
                      "オートメッセージﾞ(&A)"], Labels(bar[2].Children));
        Assert.Equal([40044, 40048, 40040, 40046], bar[3].Children.Select(i => i.Id));
        Assert.Equal(["このコンピュータの動作環境(&S)...", "-", "バージョン情報(&V)..."], Labels(bar[4].Children));
    }

    [Fact]
    public void FourSeventyTwosPruneRemovesEachSettingsItemWhereTheRemovalsBeforeItLeaveIt()
    {
        // agerc472_menu_prune_by_settings: 設定's first six items each go where their key is 0, Menu_MesSpeed read.
        static string[] SettingsPopup(params (string, string)[] keys) => Labels(new ShellMenu(
            ShellStrings.FullWidthJapanese, Settings([.. keys, ("MENU_MESSAGE", "1")]), Rules472)
            .CreateBar()[3].Children);
        string[] commands = ["メッセージの設定(&M)...", "オートメッセージの設定(&A)...", "サウンド設定(&S)...", "その他の設定(&X)..."];

        Assert.Equal(["マウスの右クリック時の動作(&M)", "メッセージスピード(&T)", "メッセージウインドウの透過(&A)",
                      "BGMの設定(&B)", "SEの設定(&E)", .. commands], SettingsPopup());
        Assert.Equal(["マウスの右クリック時の動作(&M)", "メッセージウインドウの透過(&A)", "BGMの設定(&B)",
                      "SEの設定(&E)", .. commands], SettingsPopup(("MENU_MESSPEED", "0")));
        Assert.Equal(["文字表示(&A)", "メッセージスピード(&T)", "BGMの設定(&B)", "SEの設定(&E)", .. commands],
                     SettingsPopup(("MENU_RCLICK", "0"), ("MENU_USEANTIFONT", "1"), ("MENU_MESWINA", "0")));
        Assert.Equal(["マウスの右クリック時の動作(&M)", "メッセージスピード(&T)", "メッセージウインドウの透過(&A)",
                      .. commands], SettingsPopup(("MENU_SOUNDONOFF", "0")));
    }

    [Fact]
    public void TheBuildsRulesGraySystemInfoUnderOp142AndFullscreenUnderForceScreen()
    {
        static MenuItem Refreshed(ShellRules rules, ShellState state, int id)
        {
            var menu = new ShellMenu(Ja, Settings(), rules);
            List<MenuItem> bar = ShellMenu.Build(Ja, rules);
            menu.Refresh(bar, state with { Rules = rules });
            return MenuItem.Find(bar, id)!;
        }
        var gatedOff = new ShellState(Windowed: true, TextWaitWithHandler with { SystemMenuEnabled = false });
        var forced = new ShellState(Windowed: true, TextWaitWithHandler, ForceScreen: true);

        // From 4.45D, op 0x142's gate grays このｺﾝﾋﾟｭｰﾀの動作環境; 4.43B's does not.
        Assert.True(Refreshed(EngineBuilds.Age443B.Rules.Shell, gatedOff, ShellCommands.SystemInfo).Enabled);
        Assert.False(Refreshed(EngineBuilds.Age445D.Rules.Shell, gatedOff, ShellCommands.SystemInfo).Enabled);
        Assert.False(Refreshed(Rules472, gatedOff, ShellCommands.SystemInfo).Enabled);
        // From 4.24N, display:ForceScreen 1 grays ﾌﾙｽｸﾘｰﾝ; 4.24J's refresh reads no ForceScreen.
        Assert.True(Refreshed(EngineBuilds.Age424J.Rules.Shell, forced, ShellCommands.FullScreen).Enabled);
        Assert.False(Refreshed(EngineBuilds.Age424N.Rules.Shell, forced, ShellCommands.FullScreen).Enabled);
        Assert.False(Refreshed(EngineBuilds.Age433G.Rules.Shell, forced, ShellCommands.FullScreen).Enabled);
        Assert.False(Refreshed(EngineBuilds.Age438D.Rules.Shell, forced, ShellCommands.FullScreen).Enabled);
        Assert.True(Refreshed(Rules472, forced with { ForceScreen = false }, ShellCommands.FullScreen).Enabled);
        // ウインドウサイズ固定 is checked unless display:WindowFlexible is 1.
        Assert.True(Refreshed(Rules472, forced, ShellCommands.WindowSizeFixed).Checked);
        Assert.False(Refreshed(Rules472, forced with { WindowFlexible = true }, ShellCommands.WindowSizeFixed).Checked);
    }

    [Fact]
    public void FullWidthJapaneseWidensTheKatakanaButFourSeventyTwosOwnTexts()
    {
        Assert.Equal("ゲーム(&G)", ShellStrings.WidenKatakana("ｹﾞｰﾑ(&G)"));
        Assert.Equal("パワーヴァ", ShellStrings.WidenKatakana("ﾊﾟﾜｰｳﾞｧ"));
        Assert.Equal("ジﾞ, ・「」", ShellStrings.WidenKatakana("ｼﾞﾞ, ･｢｣"));   // a mark that joins nothing stays
        Assert.Equal("BGMの設定(&B) 速い", ShellStrings.WidenKatakana("BGMの設定(&B) 速い"));

        ShellStrings wide = ShellStrings.FullWidthJapanese;
        Assert.Equal("オートメッセージﾞ(&A)", wide["command.auto"]);
        Assert.Equal("既読メッセージスキップ(&R)", wide["command.read-skip"]);
        Assert.Equal("ﾉｰｳｴｲﾄ", wide["value.no-wait"]);   // a string 4.72's AGERC formats in code, half-width
        Assert.Equal("キャンセル", wide["dialog.cancel"]);
        Assert.Equal("メッセージウインドウを表示する(&O)", wide["command.hide.hidden"]);
        Assert.Equal(ShellStrings.Japanese.Keys.Order(), wide.Keys.Order());
        Assert.All(wide.Keys.Except(["command.auto", "value.no-wait"]),
                   key => Assert.DoesNotContain(wide[key], c => c is >= '\uff61' and <= '\uff9f'));

        // The rules pick the table; a package's or another language's entries stay as written.
        Assert.Same(ShellStrings.Japanese, ShellStrings.Japanese.For(EngineBuilds.Age460B.Rules.Shell));
        Assert.Same(wide, ShellStrings.Japanese.For(Rules472));
        Assert.Same(wide, ShellStrings.JapaneseFor(Rules472));
        Assert.Equal("&Skip", ShellStrings.Load("en").For(Rules472)["command.skip"]);
        var package = new ShellStrings("de", new Dictionary<string, string> { ["command.skip"] = "ﾃｽﾄ" },
                                       ShellStrings.Japanese);
        ShellStrings layered = package.For(Rules472);
        Assert.Equal("ﾃｽﾄ", layered["command.skip"]);
        Assert.Equal("ゲーム(&G)", layered["menu.game"]);
    }

    [Fact]
    public void WindowSizeFixedFlipsDisplayWindowFlexibleAndTheWindowsFrame()
    {
        string directory = Path.Combine(Path.GetTempPath(), "ome-472-shell-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        try
        {
            string path = Path.Combine(directory, Ome.Engine.Persistence.Sys4RegIniStore.FileName);
            File.WriteAllText(path, "[display]\r\nScreenMode=1\r\nWindowFlexible=0\r\n");
            var calls = new List<string>();
            var shell = new ShellServices(new Ome.Engine.Persistence.Sys4RegIniStore(
                path, 0, settingsRules: EngineBuilds.Age472.Rules.Settings), new RecordingWindow(calls));

            shell.StartScreenMode(windowedArgument: false);   // a build that binds the key tells the window
            Assert.Equal(["fixed"], calls);
            Assert.False(shell.WindowFlexible);

            ShellCommands.Find("window-size-fixed")!.Run(new Recorder(), shell, new Recorder());
            Assert.True(shell.WindowFlexible);
            Assert.Equal(["fixed", "sizeable"], calls);

            // A build that binds no display:WindowFlexible leaves the window as it is.
            var older = new List<string>();
            new ShellServices(new Ome.Engine.Persistence.Sys4RegIniStore(
                path, 0, settingsRules: EngineBuilds.Age460B.Rules.Settings), new RecordingWindow(older))
                .StartScreenMode(windowedArgument: false);
            Assert.Empty(older);
        }
        finally
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    // ---- strings ----

    /// <summary>Every key the shell's model names.</summary>
    private static IEnumerable<string> ModelKeys()
    {
        static IEnumerable<string> TreeKeys(IEnumerable<ShellMenuNode> nodes) => nodes.SelectMany(node => node switch
        {
            ShellMenuPopup popup => TreeKeys(popup.Items).Prepend(popup.LabelKey),
            ShellMenuInert inert => [inert.LabelKey],
            _ => Array.Empty<string>(),
        });
        return TreeKeys(ShellMenu.Tree)
            .Concat(TreeKeys(ShellMenu.TreeWithScreenMenu))
            .Concat(TreeKeys(ShellMenu.TreeWithSettingsItems))
            .Concat(ShellCommands.All.SelectMany(c => new[] { c.LabelKey, c.AcceleratorKey }.OfType<string>()))
            .Append("command.hide.hidden")
            .Concat(["exit.title", "exit.prompt", "exit.quit", "exit.return-to-title", "dialog.ok", "dialog.cancel"])
            .Append("folder.prompt")
            .Concat(ShellSaveNeedsDialog.Keys)
            .Concat(Enum.GetValues<ShellSection>().Select(s => $"section.{s.ToString().ToLowerInvariant()}"))
            .Concat(ShellOptions.All.Select(o => o.LabelKey))
            .Concat(ShellPanel.PortSwitches.Concat(ShellPanel.PortChoices).Select(ShellPanel.LabelKey))
            .Concat(ShellPanel.Sections.SelectMany(s => s.Groups).Select(g => g.TitleKey))
            .Concat(ShellPanel.TextKeys)
            .Append(ShellPanel.LanguageNoteKey)
            .Concat(ShellBoxes.NameEntryKeys)
            .Concat(Ome.Engine.Model.AgeBoxText.Japanese.Keys);
    }

    [Fact]
    public void BothTablesHoldEveryKeyTheModelNames()
    {
        ShellStrings en = ShellStrings.Load("en");
        Assert.Equal("en", en.Language);
        string[] keys = ModelKeys().Distinct().ToArray();

        Assert.All(keys, key => Assert.True(Ja.Keys.Contains(key), $"ja lacks {key}"));
        Assert.All(keys, key => Assert.True(en.Keys.Contains(key), $"en lacks {key}"));
        Assert.Equal(Ja.Keys.Order(), en.Keys.Order());   // no stray or missing English key
        Assert.Equal(Ja.Keys.Order(), keys.Order());     // no key the model does not use
    }

    [Fact]
    public void AMissingStringFallsBackToJapaneseThenToItsKey()
    {
        var partial = new ShellStrings("xx", new Dictionary<string, string> { ["exit.title"] = "Leave" }, Ja);

        Assert.Equal("Leave", partial["exit.title"]);
        Assert.Equal("次の方法で終了しますか？", partial["exit.prompt"]);
        Assert.Equal("no.such.key", partial["no.such.key"]);
        Assert.False(partial.TryGet("no.such.key", out _));
        Assert.Same(Ja, ShellStrings.Load("fr"));
        Assert.Same(Ja, ShellStrings.Load(null));
        Assert.Same(Ja, ShellStrings.Load(" JA "));
        Assert.Equal("&Skip", ShellStrings.Load("EN")["command.skip"]);
    }

    [Fact]
    public void TheQuestionAboutASavesModsNamesEachModWithItsReason()
    {
        // Mod stages spec §4.3: the mod's name, id and version with its reason, that it is not enabled, that the game
        // may not be able to go on, and where declining leads. The reason is the mod's own text, shown as it is.
        Ome.Engine.Modding.MissingSaveMod[] mods =
        [
            new("example.dungeon", "変幻の坑道", "1.2.0", "変幻の坑道の階にいます"),
            new("other.mod", "Other {0}", "0.3.1", "it holds {braces} and 100%"),
        ];

        ShellSaveNeedsDialog ja = ShellSaveNeedsDialog.For(Ja, mods);
        Assert.Equal("必要なMODが有効になっていません", ja.Title);
        Assert.Equal(
            "このセーブデータは次のMODを必要としていますが、有効になっていません。\n\n"
            + "・変幻の坑道 (example.dungeon 1.2.0)\n　変幻の坑道の階にいます\n"
            + "・Other {0} (other.mod 0.3.1)\n　it holds {braces} and 100%\n\n"
            + "MODなしでは、ゲームを続けられないことがあります。\nこのまま読み込みますか？\n（読み込まない場合はタイトルに戻ります）",
            ja.Text);
        Assert.Equal(["読み込む(&L)", "読み込まない(&N)"], ja.Buttons);

        ShellSaveNeedsDialog en = ShellSaveNeedsDialog.For(ShellStrings.Load("en"), mods);
        Assert.Equal("A mod this save needs is not enabled", en.Title);
        Assert.Contains("- 変幻の坑道 (example.dungeon 1.2.0)\n   変幻の坑道の階にいます\n", en.Text);
        Assert.EndsWith("Load the save anyway?\n(If you do not, the game returns to the title.)", en.Text);
        Assert.Equal(["&Load", "Do &not load"], en.Buttons);
        // Each answer has its own access key.
        Assert.Equal(2, en.Buttons.Select(MenuItem.MnemonicOf).Distinct().Count());
        Assert.Equal(2, ja.Buttons.Select(MenuItem.MnemonicOf).Distinct().Count());
    }

    [Fact]
    public void TheEnglishBarKeepsItsMnemonicsDistinct()
    {
        // Win32's keyboard mode picks an item by its access key, so each level's keys must differ.
        static void Check(List<MenuItem> items)
        {
            char[] keys = items.Where(i => i.Kind != MenuItemKind.Separator).Select(i => i.Mnemonic).ToArray();
            Assert.DoesNotContain('\0', keys);
            Assert.Equal(keys.Length, keys.Distinct().Count());
            foreach (MenuItem popup in items.Where(i => i.Kind == MenuItemKind.Popup)) Check(popup.Children);
        }
        ShellStrings en = ShellStrings.Load("en");

        Check(new ShellMenu(en, Settings(ShippedMenuKeys)).CreateBar());
        Check(ShellMenu.Build(en));
        Check(new ShellMenu(en, Settings(ShippedMenuKeys), autoMessagePage: true).CreateBar());
        Check(ShellMenu.Build(en, autoMessagePage: true));
    }

    [Theory]
    [InlineData("Exit(&E)", 'E')]
    [InlineData("タイトルに戻る(&t)", 'T')]
    [InlineData("A && B", null)]
    [InlineData("A && &B", 'B')]
    [InlineData("OK", null)]
    public void MnemonicIsTheCharacterAfterASingleAmpersand(string text, char? expected) =>
        Assert.Equal(expected, MenuItem.MnemonicOf(text));

    // ---- the 終了 dialog ----

    [Fact]
    public void TheExitDialogSpeaksAgercsJapaneseToTheDriver()
    {
        // Dialog 3 of Himegari's AGERC.DLL, as the native driver's dialogs step reads it (2026-11-04).
        ShellExitDialog ja = ShellExitDialog.Japanese;
        Assert.Equal("終了", ja.Title);
        Assert.Equal("SYSTEM3\n次の方法で終了しますか？", ja.DriveText);
        Assert.Equal(["プログラムを終了する(&E)", "タイトルに戻る(&T)", "OK", "ｷｬﾝｾﾙ"], ja.Buttons);

        // The radios' access keys are E and T in either language.
        ShellExitDialog en = ShellExitDialog.For(ShellStrings.Load("en"));
        Assert.Equal(['E', 'T'], new[] { en.Quit, en.ReturnToTitle }.Select(t => MenuItem.MnemonicOf(t)!.Value));
        Assert.Equal(['E', 'T'], new[] { ja.Quit, ja.ReturnToTitle }.Select(t => MenuItem.MnemonicOf(t)!.Value));
    }

    // ---- options ----

    [Fact]
    public void OptionsApplyInAgercSettingsApplysOrder()
    {
        // agerc_settings_apply@0x10005c20 (docs/engine-re.md, "設定"). The ｵｰﾄﾒｯｾｰｼﾞ page's three follow the
        // delays, in the order SYS4REG.INI keeps them; 4.38D's own apply order was not read.
        Assert.Equal(["message:MessageSpeed", "message:MesWinAlpha", "message:AutoMessageTime0",
                      "message:AutoMessageTime1", "message:AutoMessagePitch0", "message:AutoMessagePitch1",
                      "message:AutoMessageOption", "message:UseAntiFont", "message:AdvanceMesOnWheel",
                      "message:AdvanceMesOnWheel", "sound:Music", "sound:SE", "sound:Voice",
                      "sound:MusicFadeOnVoicePlaying", "sound:Volume0", "sound:Volume1", "sound:Volume2",
                      "sound:Volume3", "sound:MusicFadeOnVoicePlayingVolume", "system:EffectSkipOnClick",
                      "system:EffectSkipOnClick"],
                     ShellOptions.ApplyOrder.Select(o => $"{o.RegistrySection}:{o.RegistryKey}"));
        Assert.Equal(ShellOptions.All.Select(o => o.Name).Order(), ShellOptions.ApplyOrder.Select(o => o.Name).Order());
    }

    [Fact]
    public void OptionDomainsAreTheNativeControls()
    {
        ShellOption Option(string name) => ShellOptions.Find(name)!;

        Assert.Equal((0, 100, 1), (Option("message-speed").Min, Option("message-speed").Max, Option("message-speed").Step));
        Assert.Equal(16, Option("window-opacity").Max);
        // The Auto delays are trackbars at ms / 100: a hand-written 2050 shows as 2000, and the panel writes steps.
        Assert.Equal(2000, Option("auto-wait-text").Snap(2050));
        // The ｵｰﾄﾒｯｾｰｼﾞ page's per-character times are trackbars at ms / 10.
        Assert.Equal((0, 1000, 370), (Option("auto-pitch-text").Min, Option("auto-pitch-text").Max,
                                      Option("auto-pitch-text").Snap(375)));
        Assert.True(Option("auto-wait-voice-end").IsSwitch);
        Assert.Equal("auto-wait-voice-end", Option("auto-pitch-voice").DisabledWhile);
        Assert.False(Option("auto-pitch-voice").IsVisible(Sys4StartupSettings.Empty));
        Assert.True(Option("auto-pitch-voice").IsVisible(Sys4StartupSettings.Empty, new ShellRules(AutoMessagePage: true)));
        Assert.Equal(10000, Option("master-volume").Snap(12345));
        Assert.Equal(0, Option("bgm-volume").Snap(-1));
        Assert.True(Option("effect-skip").IsSwitch);
        Assert.Equal(ShellOptionApply.Live, Option("se-volume").Apply);
        Assert.Equal(ShellOptionApply.OnOk, Option("lower-bgm-level").Apply);
        Assert.Equal([ShellSection.Message, ShellSection.Auto, ShellSection.Sound, ShellSection.Other],
                     ShellOptions.All.Select(o => o.Section).Distinct());

        // 文字の縁をなめらかにする exists only where ENABLEANTIFONT binds message:UseAntiFont.
        Assert.False(Option("smooth-text").IsVisible(Sys4StartupSettings.Empty));
        Assert.True(Option("smooth-text").IsVisible(Sys4StartupSettings.FromPairs([new("ENABLEANTIFONT", "1")])));
        Assert.True(Option("wheel-advance").IsVisible(Sys4StartupSettings.Empty));
        // AGE 4.15D binds no message:AdvanceMesOnWheel, and its 設定 page has no wheel check (docs/engine-re.md,
        // "戦女神ZERO's settings and 設定"); every other option of the panel it binds.
        Assert.True(Option("wheel-advance").IsVisible(Sys4StartupSettings.Empty, boundKeys: EngineBuilds.Age424J.Rules.Settings));
        Assert.False(Option("wheel-advance").IsVisible(Sys4StartupSettings.Empty, boundKeys: EngineBuilds.Age415D.Rules.Settings));
        Assert.Equal(["wheel-advance"],
            ShellOptions.All.Where(o => !o.AutoPageOnly && o.BuildRule(EngineBuilds.Age415D.Rules.Shell)
                                        && !EngineBuilds.Age415D.Rules.Settings.Binds(o.RegistrySection, o.RegistryKey))
                .Select(o => o.Name));
    }

    // ---- the installed games ----

    private static void AssertShippedBar(string sys4Ini)
    {
        Assert.True(File.Exists(sys4Ini), $"{sys4Ini} not found");
        Sys4StartupSettings settings = Sys4AssetCatalog.Load(sys4Ini, NewFiles.AppendCatalogs).StartupSettings;

        List<MenuItem> bar = new ShellMenu(Ja, settings).CreateBar();

        // As the windowed AGE shows it (PrintWindow captures, 2026-11-05).
        Assert.Equal(["ｹﾞｰﾑ(&G)", "画像の保存(&C)", "ﾒｯｾｰｼﾞ(&M)", "設定(&O)", "ﾍﾙﾌﾟ(&H)"], Labels(bar));
        Assert.Equal(["終了(&X)\tESC"], Labels(bar[0].Children));
        Assert.Equal(6, bar[2].Children.Count);
        Assert.Equal(["画面表示(&W)", "-", "ｻｳﾝﾄﾞ設定(&S)...", "その他の設定(&X)..."], Labels(bar[3].Children));
    }

    [Fact]
    [Trait("Category", "Workspace")]
    public void HimegarisSys4IniPrunesToTheNativeBar() => AssertShippedBar(Paths.Sys4Ini);

    [Fact]
    [Trait("Category", "Workspace")]
    [Trait("Profile", "kamidori")]
    public void KamidorisSys4IniPrunesToTheNativeBar() =>
        AssertShippedBar(Path.Combine(Paths.KamidoriDir, "SYS4INI.BIN"));
}
