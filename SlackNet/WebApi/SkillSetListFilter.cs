#nullable disable
namespace SlackNet.WebApi;

/// <summary>
/// Which skill sets to list with <see cref="ISlackbotSkillSetsApi.List"/>.
/// </summary>
/// <remarks>See the <a href="https://docs.slack.dev/reference/methods/slackbot.skillSets.list/">Slack documentation</a> for more information.</remarks>
public enum SkillSetListFilter
{
    /// <summary>
    /// Skill sets in the caller's library that they can still see.
    /// </summary>
    Library,

    /// <summary>
    /// Skill sets the caller created.
    /// </summary>
    Owned,

    /// <summary>
    /// Skill sets the caller can view and edit.
    /// </summary>
    Editable,

    /// <summary>
    /// Skill sets the caller can view.
    /// </summary>
    Accessible
}
