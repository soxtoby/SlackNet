using System;
using System.Threading;
using System.Threading.Tasks;
using Args = System.Collections.Generic.Dictionary<string, object?>;

namespace SlackNet.WebApi;

public interface ISlackbotTracesApi
{
    /// <summary>
    /// List Slackbot traces in this org as OTLP JSON, oldest first. Only the last 30 days are kept.
    /// Traces are loaded once a day, so a trace can take up to a day to show up.
    /// When pulling on a schedule, leave a gap of a day or more between <paramref name="until"/> and now.
    /// </summary>
    /// <remarks>
    /// A trace is one Slackbot turn: someone asks Slackbot something and Slackbot replies.
    /// Each turn has an <c>invoke_agent</c> span, plus an <c>execute_tool</c> span for each tool Slackbot called.
    /// Traces never include prompts, tool inputs, or tool outputs.
    /// See the <a href="https://docs.slack.dev/reference/methods/slackbot.traces.list/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="since">
    /// Start of the window, included.
    /// Later pages with a <paramref name="cursor"/> keep the same <paramref name="since"/>.
    /// </param>
    /// <param name="until">End of the window, included.</param>
    /// <param name="limit">
    /// Maximum number of spans to return. Defaults to 500.
    /// A trace's spans can be split across pages; OTel tools join them by <c>traceId</c>.
    /// </param>
    /// <param name="cursor">
    /// Paginate through collections of data by setting the cursor parameter to a <see cref="ResponseMetadata.NextCursor"/> property
    /// returned by a previous request's <see cref="SlackbotTraceListResponse.ResponseMetadata"/>.
    /// </param>
    /// <param name="cancellationToken"></param>
    Task<SlackbotTraceListResponse> List(
        DateTime since,
        DateTime until,
        int? limit = null,
        string? cursor = null,
        CancellationToken cancellationToken = default);
}

public class SlackbotTracesApi(ISlackApiClient client) : ISlackbotTracesApi
{
    public Task<SlackbotTraceListResponse> List(
        DateTime since,
        DateTime until,
        int? limit = null,
        string? cursor = null,
        CancellationToken cancellationToken = default
    ) =>
        client.Post<SlackbotTraceListResponse>("slackbot.traces.list", new Args
            {
                { "since", since.ToTimestampNumber() },
                { "until", until.ToTimestampNumber() },
                { "limit", limit },
                { "cursor", cursor }
            }, cancellationToken);
}
