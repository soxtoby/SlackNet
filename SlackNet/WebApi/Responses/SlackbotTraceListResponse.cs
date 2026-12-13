namespace SlackNet.WebApi;

public class SlackbotTraceListResponse
{
    /// <summary>
    /// An OTLP JSON <c>TracesData</c> object. It can be posted as is to an OTel collector's <c>/v1/traces</c> endpoint,
    /// using its <see cref="JsonData.ToString"/>.
    /// Because it follows OTLP JSON, its fields are camelCase (such as <c>traceId</c> and <c>startTimeUnixNano</c>) rather than snake_case.
    /// A span's <c>parentSpanId</c> can point to a span on another page, or to one that started before <c>since</c>.
    /// </summary>
    /// <remarks>
    /// Span attributes:
    /// <list type="bullet">
    /// <item><c>gen_ai.operation.name</c>: <c>invoke_agent</c> for a Slackbot turn, <c>execute_tool</c> for a tool call.</item>
    /// <item>
    /// <c>gen_ai.tool.name</c>: the tool's name as admin analytics shows it, in snake case, like <c>create_slack_skill</c>.
    /// A skill run is <c>load_skill</c>, an MCP tool is <c>mcp_&lt;tool&gt;</c>, and a tool admin analytics doesn't show is <c>slackbot_tool</c>.
    /// Names follow admin analytics, so they change when a tool is renamed.
    /// </item>
    /// <item><c>gen_ai.slack.mcp.server</c>: for an MCP tool, the app's name, or <c>Salesforce</c> for a Salesforce server.</item>
    /// <item><c>gen_ai.slack.tool.result_status</c>: <c>ok</c> or <c>error</c>. The span status follows it.</item>
    /// <item>
    /// <c>gen_ai.response.finish_reasons</c>: any of <c>completed</c>, <c>tool_call</c>, <c>output_limit</c>, <c>context_limit</c>,
    /// <c>blocked</c>, <c>paused</c>, <c>error</c> and <c>other</c>.
    /// </item>
    /// <item>
    /// <c>gen_ai.slack.skill_id</c>: on a <c>load_skill</c> span, the skill's file ID, a built-in skill's <see cref="Skill.Id"/>
    /// as <see cref="ISlackbotSkillsApi.List"/> returns it, or <c>slackbot_skill</c> for any other skill.
    /// <c>gen_ai.slack.skill_name</c> is its name.
    /// </item>
    /// <item><c>gen_ai.conversation.id</c>: an opaque ID for the conversation, the same as <see cref="SlackbotFeedback.ConversationId"/>.</item>
    /// <item><c>gen_ai.slack.turn_number</c> and <c>gen_ai.slack.is_bot_initiated</c>: on <c>invoke_agent</c> spans.</item>
    /// <item><c>gen_ai.slack.unique_id</c>: the request ID, the same as <see cref="SlackbotFeedback.UniqueId"/>.</item>
    /// </list>
    /// </remarks>
    public required JsonData TracesData { get; set; }

    public ResponseMetadata ResponseMetadata { get; set; } = new();
}
