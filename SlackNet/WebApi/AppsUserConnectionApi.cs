using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SlackNet.Events;
using Args = System.Collections.Generic.Dictionary<string, object?>;

namespace SlackNet.WebApi;

public interface IAppsUserConnectionApi
{
    /// <summary>
    /// Updates the connection status between an app and many users in one call, for backfilling an existing user base.
    /// </summary>
    /// <remarks>
    /// Users already at the requested status are left out of <see cref="UserConnectionBulkUpdateResponse.ChangedUserIds"/>, so it's safe to run the same backfill twice.
    /// Check <see cref="UserConnectionBulkUpdateResponse.Failures"/> for users whose update didn't fully succeed.
    /// See the <a href="https://docs.slack.dev/reference/methods/apps.user.connection.bulkUpdate/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="connectedUserIds">IDs of users connected to the app. One of <paramref name="connectedUserIds"/> or <paramref name="disconnectedUserIds"/> is required.</param>
    /// <param name="disconnectedUserIds">IDs of users not connected to the app. One of <paramref name="connectedUserIds"/> or <paramref name="disconnectedUserIds"/> is required.</param>
    /// <param name="cancellationToken"></param>
    Task<UserConnectionBulkUpdateResponse> BulkUpdate(
        IEnumerable<string>? connectedUserIds = null,
        IEnumerable<string>? disconnectedUserIds = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Opens or updates a standardized authentication modal for the calling app.
    /// Pass <paramref name="triggerId"/> to open a modal, or <paramref name="userId"/> to update the one already open for that user.
    /// </summary>
    /// <remarks>
    /// Slack saves the <see cref="AuthProvider.IsConnected"/> value you pass as the user's connection status, so after the user signs in or disconnects, this call is all you need.
    /// To set a user's status without a modal, use <see cref="Update"/>.
    /// If the user has closed the modal, the call still succeeds, with an <c>auth_modal_not_found</c> warning.
    /// See the <a href="https://docs.slack.dev/reference/methods/apps.user.connection.requestAuth/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="primaryProvider">The connection to render. Its <see cref="AuthProvider.IconUrl"/> defaults to the app's own avatar when omitted.</param>
    /// <param name="triggerId">
    /// The <see cref="UserConnect.TriggerId"/> from the <see cref="UserConnection"/> event. Opens a new modal.
    /// When <paramref name="primaryProvider"/> has an <see cref="AuthProvider.AuthUrl"/>, Slack may open it for the user immediately instead.
    /// </param>
    /// <param name="userId">The user whose auth modal to update. Required when <paramref name="triggerId"/> is omitted, and ignored when it is present.</param>
    /// <param name="cancellationToken"></param>
    Task RequestAuth(AuthProvider primaryProvider, string? triggerId = null, string? userId = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates the connection status between a user and an app.
    /// Use this to complete a user's request to connect with or disconnect from your app, received as a <see cref="UserConnection"/> event.
    /// </summary>
    /// <remarks>See the <a href="https://docs.slack.dev/reference/methods/apps.user.connection.update/">Slack documentation</a> for more information.</remarks>
    /// <param name="userId">The ID of the user for the status update.</param>
    /// <param name="status">The status that should be set for the user.</param>
    /// <param name="cancellationToken"></param>
    Task Update(string userId, UserConnectionStatus status, CancellationToken cancellationToken = default);
}

public class AppsUserConnectionApi(ISlackApiClient client) : IAppsUserConnectionApi
{
    public Task<UserConnectionBulkUpdateResponse> BulkUpdate(
        IEnumerable<string>? connectedUserIds = null,
        IEnumerable<string>? disconnectedUserIds = null,
        CancellationToken cancellationToken = default
    ) =>
        client.Post<UserConnectionBulkUpdateResponse>("apps.user.connection.bulkUpdate", new Args
            {
                { "connected_user_ids", connectedUserIds },
                { "disconnected_user_ids", disconnectedUserIds }
            }, cancellationToken);

    public Task RequestAuth(AuthProvider primaryProvider, string? triggerId = null, string? userId = null, CancellationToken cancellationToken = default) =>
        client.Post("apps.user.connection.requestAuth", new Args
            {
                { "primary_provider", primaryProvider },
                { "trigger_id", triggerId },
                { "user_id", userId }
            }, cancellationToken);

    public Task Update(string userId, UserConnectionStatus status, CancellationToken cancellationToken = default) =>
        client.Post("apps.user.connection.update", new Args
            {
                { "user_id", userId },
                { "status", status }
            }, cancellationToken);
}
