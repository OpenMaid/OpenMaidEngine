using Godot;
using Ome.Engine.Hosting;

public partial class AndroidMain
{
    private const int MouseFinger = int.MaxValue;
    private const int EmulatedEventDevice = -1;
    private const int ControlKey = 0x11;
    private readonly HashSet<int> _heldKeys = [];
    private readonly HashSet<int> _keysToClear = [];
    private AndroidInputRouter? _touch;
    private AndroidPoint _lastPointer;
    private ulong? _rightReleaseAt;
    private bool _mouseRight;
    private bool _skipHeld;
    private int _buttonsToClear;

    private AndroidInputRouter Touch => _touch ??= new AndroidInputRouter(
        (down, point) => SendPointerButton(0, down, point), SendPointerMove, () => TryClearButtons(1));

    public override void _Input(InputEvent input)
    {
        if (_waits == null || _paused || _exiting || _dialog != null || _startupPage != null || SafLibraryVisible
            || _padEditor != null) return;
        ulong now = Time.GetTicksMsec();
        switch (input)
        {
            case InputEventScreenTouch touch:
                RouteTouch(touch.Index, touch.Position, touch.Pressed, touch.IsCanceled(), now);
                break;
            case InputEventScreenDrag drag:
                if (!RouteOverlayDrag(drag.Index, drag.Position)) Touch.Drag(drag.Index, ToGamePoint(drag.Position), now);
                break;
            case InputEventMouseButton { Device: not EmulatedEventDevice } mouse:
                RouteMouse(mouse, now);
                break;
            case InputEventMouseMotion { Device: not EmulatedEventDevice } motion:
                if (motion.ButtonMask.HasFlag(MouseButtonMask.Left) && RouteOverlayDrag(MouseFinger, motion.Position)) break;
                AndroidPoint? point = ToGamePoint(motion.Position);
                Touch.Drag(MouseFinger, point, now);
                if (point is { } hover && !motion.ButtonMask.HasFlag(MouseButtonMask.Left)) SendPointerMove(hover);
                break;
            case InputEventKey key when !key.Echo && Win32VirtualKeyTranslator.TryTranslate(key, out int vk):
                RouteKey(vk, key.Pressed);
                break;
            default:
                return;
        }
        GetViewport().SetInputAsHandled();
    }

    private AndroidPoint? ToGamePoint(Vector2 position)
        => _canvas.TryMap(position.X, position.Y, out AndroidPoint point) ? point : null;

    private void RouteTouch(int index, Vector2 position, bool down, bool cancelled, ulong now)
    {
        if (RouteOverlay(index, position, down, cancelled)) return;
        if (cancelled)
        {
            Touch.Cancel(index);
            return;
        }
        if (down)
        {
            if (ServiceSilentInputClear()) Touch.Press(index, ToGamePoint(position), now);
        }
        else Touch.Release(index, ToGamePoint(position), now);
    }

    private void RouteMouse(InputEventMouseButton mouse, ulong now)
    {
        if (mouse.ButtonIndex == MouseButton.Left)
        {
            RouteTouch(MouseFinger, mouse.Position, mouse.Pressed, mouse.IsCanceled(), now);
            return;
        }
        AndroidPoint? point = ToGamePoint(mouse.Position);
        if (mouse.ButtonIndex == MouseButton.Right)
        {
            if (_rightReleaseAt != null) return;
            if (mouse.Pressed && point is { } inside && ServiceSilentInputClear())
            {
                _mouseRight = true;
                SendPointerButton(1, true, inside);
            }
            if (!mouse.Pressed && _mouseRight)
            {
                _mouseRight = false;
                if (point is { } end && !mouse.IsCanceled()) SendPointerButton(1, false, end);
                else TryClearButtons(2);
            }
        }
        else if (mouse.Pressed && point != null)
        {
            int steps = Math.Max(1, (int)Math.Round(mouse.Factor));
            if (mouse.ButtonIndex == MouseButton.WheelUp) _waits!.MouseWheel(120 * steps);
            if (mouse.ButtonIndex == MouseButton.WheelDown) _waits!.MouseWheel(-120 * steps);
        }
    }

