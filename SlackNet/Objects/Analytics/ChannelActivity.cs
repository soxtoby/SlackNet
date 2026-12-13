namespace SlackNet;

/// <summary>
/// Activity metrics for a channel on a single day, as shown on the channel analytics dashboard.
/// Each count covers what happened in the channel on that day.
/// </summary>
/// <remarks>See the <a href="https://docs.slack.dev/reference/methods/admin.analytics.channels.activity/">Slack documentation</a> for more information.</remarks>
public class ChannelActivity
{
    public required string ChannelId { get; set; }

    /// <summary>
    /// The workspace that owns the channel.
    /// For a channel shared across an organization's workspaces, it's the organization ID,
    /// and for a Slack Connect channel hosted by another organization, it's that organization's ID.
    /// </summary>
    public required string TeamId { get; set; }

    public int MessageCount { get; set; }
    public int MemberMessageCount { get; set; }
    public int MembersWhoPostedCount { get; set; }
    public int ReactionCount { get; set; }
    public int MembersWhoReactedCount { get; set; }
    public int MembersWhoViewedCount { get; set; }

    /// <summary>
    /// Only returned on Enterprise plans.
    /// </summary>
    public int? HuddleCount { get; set; }
}
