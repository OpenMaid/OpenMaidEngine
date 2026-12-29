namespace Ome.Engine.Hosting;

/// <summary>
/// The virtual pad's keys. Each sends one Win32 virtual key through the same path as a physical keyboard, so both the
/// scripts' logical actions (ops 0xff/0x100, which read the keyboard-to-action table) and direct key polls (op 0x10e,
/// GetAsyncKeyState) see it. The native input manager binds the arrows to actions 0-3, Enter to 4, Space to 5 and
/// Backspace to 6; SYSTEM4 adds Z to action 4 (confirm), C and Ctrl to 6 (held fast-forward), X to 7 (cancel), PageUp
/// and PageDown to 8 and 9. Later games add Shift, Tab and Q on their key settings page.
/// </summary>
public enum AndroidPadKey
{
    Up, Down, Left, Right,
    Confirm, Cancel, FastForward, Special,
    PagePrevious, PageNext,
    Sub1, Sub2, Sub3,
    Enter, Escape, Backspace, Control,
}

internal static class AndroidPadKeys
{
    public static readonly AndroidPadKey[] Directions =
        [AndroidPadKey.Up, AndroidPadKey.Down, AndroidPadKey.Left, AndroidPadKey.Right];

    public static readonly AndroidPadKey[] Actions =
    [
        AndroidPadKey.Confirm, AndroidPadKey.Cancel, AndroidPadKey.FastForward, AndroidPadKey.Special,
        AndroidPadKey.PagePrevious, AndroidPadKey.PageNext, AndroidPadKey.Sub1, AndroidPadKey.Sub2, AndroidPadKey.Sub3,
    ];

    /// <summary>Every key a pad button may send, in the order the mapping list shows them.</summary>
    public static readonly AndroidPadKey[] Mappable =
    [
        AndroidPadKey.Confirm, AndroidPadKey.Cancel, AndroidPadKey.FastForward, AndroidPadKey.Special,
        AndroidPadKey.PagePrevious, AndroidPadKey.PageNext, AndroidPadKey.Sub1, AndroidPadKey.Sub2, AndroidPadKey.Sub3,
        AndroidPadKey.Enter, AndroidPadKey.Escape, AndroidPadKey.Backspace, AndroidPadKey.Control,
        AndroidPadKey.Up, AndroidPadKey.Down, AndroidPadKey.Left, AndroidPadKey.Right,
    ];

    public static int VirtualKey(AndroidPadKey key) => key switch
    {
        AndroidPadKey.Up => 0x26,
        AndroidPadKey.Down => 0x28,
        AndroidPadKey.Left => 0x25,
        AndroidPadKey.Right => 0x27,
        AndroidPadKey.Confirm => 0x5a, // Z
        AndroidPadKey.Cancel => 0x58, // X
        AndroidPadKey.FastForward => 0x43, // C
        AndroidPadKey.Special => 0x10, // Shift
        AndroidPadKey.PagePrevious => 0x21, // PageUp
        AndroidPadKey.PageNext => 0x22, // PageDown
        AndroidPadKey.Sub1 => 0x09, // Tab
        AndroidPadKey.Sub2 => 0x51, // Q
        AndroidPadKey.Sub3 => 0x20, // Space
        AndroidPadKey.Enter => 0x0d,
        AndroidPadKey.Escape => 0x1b, // sent to the game; the shell's own Esc opens the exit menu instead
        AndroidPadKey.Backspace => 0x08,
        AndroidPadKey.Control => 0x11,
        _ => throw new ArgumentOutOfRangeException(nameof(key)),
    };

    /// <summary>The key cap, as the games print it next to their prompts.</summary>
    public static string Cap(AndroidPadKey key) => key switch
    {
        AndroidPadKey.Confirm => "Z",
        AndroidPadKey.Cancel => "X",
        AndroidPadKey.FastForward => "C",
        AndroidPadKey.Special => "Shift",
        AndroidPadKey.PagePrevious => "PgUp",
        AndroidPadKey.PageNext => "PgDn",
        AndroidPadKey.Sub1 => "Tab",
        AndroidPadKey.Sub2 => "Q",
        AndroidPadKey.Sub3 => "Space",
        AndroidPadKey.Enter => "Enter",
        AndroidPadKey.Escape => "Esc",
        AndroidPadKey.Backspace => "BS",
        AndroidPadKey.Control => "Ctrl",
        AndroidPadKey.Up => "↑",
        AndroidPadKey.Down => "↓",
        AndroidPadKey.Left => "←",
        AndroidPadKey.Right => "→",
        _ => "",
    };

    /// <summary>
    /// The directions a d-pad touch at (<paramref name="dx"/>, <paramref name="dy"/>) from the pad's centre holds:
    /// none inside the dead zone, else one of eight 45-degree sectors, a diagonal holding two keys. Y grows downward.
    /// </summary>
    public static AndroidPadKey[] DirectionsAt(double dx, double dy, double deadZone)
    {
        if (dx * dx + dy * dy <= deadZone * deadZone) return [];
        double degrees = Math.Atan2(-dy, dx) * 180 / Math.PI; // 0 right, 90 up
        int sector = (int)Math.Floor(((degrees + 360 + 22.5) % 360) / 45);
        return sector switch
        {
            0 => [AndroidPadKey.Right],
            1 => [AndroidPadKey.Up, AndroidPadKey.Right],
            2 => [AndroidPadKey.Up],
            3 => [AndroidPadKey.Up, AndroidPadKey.Left],
            4 => [AndroidPadKey.Left],
            5 => [AndroidPadKey.Down, AndroidPadKey.Left],
            6 => [AndroidPadKey.Down],
            _ => [AndroidPadKey.Down, AndroidPadKey.Right],
        };
    }
}

