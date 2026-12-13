namespace SlackNet.WebApi;

/// <summary>
/// Which to-dos to list with <see cref="ITodosApi.List"/>, by <see cref="Todo.Status"/>.
/// </summary>
public enum TodoListStatus
{
    Pending,
    Completed,
    Snoozed,
    All
}
