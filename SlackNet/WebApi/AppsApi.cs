using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Args = System.Collections.Generic.Dictionary<string, object?>;

namespace SlackNet.WebApi;

public interface IAppsApi
{
    /// <summary>
    /// Connect an existing app to the calling manager app so the manager app can configure it.
    /// The calling user must be an owner of the app being connected.
    /// </summary>
    /// <remarks>
    /// Called with a manager app user token, which you can use with <see cref="ISlackApiClient.WithAccessToken"/>.
    /// The token must be on the manager app's own org (or, for a manager app developed on a standalone workspace, that workspace).
    /// Within it, a token on an org, or on a workspace that belongs to an org, can connect any app developed in that org;
    /// a token on a standalone workspace can only connect apps developed on that workspace.
    /// If the app is already managed by the calling manager app, a <see cref="SlackException"/> is thrown with an <c>app_already_managed</c> error.
    /// If you're reconciling state, treat that error as success.
    /// See the <a href="https://docs.slack.dev/reference/methods/apps.connectManager/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="appId">The ID of the app to connect to the calling manager app.</param>
    /// <param name="cancellationToken"></param>
    /// <returns>
    /// The connected app's signing secret.
    /// Returned only to manager apps approved to read it, and only in their own org; null for every other caller.
    /// </returns>
    Task<string?> ConnectManager(string appId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Disconnect the manager app from a managed app so it is no longer managed.
    /// The managed app's developer regains full control.
    /// </summary>
    /// <remarks>
    /// Called with a manager app token, either its user token or its bot token, which you can use with <see cref="ISlackApiClient.WithAccessToken"/>.
    /// This method can only disconnect apps that are currently managed by the calling manager app and that are reachable from this token:
    /// a token on an org, or on a workspace that belongs to an org, reaches apps developed in that org;
    /// a token on a standalone workspace reaches only apps developed on that workspace.
    /// To manage the app again, use <see cref="ConnectManager"/>.
    /// See the <a href="https://docs.slack.dev/reference/methods/apps.disconnectManager/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="appId">The ID of the managed app to disconnect from its manager.</param>
    /// <param name="cancellationToken"></param>
    Task DisconnectManager(string appId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Install a managed app on behalf of a manager app, without sending the user through the OAuth install flow.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Called with a user token or bot token issued to the manager app, which you can use with <see cref="ISlackApiClient.WithAccessToken"/>.
    /// A bot token can only reinstall a managed app that's already installed.
    /// </para>
    /// <para>
    /// Grants add up. Calling the method again with a different workspace adds to the app's grants and revokes nothing.
    /// To remove a grant, use <see cref="IAppsManagedTeamAccessApi.Revoke"/>.
    /// </para>
    /// <para>
    /// Some errors, such as <c>app_approval_request_eligible</c>, include an install URL based on the app's current manifest, pointing to the team that refused,
    /// which you can redirect the user to for the standard OAuth install.
    /// Read it with <see cref="SlackException.ErrorField{T}"/> using <c>oauth_authorize_url</c>. It isn't guaranteed, so always check for it before you redirect.
    /// When this call files an approval request with <paramref name="requestApproval"/>, read the request's ID from the <c>app_approval_request_pending</c> error using <c>request_id</c>.
    /// </para>
    /// See the <a href="https://docs.slack.dev/reference/methods/apps.managedInstall/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="appId">The ID of the managed app to install.</param>
    /// <param name="teamId">
    /// When called with an org token, one can specify a single workspace within that org to create a grant on, or provide the enterprise ID to grant to all workspaces.
    /// Mutually exclusive with <paramref name="teamIds"/>. This field will be ignored if the API call is sent using a workspace-level token.
    /// </param>
    /// <param name="teamIds">
    /// When called with an org token, the workspaces within that org to create grants on.
    /// Workspace IDs only: unlike <paramref name="teamId"/>, an enterprise ID is rejected, so this argument can never fan the install out to the whole org and never marks the app for future workspaces.
    /// Mutually exclusive with <paramref name="teamId"/>. Ignored if the API call is sent using a workspace-level token.
    /// </param>
    /// <param name="excludeFutureWorkspaces">
    /// Only applies when the install grants the app to every workspace in the org (an org token with no <paramref name="teamId"/>, or the enterprise ID passed as <paramref name="teamId"/>).
    /// By default such an install also marks the app to be granted automatically on workspaces created later.
    /// Set to <c>true</c> to grant only the workspaces that exist now, leaving later ones to a subsequent <see cref="ManagedInstall"/> call.
    /// Ignored when <paramref name="teamId"/> names a single workspace or when <paramref name="teamIds"/> is used, neither of which grants future workspaces.
    /// </param>
    /// <param name="botScopes">
    /// List of bot scopes to request for the managed app. Must be a subset of the app's configured bot scopes.
    /// Defaults to all configured bot scopes if omitted.
    /// </param>
    /// <param name="userScopes">
    /// List of user scopes to request for the managed app, for a user token issued to the calling user. Must be a subset of the app's configured user scopes.
    /// Defaults to all configured user scopes if omitted.
    /// Only for manager apps enabled for user scopes, and only with a user token: rejected with <c>user_scopes_not_allowed_for_bot_token</c> on a bot token.
    /// </param>
    /// <param name="requestApproval">
    /// Set to <c>true</c> to file an admin approval request for the calling user when the install would return <c>app_approval_request_eligible</c>;
    /// returns <c>app_approval_request_pending</c> with <c>request_id</c> instead. Scope and app errors are checked first. User tokens only.
    /// </param>
    /// <param name="approvalRequestReason">
    /// Reason shown to admins on the request filed by <paramref name="requestApproval"/>. Plain text: <c>&lt;</c> and <c>&gt;</c> are rejected.
    /// Defaults to one naming the manager app and the user.
    /// </param>
    /// <param name="cancellationToken"></param>
    Task<ManagedInstallResponse> ManagedInstall(
        string appId,
        string? teamId = null,
        IEnumerable<string>? teamIds = null,
        bool excludeFutureWorkspaces = false,
        IEnumerable<string>? botScopes = null,
        IEnumerable<string>? userScopes = null,
        bool requestApproval = false,
        string? approvalRequestReason = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Uninstalls your app from a workspace.
    /// Unlike <see cref="IAuthApi.Revoke"/>, which revokes a single token, this method revokes <i>all</i> tokens associated with a single installation of an app.
    /// </summary>
    /// <remarks>
    /// Called with a token from the installation being uninstalled, which you can use with <see cref="ISlackApiClient.WithAccessToken"/>.
    /// See the <a href="https://docs.slack.dev/reference/methods/apps.uninstall/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="clientId">Issued when you created your application.</param>
    /// <param name="clientSecret">Issued when you created your application.</param>
    /// <param name="cancellationToken"></param>
    Task Uninstall(string clientId, string clientSecret, CancellationToken cancellationToken = default);
}

public class AppsApi(ISlackApiClient client) : IAppsApi
{
    public async Task<string?> ConnectManager(string appId, CancellationToken cancellationToken = default) =>
        (await client.Post<ConnectManagerResponse>("apps.connectManager", new Args { { "app_id", appId } }, cancellationToken).ConfigureAwait(false))
        .SigningSecret;

    public Task DisconnectManager(string appId, CancellationToken cancellationToken = default) =>
        client.Post("apps.disconnectManager", new Args { { "app_id", appId } }, cancellationToken);

    public Task<ManagedInstallResponse> ManagedInstall(
        string appId,
        string? teamId = null,
        IEnumerable<string>? teamIds = null,
        bool excludeFutureWorkspaces = false,
        IEnumerable<string>? botScopes = null,
        IEnumerable<string>? userScopes = null,
        bool requestApproval = false,
        string? approvalRequestReason = null,
        CancellationToken cancellationToken = default
    ) =>
        client.Post<ManagedInstallResponse>("apps.managedInstall", new Args
            {
                { "app_id", appId },
                { "team_id", teamId },
                { "team_ids", teamIds },
                { "exclude_future_workspaces", excludeFutureWorkspaces },
                { "bot_scopes", botScopes },
                { "user_scopes", userScopes },
                // Slack rejects request_approval from bot tokens, so it's only sent when it's true.
                { "request_approval", requestApproval ? true : null },
                { "approval_request_reason", approvalRequestReason }
            }, cancellationToken);

    public Task Uninstall(string clientId, string clientSecret, CancellationToken cancellationToken = default) =>
        client.Post("apps.uninstall", new Args(), new SlackFormContent // apps.uninstall doesn't accept JSON, and form content keeps the client secret out of the URL
                {
                    { "client_id", clientId },
                    { "client_secret", clientSecret }
                },
            cancellationToken);
}