/// <summary>
/// Which pad keys each finger holds, and the key edges that result. Several fingers may hold the same key, and a key a
/// physical keyboard already holds sends no edge of its own (<paramref name="heldElsewhere"/>). A key released within
/// <see cref="MinimumHoldMs"/> of its press stays down until <see cref="Tick"/> reaches that time, so games that poll
/// the held state at frame rate still see a short tap.
/// </summary>
internal sealed class AndroidVirtualPad(Action<int, bool> key, Func<int, bool> heldElsewhere)
{
    public const ulong MinimumHoldMs = AndroidInputRouter.MinimumHoldMs;
    private readonly Dictionary<int, HashSet<AndroidPadKey>> _fingers = [];
    private readonly Dictionary<AndroidPadKey, ulong> _down = [];
    private readonly HashSet<AndroidPadKey> _pendingUp = [];

    /// <summary>Whether <paramref name="finger"/> is a pad touch, even one that holds no key right now.</summary>
    public bool Owns(int finger) => _fingers.ContainsKey(finger);

    /// <summary>Whether the pad holds <paramref name="virtualKey"/> down in the engine.</summary>
    public bool HoldsVirtualKey(int virtualKey) => _down.Keys.Any(k => AndroidPadKeys.VirtualKey(k) == virtualKey);

    /// <summary>Whether a finger holds <paramref name="padKey"/>, for drawing it pressed.</summary>
    public bool IsPressed(AndroidPadKey padKey) => _fingers.Values.Any(keys => keys.Contains(padKey));

    public bool Any => _fingers.Count != 0 || _down.Count != 0;

    /// <summary>Starts or moves a pad touch: <paramref name="finger"/> now holds exactly <paramref name="keys"/>.</summary>
    public void Set(int finger, IEnumerable<AndroidPadKey> keys, ulong now)
    {
        var next = keys.ToHashSet();
        if (!_fingers.TryGetValue(finger, out var held)) _fingers[finger] = held = [];
        var released = held.Except(next).ToArray();
        var pressed = next.Except(held).ToArray();
        held.Clear();
        held.UnionWith(next);
        foreach (var padKey in released) ReleaseIfUnheld(padKey, now);
        foreach (var padKey in pressed) Press(padKey, now);
    }

    /// <summary>Ends a pad touch, releasing what it held.</summary>
    public void Release(int finger, ulong now)
    {
        if (!_fingers.Remove(finger, out var held)) return;
        foreach (var padKey in held) ReleaseIfUnheld(padKey, now);
    }

    /// <summary>Ends every pad touch with ordinary key-up edges, as when the pad is hidden.</summary>
    public void ReleaseAll(ulong now)
    {
        foreach (int finger in _fingers.Keys.ToArray()) Release(finger, now);
    }

    public void Tick(ulong now)
    {
        foreach (var padKey in _pendingUp.ToArray())
        {
            if (now - _down[padKey] < MinimumHoldMs) continue;
            _pendingUp.Remove(padKey);
            SendUp(padKey);
        }
    }

    /// <summary>
    /// Forgets every touch and returns the virtual keys still down in the engine, for the caller to clear without
    /// edges (a dialog, the app pausing): no key-up is sent.
    /// </summary>
    public int[] TakeForSilentClear()
    {
        int[] keys = _down.Keys.Select(AndroidPadKeys.VirtualKey).Distinct().ToArray();
        _fingers.Clear();
        _down.Clear();
        _pendingUp.Clear();
        return keys;
    }

    private void Press(AndroidPadKey padKey, ulong now)
    {
        if (_down.ContainsKey(padKey))
        {
            // Still down: either held by another finger, or a short tap's release is pending. Finish the pending tap
            // first so the second press has its own edge.
            if (!_pendingUp.Remove(padKey)) return;
            SendUp(padKey);
        }
        _down[padKey] = now;
        int virtualKey = AndroidPadKeys.VirtualKey(padKey);
        if (!heldElsewhere(virtualKey) && !OtherPadKeyHolds(padKey, virtualKey)) key(virtualKey, true);
    }

    private void ReleaseIfUnheld(AndroidPadKey padKey, ulong now)
    {
        if (IsPressed(padKey) || !_down.TryGetValue(padKey, out ulong at)) return;
        if (now - at < MinimumHoldMs)
        {
            _pendingUp.Add(padKey);
            return;
        }
        SendUp(padKey);
    }

    private void SendUp(AndroidPadKey padKey)
    {
        _down.Remove(padKey);
        int virtualKey = AndroidPadKeys.VirtualKey(padKey);
        if (!heldElsewhere(virtualKey) && !OtherPadKeyHolds(padKey, virtualKey)) key(virtualKey, false);
    }

    private bool OtherPadKeyHolds(AndroidPadKey padKey, int virtualKey)
        => _down.Keys.Any(k => k != padKey && AndroidPadKeys.VirtualKey(k) == virtualKey);
}
