using Ome.Launcher.Core;

namespace Ome.Launcher.ViewModels;

/// <summary>The window's words for a rendering method, a graphics driver and a pair that does not go together
/// (<see cref="RenderingChoice"/>, launcher spec §8.5).</summary>
public static class RenderingText
{
    public static string Method(LauncherStrings s, string method) => s[$"rendering.method-{method}"];
    public static string Driver(LauncherStrings s, string driver) => s[$"rendering.driver-{driver}"];

    /// <summary>The methods a dropdown offers: <paramref name="first"/> for <see cref="RenderingChoice.Default"/>, then
    /// Mobile and Compatibility. Forward+ draws what Mobile draws and holds more memory, so it is offered only where
    /// the file already names it (<paramref name="current"/>).</summary>
    public static IReadOnlyList<OptionChoice> Methods(LauncherStrings s, string first, string current)
        => [.. RenderingChoice.Methods
            .Where(method => method != RenderingChoice.ForwardPlus || current == RenderingChoice.ForwardPlus)
            .Select(method => new OptionChoice(method, method == RenderingChoice.Default ? first : Method(s, method)))];

    /// <summary>The drivers a dropdown offers: <paramref name="first"/> for <see cref="RenderingChoice.Default"/>, then
    /// each driver; Direct3D 12 on Windows, or where the file already names it.</summary>
    public static IReadOnlyList<OptionChoice> Drivers(LauncherStrings s, string first, string current, OmePlatform platform)
        => [.. RenderingChoice.Drivers
            .Where(driver => driver != RenderingChoice.Direct3D12 || platform == OmePlatform.Windows
                                                                  || current == RenderingChoice.Direct3D12)
            .Select(driver => new OptionChoice(driver, driver == RenderingChoice.Default ? first : Driver(s, driver)))];

    /// <summary>Why the engine would not start with <paramref name="choice"/>, in the window's words, or null.</summary>
    public static string? Problem(LauncherStrings s, RenderingChoice choice, OmePlatform platform)
    {
        if (choice.Problem(platform) == null) return null;
        if (choice.Driver == RenderingChoice.Direct3D12 && platform != OmePlatform.Windows)
            return s["rendering.problem-windows"];
        return s.Format("rendering.problem-pair", Method(s, choice.Method), Driver(s, choice.Driver),
                        string.Join(s["rendering.problem-or"], RenderingChoice.DriversOf(choice.Method).Select(driver => Driver(s, driver))));
    }
}
