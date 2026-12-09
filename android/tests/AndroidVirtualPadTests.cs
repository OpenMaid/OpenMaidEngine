using Ome.Engine.Hosting;

public sealed class AndroidVirtualPadTests
{
    private readonly List<(int Key, bool Down)> _edges = [];
    private readonly HashSet<int> _keyboard = [];

    private AndroidVirtualPad Pad() => new((key, down) => _edges.Add((key, down)), _keyboard.Contains);

    [Theory]
    [InlineData(AndroidPadKey.Up, 0x26)]
    [InlineData(AndroidPadKey.Down, 0x28)]
    [InlineData(AndroidPadKey.Left, 0x25)]
    [InlineData(AndroidPadKey.Right, 0x27)]
    [InlineData(AndroidPadKey.Confirm, 0x5a)]
    [InlineData(AndroidPadKey.Cancel, 0x58)]
    [InlineData(AndroidPadKey.FastForward, 0x43)]
    [InlineData(AndroidPadKey.Special, 0x10)]
    [InlineData(AndroidPadKey.PagePrevious, 0x21)]
    [InlineData(AndroidPadKey.PageNext, 0x22)]
    [InlineData(AndroidPadKey.Sub1, 0x09)]
    [InlineData(AndroidPadKey.Sub2, 0x51)]
    [InlineData(AndroidPadKey.Sub3, 0x20)]
    [InlineData(AndroidPadKey.Enter, 0x0d)]
    [InlineData(AndroidPadKey.Escape, 0x1b)]
    [InlineData(AndroidPadKey.Backspace, 0x08)]
    [InlineData(AndroidPadKey.Control, 0x11)]
    public void EachPadKeySendsTheWin32KeyTheEngineBinds(AndroidPadKey key, int virtualKey)
    {
        Assert.Equal(virtualKey, AndroidPadKeys.VirtualKey(key));
        Assert.Contains(key, AndroidPadKeys.Mappable);
        Assert.NotEqual("", AndroidPadKeys.Cap(key));
    }

    [Fact]
    public void TheSystem4KeysReachTheirLogicalActions()
    {
        // SYSTEM4's mapping (docs/engine-re.md, "Logical input-action configuration"): Z confirm, C fast-forward,
        // X cancel, PageUp and PageDown 8 and 9, over the native arrows.
        var bindings = new Ome.Engine.Model.InputBindings();
        bindings.SetActionCount(10);
        bindings.MapKeyboardScanCode(4, 0x2c);
        bindings.MapKeyboardScanCode(6, 0x2e);
        bindings.MapKeyboardScanCode(7, 0x2d);
        bindings.MapKeyboardScanCode(8, 0xc9);
        bindings.MapKeyboardScanCode(9, 0xd1);
        (AndroidPadKey Key, int Action)[] expected =
        [
            (AndroidPadKey.Up, 0), (AndroidPadKey.Right, 1), (AndroidPadKey.Down, 2), (AndroidPadKey.Left, 3),
            (AndroidPadKey.Confirm, 4), (AndroidPadKey.Sub3, 5), (AndroidPadKey.FastForward, 6),
            (AndroidPadKey.Cancel, 7), (AndroidPadKey.PagePrevious, 8), (AndroidPadKey.PageNext, 9),
        ];
        foreach (var (key, action) in expected)
            Assert.Equal(action, bindings.KeyboardAction(AndroidPadKeys.VirtualKey(key)));
    }

    [Theory]
    [InlineData(10, 0, new[] { AndroidPadKey.Right })]
    [InlineData(-10, 0, new[] { AndroidPadKey.Left })]
    [InlineData(0, -10, new[] { AndroidPadKey.Up })]
    [InlineData(0, 10, new[] { AndroidPadKey.Down })]
    [InlineData(10, -10, new[] { AndroidPadKey.Up, AndroidPadKey.Right })]
    [InlineData(-10, 10, new[] { AndroidPadKey.Down, AndroidPadKey.Left })]
    [InlineData(10, -2, new[] { AndroidPadKey.Right })]
    [InlineData(1, 1, new AndroidPadKey[0])]
    public void TheDPadHasEightSectorsAndADeadZone(double dx, double dy, AndroidPadKey[] keys)
        => Assert.Equal(keys.Order(), AndroidPadKeys.DirectionsAt(dx, dy, 3).Order());

