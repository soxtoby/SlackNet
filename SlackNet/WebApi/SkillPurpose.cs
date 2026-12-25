#nullable disable
namespace SlackNet.WebApi;

/// <summary>
/// Why the caller is reading a skill with <see cref="ISlackbotSkillsApi.Info"/>.
/// </summary>
/// <remarks>See the <a href="https://docs.slack.dev/reference/methods/slackbot.skills.info/">Slack documentation</a> for more information.</remarks>
public enum SkillPurpose
{
    /// <summary>
    /// To follow its instructions now.
    /// </summary>
    Run,

    /// <summary>
    /// To read it without running it.
    /// </summary>
    Reference
}
