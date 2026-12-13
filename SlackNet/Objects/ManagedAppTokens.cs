namespace SlackNet;

/// <summary>
/// The tokens for a managed app installed with <see cref="WebApi.IAppsApi.ManagedInstall"/>.
/// </summary>
public class ManagedAppTokens
{
    /// <summary>
    /// App level token with <c>connections:write</c> if socket mode is enabled.
    /// </summary>
    public string? AppLevelToken { get; set; }

    /// <summary>
    /// Bot API access token if bot scopes are requested.
    /// It can be an empty string, so check for a non-empty value.
    /// </summary>
    public string? BotAccessToken { get; set; }

    /// <summary>
    /// Bot refresh token if token rotation is enabled.
    /// </summary>
    public string? BotRefreshToken { get; set; }

    /// <summary>
    /// Number of seconds when the bot token expires.
    /// </summary>
    public int? BotTokenExpiresIn { get; set; }

    /// <summary>
    /// User API access token for the calling user, if user scopes are requested. Never returned on a bot-token call.
    /// </summary>
    public string? UserAccessToken { get; set; }

    /// <summary>
    /// User refresh token if token rotation is enabled.
    /// </summary>
    public string? UserRefreshToken { get; set; }

    /// <summary>
    /// Number of seconds when the user token expires.
    /// </summary>
    public int? UserTokenExpiresIn { get; set; }
}
