using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Args = System.Collections.Generic.Dictionary<string, object?>;

namespace SlackNet.WebApi;

/// <summary>
/// Manages managed apps' access to the workspaces in an org.
/// These methods require an org-level user token or bot token issued to the manager app, which you can use with <see cref="ISlackApiClient.WithAccessToken"/>.
/// </summary>
public interface IAppsManagedTeamAccessApi
{
    /// <summary>
    /// Revoke a managed app's access to workspaces in an org.
    /// The app stays installed on the org, and only the workspace grants named in <paramref name="teamIds"/> are removed.
    /// </summary>
    /// <remarks>
    /// This is the inverse of the <c>teamIds</c> argument of <see cref="IAppsApi.ManagedInstall"/>.
    /// See the <a href="https://docs.slack.dev/reference/methods/apps.managed.teamAccess.revoke/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="appId">Encoded ID of the managed app to revoke workspace access from. Must be an app the calling manager app manages.</param>
    /// <param name="teamIds">
    /// The workspaces to revoke the app's access on.
    /// Workspace IDs only: an enterprise ID is rejected, so this method can never revoke the app across the whole org,
    /// and it never clears the org-wide install or the setting that grants workspaces created later.
    /// A workspace the app has no grant on is accepted and ignored, so the same request can safely be sent again.
    /// </param>
    /// <param name="excludeFutureWorkspaces">
    /// Set to <c>true</c> to also stop the app being granted automatically on workspaces created later.
    /// An org-wide <see cref="IAppsApi.ManagedInstall"/> marks the app for that, and revoking workspaces does not undo it,
    /// so an app revoked everywhere otherwise comes back on the next workspace the org creates.
    /// Applied before any grant is removed, so a failed request leaves the app's current grants untouched and is safe to retry.
    /// </param>
    /// <param name="cancellationToken"></param>
    Task Revoke(string appId, IEnumerable<string> teamIds, bool excludeFutureWorkspaces = false, CancellationToken cancellationToken = default);
}

public class AppsManagedTeamAccessApi(ISlackApiClient client) : IAppsManagedTeamAccessApi
{
    public Task Revoke(string appId, IEnumerable<string> teamIds, bool excludeFutureWorkspaces = false, CancellationToken cancellationToken = default) =>
        client.Post("apps.managed.teamAccess.revoke", new Args
            {
                { "app_id", appId },
                { "team_ids", teamIds },
                { "exclude_future_workspaces", excludeFutureWorkspaces }
            }, cancellationToken);
}
