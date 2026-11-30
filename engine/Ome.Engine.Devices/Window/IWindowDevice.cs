namespace Ome.Engine.Devices;

/// <summary>
/// The game's window (engine layering spec §6.1, milestone 9): in a window, or fullscreen. The shell-services native
/// decides a switch (whether it happens, what it stores, what it launches) and tells the window to show it.
/// <para>Called on the front end's thread, where every switch is made: the menu, Alt+Enter, the maximize box, and the
/// frame service that takes op 0x2cf's request. Milestone 11 decides the threads.</para>
/// </summary>
public interface IWindowDevice
{
    /// <summary>Show the game in a window (with its menu bar) or fullscreen (without one).</summary>
    void ShowScreenMode(bool windowed);

    /// <summary>The game's area at the monitor's 96 dpi: the window's client below the menu bar, or the screen in
    /// fullscreen; null for a window that cannot say.</summary>
    (int Width, int Height)? GameAreaSize => null;

    /// <summary>Give a window's game area this size at 96 dpi, for this run, within the screen: now in a window, and
    /// at the next switch to one in fullscreen.</summary>
    void SizeWindowGameArea(int width, int height) { }

    /// <summary>Let the player size the window by its frame, or not (AGE 4.72's display:WindowFlexible).</summary>
    void ShowWindowSizeable(bool sizeable) { }
}
