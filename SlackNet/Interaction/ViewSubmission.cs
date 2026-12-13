#nullable disable
using System.Collections.Generic;
using SlackNet.Blocks;
using SlackNet.WebApi;

namespace SlackNet.Interaction;

public class ViewSubmission : InteractionRequest
{
    /// <summary>
    /// The source view of the modal that the user submitted.
    /// </summary>
    public ViewInfo View { get; set; }

    /// <summary>
    /// A unique value which is optionally accepted in <see cref="IViewsApi"/> API calls.
    /// When provided to those APIs, the hash is validated such that only the most recent view can be updated.
    /// This should be used to ensure the correct view is being updated when updates are happening asynchronously.
    /// </summary>
    public string Hash { get; set; }

    /// <summary>
    /// Present when a comment is posted or edited in a Work Object flexpane, to allow the app to acknowledge the action via <see cref="IEntityApi.AcknowledgeCommentAction"/>.
    /// </summary>
    public string TriggerId { get; set; }

    /// <summary>
    /// Response URLs for the select menus in the view that have <see cref="ConversationSelectMenu.ResponseUrlEnabled"/> or <see cref="ChannelSelectMenu.ResponseUrlEnabled"/> set,
    /// used to send message responses to the conversations the user selected.
    /// </summary>
    public IList<ViewResponseUrl> ResponseUrls { get; set; } = [];
}

public class ViewResponseUrl
{
    /// <summary>
    /// The ID of the block containing the select menu.
    /// </summary>
    public string BlockId { get; set; }

    /// <summary>
    /// The ID of the select menu.
    /// </summary>
    public string ActionId { get; set; }

    /// <summary>
    /// The ID of the conversation the response URL will publish to.
    /// </summary>
    public string ChannelId { get; set; }

    /// <summary>
    /// The URL to send message responses to.
    /// </summary>
    public string ResponseUrl { get; set; }
}
