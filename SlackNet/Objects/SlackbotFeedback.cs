using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace SlackNet;

/// <summary>
/// Feedback a person gave Slackbot.
/// </summary>
/// <remarks>See the <a href="https://docs.slack.dev/reference/methods/slackbot.feedback.list/">Slack documentation</a> for more information.</remarks>
public class SlackbotFeedback
{
    /// <summary>
    /// The rating the user gave. <see cref="SlackbotFeedbackRating.NoRating"/> only appears on older feedback. Survey responses are not included.
    /// </summary>
    public SlackbotFeedbackRating Rating { get; set; }

    /// <summary>
    /// When the feedback was given, in unix seconds.
    /// </summary>
    public int DateCreated { get; set; }

    /// <summary>
    /// When the feedback was given.
    /// </summary>
    [JsonIgnore]
    public DateTime Created => DateCreated.ToDateTime().GetValueOrDefault();

    /// <summary>
    /// Workspace the user gave feedback from.
    /// </summary>
    public required string TeamId { get; set; }

    /// <summary>
    /// User who gave the feedback.
    /// </summary>
    public required string UserId { get; set; }

    /// <summary>
    /// What the user wrote in the feedback form, or null when they wrote nothing.
    /// </summary>
    public string? UserComments { get; set; }

    /// <summary>
    /// ID of the request that produced the rated turn, or null when it was not recorded.
    /// </summary>
    public string? UniqueId { get; set; }

    /// <summary>
    /// ID of the Slackbot conversation the rated turn is in, the same as <c>conversation_id</c> on Slackbot's traces
    /// (for example <c>1712345500000000</c>), or null when it was not recorded.
    /// </summary>
    public string? ConversationId { get; set; }

    /// <summary>
    /// Whether <see cref="Messages"/> has the conversation.
    /// </summary>
    public SlackbotFeedbackMessagesStatus MessagesStatus { get; set; }

    /// <summary>
    /// The conversation up to and including the turn the user rated, oldest first: each turn is what they asked, then Slackbot's reply.
    /// A question is left out when Slackbot started that turn rather than the user.
    /// The rated turn is always included, but earlier turns can be missing: only the first 100 messages of a thread are read,
    /// so in a longer conversation the turns between those and the rated turn are left out.
    /// Null unless <see cref="MessagesStatus"/> is <see cref="SlackbotFeedbackMessagesStatus.Shared"/>.
    /// </summary>
    public IList<SlackbotFeedbackMessage>? Messages { get; set; }

    /// <summary>
    /// Reasons the user picked. Positive feedback says what Slackbot helped with; negative feedback says what went wrong.
    /// </summary>
    public IList<SlackbotFeedbackSelection> FeedbackSelections { get; set; } = [];
}

/// <summary>
/// The rating a user gave in <see cref="SlackbotFeedback"/>.
/// </summary>
public enum SlackbotFeedbackRating
{
    Positive,
    Negative,
    NoRating
}

/// <summary>
/// Whether <see cref="SlackbotFeedback.Messages"/> has the conversation.
/// </summary>
public enum SlackbotFeedbackMessagesStatus
{
    Shared,

    /// <summary>
    /// The user did not agree to share the conversation.
    /// </summary>
    NotShared,

    /// <summary>
    /// The conversation was shared but could not be read.
    /// </summary>
    Unavailable
}

/// <summary>
/// A reason a user picked in <see cref="SlackbotFeedback"/>.
/// </summary>
public enum SlackbotFeedbackSelection
{
    FoundInformation,
    DraftedContent,
    ScheduledMeetings,
    BrainstormedIdeas,
    ManagedTasks,
    InaccurateInformation,
    WrongDatesOrTimes,
    WrongPersonCredited,
    MissedKnownInformation,
    IrrelevantSourcesOrActions,
    BrokenLinks,
    ActionFailed,
    Slow,
    ToneOrFormatting,
    InappropriateContent,
    Other
}

/// <summary>
/// A message in the conversation a user rated in <see cref="SlackbotFeedback"/>.
/// </summary>
public class SlackbotFeedbackMessage
{
    public SlackbotFeedbackMessageRole Role { get; set; }

    /// <summary>
    /// Text of the message.
    /// </summary>
    public required string Text { get; set; }
}

/// <summary>
/// Who sent a <see cref="SlackbotFeedbackMessage"/>.
/// </summary>
public enum SlackbotFeedbackMessageRole
{
    /// <summary>
    /// The question.
    /// </summary>
    User,

    /// <summary>
    /// Slackbot's reply.
    /// </summary>
    Assistant
}
