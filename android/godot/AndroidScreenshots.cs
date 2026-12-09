using Godot;
using static Ome.Android.Hosting.AndroidUiText;

public partial class AndroidMain
{
    private void SaveAndroidScreenshot()
    {
        if (_gameViewport == null) return;
        try
        {
            const string folder = "user://screenshots";
            Directory.CreateDirectory(ProjectSettings.GlobalizePath(folder));
            string name = $"{DateTime.UtcNow:yyyyMMdd-HHmmss-fff}-{Time.GetTicksMsec()}.png";
            string path = $"{folder}/{name}";
            using Image image = _gameViewport.GetTexture().GetImage();
            if (image.IsEmpty()) throw new IOException(T("The game has not rendered a frame.", "游戏尚未渲染画面。"));
            Error error = image.SavePng(path);
            if (error != Error.Ok) throw new IOException(error.ToString());
            GD.Print($"[android-screenshot] {path}");
            ShowScreenshotNotice(T("Screenshot saved", "截图已保存"));
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            GD.PushWarning($"[android-screenshot] {error.Message}");
            ShowScreenshotNotice(T("Screenshot failed", "截图失败"));
        }
    }

    private void ShowScreenshotNotice(string message)
    {
        var center = new CenterContainer { MouseFilter = MouseFilterEnum.Ignore, ZIndex = 10 };
        AddChild(center);
        center.SetAnchorsAndOffsetsPreset(LayoutPreset.BottomWide);
        center.OffsetTop = -InterfacePixels(72);
        var toast = new PanelContainer { MouseFilter = MouseFilterEnum.Ignore };
        toast.AddThemeStyleboxOverride("panel", AndroidUiStyle.Box(AndroidUiStyle.Raised with { A = 0.94f },
            AndroidUiStyle.Border, InterfacePixels(1), InterfacePixels(18), InterfacePixels(18), InterfacePixels(8)));
        center.AddChild(toast);
        toast.AddChild(new Label { Text = message });
        Tween fade = center.CreateTween();
        fade.TweenInterval(1.4);
        fade.TweenProperty(center, "modulate:a", 0f, 0.25);
        fade.TweenCallback(Callable.From(center.QueueFree));
    }
}
