using SlackNet.Blocks;

namespace SlackNet;

/// <summary>
/// Authentication provider information, including its icon, name, and connection state.
/// </summary>
/// <remarks>See the <a href="https://docs.slack.dev/reference/block-kit/blocks/auth-provider-block/">Slack documentation</a> for more information.</remarks>
public class AuthProvider
{
    /// <summary>
    /// Unique identifier for this provider within the app.
    /// Sent as the value of the Connect button and the standalone Disconnect button in interaction payloads, which identifies the provider.
    /// Their <c>action_id</c>s are always <c>auth_provider_connect</c> and <c>auth_provider_disconnect</c>.
    /// A Disconnect folded into the <see cref="Accessory"/> overflow arrives on that overflow's <c>action_id</c> instead; see <see cref="Accessory"/>.
    /// </summary>
    public required string Value { get; set; }

    /// <summary>
    /// Human-readable name of the provider.
    /// </summary>
    public required PlainText Name { get; set; }

    /// <summary>
    /// Brief description of what this connection enables. Shown only while the user isn't connected.
    /// </summary>
    public PlainText? Description { get; set; }

    /// <summary>
    /// URL for the provider icon image. Must be HTTPs format.
    /// Falls back to the app's avatar when absent or when the image fails to load.
    /// </summary>
    public string? IconUrl { get; set; }

    /// <summary>
    /// OAuth redirect URL opened when the user clicks Connect. Must be HTTPs format on a registered auth host.
    /// While you develop, an app that isn't distributed or listed in the Slack Marketplace can also use <c>http</c> or <c>https</c> <c>localhost</c> or <c>127.0.0.1</c>,
    /// with an optional port, shown only to the app's collaborators.
    /// </summary>
    public string? AuthUrl { get; set; }

    /// <summary>
    /// URL opened when the user clicks Disconnect. Must be HTTPs format on a registered auth host.
    /// While you develop, an app that isn't distributed or listed in the Slack Marketplace can also use <c>http</c> or <c>https</c> <c>localhost</c> or <c>127.0.0.1</c>,
    /// with an optional port, shown only to the app's collaborators.
    /// </summary>
    public string? DisconnectUrl { get; set; }

    /// <summary>
    /// Whether this provider is currently connected or disconnected. Slack records this state for the user.
    /// </summary>
    public required bool IsConnected { get; set; }

    /// <summary>
    /// Display name of the connected account, shown when <see cref="IsConnected"/> is true.
    /// </summary>
    public PlainText? ConnectedIdentity { get; set; }

    /// <summary>
    /// Additional context about the connection (e.g., org or workspace name).
    /// </summary>
    public PlainText? ConnectedContext { get; set; }

    /// <summary>
    /// Overflow menu shown when connected (e.g., Switch accounts).
    /// Slack adds Disconnect as its first option; picking it arrives on this overflow's <see cref="OverflowMenu.ActionId"/>
    /// with a <see cref="OverflowAction.SelectedOption"/> value of <c>auth_provider_disconnect</c> and no provider value.
    /// Options of your own that use that value are dropped.
    /// </summary>
    public OverflowMenu? Accessory { get; set; }
}
