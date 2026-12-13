namespace SlackNet.WebApi;

/// <summary>
/// Which channels to include in <see cref="IAdminAnalyticsChannelsApi"/> results.
/// </summary>
public enum AnalyticsChannelPrivacy
{
    Public,

    /// <summary>
    /// Needs permission to view private channel analytics.
    /// </summary>
    Private,

    /// <summary>
    /// Needs permission to view private channel analytics.
    /// </summary>
    All
}
