using static Ome.Android.Hosting.AndroidUiText;

namespace Ome.Engine.Hosting;

/// <summary>Every interface string of the virtual pad, its settings and its layout editor, in English and Chinese.
/// </summary>
internal static class AndroidPadText
{
    /// <summary>What a key usually does in AGE games.</summary>
    public static string Caption(AndroidPadKey key) => key switch
    {
        AndroidPadKey.Confirm or AndroidPadKey.Enter => T("OK", "决定"),
        AndroidPadKey.Cancel or AndroidPadKey.Escape => T("Cancel", "取消"),
        AndroidPadKey.FastForward or AndroidPadKey.Backspace or AndroidPadKey.Control => T("Skip", "快进"),
        AndroidPadKey.Special => T("Special", "特殊"),
        AndroidPadKey.PagePrevious => T("Prev", "前切换"),
        AndroidPadKey.PageNext => T("Next", "次切换"),
        AndroidPadKey.Sub1 => T("Sub 1", "副键1"),
        AndroidPadKey.Sub2 => T("Sub 2", "副键2"),
        AndroidPadKey.Sub3 => T("Sub 3", "副键3"),
        AndroidPadKey.Up => T("Up", "上"),
        AndroidPadKey.Down => T("Down", "下"),
        AndroidPadKey.Left => T("Left", "左"),
        AndroidPadKey.Right => T("Right", "右"),
        _ => "",
    };

    public static string Settings => T("Settings", "设置");
    public static string Keys => T("Keys", "按键");
    public static string Show => T("Show", "显示");
    public static string KeysOn => T("Virtual keys on", "虚拟按键已开启");
    public static string KeysOff => T("Virtual keys off", "虚拟按键已关闭");
    public static string Hidden => T("Buttons hidden. Tap ··· at the top right to bring them back.",
                                     "悬浮按钮已隐藏，点右上角「···」恢复");
    public static string SettingsTitle => T("Touch controls", "悬浮按键设置");
    public static string VirtualKeys => T("Virtual keys", "虚拟按键");
    public static string Off => T("Off", "关闭");
    public static string On => T("On", "开启");
    public static string Opacity => T("Button opacity", "按钮不透明度");
    public static string[] OpacityLevels => [T("Faint", "淡"), T("Medium", "适中"), T("Clear", "清晰")];
    public static string Customize => T("Customize key layout…", "自定义按键布局…");
    public static string SettingsHint => T(
        "The keys send the keyboard keys the game reads: arrows move, Z confirms, X cancels, hold C to skip; "
        + "the rest match the game's key settings. The layout editor moves, resizes, adds, removes and remaps keys "
        + "for each game.",
        "按键发送的是游戏认的键盘键：方向键移动，Z\u00a0决定、X\u00a0取消、按住\u00a0C\u00a0快进，其余对应游戏「按键设置」里的键。"
        + "在自定义布局里可拖动位置、调整大小、增删按键和改键，按游戏分别保存。");
    public static string Done => T("Done", "完成");
    public static string AddKey => T("Add key", "添加按键");
    public static string AddDPad => T("Add d-pad", "添加方向键");
    public static string Reset => T("Default", "恢复默认");
    public static string Cancel => T("Cancel", "取消");
    public static string Save => T("Save", "保存");
    public static string Smaller => T("Smaller", "缩小");
    public static string Larger => T("Larger", "放大");
    public static string Remap => T("Key", "改键");
    public static string RemapTo(AndroidPadKey key) => T($"Key: {AndroidPadKeys.Cap(key)} {Caption(key)}",
                                                         $"改键：{AndroidPadKeys.Cap(key)} {Caption(key)}");
    public static string Delete => T("Delete", "删除");
    public static string EditorHint => T(
        "Drag keys to move them; select one to resize, remap or delete it. The script waits and gets no input "
        + "meanwhile; a playing movie goes on.",
        "拖动按键调整位置；点选后可缩放、改键或删除。编辑期间游戏脚本暂停、不接收输入，正在播放的动画会继续。");
    public static string ChooseNewKey => T("Which key to add", "添加哪个键");
    public static string ChooseRemap => T("Change to which key", "改成哪个键");
    public static string Saved => T("Key layout saved", "按键布局已保存");
    public static string Restored => T("Default key layout restored", "已恢复默认按键布局");
}
