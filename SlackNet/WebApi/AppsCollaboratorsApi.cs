using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Args = System.Collections.Generic.Dictionary<string, object?>;

namespace SlackNet.WebApi;

/// <summary>
/// Manages the collaborators of managed apps.
/// These methods require a user token issued to the manager app, or an <a href="https://docs.slack.dev/authentication/tokens/#config">app configuration access token</a>,
/// which you can use with <see cref="ISlackApiClient.WithAccessToken"/>.
/// With a manager app's token, these methods only work on apps the manager app manages. A configuration token skips that check and works on any app its user can manage.
/// </summary>
public interface IAppsCollaboratorsApi
{
    /// <summary>
    /// Add a collaborator to a managed app.
    /// </summary>
    /// <remarks>
    /// The user can be a person or your manager app's own bot user, and every collaborator is added as an owner.
    /// Adding your manager app's bot user as an owner is what lets you manage the app with a bot token later, after the person who created it is gone.
    /// Only a user token can add it, so add the bot user with the creator's token right after you create the app.
    /// See the <a href="https://docs.slack.dev/reference/methods/apps.collaborators.add/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="appId">The ID of the app to add the collaborator to.</param>
    /// <param name="userId">The ID of the user to add as a collaborator.</param>
    /// <param name="cancellationToken"></param>
    Task Add(string appId, string userId, CancellationToken cancellationToken = default);

    /// <summary>
    /// List collaborators for a managed app.
    /// </summary>
    /// <remarks>
    /// The response doesn't include a name, email, or permission level, and it doesn't distinguish collaborators added as readers from owners.
    /// See the <a href="https://docs.slack.dev/reference/methods/apps.collaborators.list/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="appId">The ID of the app to list collaborators for.</param>
    /// <param name="limit">The maximum number of items to return.</param>
    /// <param name="cursor">
    /// Set <paramref name="cursor"/> to the <see cref="ResponseMetadata.NextCursor"/> returned in <see cref="AppCollaboratorListResponse.ResponseMetadata"/>
    /// by the previous call to list items in the next page.
    /// </param>
    /// <param name="cancellationToken"></param>
    Task<AppCollaboratorListResponse> List(string appId, int limit = 100, string? cursor = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Remove a collaborator from a managed app.
    /// </summary>
    /// <remarks>
    /// You can't remove the last collaborator with owner permissions.
    /// While the app is managed, only your manager app can remove its own bot user.
    /// See the <a href="https://docs.slack.dev/reference/methods/apps.collaborators.remove/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="appId">The ID of the app the user is a collaborator on.</param>
    /// <param name="userId">The ID of the user to remove as a collaborator.</param>
    /// <param name="cancellationToken"></param>
    /// <returns>Warnings, such as a reminder to rotate any secrets the removed collaborator could access, including app-level tokens.</returns>
    Task<IList<string>> Remove(string appId, string userId, CancellationToken cancellationToken = default);
}

public class AppsCollaboratorsApi(ISlackApiClient client) : IAppsCollaboratorsApi
{
    public Task Add(string appId, string userId, CancellationToken cancellationToken = default) =>
        client.Post("apps.collaborators.add", new Args
            {
                { "app_id", appId },
                { "user_id", userId }
            }, cancellationToken);

    public Task<AppCollaboratorListResponse> List(string appId, int limit = 100, string? cursor = null, CancellationToken cancellationToken = default) =>
        client.Post<AppCollaboratorListResponse>("apps.collaborators.list", new Args
            {
                { "app_id", appId },
                { "limit", limit },
                { "cursor", cursor }
            }, cancellationToken);

    public async Task<IList<string>> Remove(string appId, string userId, CancellationToken cancellationToken = default) =>
        (await client.Post<CollaboratorRemoveResponse>("apps.collaborators.remove", new Args
            {
                { "app_id", appId },
                { "user_id", userId }
            }, cancellationToken).ConfigureAwait(false)).Warnings;
}