    private void RouteKey(int key, bool down)
    {
        if (key == 0x1b)
        {
            if (down) OpenExitConfirmation();
            return;
        }
        if (down && !ServiceSilentInputClear()) return;
        bool changed = down ? _heldKeys.Add(key) : _heldKeys.Remove(key);
        // A key the virtual pad holds is already down in the engine: the keyboard adds no edge of its own.
        if (changed && (key != ControlKey || !_skipHeld) && _pad?.HoldsVirtualKey(key) != true) _waits!.Key(key, down);
    }

    private void SendPointerMove(AndroidPoint point)
    {
        _lastPointer = point;
        _waits?.PointerMoved(point.X, point.Y);
    }

    private void SendPointerButton(int button, bool down, AndroidPoint point)
    {
        _lastPointer = point;
        _waits?.MouseButton(button, down, point.X, point.Y);
    }

    private void RightClick()
    {
        if (_mouseRight || _rightReleaseAt != null || !ServiceSilentInputClear()) return;
        SendPointerButton(1, true, _lastPointer);
        _rightReleaseAt = Time.GetTicksMsec() + AndroidInputRouter.MinimumHoldMs;
    }

    private void ToggleSkip()
    {
        if (!ServiceSilentInputClear()) return;
        _skipHeld = !_skipHeld;
        if (!_heldKeys.Contains(ControlKey) && _pad?.HoldsVirtualKey(ControlKey) != true) _waits?.Key(ControlKey, _skipHeld);
    }

    private void ServiceInput()
    {
        if (!ServiceSilentInputClear()) return;
        ulong now = Time.GetTicksMsec();
        _touch?.Tick(now);
        _pad?.Tick(now);
        if (_rightReleaseAt is { } release && release <= now)
        {
            _rightReleaseAt = null;
            SendPointerButton(1, false, _lastPointer);
        }
        UpdateOverlayToggles();
    }

    private void TryClearButtons(int mask)
    {
        _buttonsToClear |= mask;
        ServiceSilentInputClear();
    }

    private void ClearInputSilently()
    {
        _keysToClear.UnionWith(_heldKeys);
        if (_skipHeld) _keysToClear.Add(ControlKey);
        // Virtual pad keys go up without edges too, so a dialog, the editor or a pause never leaves one held.
        _keysToClear.UnionWith(TakePadKeysForSilentClear());
        ResetInputState();
        TryClearButtons(3);
    }

    private bool ServiceSilentInputClear()
    {
        if (_waits == null || _vm == null || (_buttonsToClear == 0 && _keysToClear.Count == 0)) return true;
        var vm = _vm;
        // Apply the held-state changes on the VM thread without going through RouteMouseButton,
        // whose release can activate a click under CLICKONUP.
        bool cleared = _waits.TryInvoke(() =>
        {
            if (_buttonsToClear != 0) vm.UpdateMouseButtonState(_buttonsToClear, false);
            if ((_buttonsToClear & 1) != 0) vm.UpdatePhysicalMouseButtonState(0, false);
            if ((_buttonsToClear & 2) != 0) vm.UpdatePhysicalMouseButtonState(1, false);
            foreach (int key in _keysToClear) vm.UpdateKeyboardVirtualKeyState(key, false);
            return true;
        }, 8, out _);
        if (!cleared) return false;
        _buttonsToClear = 0;
        _keysToClear.Clear();
        return true;
    }

    private void ResetInputState()
    {
        _touch?.Reset();
        _overlayTouches.Clear();
        _heldKeys.Clear();
        _skipHeld = false;
        _mouseRight = false;
        _rightReleaseAt = null;
    }
}