    [Fact]
    public void HoldingAndReleasingSendsOneEdgeEach()
    {
        var pad = Pad();
        pad.Set(1, [AndroidPadKey.Confirm], 0);
        pad.Tick(500);
        Assert.Equal([(0x5a, true)], _edges);
        pad.Release(1, 600);
        Assert.Equal([(0x5a, true), (0x5a, false)], _edges);
        Assert.False(pad.Any);
    }

    [Fact]
    public void AShortTapStaysDownForTheMinimumHold()
    {
        var pad = Pad();
        pad.Set(1, [AndroidPadKey.Cancel], 100);
        pad.Release(1, 101);
        pad.Tick(147);
        Assert.Equal([(0x58, true)], _edges);
        pad.Tick(148);
        Assert.Equal([(0x58, true), (0x58, false)], _edges);
    }

    [Fact]
    public void ARepeatedTapFinishesThePendingReleaseFirst()
    {
        var pad = Pad();
        pad.Set(1, [AndroidPadKey.Confirm], 0);
        pad.Release(1, 5);
        pad.Set(2, [AndroidPadKey.Confirm], 10);
        Assert.Equal([(0x5a, true), (0x5a, false), (0x5a, true)], _edges);
    }

    [Fact]
    public void TwoFingersHoldIndependentKeysTogether()
    {
        var pad = Pad();
        pad.Set(1, [AndroidPadKey.Right], 0);
        pad.Set(2, [AndroidPadKey.FastForward], 10);
        pad.Release(1, 200);
        Assert.True(pad.IsPressed(AndroidPadKey.FastForward));
        pad.Release(2, 300);
        Assert.Equal([(0x27, true), (0x43, true), (0x27, false), (0x43, false)], _edges);
    }

    [Fact]
    public void TwoFingersOnOneKeyReleaseItOnlyWhenBothLift()
    {
        var pad = Pad();
        pad.Set(1, [AndroidPadKey.Confirm], 0);
        pad.Set(2, [AndroidPadKey.Confirm], 0);
        pad.Release(1, 100);
        Assert.Equal([(0x5a, true)], _edges);
        pad.Release(2, 100);
        Assert.Equal([(0x5a, true), (0x5a, false)], _edges);
    }

    [Fact]
    public void SlidingTheDPadChangesOnlyTheDirectionsThatChange()
    {
        var pad = Pad();
        pad.Set(1, [AndroidPadKey.Up], 0);
        pad.Set(1, [AndroidPadKey.Up, AndroidPadKey.Right], 100);
        pad.Set(1, [AndroidPadKey.Right], 200);
        pad.Set(1, [], 300);
        Assert.Equal([(0x26, true), (0x27, true), (0x26, false), (0x27, false)], _edges);
        Assert.True(pad.Owns(1));
        pad.Release(1, 400);
        Assert.False(pad.Owns(1));
    }

    [Fact]
    public void AKeyTheKeyboardHoldsSendsNoEdgeOfItsOwn()
    {
        var pad = Pad();
        _keyboard.Add(0x5a);
        pad.Set(1, [AndroidPadKey.Confirm], 0);
        pad.Release(1, 100);
        Assert.Empty(_edges);
    }

    [Fact]
    public void TwoPadKeysSharingAVirtualKeyShareItsEdges()
    {
        var pad = Pad();
        pad.Set(1, [AndroidPadKey.Up], 0);
        pad.Set(2, [AndroidPadKey.Up], 0);
        Assert.True(pad.HoldsVirtualKey(0x26));
        pad.Release(1, 100);
        pad.Release(2, 100);
        Assert.Equal([(0x26, true), (0x26, false)], _edges);
    }

    [Fact]
    public void ASilentClearForgetsEverythingWithoutEdges()
    {
        var pad = Pad();
        pad.Set(1, [AndroidPadKey.Left, AndroidPadKey.Up], 0);
        pad.Set(2, [AndroidPadKey.Confirm], 0);
        pad.Release(2, 1); // pending release
        _edges.Clear();
        int[] cleared = pad.TakeForSilentClear();
        Assert.Equal(new[] { 0x25, 0x26, 0x5a }, cleared.Order());
        Assert.False(pad.Any);
        pad.Tick(1000);
        pad.Release(1, 1000);
        Assert.Empty(_edges);
    }

    [Fact]
    public void ReleaseAllSendsOrdinaryReleases()
    {
        var pad = Pad();
        pad.Set(1, [AndroidPadKey.Down], 0);
        pad.Set(2, [AndroidPadKey.Special], 0);
        pad.ReleaseAll(500);
        Assert.Equal(4, _edges.Count);
        Assert.False(pad.Any);
    }
}

