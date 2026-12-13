#nullable disable
using SlackNet.WebApi;

namespace SlackNet.Events;

/// <summary>
/// Slack requests the connection status of a user with your app.
/// Sent when Slack has no record of whether a user is connected to your app and cannot decide whether to offer them a Connect button.
/// Acknowledge the event as usual, then call either <see cref="IAppsUserConnectionApi.Update"/> or <see cref="IAppsUserConnectionApi.BulkUpdate"/> to report the user's connection status.
/// </summary>
/// <remarks>
/// Acknowledging the event isn't enough: until you report a status, Slack shows no Connect button for that user.
/// Slack asks at most once an hour for each user, so a missed answer can leave the user without a button for up to an hour.
/// Apps using standardized app authentication must subscribe to this event.
/// See the <a href="https://docs.slack.dev/reference/events/user_connection_status_requested/">Slack documentation</a> for more information.
/// </remarks>
public class UserConnectionStatusRequested : Event
{
    /// <summary>
    /// The <see cref="SlackNet.User.Id"/> of the user whose connection status Slack is requesting.
    /// </summary>
    public string User { get; set; }
}
