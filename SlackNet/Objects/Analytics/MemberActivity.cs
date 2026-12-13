using System;
using Newtonsoft.Json;

namespace SlackNet;

/// <summary>
/// Activity metrics for a member on a single day, as shown on the member analytics dashboard.
/// A member with no activity on that day has 0 for each metric.
/// </summary>
/// <remarks>See the <a href="https://docs.slack.dev/reference/methods/admin.analytics.members.activity/">Slack documentation</a> for more information.</remarks>
public class MemberActivity
{
    public required string UserId { get; set; }
    public required string TeamId { get; set; }
    public string? EnterpriseId { get; set; }

    /// <summary>
    /// When the member was created, in seconds since the epoch (UNIX time).
    /// </summary>
    public int DateCreated { get; set; }

    /// <summary>
    /// When the member was created.
    /// </summary>
    [JsonIgnore]
    public DateTime Created => DateCreated.ToDateTime().GetValueOrDefault();

    public required string AccountType { get; set; }
    public bool IsAdmin { get; set; }
    public bool IsOwner { get; set; }
    public bool IsPrimaryOwner { get; set; }
    public bool IsRestricted { get; set; }
    public bool IsUltraRestricted { get; set; }
    public bool? IsInvitedMember { get; set; }
    public bool? IsInvitedGuest { get; set; }

    /// <summary>
    /// When the member was deactivated, in seconds since the epoch (UNIX time).
    /// </summary>
    public int? DateDeleted { get; set; }

    /// <summary>
    /// When the member was deactivated.
    /// </summary>
    [JsonIgnore]
    public DateTime? Deleted => DateDeleted?.ToDateTime();

    /// <summary>
    /// The very first time the member signed in to any workspace within the organization, in seconds since the epoch (UNIX time).
    /// Null for a member who has never signed in.
    /// </summary>
    public int? DateClaimed { get; set; }

    /// <summary>
    /// The very first time the member signed in to any workspace within the organization.
    /// Null for a member who has never signed in.
    /// </summary>
    [JsonIgnore]
    public DateTime? Claimed => DateClaimed?.ToDateTime();

    /// <summary>
    /// When the member was last active, in seconds since the epoch (UNIX time).
    /// Null for a member who has never been active.
    /// </summary>
    public int? DateLastActive { get; set; }

    /// <summary>
    /// When the member was last active.
    /// Null for a member who has never been active.
    /// </summary>
    [JsonIgnore]
    public DateTime? LastActive => DateLastActive?.ToDateTime();

    /// <summary>
    /// When the member was last active on the Slack desktop app, in seconds since the epoch (UNIX time).
    /// Null for a member who has never been active on it.
    /// </summary>
    public int? DateLastActiveDesktop { get; set; }

    /// <summary>
    /// When the member was last active on the Slack desktop app.
    /// Null for a member who has never been active on it.
    /// </summary>
    [JsonIgnore]
    public DateTime? LastActiveDesktop => DateLastActiveDesktop?.ToDateTime();

    /// <summary>
    /// When the member was last active on the Slack Android app, in seconds since the epoch (UNIX time).
    /// Null for a member who has never been active on it.
    /// </summary>
    public int? DateLastActiveAndroid { get; set; }

    /// <summary>
    /// When the member was last active on the Slack Android app.
    /// Null for a member who has never been active on it.
    /// </summary>
    [JsonIgnore]
    public DateTime? LastActiveAndroid => DateLastActiveAndroid?.ToDateTime();

    /// <summary>
    /// When the member was last active on the Slack iOS app, in seconds since the epoch (UNIX time).
    /// Null for a member who has never been active on it.
    /// </summary>
    public int? DateLastActiveIos { get; set; }

    /// <summary>
    /// When the member was last active on the Slack iOS app.
    /// Null for a member who has never been active on it.
    /// </summary>
    [JsonIgnore]
    public DateTime? LastActiveIos => DateLastActiveIos?.ToDateTime();

    /// <summary>
    /// 1 if the member posted a message or read at least one channel or direct message on the day, otherwise 0.
    /// </summary>
    public int ActiveDayCount { get; set; }

    /// <summary>
    /// 1 if the member posted a message or read at least one channel or direct message on the day via the Slack desktop app, otherwise 0.
    /// </summary>
    public int ActiveOnDesktopDayCount { get; set; }

    /// <summary>
    /// 1 if the member posted a message or read at least one channel or direct message on the day via the Slack Android app, otherwise 0.
    /// </summary>
    public int ActiveOnAndroidDayCount { get; set; }

    /// <summary>
    /// 1 if the member posted a message or read at least one channel or direct message on the day via the Slack iOS app, otherwise 0.
    /// </summary>
    public int ActiveOnIosDayCount { get; set; }

