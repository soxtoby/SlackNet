using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Args = System.Collections.Generic.Dictionary<string, object?>;

namespace SlackNet.WebApi;

/// <summary>
/// Retrieves analytics for the members of an organization or workspace.
/// </summary>
public interface IAdminAnalyticsMembersApi
{
    /// <summary>
    /// Retrieves activity metrics for each member of an organization or workspace for one day.
    /// Returns the same metrics as the member analytics dashboard, sorted by user ID.
    /// </summary>
    /// <remarks>
    /// Together with <see cref="Metadata"/>, this replaces <see cref="IAdminAnalyticsApi.GetMemberAnalytics"/>.
    /// Members are identified by ID only. <see cref="Metadata"/> returns their names, email addresses and other profile fields,
    /// and supports searching by name and email.
    /// See the <a href="https://docs.slack.dev/reference/methods/admin.analytics.members.activity/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="date">
    /// The day to report on, in UTC. Each metric counts that day's activity. Defaults to the most recent day with data.
    /// The response's <see cref="MemberActivityResponse.AvailableDateRange"/> gives the earliest and latest days you can request.
    /// </param>
    /// <param name="teamId">
    /// Workspace ID to scope the results to. With an organization-level token, omit it for organization-wide results.
    /// A workspace-level token may only pass its own workspace.
    /// </param>
    /// <param name="memberTypes">Member types to include. Omit to include every member type.</param>
    /// <param name="userIds">
    /// User IDs to return. Use <see cref="Metadata"/>, which supports searching by name and email, to find them;
    /// this method never returns names or email addresses. Deactivated members may be included. Omit to return every member.
    /// </param>
    /// <param name="cursor">
    /// Paginate through collections of data by setting the cursor parameter to a <see cref="ResponseMetadata.NextCursor"/> property
    /// returned by a previous request's <see cref="MemberActivityResponse.ResponseMetadata"/>.
    /// Default value fetches the first "page" of the collection.
    /// </param>
    /// <param name="limit">Maximum number of members to return. Defaults to 100.</param>
    /// <param name="cancellationToken"></param>
    Task<MemberActivityResponse> Activity(
        DateTime? date = null,
        string? teamId = null,
        IEnumerable<AnalyticsMemberType>? memberTypes = null,
        IEnumerable<string>? userIds = null,
        string? cursor = null,
        int? limit = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves profile metadata for each member of an organization or workspace.
    /// Returns the same profile fields as the member analytics dashboard, sorted by user ID, as the companion of <see cref="Activity"/>.
    /// </summary>
    /// <remarks>
    /// To cover the members in a response from <see cref="Activity"/>, pass its <see cref="MemberActivityResponse.Date"/> as <paramref name="includeDeactivatedSince"/>.
    /// See the <a href="https://docs.slack.dev/reference/methods/admin.analytics.members.metadata/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="includeDeactivatedSince">
    /// Also return members deactivated on or after this day, in UTC. Without it, only active members are returned.
    /// </param>
    /// <param name="teamId">
    /// Workspace ID to scope the results to. With an organization-level token, omit it for organization-wide results.
    /// A workspace-level token may only pass its own workspace.
    /// </param>
    /// <param name="memberTypes">Member types to include. Omit to include every member type.</param>
    /// <param name="query">
    /// Space-delimited search terms matched against member names, and against email addresses when the organization shows them.
    /// When the organization hides email addresses, or hides guest email addresses, the search does not match on email at all,
    /// so a hidden address cannot be recovered by searching for it. Only matching members are returned.
    /// </param>
    /// <param name="cursor">
    /// Paginate through collections of data by setting the cursor parameter to a <see cref="ResponseMetadata.NextCursor"/> property
    /// returned by a previous request's <see cref="MemberMetadataResponse.ResponseMetadata"/>.
    /// Default value fetches the first "page" of the collection.
    /// </param>
    /// <param name="limit">Maximum number of members to return. Defaults to 100.</param>
    /// <param name="cancellationToken"></param>
    Task<MemberMetadataResponse> Metadata(
        DateTime? includeDeactivatedSince = null,
        string? teamId = null,
        IEnumerable<AnalyticsMemberType>? memberTypes = null,
        string? query = null,
        string? cursor = null,
        int? limit = null,
        CancellationToken cancellationToken = default);
}

public class AdminAnalyticsMembersApi(ISlackApiClient client) : IAdminAnalyticsMembersApi
{
    public Task<MemberActivityResponse> Activity(
        DateTime? date = null,
        string? teamId = null,
        IEnumerable<AnalyticsMemberType>? memberTypes = null,
        IEnumerable<string>? userIds = null,
        string? cursor = null,
        int? limit = null,
        CancellationToken cancellationToken = default
    ) =>
        client.Get<MemberActivityResponse>("admin.analytics.members.activity", new Args
            {
                { "date", date },
                { "team_id", teamId },
                { "member_types", memberTypes },
                { "user_ids", userIds },
                { "cursor", cursor },
                { "limit", limit }
            }, cancellationToken);

    public Task<MemberMetadataResponse> Metadata(
        DateTime? includeDeactivatedSince = null,
        string? teamId = null,
        IEnumerable<AnalyticsMemberType>? memberTypes = null,
        string? query = null,
        string? cursor = null,
        int? limit = null,
        CancellationToken cancellationToken = default
    ) =>
        client.Get<MemberMetadataResponse>("admin.analytics.members.metadata", new Args
            {
                { "include_deactivated_since", includeDeactivatedSince },
                { "team_id", teamId },
                { "member_types", memberTypes },
                { "query", query },
                { "cursor", cursor },
                { "limit", limit }
            }, cancellationToken);
}
