using Godot;
using Ome.Engine.Devices;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Sys4;

public partial class AndroidMain : IWindowDevice, ICursorDevice
{
    private SubViewport? _gameViewport;
    private TextureRect? _gameView;
    private TextureRect? _softwareView;
    private GpuRetainedRenderer? _gpuRenderer;
    private ReferenceRenderer? _softwareRenderer;
    private Image? _softwareImage;
    private ImageTexture? _softwareTexture;
    private AndroidCanvasRect _canvas;
    private bool _preferGpu;

    private void SetupGameView(Sys4LogicalCanvas logical, bool preferGpu)
    {
        _preferGpu = preferGpu;
        var resolution = new Vector2I(logical.Width, logical.Height);
        _gameViewport = new SubViewport
        {
            Size = resolution,
            Disable3D = true,
            GuiDisableInput = true,
            RenderTargetUpdateMode = SubViewport.UpdateMode.Always,
        };
        AddChild(_gameViewport);
        var stage = new Node2D();
        _gameViewport.AddChild(stage);
        _softwareImage = Image.CreateEmpty(logical.Width, logical.Height, false, Image.Format.Rgba8);
        _softwareTexture = ImageTexture.CreateFromImage(_softwareImage);
        _softwareView = new TextureRect
        {
            Size = resolution,
            Texture = _softwareTexture,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            MouseFilter = MouseFilterEnum.Ignore,
            Material = new ShaderMaterial
            {
                Shader = new Shader { Code = "shader_type canvas_item; render_mode unshaded; void fragment() { COLOR.a = 1.0; }" },
            },
        };
        stage.AddChild(_softwareView);
        _gpuRenderer = new GpuRetainedRenderer(stage);
        _softwareRenderer = new ReferenceRenderer(logical);

        _gameView = new TextureRect
        {
            Texture = _gameViewport.GetTexture(),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            MouseFilter = MouseFilterEnum.Ignore,
            ZIndex = -1,
        };
        AddChild(_gameView);
        CreateTouchOverlay();
        LayoutGame();
    }

    private void LayoutGame()
    {
        if (_gameView == null || _gameViewport == null) return;
        var logical = _gameViewport.Size;
        // Reserve room for the shortcut columns on displays that have little natural pillarboxing.
        var (safeLeft, safeRight) = SafeInsets();
        _canvas = AndroidStageLayout.Canvas(Size.X, Size.Y, logical.X, logical.Y, Math.Max(safeLeft, safeRight));
        _gameView.Position = new Vector2((float)_canvas.X, (float)_canvas.Y);
        _gameView.Size = new Vector2((float)_canvas.Width, (float)_canvas.Height);
        LayoutTouchOverlay();
    }

    private void PresentFrame(FrameDescription frame)
    {
        bool gpu = _preferGpu && _gpuRenderer!.TryDraw(frame);
        _gpuRenderer!.Visible = gpu;
        _softwareView!.Visible = !gpu;
        if (gpu) return;
        ReferenceRenderer renderer = _softwareRenderer!;
        renderer.Draw(frame);
        _softwareImage!.SetData(renderer.Width, renderer.Height, false, Image.Format.Rgba8, renderer.Pixels);
        _softwareTexture!.Update(_softwareImage);
    }

    private void CloseGameView()
    {
        CloseTouchOverlay();
        _gpuRenderer?.Dispose();
        _gpuRenderer = null;
        if (_gameView != null)
        {
            _gameView.Hide();
            _gameView.Texture = null;
            _gameView.QueueFree();
            _gameView = null;
        }
        if (_gameViewport != null)
        {
            _gameViewport.RenderTargetUpdateMode = SubViewport.UpdateMode.Disabled;
            _gameViewport.QueueFree();
            _gameViewport = null;
        }
        _softwareView = null;
        _softwareTexture?.Dispose();
        _softwareTexture = null;
        _softwareImage?.Dispose();
        _softwareImage = null;
        _softwareRenderer = null;
    }

    void IWindowDevice.ShowScreenMode(bool windowed) => LayoutGame();
    (int Width, int Height)? IWindowDevice.GameAreaSize =>
        _gameViewport == null ? null : (_gameViewport.Size.X, _gameViewport.Size.Y);

    // Touch has no desktop cursor. The VM still owns its logical pointer position.
    void ICursorDevice.SetCursor(RgbaImage image, int hotspotX, int hotspotY) { }
    void ICursorDevice.ClearCursor() { }
    void ICursorDevice.WarpCursor(int x, int y) { }
}
