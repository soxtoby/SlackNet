using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Args = System.Collections.Generic.Dictionary<string, object?>;

namespace SlackNet.WebApi;

/// <summary>
/// Configures the permissions of managed apps.
/// These methods require a user token or bot token issued to the manager app, which you can use with <see cref="ISlackApiClient.WithAccessToken"/>.
/// Either way, these methods can only set permissions for apps the manager app manages.
/// </summary>
public interface IAppsManagedPermissionsApi
{
    /// <summary>
    /// Set who can interact with a managed app.
    /// Lets a manager app configure the permissions of an app it manages, using its user token or bot token.
    /// Permissions can only be set before the app is installed: if the app is already installed, this method makes no change and returns the app's current permissions.
    /// </summary>
    /// <remarks>See the <a href="https://docs.slack.dev/reference/methods/apps.managed.permissions.set/">Slack documentation</a> for more information.</remarks>
    /// <param name="appId">ID of the managed app to configure.</param>
    /// <param name="permissions">
    /// Who can interact with the app. Use <see cref="ManagedAppPermissionType.Everyone"/> to allow all members, <see cref="ManagedAppPermissionType.AppOwner"/> to restrict access to the app's owner,
    /// or <see cref="ManagedAppPermissionType.SpecificUsers"/> to allow only the members and user groups you list in <paramref name="userIds"/> and <paramref name="usergroupIds"/>.
    /// </param>
    /// <param name="userIds">
    /// The members who may interact with the app. With <see cref="ManagedAppPermissionType.SpecificUsers"/>, pass <paramref name="userIds"/>, <paramref name="usergroupIds"/>, or both; neither is allowed with any other value.
    /// The lists don't include the app's owner unless you list them.
    /// </param>
    /// <param name="usergroupIds">
    /// The user groups whose members may interact with the app. Each must be an org-level or IdP-synced user group in the app's organization.
    /// Allowed only with <see cref="ManagedAppPermissionType.SpecificUsers"/>, alongside or instead of <paramref name="userIds"/>, and only in Enterprise orgs.
    /// </param>
    /// <param name="cancellationToken"></param>
    /// <returns>The app's permissions, which are unchanged if the app was already installed.</returns>
    Task<AppPermissions> Set(
        string appId,
        ManagedAppPermissionType permissions,
        IEnumerable<string>? userIds = null,
        IEnumerable<string>? usergroupIds = null,
        CancellationToken cancellationToken = default);
}

public class AppsManagedPermissionsApi(ISlackApiClient client) : IAppsManagedPermissionsApi
{
    public Task<AppPermissions> Set(
        string appId,
        ManagedAppPermissionType permissions,
        IEnumerable<string>? userIds = null,
        IEnumerable<string>? usergroupIds = null,
        CancellationToken cancellationToken = default
    ) =>
        client.Post<AppPermissions>("apps.managed.permissions.set", new Args
            {
                { "app_id", appId },
                { "permissions", permissions },
                { "user_ids", userIds },
                { "usergroup_ids", usergroupIds }
            }, cancellationToken);
}
