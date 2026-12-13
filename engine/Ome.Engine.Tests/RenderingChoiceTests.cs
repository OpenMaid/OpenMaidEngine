using Ome.Launcher.Core;
using Xunit;

namespace Ome.Engine.Tests;

/// <summary>Godot's rendering method and graphics driver as the launcher keeps them (launcher spec §8.5): which pairs
/// go together, the flags of each, and a profile's choice over the machine's.</summary>
public sealed class RenderingChoiceTests
{
    [Theory]
    [InlineData("default", "default", "")]
    [InlineData("mobile", "default", "--rendering-method mobile")]
    [InlineData("forward_plus", "vulkan", "--rendering-method forward_plus --rendering-driver vulkan")]
    [InlineData("mobile", "d3d12", "--rendering-method mobile --rendering-driver d3d12")]
    [InlineData("default", "d3d12", "--rendering-driver d3d12")]
    [InlineData("compatibility", "default", "--rendering-method gl_compatibility")]
    [InlineData("compatibility", "opengl3", "--rendering-method gl_compatibility --rendering-driver opengl3")]
    // OpenGL with no method named takes the one method that draws on it.
    [InlineData("default", "opengl3", "--rendering-method gl_compatibility --rendering-driver opengl3")]
    public void APairThatGoesTogetherHasItsFlags(string method, string driver, string flags)
    {
        var choice = new RenderingChoice(method, driver);
        Assert.Null(choice.Problem(OmePlatform.Windows));
        Assert.Equal(flags, string.Join(' ', choice.GodotArguments()));
    }

    [Theory]
    [InlineData("mobile", "opengl3", "\"vulkan\" or \"d3d12\"")]
    [InlineData("forward_plus", "opengl3", "\"vulkan\" or \"d3d12\"")]
    [InlineData("compatibility", "vulkan", "\"opengl3\"")]
    [InlineData("compatibility", "d3d12", "\"opengl3\"")]
    public void APairThatDoesNotIsNamedWithTheDriversOfItsMethod(string method, string driver, string drivers)
    {
        string problem = new RenderingChoice(method, driver).Problem(OmePlatform.Windows)!;
        Assert.Equal($"the rendering method \"{method}\" does not draw on the graphics driver \"{driver}\"; it draws on "
                     + drivers, problem);
    }

    [Fact]
    public void Direct3D12IsWindowsOnly()
    {
        Assert.Null(new RenderingChoice(Driver: "d3d12").Problem(OmePlatform.Windows));
        Assert.Contains("Windows only", new RenderingChoice(Driver: "d3d12").Problem(OmePlatform.Linux));
        Assert.Contains("Windows only", new RenderingChoice("mobile", "d3d12").Problem(OmePlatform.Linux));
        Assert.Null(new RenderingChoice("mobile", "vulkan").Problem(OmePlatform.Linux));
    }

    [Fact]
    public void AProfilesChoiceStandsOverTheMachinesKeyByKey()
    {
        var machine = new RenderingChoice("compatibility", "opengl3");
        Assert.Equal(machine, RenderingChoice.Defaults.Over(machine));
        Assert.Equal(new RenderingChoice("mobile", "vulkan"), new RenderingChoice("mobile", "vulkan").Over(machine));
        // Half a pair over the machine's other half can be a pair that does not go together.
        RenderingChoice half = new RenderingChoice(Method: "mobile").Over(machine);
        Assert.Equal(new RenderingChoice("mobile", "opengl3"), half);
        Assert.NotNull(half.Problem(OmePlatform.Windows));
    }

    [Fact]
    public void TheLaunchersSettingsKeepThePair()
    {
        OmeHome home = new(Path.Combine(Path.GetTempPath(), "ome-rendering-" + Guid.NewGuid().ToString("N")), OmeHomeKind.Explicit);
        var settings = LauncherSettings.Defaults with { Rendering = new RenderingChoice("compatibility", "opengl3") };
        string text = LauncherSettingsStore.Serialize(settings, home);
        Assert.Contains("rendering_method = \"compatibility\"\nrendering_driver = \"opengl3\"", text);
        LauncherSettingsFile read = LauncherSettingsStore.Parse(text, home);
        Assert.Empty(read.Warnings);
        Assert.Equal(settings.Rendering, read.Settings.Rendering);

        LauncherSettingsFile bad = LauncherSettingsStore.Parse("ome_launcher = 1\nrendering_driver = \"metal\"\n", home);
        Assert.Equal(RenderingChoice.Defaults, bad.Settings.Rendering);
        Assert.Contains("rendering_driver: 'metal' is not one of", Assert.Single(bad.Warnings));
    }
}
