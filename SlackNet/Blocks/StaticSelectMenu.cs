#nullable disable
namespace SlackNet.Blocks;

/// <summary>
/// This is the simplest form of select menu, with a static list of options passed in when defining the element.
/// </summary>
[SlackType("static_select")]
public class StaticSelectMenu : StaticSelectMenuBase
{
    public StaticSelectMenu() : base("static_select") { }

    /// <summary>
    /// A single <see cref="Option"/> that exactly matches one of the options within <see cref="StaticSelectMenuBase.Options"/> or <see cref="StaticSelectMenuBase.OptionGroups"/>.
    /// This option will be selected when the menu initially loads.
    /// </summary>
    public Option InitialOption { get; set; }

    /// <summary>
    /// Indicates whether the menu shows a search input that filters the options as the user types. Set to true for long lists of options.
    /// If omitted, the menu shows a search input until the new default reaches the workspace (starting January 13, 2027, and in all workspaces by January 20, 2027), and doesn't show one after that.
    /// Menus that don't set this field and were sent before the new default reaches the workspace continue to show a search input.
    /// </summary>
    public bool? ShowSearchInput { get; set; }
}

[SlackType("static_select")]
public class StaticSelectAction : BlockAction
{
    public Option SelectedOption { get; set; }
}

[SlackType("static_select")]
public class StaticSelectValue : ElementValue
{
    public Option SelectedOption { get; set; }
}