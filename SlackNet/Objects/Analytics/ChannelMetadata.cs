using System;
using Newtonsoft.Json;
using SlackNet.WebApi;

namespace SlackNet;

/// <summary>
/// Metadata for a channel, as shown on the channel analytics dashboard: its name, topic, purpose, sharing,
/// and member counts as of the latest day with analytics data.
/// </summary>
/// <remarks>See the <a href="https://docs.slack.dev/reference/methods/admin.analytics.channels.metadata/">Slack documentation</a> for more information.</remarks>
public class ChannelMetadata
{
    public required string ChannelId { get; set; }

    /// <summary>
    /// The workspace that owns the channel.
    /// For a channel shared across an organization's workspaces, it's the organization ID,
    /// and for a Slack Connect channel hosted by another organization, it's that organization's ID.
    /// </summary>
    public required string TeamId { get; set; }

    public required string Name { get; set; }
    public string? Topic { get; set; }
    public string? Purpose { get; set; }

    /// <summary>
    /// When the channel was created, in seconds since the epoch (UNIX time).
    /// </summary>
    public int DateCreated { get; set; }

    /// <summary>
    /// When the channel was created.
    /// </summary>
    [JsonIgnore]
    public DateTime Created => DateCreated.ToDateTime().GetValueOrDefault();

    public bool IsPrivate { get; set; }
    public bool IsExtShared { get; set; }
    public bool IsOrgShared { get; set; }

    /// <summary>
    /// As of <see cref="ChannelMetadataResponse.Date"/>.
    /// Null when the channel has no analytics data for that day, such as one created after it.
    /// </summary>
    public int? TotalMemberCount { get; set; }

    /// <summary>
    /// As of <see cref="ChannelMetadataResponse.Date"/>.
    /// Null when the channel has no analytics data for that day, such as one created after it.
    /// </summary>
    public int? FullMemberCount { get; set; }

    /// <summary>
    /// As of <see cref="ChannelMetadataResponse.Date"/>.
    /// Null when the channel has no analytics data for that day, such as one created after it.
    /// </summary>
    public int? GuestMemberCount { get; set; }

    /// <summary>
    /// The time a message was last posted, as of <see cref="ChannelMetadataResponse.Date"/>, in seconds since the epoch (UNIX time).
    /// Null when the channel has no analytics data for that day, such as one created after it, or has no messages yet.
    /// </summary>
    public int? DateLastMessagePosted { get; set; }

    /// <summary>
    /// The time a message was last posted, as of <see cref="ChannelMetadataResponse.Date"/>.
    /// Null when the channel has no analytics data for that day, such as one created after it, or has no messages yet.
    /// </summary>
    [JsonIgnore]
    public DateTime? LastMessagePosted => DateLastMessagePosted?.ToDateTime();
}
