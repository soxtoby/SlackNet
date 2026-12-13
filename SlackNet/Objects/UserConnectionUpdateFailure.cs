namespace SlackNet;

/// <summary>
/// A user whose connection status update did not fully succeed.
/// </summary>
public class UserConnectionUpdateFailure
{
    public required string UserId { get; set; }

    /// <summary>
    /// Why this user's update did not fully succeed.
    /// Null if Slack returned an error SlackNet doesn't know, which should be treated as a generic failure.
    /// </summary>
    public UserConnectionUpdateError? Error { get; set; }
}
