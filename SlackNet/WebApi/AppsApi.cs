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

    public Task Uninstall(string clientId, string clientSecret, CancellationToken cancellationToken = default) =>
        client.Post("apps.uninstall", new Args(), new SlackFormContent // apps.uninstall doesn't accept JSON, and form content keeps the client secret out of the URL
                {
                    { "client_id", clientId },
                    { "client_secret", clientSecret }
                },
            cancellationToken);
}
