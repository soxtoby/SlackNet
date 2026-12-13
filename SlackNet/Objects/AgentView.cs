using System;
using Newtonsoft.Json;

namespace SlackNet;

/// <summary>
/// A view attached to a code channel, rendered as a tab in the channel.
/// </summary>
/// <remarks>See the <a href="https://docs.slack.dev/reference/methods/agents.conversations.listViews/">Slack documentation</a> for more information.</remarks>
public class AgentView
{
    /// <summary>
    /// The encoded channel tab ID of the view.
    /// For the Code tab diff (a diff with no view key) this is always <c>code</c>; a keyed diff has its own tab ID.
    /// For a pull request view it is the tab's ID, or <c>pr-</c> followed by 16 hexadecimal characters.
    /// </summary>
    public required string ViewId { get; set; }

    /// <summary>
    /// The type of the view.
    /// </summary>
    public AgentViewType Type { get; set; }

    /// <summary>
    /// The agent-assigned stable key of the view. Absent for the Code tab diff, canvas views, and list views.
    /// </summary>
    public string? ViewKey { get; set; }

    /// <summary>
    /// The display label of the view tab, when one is stored.
    /// </summary>
    public string? Name { get; set; }

    /// <summary>
    /// The display label of the view tab.
    /// </summary>
    [Obsolete("Use Name instead.")]
    [JsonIgnore]
    public string? Label
    {
        get => Name;
        set => Name = value;
    }

    /// <summary>
    /// The encoded ID of the backing file, of the canvas itself for a canvas view, or of the list itself for a list view.
    /// Absent for pull request views.
    /// </summary>
    public string? FileId { get; set; }

    /// <summary>
    /// For pull request views, the stored pull request URL in canonical form.
    /// </summary>
    public string? PrUrl { get; set; }

    /// <summary>
    /// The user ID of the agent bot that created the view, and the only one that can update it.
    /// It is also the only one that can remove it, except for canvas and list views, which any of the channel's agent bots can remove.
    /// Absent when any of the channel's agent bots can update the view, such as the Code tab diff.
    /// </summary>
    public string? OwnerBotUserId { get; set; }

    /// <summary>
    /// The current content version of the view.
    /// </summary>
    public int ContentVersion { get; set; }

    /// <summary>
    /// Unix timestamp of when the view was first created, or <c>0</c> when unknown.
    /// </summary>
    public int DateAdded { get; set; }

    /// <summary>
    /// The time the view was first created.
    /// </summary>
    [JsonIgnore]
    public DateTime Added => DateAdded.ToDateTime().GetValueOrDefault();
}

/// <summary>
/// The kind of an <see cref="AgentView"/>, which determines what it renders.
/// </summary>
public enum AgentViewType
{
    /// <summary>
    /// A full, self-contained HTML document, rendered in a sandboxed context.
    /// </summary>
    Html,

    /// <summary>
    /// A unified diff, shown in the channel's code tab, or in a tab of its own when it has a view key.
    /// </summary>
    Diff,

    /// <summary>
    /// Block Kit blocks.
    /// </summary>
    BlockKit,

    /// <summary>
    /// A canvas.
    /// </summary>
    Canvas,

    /// <summary>
    /// A Slack List.
    /// </summary>
    List,

    /// <summary>
    /// A pull request on github.com.
    /// </summary>
    PullRequest
}
