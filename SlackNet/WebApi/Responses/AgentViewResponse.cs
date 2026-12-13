namespace SlackNet.WebApi;

public class AgentViewResponse
{
    /// <summary>
    /// The encoded ID of the code channel the view belongs to.
    /// </summary>
    public required string ChannelId { get; set; }

    /// <summary>
    /// The encoded channel tab ID of the view.
    /// For the Code tab diff (a diff with no view key) this is always <c>code</c>; a keyed diff gets its own tab ID.
    /// For pull request views it is the tab's ID, or <c>pr-</c> followed by 16 hexadecimal characters.
    /// </summary>
    public required string ViewId { get; set; }

    /// <summary>
    /// The encoded ID of the backing file for the view.
    /// For HTML and Block Kit views this is the agent-owned content file (for an HTML view attached by file ID, that file); for diff views it is the diff snippet file;
    /// for canvas views it is the canvas's file ID (same value as <see cref="CanvasId"/>); for list views it is the list's file ID (same value as <see cref="ListId"/>).
    /// For pull request views, which have no backing file, it is an empty string.
    /// </summary>
    public required string FileId { get; set; }

    /// <summary>
    /// For pull request views, the stored pull request URL in canonical form. Absent for other view types.
    /// </summary>
    public string? PrUrl { get; set; }

    /// <summary>
    /// Server-assigned content version, monotonically increasing per view.
    /// </summary>
    public int ContentVersion { get; set; }

    /// <summary>
    /// The type of the view that was created or updated.
    /// </summary>
    public AgentViewType Type { get; set; }

    /// <summary>
    /// For canvas views, the encoded ID of the attached canvas. Absent for other view types.
    /// </summary>
    public string? CanvasId { get; set; }

    /// <summary>
    /// For list views, the encoded ID of the attached Slack List. Absent for other view types.
    /// </summary>
    public string? ListId { get; set; }
}
