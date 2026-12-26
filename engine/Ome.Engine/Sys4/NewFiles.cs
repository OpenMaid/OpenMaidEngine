namespace Ome.Engine.Sys4;

/// <summary>How an engine build takes files that the game's own list does not have, such as a mod's new scripts and
/// pictures (SYS3 mods design §3). It is a value of the build, not of its generation: AGE 0.87D and 3.37C are both SYS3,
/// and only the later one mounts append catalogs. No native reads it; the catalog reader and the mod loader do.</summary>
public enum NewFiles
{
    /// <summary>It takes none, so a mod can only change files the game has.</summary>
    None,
    /// <summary>It mounts append catalogs (<c>*.AAI</c> beside the program). A new file's number is
    /// <c>selector &lt;&lt; 24 | record</c>.</summary>
    AppendCatalogs,
    /// <summary>It has the one list and reads it whatever its length, so new files go after the game's own in a longer copy of
    /// it. A new file's number is its position there (SYS3 mods design §5.2).</summary>
    LongerList,
}