public sealed class AndroidPadLayoutTests
{
    [Theory]
    [InlineData(1920, 1080)]
    [InlineData(2400, 1080)]
    [InlineData(1024, 768)]
    [InlineData(1280, 720)]
    public void TheDefaultPadFitsOnScreenWithoutOverlaps(double width, double height)
    {
        var items = AndroidPadLayout.Default(width, height, 30, 30);
        Assert.Equal(10, items.Length);
        Assert.Single(items, item => item.Kind == AndroidPadItemKind.DPad);
        Assert.Equal(AndroidPadKeys.Actions.Order(), items.Where(i => i.Kind == AndroidPadItemKind.Key).Select(i => i.Key).Order());
        var places = items.Select(item => AndroidPadLayout.Place(item, width, height, 30, 30)).ToArray();
        foreach (var p in places)
        {
            Assert.InRange(p.CenterX - p.Radius, 29.9, width);
            Assert.InRange(p.CenterX + p.Radius, 0, width - 29.9);
            Assert.InRange(p.CenterY - p.Radius, 0, height);
            Assert.InRange(p.CenterY + p.Radius, 0, height);
        }
        for (int i = 0; i < places.Length; i++)
            for (int j = i + 1; j < places.Length; j++)
            {
                double dx = places[i].CenterX - places[j].CenterX, dy = places[i].CenterY - places[j].CenterY;
                Assert.True(Math.Sqrt(dx * dx + dy * dy) >= places[i].Radius + places[j].Radius - 0.01, $"{i} overlaps {j}");
            }
    }

    [Fact]
    public void AControlNearTheEdgeIsPulledBackInsideOnAnotherScreen()
    {
        var item = new AndroidPadItem(AndroidPadItemKind.Key, AndroidPadKey.Confirm, 1, 1, 0.2);
        var place = AndroidPadLayout.Place(item, 800, 600, 0, 40);
        Assert.Equal(800 - 40 - 60, place.CenterX, 3);
        Assert.Equal(600 - 60, place.CenterY, 3);
    }

    [Fact]
    public void HitTestingPrefersTheNearestControlAndAllowsSomeSlop()
    {
        AndroidPadItem[] items =
        [
            new(AndroidPadItemKind.Key, AndroidPadKey.Confirm, 0.5, 0.5, 0.1),
            new(AndroidPadItemKind.Key, AndroidPadKey.Cancel, 0.6, 0.5, 0.1),
        ];
        Assert.Equal(0, AndroidPadLayout.HitTest(items, 1000, 1000, 500, 500));
        Assert.Equal(1, AndroidPadLayout.HitTest(items, 1000, 1000, 590, 500));
        Assert.Equal(0, AndroidPadLayout.HitTest(items, 1000, 1000, 500, 556)); // within 15 % slop
        Assert.Equal(-1, AndroidPadLayout.HitTest(items, 1000, 1000, 500, 600));
    }

    [Fact]
    public void ADPadTouchHoldsDirectionsAndAButtonItsKey()
    {
        var dpad = new AndroidPadItem(AndroidPadItemKind.DPad, AndroidPadKey.Up, 0.5, 0.5, 0.3);
        var place = AndroidPadLayout.Place(dpad, 1000, 1000);
        Assert.Equal([AndroidPadKey.Left], AndroidPadLayout.KeysAt(dpad, place, 380, 500));
        Assert.Empty(AndroidPadLayout.KeysAt(dpad, place, 505, 500));
        var key = dpad with { Kind = AndroidPadItemKind.Key, Key = AndroidPadKey.Sub2 };
        Assert.Equal([AndroidPadKey.Sub2], AndroidPadLayout.KeysAt(key, place, 0, 0));
    }

    [Fact]
    public void ColumnsStayClearOfADisplayCutout()
    {
        var canvas = AndroidStageLayout.Canvas(2400, 1080, 1280, 720, safe: 90);
        var left = AndroidStageLayout.Column(canvas, 2400, 1080, 4, right: false, safe: 90);
        var right = AndroidStageLayout.Column(canvas, 2400, 1080, 5, right: true, safe: 90);
        Assert.All(left, r => Assert.True(r.X >= 90 && r.X + r.Width <= canvas.X));
        Assert.All(right, r => Assert.True(r.X >= canvas.X + canvas.Width && r.X + r.Width <= 2400 - 90));
    }

