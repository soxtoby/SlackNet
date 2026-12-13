#nullable disable
using SlackNet.WebApi;

namespace SlackNet.Events;

/// <summary>
/// A managed app was deleted.
/// Slack sends this event to the app's manager app, whether the app was deleted with <see cref="IAppsManifestApi.Delete"/>, from the app settings, or by a workspace admin.
/// Use it to clean up any resources on your platform for the deleted app.
/// </summary>
/// <remarks>
/// Slack sends the event only while your manager app still manages the app.
/// If you disconnected the app with <see cref="IAppsApi.DisconnectManager"/> before it was deleted, your manager app receives nothing.
/// It's an app-level event, delivered directly to your manager app, so its <see cref="EventCallback"/> has no <see cref="EventCallback.Authorizations"/>,
/// and its <see cref="EventCallback.ApiAppId"/> is your manager app's ID, not the deleted app's.
/// The event doesn't include the deleted app's name, workspace, or manifest, and you can't read them afterward with <see cref="IAppsManifestApi.Export"/>.
/// Store whatever you need about a managed app while it exists, keyed by its app ID.
/// See the <a href="https://docs.slack.dev/reference/events/managed_app_deleted/">Slack documentation</a> for more information.
/// </remarks>
public class ManagedAppDeleted : Event
{
    /// <summary>
    /// ID of the deleted managed app.
    /// </summary>
    public string AppId { get; set; }
}
