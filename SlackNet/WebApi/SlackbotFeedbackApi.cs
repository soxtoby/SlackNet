using System;
using System.Threading;
using System.Threading.Tasks;
using Args = System.Collections.Generic.Dictionary<string, object?>;

namespace SlackNet.WebApi;

public interface ISlackbotFeedbackApi
{
    /// <summary>
    /// List the feedback people gave Slackbot in this org, newest first. Only the last 30 days are kept.
    /// </summary>
    /// <remarks>
    /// To match feedback to a trace from <see cref="ISlackbotTracesApi.List"/>:
    /// <see cref="SlackbotFeedback.UniqueId"/> matches the <c>gen_ai.slack.unique_id</c> span attribute and identifies the exact turn that was rated.
    /// <see cref="SlackbotFeedback.ConversationId"/> matches the <c>gen_ai.conversation.id</c> span attribute and identifies the conversation, which can contain many turns.
    /// See the <a href="https://docs.slack.dev/reference/methods/slackbot.feedback.list/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="since">
    /// Start of the window, included.
    /// Later pages with a <paramref name="cursor"/> keep the same <paramref name="since"/>.
    /// </param>
    /// <param name="until">End of the window, included.</param>
    /// <param name="limit">Maximum number of feedback items to return. Defaults to 100.</param>
    /// <param name="cursor">
    /// Paginate through collections of data by setting the cursor parameter to a <see cref="ResponseMetadata.NextCursor"/> property
    /// returned by a previous request's <see cref="SlackbotFeedbackListResponse.ResponseMetadata"/>.
    /// </param>
    /// <param name="cancellationToken"></param>
    Task<SlackbotFeedbackListResponse> List(
        DateTime since,
        DateTime until,
        int? limit = null,
        string? cursor = null,
        CancellationToken cancellationToken = default);
}

public class SlackbotFeedbackApi(ISlackApiClient client) : ISlackbotFeedbackApi
{
    public Task<SlackbotFeedbackListResponse> List(
        DateTime since,
        DateTime until,
        int? limit = null,
        string? cursor = null,
        CancellationToken cancellationToken = default
    ) =>
        client.Post<SlackbotFeedbackListResponse>("slackbot.feedback.list", new Args
            {
                { "since", since.ToTimestampNumber() },
                { "until", until.ToTimestampNumber() },
                { "limit", limit },
                { "cursor", cursor }
            }, cancellationToken);
}
