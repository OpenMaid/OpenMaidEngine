using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Ome.Engine.Devices;
using Ome.Engine.Diagnostics;
using Ome.Engine.Hosting;
using Ome.Engine.Model;
using Ome.Engine.Natives;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Xunit;
using static GraphicsTestSupport;

/// <summary>
/// AGE 4.85Q's op 0x1c9, the drawn cursor, and ops 0x262 and 0x263, a surface's pixel lock (docs/engine-re.md,
/// "天冥のコンキスタ against 天結いラビリンスマイスター, triaged").
/// </summary>
public class Age485QCursorAndPixelLockTests
{
    private const int Imm = 0;
    private const int Exit = 0x2, SetDrawnCursor = 0x1c9, Lock = 0x262, Unlock = 0x263, Fill = 0x20b;

    private static readonly OpcodeTable Table = OpcodeTableJson.Load(Paths.OpcodesJson, "SYS4485");

    private static Operand I(long value) => new(Imm, value);

    private static (VirtualMachine Vm, RecordingWaits Waits) Run(Action<VirtualMachine>? setup,
                                                                 params (int, Operand[])[] ops)
    {
        var waits = new RecordingWaits();
        Script script = ScriptAssembler.Assemble(Table, "GENMAPANEL.BIN", ops.Append((Exit, [])).ToList(), []);
        var vm = new VirtualMachine(script, Table, waits, new VmOptions(), build: EngineBuilds.Age485Q);
        setup?.Invoke(vm);
        vm.Run();
        return (vm, waits);
    }

    [Fact]
    public void OpOneC9GivesThePictureAndItsHotspotToTheCursor()
    {
        // GENMAPANEL: `1c9 0x5914 0 0` as it starts.
        var (vm, waits) = Run(null, (SetDrawnCursor, [I(0x5914), I(0), I(0)]),
                              (SetDrawnCursor, [I(7), I(3), I(5)]));

        Assert.Equal("exit", vm.HaltReason);
        Assert.Equal([(0x5914L, 0, 0), (7L, 3, 5)], waits.DrawnCursors);
    }

    [Fact]
    public void TheDrawnCursorIsThePictureAsThePointerWithItsHotspot()
    {
        // Record 1 a picture (served as a language package's PNG), record 2 none the catalog can draw.
        var catalog = Sys4AssetCatalog.Parse(SyntheticCatalog.Build(["SYSTEM4.BIN", "SO019A.AGF", "@"]));
        RgbaImage picture = Image(3, 2, (x, y) => [(byte)(x * 80), (byte)(y * 120), 7, 255]);
        var resources = new ResourceMap(catalog, new PngStore(PngWriter.Write(picture)));
        var cursor = new KeepingCursor();
        using var locator = new PageLocatorState("GENMAPANEL", null);
        IInputAndWaits waits = HeadlessNativesTests.Waits(locator, new FrameClock(), cursor: cursor,
                                                          resources: resources);

        waits.SetDrawnCursor(1, 2, 1);
        waits.SetDrawnCursor(2, 0, 0);   // no picture: the cursor stays
        waits.ClearCursorResource();

        Assert.Equal(["SetCursor 3x2 at (2, 1)", "ClearCursor"], cursor.Calls);
        Assert.Equal(picture.Pixels, cursor.Image!.Pixels);
    }

    [Fact]
    public void TheLockOnlyBatchesFillsAndTracesAnEmptySurface()
    {
        // DRAWMINIMAP: `262 0x4c`, the map's fills into 0x4c, `263 0x4c`; 0x4d was never made here.
        var (vm, waits) = Run(vm => vm.Graphics.CreateSurface(0x4c, 8, 8),
                              (Lock, [I(0x4c)]),
                              (Fill, [I(0x4c), I(0), I(0), I(4), I(4), I(0x80), I(0x112233)]),
                              (Unlock, [I(0x4c)]),
                              (Lock, [I(0x4d)]),
                              (Unlock, [I(0x4d)]));

        Assert.Equal("exit", vm.HaltReason);
        RgbaImage pixels = vm.Graphics.SurfacePixels(0x4c)!;
        int at = (1 * pixels.Width + 1) * 4;
        Assert.Equal(new byte[] { 0x11, 0x22, 0x33, 0x80 }, pixels.Pixels[at..(at + 4)]);
        Assert.Contains(waits.Warnings,
                        warning => warning.Contains("関数：LockTextureEx エラー：テクスチャが作成されていません． TEXTURE=77"));
        Assert.Contains(waits.Warnings,
                        warning => warning.Contains("関数：UnLockTextureEx エラー：テクスチャが作成されていません． TEXTURE=77"));
        Assert.DoesNotContain(waits.Warnings, warning => warning.Contains("TEXTURE=76"));
    }

    // Every record's bytes are the one PNG, served as a language package's picture is; the placeholder "@" has none.
    private sealed class PngStore(byte[] png) : IAssetStore
    {
        public Stream Open(AssetEntry entry) => new MemoryStream(ReadAll(entry));
        public byte[] ReadAll(AssetEntry entry)
            => entry.Name == "@" ? throw new FileNotFoundException(entry.Name) : png;
        public (byte[] Bytes, bool Png) ReadImage(AssetEntry entry) => (ReadAll(entry), true);
    }

    private sealed class KeepingCursor : ICursorDevice
    {
        public List<string> Calls { get; } = [];
        public RgbaImage? Image { get; private set; }

        public void SetCursor(RgbaImage image, int hotspotX, int hotspotY)
        {
            Image = image;
            Calls.Add($"SetCursor {image.Width}x{image.Height} at ({hotspotX}, {hotspotY})");
        }

        public void ClearCursor() => Calls.Add(nameof(ClearCursor));
        public void WarpCursor(int x, int y) => Calls.Add(nameof(WarpCursor));
        public void SetCursorShown(bool shown) => Calls.Add(nameof(SetCursorShown));
    }
}
