using System.Globalization;
using Ome.Engine.Modding;

namespace Ome.Engine.Frontend.Shell;

/// <summary>
/// The question before a load of a save its mods marked as needing them, when the running stack lacks some
/// (docs/superpowers/specs/2026-12-02-mod-stages-design.md, §4.3), in the shell's own words. It is the port's own
/// dialog, with no original in AGE: it names each mod with the reason the mod gave, says the game may not be able to
/// go on, and offers to load anyway or not to, which returns to the title. The frontend draws it.
/// </summary>
public sealed record ShellSaveNeedsDialog(string Title, string Text, string Load, string Decline)
{
    public const string TitleKey = "save-needs.title";
    public const string IntroKey = "save-needs.intro";
    /// <summary>One mod's lines: {0} its name, {1} its id, {2} the version that marked the save, {3} its reason.</summary>
    public const string ModKey = "save-needs.mod";
    public const string PromptKey = "save-needs.prompt";
    public const string LoadKey = "save-needs.load";
    public const string DeclineKey = "save-needs.decline";

    public static readonly string[] Keys = [TitleKey, IntroKey, ModKey, PromptKey, LoadKey, DeclineKey];

    public static ShellSaveNeedsDialog For(ShellStrings strings, IReadOnlyList<MissingSaveMod> mods) => new(
        strings[TitleKey],
        strings[IntroKey] + "\n\n"
        + string.Join("\n", mods.Select(mod => string.Format(
            CultureInfo.InvariantCulture, strings[ModKey], mod.Name, mod.Id, mod.Version, mod.Reason)))
        + "\n\n" + strings[PromptKey],
        strings[LoadKey], strings[DeclineKey]);

    /// <summary>The buttons' texts, left to right. The second is the default, and what the ✕ and Esc answer.</summary>
    public IReadOnlyList<string> Buttons => [Load, Decline];
}