    [Theory]
    [InlineData(1920, 1080, 1280, 720)]
    [InlineData(2400, 1080, 800, 600)]
    [InlineData(1024, 768, 800, 600)]
    public void TopAlignedColumnsClearTheDefaultPad(double width, double height, int logicalWidth, int logicalHeight)
    {
        var canvas = AndroidStageLayout.Canvas(width, height, logicalWidth, logicalHeight);
        var pad = AndroidPadLayout.Default(width, height)
            .Select(item => AndroidPadLayout.Place(item, width, height)).ToArray();
        foreach (bool right in new[] { false, true })
        {
            var rects = AndroidStageLayout.Column(canvas, width, height, right ? 6 : 4, right, top: true);
            Assert.True(rects[0].Y < height * 0.03);
            foreach (var rect in rects)
                foreach (var key in pad)
                {
                    bool apart = rect.X > key.CenterX + key.Radius || rect.X + rect.Width < key.CenterX - key.Radius
                                 || rect.Y > key.CenterY + key.Radius || rect.Y + rect.Height < key.CenterY - key.Radius;
                    Assert.True(apart, $"{rect} covers a pad key at {key}");
                }
        }
    }
}

public sealed class AndroidOverlayPrefsTests
{
    [Fact]
    public void DefaultsShowTheToolsButNotThePad()
    {
        var prefs = AndroidOverlayPrefs.Parse(null);
        Assert.False(prefs.VirtualKeys);
        Assert.False(prefs.Hidden);
        Assert.Equal(1, prefs.Opacity);
        Assert.Null(prefs.Layout);
    }

    [Fact]
    public void SettingsAndALayoutRoundTrip()
    {
        var prefs = new AndroidOverlayPrefs(true, true, 2,
        [
            new(AndroidPadItemKind.DPad, AndroidPadKey.Up, 0.1, 0.8, 0.3),
            new(AndroidPadItemKind.Key, AndroidPadKey.Escape, 0.9, 0.85, 0.12),
        ]);
        var read = AndroidOverlayPrefs.Parse(prefs.Serialize());
        Assert.True(read.VirtualKeys);
        Assert.True(read.Hidden);
        Assert.Equal(2, read.Opacity);
        Assert.Equal(prefs.Layout, read.Layout);
    }

    [Fact]
    public void SaveAndLoadUseTheGameDirectory()
    {
        string directory = Path.Combine(Path.GetTempPath(), "ome-overlay-" + Guid.NewGuid().ToString("N"));
        try
        {
            Assert.Equal(new AndroidOverlayPrefs(), AndroidOverlayPrefs.Load(directory));
            new AndroidOverlayPrefs(VirtualKeys: true).Save(directory);
            Assert.True(AndroidOverlayPrefs.Load(directory).VirtualKeys);
            Assert.False(File.Exists(Path.Combine(directory, AndroidOverlayPrefs.FileName + ".tmp")));
        }
        finally
        {
            if (Directory.Exists(directory)) Directory.Delete(directory, true);
        }
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("[]")]
    [InlineData("{\"virtualKeys\":\"yes\",\"opacity\":9}")]
    public void DamagedSettingsFallBackField(string json)
    {
        var prefs = AndroidOverlayPrefs.Parse(json);
        Assert.False(prefs.VirtualKeys);
        Assert.InRange(prefs.Opacity, 0, 2);
    }

    [Theory]
    [InlineData("{\"virtualKeys\":true,\"layout\":[{\"kind\":\"key\",\"key\":\"Nope\",\"x\":0.5,\"y\":0.5,\"size\":0.1}]}")]
    [InlineData("{\"virtualKeys\":true,\"layout\":[{\"kind\":\"key\",\"key\":\"Confirm\",\"x\":\"a\",\"y\":0.5,\"size\":0.1}]}")]
    [InlineData("{\"virtualKeys\":true,\"layout\":[{\"kind\":3}]}")]
    [InlineData("{\"virtualKeys\":true,\"layout\":[{\"kind\":\"wheel\",\"x\":0.5,\"y\":0.5,\"size\":0.1}]}")]
    public void ADamagedLayoutFallsBackToTheDefaultPad(string json)
    {
        var prefs = AndroidOverlayPrefs.Parse(json);
        Assert.True(prefs.VirtualKeys);
        Assert.Null(prefs.Layout);
    }

