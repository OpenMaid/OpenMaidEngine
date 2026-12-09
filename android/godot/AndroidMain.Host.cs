using Ome.Engine.Hosting;

/// <summary>The extension point for an app that embeds the runtime (<see cref="AndroidHostOptions"/>).</summary>
public partial class AndroidMain
{
    private AndroidHostOptions _host = new();

    /// <summary>Lets an embedding app's own partial file change the host options before anything starts. The
    /// standalone build has no implementation, so the call compiles away.</summary>
    partial void ConfigureHost(string[] args, ref AndroidHostOptions host);

    private void ResolveHost()
    {
        AndroidHostOptions host = new();
        ConfigureHost(Godot.OS.GetCmdlineUserArgs(), ref host);
        _host = host;
    }
}
