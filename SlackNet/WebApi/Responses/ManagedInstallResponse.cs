using System.Collections.Generic;

namespace SlackNet.WebApi;

public class ManagedInstallResponse
{
    /// <summary>
    /// The ID of the installed app.
    /// </summary>
    public required string AppId { get; set; }

    /// <summary>
    /// The workspace or org the calling token belongs to, which is an enterprise ID for an org token.
    /// It isn't necessarily the team ID you passed, so read <see cref="TeamIds"/> for the workspaces the call acted on.
    /// </summary>
    public required string TeamId { get; set; }

    /// <summary>
    /// Set of corresponding tokens for the managed app.
    /// </summary>
    public ManagedAppTokens ApiAccessTokens { get; set; } = new();

    /// <summary>
    /// The managed app's signing secret. Returned only to manager apps approved to read it, and only in their own org; absent for every other caller.
    /// </summary>
    public string? SigningSecret { get; set; }

    /// <summary>
    /// The workspaces this call granted the app on, resolved from the <c>teamIds</c> argument or from a <c>teamId</c> naming a single workspace.
    /// Every workspace listed has a grant, because a refused grant returns <c>installation_failed</c> instead.
    /// Empty when the call named no workspace, including the org-wide install, whose grant covers every workspace in the org and is described by <see cref="TeamId"/>.
    /// A workspace that already had a grant is still listed, and its existing grant is left untouched.
    /// </summary>
    public IList<string> TeamIds { get; set; } = [];
}