    [Fact]
    public void OutOfRangeValuesAreClampedAndTooManyItemsRejected()
    {
        var read = AndroidOverlayPrefs.Parse(
            "{\"layout\":[{\"kind\":\"key\",\"key\":\"Confirm\",\"x\":7,\"y\":-1,\"size\":5}]}");
        var item = Assert.Single(read.Layout!);
        Assert.Equal((1.0, 0.0, AndroidPadLayout.MaximumKeySize), (item.X, item.Y, item.Size));
        string many = string.Join(",", Enumerable.Repeat("{\"kind\":\"dpad\",\"x\":0.5,\"y\":0.5,\"size\":0.3}", 25));
        Assert.Null(AndroidOverlayPrefs.Parse("{\"layout\":[" + many + "]}").Layout);
    }

    [Fact]
    public void OversizedFilesAreIgnored()
        => Assert.Equal(new AndroidOverlayPrefs(),
            AndroidOverlayPrefs.Parse("{\"virtualKeys\":true,\"x\":\"" + new string('a', 70000) + "\"}"));
}

public sealed class AndroidPadEditorTests
{
    private static readonly AndroidPadItem[] Defaults = AndroidPadLayout.Default(1920, 1080);

    [Fact]
    public void AnUntouchedDefaultSavesAsNoLayout()
    {
        var editor = new AndroidPadEditor(null, Defaults);
        Assert.False(editor.Changed);
        Assert.Null(editor.Result);
    }

    [Fact]
    public void MovingResizingAndRemappingChangeOnlyTheSelectedControl()
    {
        var editor = new AndroidPadEditor(null, Defaults);
        int index = Array.FindIndex(Defaults, i => i.Key == AndroidPadKey.Confirm && i.Kind == AndroidPadItemKind.Key);
        editor.Select(index);
        editor.MoveTo(0.3, 0.4);
        editor.Grow();
        editor.Remap(AndroidPadKey.Enter);
        var result = editor.Result!;
        Assert.Equal(Defaults.Length, result.Count);
        Assert.Equal((0.3, 0.4, AndroidPadKey.Enter), (result[index].X, result[index].Y, result[index].Key));
        Assert.True(result[index].Size > Defaults[index].Size);
        for (int i = 0; i < Defaults.Length; i++)
            if (i != index) Assert.Equal(Defaults[i], result[i]);
    }

    [Fact]
    public void SizesStayInRange()
    {
        var editor = new AndroidPadEditor(null, Defaults);
        editor.Select(0); // the d-pad
        for (int i = 0; i < 40; i++) editor.Grow();
        Assert.Equal(AndroidPadLayout.MaximumDPadSize, editor.Items[0].Size);
        for (int i = 0; i < 80; i++) editor.Shrink();
        Assert.Equal(AndroidPadLayout.MinimumDPadSize, editor.Items[0].Size);
        editor.Remap(AndroidPadKey.Confirm); // a d-pad has no key to remap
        Assert.Equal(AndroidPadItemKind.DPad, editor.Items[0].Kind);
    }

    [Fact]
    public void AddingAndRemovingRespectTheLimit()
    {
        var editor = new AndroidPadEditor([], Defaults);
        Assert.Equal(-1, editor.Selected);
        for (int i = 0; i < AndroidPadLayout.MaximumItems; i++) Assert.True(editor.Add(AndroidPadItemKind.Key, AndroidPadKey.Sub2));
        Assert.False(editor.Add(AndroidPadItemKind.DPad));
        editor.RemoveSelected();
        Assert.Equal(AndroidPadLayout.MaximumItems - 1, editor.Items.Count);
        Assert.Equal(editor.Items.Count - 1, editor.Selected);
        Assert.True(editor.Add(AndroidPadItemKind.DPad));
        Assert.Equal(AndroidPadItemKind.DPad, editor.Items[^1].Kind);
    }

    [Fact]
    public void ResetGoesBackToTheDefaultAndSavesNoLayout()
    {
        var editor = new AndroidPadEditor([new(AndroidPadItemKind.Key, AndroidPadKey.Sub1, 0.1, 0.1, 0.1)], Defaults);
        Assert.NotNull(editor.Result);
        editor.ResetToDefault();
        Assert.Equal(Defaults, editor.Items);
        Assert.Null(editor.Result);
        editor.Shrink();
        Assert.NotNull(editor.Result);
    }
}
