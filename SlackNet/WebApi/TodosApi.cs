using System;
using System.Threading;
using System.Threading.Tasks;
using Args = System.Collections.Generic.Dictionary<string, object?>;

namespace SlackNet.WebApi;

/// <summary>
/// Creates, lists and updates the to-dos of the user who authorized the token.
/// These methods take a user token, which you can use with <see cref="ISlackApiClient.WithAccessToken"/>.
/// </summary>
public interface ITodosApi
{
    /// <summary>
    /// Creates a to-do for the calling user, either a free-text to-do or one sourced from a Slack message.
    /// </summary>
    /// <remarks>
    /// <para>There are two kinds of to-do you can create:</para>
    /// <list type="bullet">
    /// <item>
    /// For a free-text to-do, pass a <paramref name="title"/>. The to-do's <see cref="Todo.SourceType"/> is <see cref="TodoSourceType.Manual"/>.
    /// </item>
    /// <item>
    /// For a to-do from a message, pass the message's <paramref name="channelId"/> and <paramref name="messageTs"/>.
    /// The to-do's <see cref="Todo.SourceType"/> is <see cref="TodoSourceType.Message"/>, and its title is the message's preview text,
    /// so the method ignores any <paramref name="title"/> you pass.
    /// The user must be able to access the message, and if they've already saved it, the method returns <c>already_saved</c>.
    /// </item>
    /// </list>
    /// <para>To change a to-do after creating it, or to mark it complete, use <see cref="Update"/>. There's no method to delete a to-do.</para>
    /// See the <a href="https://docs.slack.dev/reference/methods/todos.create/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="title">
    /// Plain-text title for the to-do. Required for a free-text to-do.
    /// Optional for a message-sourced to-do (<paramref name="channelId"/> + <paramref name="messageTs"/>), whose title is the source message's preview text;
    /// a <paramref name="title"/> passed with one is ignored.
    /// </param>
    /// <param name="dateDue">When the to-do is due. Omit to create a to-do with no due date.</param>
    /// <param name="channelId">
    /// Channel of the source message. Provide together with <paramref name="messageTs"/> to create a message-sourced to-do; omit both for a free-text to-do.
    /// </param>
    /// <param name="messageTs">
    /// Timestamp of the source message. Provide together with <paramref name="channelId"/>; passing only one of the two returns <c>invalid_arguments</c>.
    /// </param>
    /// <param name="cancellationToken"></param>
    /// <returns>The newly created to-do.</returns>
    Task<Todo> Create(
        string? title = null,
        DateTime? dateDue = null,
        string? channelId = null,
        string? messageTs = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the user's to-dos, including messages and files they've saved to act on, manually created to-dos, and Salesforce task to-dos.
    /// </summary>
    /// <remarks>
    /// <para>
    /// A to-do sourced from a message or file is returned only if the user can still access that message or file.
    /// By default, the method returns <see cref="TodoStatus.Pending"/> to-dos sorted by <see cref="Todo.DateDue"/>, earliest first.
    /// </para>
    /// <para>Pass a to-do's <see cref="Todo.Id"/> to <see cref="Update"/> to change it.</para>
    /// See the <a href="https://docs.slack.dev/reference/methods/todos.list/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="status">Filter to-dos by status. Defaults to <see cref="TodoListStatus.Pending"/>.</param>
    /// <param name="sortBy">Sort order for to-dos. Defaults to <see cref="TodoSort.DateDue"/>.</param>
    /// <param name="sortDirection">Sort direction. Defaults to <see cref="SortDirection.Ascending"/>.</param>
    /// <param name="limit">Number of to-dos per page. Defaults to 20.</param>
    /// <param name="cursor">
    /// Paginate through collections of data by setting the cursor parameter to a <see cref="ResponseMetadata.NextCursor"/> property
    /// returned by a previous request's <see cref="TodoListResponse.ResponseMetadata"/>.
    /// A cursor only works with the <paramref name="status"/>, <paramref name="sortBy"/>, and <paramref name="sortDirection"/> it was returned for;
    /// otherwise, the method returns <c>invalid_cursor</c>.
    /// </param>
    /// <param name="cancellationToken"></param>
    Task<TodoListResponse> List(
        TodoListStatus? status = null,
        TodoSort? sortBy = null,
        SortDirection? sortDirection = null,
        int? limit = null,
        string? cursor = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates one of the user's to-dos: mark it complete, reschedule it, snooze it, or retitle a manual to-do.
    /// A Salesforce task to-do can only be snoozed or woken with this method.
    /// </summary>
    /// <remarks>
    /// <para>Pass at least one field to change. Fields you leave out stay the same.</para>
    /// <list type="bullet">
    /// <item>To complete a to-do, set <paramref name="status"/> to <see cref="TodoStatus.Completed"/>. There's no method to delete a to-do, so mark it complete instead.</item>
    /// <item>To reopen or wake a to-do, set <paramref name="status"/> to <see cref="TodoStatus.Pending"/>.</item>
    /// <item>
    /// To snooze a to-do, set <paramref name="status"/> to <see cref="TodoStatus.Snoozed"/> and pass <paramref name="dateSnoozedUntil"/>.
    /// To move the snooze time of a to-do that's already snoozed, pass only <paramref name="dateSnoozedUntil"/>.
    /// </item>
    /// <item>To reschedule a to-do, pass a new <paramref name="dateDue"/>, or set <paramref name="clearDateDue"/> to clear the due date.</item>
    /// <item>
    /// To retitle a to-do, pass a new <paramref name="title"/>. Only to-dos with a <see cref="Todo.SourceType"/> of <see cref="TodoSourceType.Manual"/> can be retitled.
    /// A to-do from a message or file takes its title from that message or file.
    /// </item>
    /// </list>
    /// <para>
    /// A to-do with a <see cref="Todo.SourceType"/> of <see cref="TodoSourceType.SalesforceTask"/> writes its status and due date back to the task in Salesforce,
    /// so this method can only snooze it or wake it. To make other changes, use Slack or Salesforce.
    /// </para>
    /// See the <a href="https://docs.slack.dev/reference/methods/todos.update/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="todoId">The to-do to update, as returned in the <see cref="Todo.Id"/> of a <see cref="List"/> entry.</param>
    /// <param name="status">
    /// New status for the to-do. <see cref="TodoStatus.Snoozed"/> also requires <paramref name="dateSnoozedUntil"/>.
    /// <see cref="TodoStatus.Pending"/> un-completes a completed to-do and wakes a snoozed one. Omit to leave the status unchanged.
    /// </param>
    /// <param name="title">
    /// New plain-text title. Only a manual to-do (<see cref="Todo.SourceType"/> of <see cref="TodoSourceType.Manual"/>) carries a title of its own;
    /// a message- or file-sourced to-do takes its title from the source message or file, so passing <paramref name="title"/> for one returns <c>title_not_editable</c>.
    /// Omit to leave the title unchanged.
    /// </param>
    /// <param name="dateDue">New due date. Omit to leave the due date unchanged.</param>
    /// <param name="dateSnoozedUntil">
    /// When a snoozed to-do resurfaces. Required when <paramref name="status"/> is <see cref="TodoStatus.Snoozed"/>.
    /// On its own, without a <paramref name="status"/>, it re-snoozes an already snoozed to-do to a new time.
    /// Ignored when <paramref name="status"/> is <see cref="TodoStatus.Pending"/> (which wakes the to-do) or <see cref="TodoStatus.Completed"/>.
    /// </param>
    /// <param name="clearDateDue">
    /// Clears the due date, instead of setting <paramref name="dateDue"/>:
    /// the to-do stays a to-do and keeps appearing in <see cref="List"/>, just without a <see cref="Todo.DateDue"/>.
    /// </param>
    /// <param name="cancellationToken"></param>
    /// <returns>The to-do as it stands after the update.</returns>
    Task<Todo> Update(
        string todoId,
        TodoStatus? status = null,
        string? title = null,
        DateTime? dateDue = null,
        DateTime? dateSnoozedUntil = null,
        bool clearDateDue = false,
        CancellationToken cancellationToken = default);
}

public class TodosApi(ISlackApiClient client) : ITodosApi
{
    public async Task<Todo> Create(
        string? title = null,
        DateTime? dateDue = null,
        string? channelId = null,
        string? messageTs = null,
        CancellationToken cancellationToken = default
    ) =>
        (await client.Post<TodoResponse>("todos.create", new Args
            {
                { "title", title },
                { "date_due", dateDue?.ToTimestampNumber() },
                { "channel_id", channelId },
                { "message_ts", messageTs }
            }, cancellationToken).ConfigureAwait(false))
        .Todo;

    public Task<TodoListResponse> List(
        TodoListStatus? status = null,
        TodoSort? sortBy = null,
        SortDirection? sortDirection = null,
        int? limit = null,
        string? cursor = null,
        CancellationToken cancellationToken = default
    ) =>
        client.Post<TodoListResponse>("todos.list", new Args
            {
                { "status", status },
                { "sort_by", sortBy },
                { "sort_direction", sortDirection },
                { "limit", limit },
                { "cursor", cursor }
            }, cancellationToken);

    public async Task<Todo> Update(
        string todoId,
        TodoStatus? status = null,
        string? title = null,
        DateTime? dateDue = null,
        DateTime? dateSnoozedUntil = null,
        bool clearDateDue = false,
        CancellationToken cancellationToken = default
    ) =>
        (await client.Post<TodoResponse>("todos.update", new Args
            {
                { "todo_id", todoId },
                { "status", status },
                { "title", title },
                // Slack clears the due date when it's 0
                { "date_due", clearDateDue ? 0 : dateDue?.ToTimestampNumber() },
                { "date_snoozed_until", dateSnoozedUntil?.ToTimestampNumber() }
            }, cancellationToken).ConfigureAwait(false))
        .Todo;
}
