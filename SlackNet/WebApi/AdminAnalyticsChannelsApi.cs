using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Args = System.Collections.Generic.Dictionary<string, object?>;

namespace SlackNet.WebApi;

/// <summary>
/// Retrieves analytics for the channels of an organization or workspace.
/// </summary>
public interface IAdminAnalyticsChannelsApi
{
    /// <summary>
    /// Retrieves activity metrics for each channel of an organization or workspace for one day.
    /// Returns the same metrics as the channel analytics dashboard, sorted by channel ID.
    /// </summary>
    /// <remarks>
    /// Channels are identified by ID only. <see cref="Metadata"/> returns their names, topics, purposes, member counts and last-message times,
    /// and supports searching by name.
    /// See the <a href="https://docs.slack.dev/reference/methods/admin.analytics.channels.activity/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="date">
    /// The day to report on, in UTC. Each metric counts that day's activity. Defaults to the most recent day with data.
    /// The response's <see cref="ChannelActivityResponse.AvailableDateRange"/> gives the earliest and latest days you can request.
    /// </param>
    /// <param name="teamId">
    /// Workspace ID to scope the results to. With an organization-level token, omit it for organization-wide results.
    /// A workspace-level token may only pass its own workspace.
    /// </param>
    /// <param name="privacy">
    /// Which channels to include: <see cref="AnalyticsChannelPrivacy.Public"/> (the default), <see cref="AnalyticsChannelPrivacy.Private"/>, or <see cref="AnalyticsChannelPrivacy.All"/>.
    /// <see cref="AnalyticsChannelPrivacy.Private"/> and <see cref="AnalyticsChannelPrivacy.All"/> need permission to view private channel analytics.
    /// </param>
    /// <param name="channelIds">
    /// Channel IDs to return. Use <see cref="Metadata"/>, which supports searching by name, to find them.
    /// Every ID must be a channel in the token's organization or workspace: a channel of another organization returns <c>invalid_auth</c>,
    /// and an ID that is not a channel returns <c>invalid_arguments</c>.
    /// Channels outside <paramref name="teamId"/> or <paramref name="privacy"/> are left out of the results. Omit to return every channel.
    /// </param>
    /// <param name="cursor">
    /// Paginate through collections of data by setting the cursor parameter to a <see cref="ResponseMetadata.NextCursor"/> property
    /// returned by a previous request's <see cref="ChannelActivityResponse.ResponseMetadata"/>.
    /// Default value fetches the first "page" of the collection.
    /// </param>
    /// <param name="limit">
    /// Maximum number of channels to return. Defaults to 100.
    /// A page can hold fewer, even none, before the last one; keep paging while <see cref="ResponseMetadata.NextCursor"/> is present.
    /// </param>
    /// <param name="cancellationToken"></param>
    Task<ChannelActivityResponse> Activity(
        DateTime? date = null,
        string? teamId = null,
        AnalyticsChannelPrivacy? privacy = null,
        IEnumerable<string>? channelIds = null,
        string? cursor = null,
        int? limit = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves metadata for each channel of an organization or workspace: name, topic, purpose, sharing,
    /// and member counts as of the latest day with analytics data. Sorted by channel ID, with optional search by name.
    /// </summary>
    /// <remarks>
    /// Archived and deleted channels are left out.
    /// See the <a href="https://docs.slack.dev/reference/methods/admin.analytics.channels.metadata/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="teamId">
    /// Workspace ID to scope the results to. With an organization-level token, omit it for organization-wide results.
    /// A workspace-level token may only pass its own workspace.
    /// </param>
    /// <param name="privacy">
    /// Which channels to include: <see cref="AnalyticsChannelPrivacy.Public"/> (the default), <see cref="AnalyticsChannelPrivacy.Private"/>, or <see cref="AnalyticsChannelPrivacy.All"/>.
    /// <see cref="AnalyticsChannelPrivacy.Private"/> and <see cref="AnalyticsChannelPrivacy.All"/> need permission to view private channel analytics.
    /// </param>
    /// <param name="query">Space-delimited search terms matched against channel names. Only matching channels are returned.</param>
    /// <param name="cursor">
    /// Paginate through collections of data by setting the cursor parameter to a <see cref="ResponseMetadata.NextCursor"/> property
    /// returned by a previous request's <see cref="ChannelMetadataResponse.ResponseMetadata"/>.
    /// Default value fetches the first "page" of the collection.
    /// </param>
    /// <param name="limit">
    /// Maximum number of channels to return. Defaults to 100.
    /// A page can hold fewer, even none, before the last one; keep paging while <see cref="ResponseMetadata.NextCursor"/> is present.
    /// </param>
    /// <param name="cancellationToken"></param>
    Task<ChannelMetadataResponse> Metadata(
        string? teamId = null,
        AnalyticsChannelPrivacy? privacy = null,
        string? query = null,
        string? cursor = null,
        int? limit = null,
        CancellationToken cancellationToken = default);
}

public class AdminAnalyticsChannelsApi(ISlackApiClient client) : IAdminAnalyticsChannelsApi
{
    public Task<ChannelActivityResponse> Activity(
        DateTime? date = null,
        string? teamId = null,
        AnalyticsChannelPrivacy? privacy = null,
        IEnumerable<string>? channelIds = null,
        string? cursor = null,
        int? limit = null,
        CancellationToken cancellationToken = default
    ) =>
        client.Get<ChannelActivityResponse>("admin.analytics.channels.activity", new Args
            {
                { "date", date },
                { "team_id", teamId },
                { "privacy", privacy },
                { "channel_ids", channelIds },
                { "cursor", cursor },
                { "limit", limit }
            }, cancellationToken);

    public Task<ChannelMetadataResponse> Metadata(
        string? teamId = null,
        AnalyticsChannelPrivacy? privacy = null,
        string? query = null,
        string? cursor = null,
        int? limit = null,
        CancellationToken cancellationToken = default
    ) =>
        client.Get<ChannelMetadataResponse>("admin.analytics.channels.metadata", new Args
            {
                { "team_id", teamId },
                { "privacy", privacy },
                { "query", query },
                { "cursor", cursor },
                { "limit", limit }
            }, cancellationToken);
}
