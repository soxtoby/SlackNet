using System;
using Newtonsoft.Json;

namespace SlackNet;

/// <summary>
/// One of a user's to-dos: a message or file they've saved to act on, a to-do they created by hand, or a Salesforce task to-do.
/// </summary>
/// <remarks>See the <a href="https://docs.slack.dev/reference/methods/todos.list/">Slack documentation</a> for more information.</remarks>
public class Todo
{
    /// <summary>
    /// Unique to-do ID.
    /// Treat it as an opaque string: it doesn't follow the format of other Slack IDs, and it can be longer.
    /// </summary>
    public required string Id { get; set; }

    /// <summary>
    /// Plain-text title. For message-sourced to-dos this is the saved message's preview text.
    /// Always empty for Salesforce task to-dos: their title is the Task's Subject, which is stored in Salesforce, not on the to-do.
    /// </summary>
    public required string Title { get; set; }

    /// <summary>
    /// Status of the to-do.
    /// </summary>
    public TodoStatus Status { get; set; }

    /// <summary>
    /// When the to-do was created (Unix seconds).
    /// </summary>
    public long DateCreated { get; set; }

    /// <summary>
    /// When the to-do was created.
    /// </summary>
    [JsonIgnore]
    public DateTime Created => DateCreated.ToDateTime().GetValueOrDefault();

    /// <summary>
    /// Due date (Unix seconds), if the user set one.
    /// </summary>
    public long? DateDue { get; set; }

    /// <summary>
    /// Due date, if the user set one.
    /// </summary>
    [JsonIgnore]
    public DateTime? Due => DateDue?.ToDateTime();

    /// <summary>
    /// When the to-do was completed (Unix seconds). Only for completed items.
    /// </summary>
    public long? DateCompleted { get; set; }

    /// <summary>
    /// When the to-do was completed. Only for completed items.
    /// </summary>
    [JsonIgnore]
    public DateTime? Completed => DateCompleted?.ToDateTime();

    /// <summary>
    /// When a snoozed item resurfaces (Unix seconds). Only for snoozed items.
    /// </summary>
    public long? DateSnoozedUntil { get; set; }

    /// <summary>
    /// When a snoozed item resurfaces. Only for snoozed items.
    /// </summary>
    [JsonIgnore]
    public DateTime? SnoozedUntil => DateSnoozedUntil?.ToDateTime();

    /// <summary>
    /// Where the to-do came from.
    /// </summary>
    public TodoSourceType SourceType { get; set; }

    /// <summary>
    /// Source message channel. Only for message-sourced to-dos.
    /// </summary>
    public string? ChannelId { get; set; }

    /// <summary>
    /// Source message timestamp. Only for message-sourced to-dos.
    /// </summary>
    public string? MessageTs { get; set; }

    /// <summary>
    /// Deep link to the source item, or to the record in Slack for a Salesforce task to-do. Omitted for manual to-dos.
    /// </summary>
    public string? Permalink { get; set; }
}

/// <summary>
/// Status of a <see cref="Todo"/>.
/// </summary>
public enum TodoStatus
{
    Pending,
    Completed,
    Snoozed
}

/// <summary>
/// Where a <see cref="Todo"/> came from.
/// </summary>
public enum TodoSourceType
{
    Message,
    File,
    Manual,
    SalesforceTask
}
