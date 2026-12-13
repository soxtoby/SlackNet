namespace SlackNet.WebApi;

public class AppCreationResponse
{
    public required string AppId { get; set; }
    public AppCredentials Credentials { get; set; } = new();
    public string? OauthAuthorizeUrl { get; set; }

    /// <summary>
    /// The team ID where the app was created.
    /// </summary>
    public string? TeamId { get; set; }

    /// <summary>
    /// The team domain where the app was created.
    /// </summary>
    public string? TeamDomain { get; set; }

    /// <summary>
    /// An app-level token (<c>xapp-</c>) with the <c>connections:write</c> and <c>authorizations:read</c> scopes.
    /// Returned only when <see cref="IAppsManifestApi.Create"/> is called with <c>generateAppToken</c> set to <c>true</c>.
    /// </summary>
    public string? AppToken { get; set; }
}