    /// <summary>
    /// 1 if the member read or posted a message to a channel or direct message shared with at least one external workspace on the day, otherwise 0.
    /// </summary>
    public int ActiveOnSlackConnectDayCount { get; set; }

    /// <summary>
    /// Total messages posted by the member on the day to all message and conversation types,
    /// whether public, private, multi-person direct message, etc.
    /// </summary>
    public int MessageCount { get; set; }

    /// <summary>
    /// Total messages posted by the member in private channels and public channels on the day, not including direct messages.
    /// </summary>
    public int ChannelMessageCount { get; set; }

    /// <summary>
    /// Total reactions added to any message type in any conversation type by the member on the day.
    /// </summary>
    public int ReactionCount { get; set; }

    /// <summary>
    /// Total files uploaded by the member on the day.
    /// </summary>
    public int FilesAddedCount { get; set; }

    /// <summary>
    /// Total number of Slack huddles made or joined on the day.
    /// </summary>
    public int SlackHuddlesCount { get; set; }

    /// <summary>
    /// The number of searches the member performed in Slack on the day.
    /// </summary>
    public int SearchCount { get; set; }

    public int MaxChannelsJoinedCount { get; set; }

    public int WorkflowRunCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? CanvasesCreatedCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? CanvasesViewedCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? CanvasesEditedCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? CommentsAddedToCanvasesCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? CanvasesSharedCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? ReactionsAddedToCanvasesCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? ListsCreatedCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? ListsViewedCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? ListsEditedCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? CommentsAddedToListsCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? ListsSharedCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? ClipsCreatedCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? VideoClipsCreatedCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? AudioClipsCreatedCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? ClipsPlayedCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? VideoClipsPlayedCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? AudioClipsPlayedCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? SlackbotSkillsCreatedCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? SlackbotSkillUsageCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? MessagesReadFromAppsCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? ActionsTakenWithAppsCount { get; set; }

    /// <summary>
    /// Only returned for organization-level requests.
    /// </summary>
    public int? AutomationsExecutedWithAppsCount { get; set; }

    /// <summary>
    /// Only returned on paid or Slack AI plans, and not to an enterprise workspace token.
    /// </summary>
    public int? AiUsageCount { get; set; }

    /// <summary>
    /// Only returned on paid or Slack AI plans, and not to an enterprise workspace token.
    /// </summary>
    public int? MessagesSentToSlackbotCount { get; set; }

    /// <summary>
    /// Only returned on paid or Slack AI plans, and not to an enterprise workspace token.
    /// </summary>
    public int? ChannelSummariesViewedCount { get; set; }

    /// <summary>
    /// Only returned on paid or Slack AI plans, and not to an enterprise workspace token.
    /// </summary>
    public int? ThreadSummariesViewedCount { get; set; }

    /// <summary>
    /// Only returned on paid or Slack AI plans, and not to an enterprise workspace token.
    /// </summary>
    public int? RecapsViewedCount { get; set; }

    /// <summary>
    /// Only returned on paid or Slack AI plans, and not to an enterprise workspace token.
    /// </summary>
    public int? AiHuddleNotesGeneratedCount { get; set; }

    /// <summary>
    /// Only returned on paid or Slack AI plans, and not to an enterprise workspace token.
    /// </summary>
    public int? MessageExplanationsViewedCount { get; set; }

    /// <summary>
    /// Only returned on paid or Slack AI plans, and not to an enterprise workspace token.
    /// </summary>
    public int? FileSummariesViewedCount { get; set; }

    /// <summary>
    /// Only returned on paid or Slack AI plans, and not to an enterprise workspace token.
    /// </summary>
    public int? KeywordSearchSummariesViewedCount { get; set; }

    /// <summary>
    /// Only returned on paid or Slack AI plans, and not to an enterprise workspace token.
    /// </summary>
    public int? NaturalLanguageSearchSummariesViewedCount { get; set; }

    /// <summary>
    /// Only returned on paid or Slack AI plans, and not to an enterprise workspace token.
    /// </summary>
    public int? TranslationsGeneratedCount { get; set; }

    /// <summary>
    /// Only returned on paid or Slack AI plans, and not to an enterprise workspace token.
    /// </summary>
    public int? FileTranslationsGeneratedCount { get; set; }

    /// <summary>
    /// Only returned on paid or Slack AI plans, and not to an enterprise workspace token.
    /// </summary>
    public int? MessageTranslationsGeneratedCount { get; set; }

    /// <summary>
    /// Only returned on paid or Slack AI plans, and not to an enterprise workspace token.
    /// </summary>
    public int? AiAssistedWorkflowDraftsCreatedCount { get; set; }
}
