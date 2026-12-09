using Godot;
using Ome.Engine.Frontend.Shell;
using Ome.Engine.Modding;
using Ome.Engine.Profiles;
using Ome.Engine.Sys4;
using Ome.Engine.Vm;
using Ome.Mods.Packages;
using Ome.Scripting.Lua;
using System.Runtime.InteropServices;

public partial class AndroidMain
{
    private static string AndroidAbi => RuntimeInformation.ProcessArchitecture switch
    {
        Architecture.X64 => "x86_64",
        Architecture.Arm64 => "arm64-v8a",
        var arch => arch.ToString(),
    };

    private void CheckAndroidPackage(bool strict)
    {
        var table = OmeRuntimeMetadata.LoadOpcodeTable();
        if (table.Count != 558 || !table.TryGet(0x55, out string label, out int argc) || label != "mov" || argc != 2)
            throw new InvalidDataException("The embedded opcode table is invalid.");
        ReadOnlySpan<byte> bytes = [0x90, 0xed, 0x8f, 0x97, 0x90, 0x5f, 0x5a, 0x45, 0x52, 0x4f];
        const string sample = "戦女神ZERO";
        if (Sys4TextEncoding.Strict.GetString(bytes) != sample ||
            !Sys4TextEncoding.Strict.GetBytes(sample).AsSpan().SequenceEqual(bytes))
            throw new InvalidDataException("The CP932 round-trip check failed.");

        var policy = LoadAndroidTextPolicy();
        string font = CheckJapaneseGlyphs(policy);
        string chinese = CheckChineseGlyphs(policy);
        string renderer = RenderingServer.GetCurrentRenderingMethod();
        string driver = RenderingServer.GetCurrentRenderingDriverName();
        if (OS.HasFeature("android") &&
            (renderer != "gl_compatibility" || !driver.StartsWith("opengl3", StringComparison.Ordinal)))
            throw new InvalidOperationException($"Android requires Compatibility/OpenGL ES. Found {renderer}/{driver}.");

        bool media = AndroidFfmpegNative.TryGetAvailability(out string? reason);
        if (strict)
        {
            CheckCompiledPaths();
            if (!media) throw new InvalidDataException(reason);
        }
        GD.Print($"[android-smoke] ok=true abi={AndroidAbi} renderer={renderer}/{driver} opcodes={table.Count} " +
                 $"cp932=ok font=\"{font}\" chinese-font={chinese} text-policy={policy.Id} " +
                 $"ffmpeg={(media ? "4" : "headless")}");
    }

    private static void CheckCompiledPaths()
    {
        if (GameProfileRegistry.BuiltIn.Profiles.Length < 2 || ShellStrings.Embedded("en") is not { Count: > 0 })
            throw new InvalidDataException("The embedded profiles or shell strings did not load.");
        if (ShippedPackages.Ids.Count == 0) throw new InvalidDataException("The engine ships no packages.");
        foreach (string id in ShippedPackages.Ids)
        {
            using ModPackage? package = ShippedPackages.Open(id);
            if (package?.Id != id) throw new InvalidDataException($"The shipped package {id} did not open.");
        }
        if (!GameSession.FromJson(new GameSession().ToJson()).ToJson().StartsWith('{'))
            throw new InvalidDataException("A session snapshot did not round-trip.");
        using var lua = new LuaModRuntime();
        var check = lua.Check(new ModSource("smoke", "smoke.lua", "return 1 + 1"));
        if (check.Errors.Count != 0) throw new InvalidDataException($"Lua did not compile: {check.Errors[0].Message}");
    }
}
