namespace Ome.Launcher.Core;

/// <summary>
/// Godot's rendering method and graphics driver for a start (launcher spec §8.5), as <c>launcher.toml</c> keeps them
/// for this machine and a profile's <c>[launcher]</c> table for the profile. Each is one of a fixed list;
/// <see cref="Default"/> leaves the choice to the next level: a profile's to the machine's, and the machine's to the
/// engine's own (the project's method, Godot's driver order).
/// <para>The methods and the drivers go together in two groups, which Godot enforces at its start by ending without a
/// window: Forward+ and Mobile draw on Vulkan or Direct3D 12, and Compatibility on OpenGL. <see cref="Problem"/> names
/// a pair that does not, so that the launcher's checks refuse it first.</para>
/// </summary>
public sealed record RenderingChoice(string Method = RenderingChoice.Default, string Driver = RenderingChoice.Default)
{
    public const string Default = "default";
    public const string ForwardPlus = "forward_plus", Mobile = "mobile", Compatibility = "compatibility";
    public const string Vulkan = "vulkan", Direct3D12 = "d3d12", OpenGl = "opengl3";

    public static readonly IReadOnlyList<string> Methods = [Default, ForwardPlus, Mobile, Compatibility];
    public static readonly IReadOnlyList<string> Drivers = [Default, Vulkan, Direct3D12, OpenGl];

    public static RenderingChoice Defaults { get; } = new();

    public bool IsDefault => Method == Default && Driver == Default;

    /// <summary>This choice with each <see cref="Default"/> taken from <paramref name="machine"/>: a profile's choice
    /// over the machine's.</summary>
    public RenderingChoice Over(RenderingChoice machine)
        => new(Method == Default ? machine.Method : Method, Driver == Default ? machine.Driver : Driver);

    /// <summary>The drivers <paramref name="method"/> draws on; every driver for <see cref="Default"/>, which takes the
    /// method that fits the driver.</summary>
    public static IReadOnlyList<string> DriversOf(string method) => method switch
    {
        ForwardPlus or Mobile => [Vulkan, Direct3D12],
        Compatibility => [OpenGl],
        _ => [Vulkan, Direct3D12, OpenGl],
    };

    /// <summary>Why the engine would not start with this pair on <paramref name="platform"/>, or null: a driver the
    /// method does not draw on, or Direct3D 12 outside Windows.</summary>
    public string? Problem(OmePlatform platform)
    {
        if (Driver == Direct3D12 && platform != OmePlatform.Windows)
            return $"the graphics driver \"{Direct3D12}\" is Windows only; choose \"{Vulkan}\" or \"{OpenGl}\"";
        if (Driver != Default && !DriversOf(Method).Contains(Driver))
            return $"the rendering method \"{Method}\" does not draw on the graphics driver \"{Driver}\"; it draws on "
                   + string.Join(" or ", DriversOf(Method).Select(driver => $"\"{driver}\""));
        return null;
    }

    /// <summary>Godot's flags for this pair, before the <c>--</c>. An OpenGL driver with no method named takes
    /// Compatibility, the one method that draws on it.</summary>
    public IReadOnlyList<string> GodotArguments()
    {
        var arguments = new List<string>();
        string method = Method == Default && Driver == OpenGl ? Compatibility : Method;
        if (method != Default)
            arguments.AddRange(["--rendering-method", method == Compatibility ? "gl_compatibility" : method]);
        if (Driver != Default) arguments.AddRange(["--rendering-driver", Driver]);
        return arguments;
    }
}
