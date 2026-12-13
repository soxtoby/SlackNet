namespace SlackNet.WebApi;

/// <summary>
/// The field used to sort the to-dos listed by <see cref="ITodosApi.List"/>.
/// </summary>
public enum TodoSort
{
    /// <summary>
    /// Sort by <see cref="Todo.DateDue"/>.
    /// </summary>
    DateDue,

    /// <summary>
    /// Sort by <see cref="Todo.DateCreated"/>.
    /// </summary>
    DateCreated
}
