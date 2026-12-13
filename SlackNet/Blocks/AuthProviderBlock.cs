#nullable disable
using System.Collections.Generic;

namespace SlackNet.Blocks;

/// <summary>
/// Displays authentication provider information, including its icon, name, and connection state.
/// Clicks reach your app as block actions with fixed action IDs: <c>auth_provider_connect</c> for Connect and <c>auth_provider_disconnect</c> for Disconnect,
/// with the provider's <see cref="Value"/> as the action's value.
/// </summary>
/// <remarks>See the <a href="https://docs.slack.dev/reference/block-kit/blocks/auth-provider-block">Slack documentation</a> for more information.</remarks>
[SlackType("auth_provider")]
public class AuthProviderBlock() : Block("auth_provider")
{
    /// <summary>
    /// Unique identifier for this provider within the app.
    /// Sent as the value of the Connect button and the standalone Disconnect button in interaction payloads, which identifies the provider.
    /// Their <c>action_id</c>s are always <c>auth_provider_connect</c> and <c>auth_provider_disconnect</c>.
    /// A Disconnect folded into the <see cref="Accessory"/> overflow arrives on that overflow's <c>action_id</c> instead; see <see cref="Accessory"/>.
    /// </summary>
    public string Value { get; set; }

    /// <summary>
    /// Human-readable name of the provider.
    /// </summary>
    public PlainText Name { get; set; }

    /// <summary>
    /// Whether this provider is currently connected or disconnected. Slack records this state for the user.
    /// </summary>
    public bool IsConnected { get; set; }

    /// <summary>
    /// Brief description of what this connection enables. Shown only while the user isn't connected.
    /// </summary>
    public PlainText Description { get; set; }

    /// <summary>
    /// URL for the provider icon image. Must be HTTPs format.
    /// Falls back to the app's avatar when absent. If the image fails to load, Slack shows a default icon.
    /// </summary>
    public string IconUrl { get; set; }

    /// <summary>
    /// OAuth redirect URL opened when the user clicks Connect. Must be HTTPs format on a host listed in the app manifest's user connection auth hosts,
    /// or localhost while you develop.
    /// </summary>
    public string AuthUrl { get; set; }

    /// <summary>
    /// URL opened when the user clicks Disconnect. Must be HTTPs format on a host listed in the app manifest's user connection auth hosts,
    /// or localhost while you develop.
    /// </summary>
    public string DisconnectUrl { get; set; }

    /// <summary>
    /// Display name of the connected account, shown when <see cref="IsConnected"/> is true.
    /// Slack keeps it for up to an hour to show your views and never saves it with a view, so send it every time you publish or update a view,
    /// and republish a Home tab to keep showing it.
    /// </summary>
    public PlainText ConnectedIdentity { get; set; }

    /// <summary>
    /// Additional context about the connection, such as an org, tenant, or workspace name. Kept the same way as <see cref="ConnectedIdentity"/>.
    /// </summary>
    public PlainText ConnectedContext { get; set; }

    /// <summary>
    /// Overflow menu shown when connected (e.g., Switch accounts).
    /// Slack adds Disconnect as its first option; picking it arrives on this overflow's <see cref="OverflowMenu.ActionId"/>
    /// with a <see cref="OverflowAction.SelectedOption"/> value of <c>auth_provider_disconnect</c> and no provider value.
    /// Options of your own that use that value are dropped.
    /// Don't use <c>auth_provider_connect</c> or <c>auth_provider_disconnect</c> as the overflow's action ID.
    /// </summary>
    public OverflowMenu Accessory { get; set; }

    /// <summary>
    /// Stable blocks rendered by clients that don't recognize auth provider blocks, spliced into the parent blocks array.
    /// </summary>
    [IgnoreIfEmpty]
    public IList<Block> Fallback { get; set; } = [];
}
