using System.Text.RegularExpressions;
using Ome.Engine.Sys4;
using Ome.Mods.Launch;
using Xunit;

/// <summary>
/// The one table of the engine's launch flags (backlog, "Unknown launch flags are ignored"): the start warns about an
/// argument it does not name, every reader's flag is in it, and the tools reference lists the same flags.
/// </summary>
public class LaunchFlagsTests
{
    // A string literal that is a flag and nothing else: how each reader names the flag it reads.
    private static readonly Regex FlagLiteral = new("\"(--[a-z][a-z0-9-]*)\"", RegexOptions.CultureInvariant);

    // The files whose literals are the engine's flags: the Godot host, its front-end library, the launch code, and the
    // selections the run resolver shares with Ome.Cli.
    private static IEnumerable<string> ReaderSources()
    {
        string engine = Path.Combine(Paths.Repo, "engine");
        foreach (string file in Directory.GetFiles(Path.Combine(Paths.Repo, "godot"), "*.cs")) yield return file;
        foreach (string file in Directory.GetFiles(Path.Combine(engine, "Ome.Engine.Frontend"), "*.cs",
                                                   SearchOption.AllDirectories))
            if (!file.Contains($"{Path.DirectorySeparatorChar}obj{Path.DirectorySeparatorChar}")
                && !file.Contains($"{Path.DirectorySeparatorChar}bin{Path.DirectorySeparatorChar}"))
                yield return file;
        foreach (string file in Directory.GetFiles(Path.Combine(engine, "Ome.Mods", "Launch"), "*.cs")) yield return file;
        yield return Path.Combine(engine, "Ome.Engine", "Sys4", "AssetLaunchOptions.cs");
        yield return Path.Combine(engine, "Ome.Engine", "Sys4", "GameRootSelection.cs");
        yield return Path.Combine(engine, "Ome.Engine", "Profiles", "GameProfileSelection.cs");
    }

    [Fact]
    public void EveryReadersFlagIsInTheTableAndEveryFlagHasAReader()
    {
        var literals = new SortedSet<string>(StringComparer.Ordinal);
        foreach (string file in ReaderSources())
            foreach (Match match in FlagLiteral.Matches(File.ReadAllText(file)))
                literals.Add(match.Groups[1].Value);
        var table = new SortedSet<string>(LaunchFlags.All.Select(flag => flag.Name), StringComparer.Ordinal);

        Assert.Empty(literals.Except(table));
        Assert.Empty(table.Except(literals));
        Assert.Equal(LaunchFlags.All.Count, table.Count);   // no flag twice
    }

    [Fact]
    public void TheToolsReferenceListsTheSameFlagsWithTheSameValues()
    {
        string[] lines = File.ReadAllLines(Path.Combine(Paths.Repo, "docs", "tools-reference.md"));
        int start = Array.FindIndex(lines, line => line.StartsWith("**Launch flags.**", StringComparison.Ordinal));
        Assert.True(start >= 0, "docs/tools-reference.md has no **Launch flags.** paragraph");
        var row = new Regex(@"^\| `([^`]+)` \|", RegexOptions.CultureInvariant);
        var documented = new List<string>();
        for (int index = start + 1; index < lines.Length; index++)
        {
            if (documented.Count > 0 && !lines[index].StartsWith('|')) break;
            Match match = row.Match(lines[index]);
            if (match.Success) documented.Add(match.Groups[1].Value);
        }

        Assert.Equal(LaunchFlags.All.Select(flag => flag.Usage), documented);
    }

    [Fact]
    public void KnownFlagsAndTheirValuesPass()
    {
        Assert.Empty(LaunchFlags.Check([]));
        Assert.Empty(LaunchFlags.Check(["--game", "kamidori", "--game-root", "../games/kamidori", "--windowed",
                                        "--mod", "a.omp", "--mod", "b", "--seed", "0xa57=1", "--speed", "-1"]));
    }

    [Fact]
    public void AnUnknownFlagIsReportedWithTheNearestName()
    {
        IReadOnlyList<string> warnings = LaunchFlags.Check(["--windowd", "--zzzzzzzz"]);

        Assert.Equal(["ignoring --windowd: the engine reads no such flag; did you mean --windowed?",
                      "ignoring --zzzzzzzz: the engine reads no such flag"], warnings);
    }

    [Fact]
    public void AValueJoinedByAnEqualsSignIsReported()
    {
        Assert.Equal(["ignoring --speed=2: the engine reads no such flag (give its value apart: --speed 2)",
                      "ignoring --windowed=1: the engine reads no such flag (--windowed takes no value)"],
                     LaunchFlags.Check(["--speed=2", "--windowed=1"]));
    }

    [Fact]
    public void AValueAfterAFlagThatTakesNoneIsReported()
    {
        Assert.Equal(["ignoring '1' after --fps-counter: it is no flag's value"],
                     LaunchFlags.Check(["--fps-counter", "1"]));
        Assert.Equal(["ignoring 'SC0000': it is no flag's value"], LaunchFlags.Check(["SC0000"]));
    }

    [Fact]
    public void AFlagWithItsValueMissingLeavesTheNextFlagToBeRead()
    {
        // The run resolver reads a following "--" argument as the next flag, not as the value; the flag's own reader
        // reports the missing value.
        Assert.Empty(LaunchFlags.Check(["--scene", "--windowed"]));
        Assert.Equal(["ignoring --zzzzzzzz: the engine reads no such flag"],
                     LaunchFlags.Check(["--scene", "--zzzzzzzz"]));
    }
}
