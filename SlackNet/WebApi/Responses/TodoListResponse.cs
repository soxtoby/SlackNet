using System.Collections.Generic;

namespace SlackNet.WebApi;

public class TodoListResponse
{
    /// <summary>
    /// The user's to-dos.
    /// </summary>
    public IList<Todo> Todos { get; set; } = [];

    public ResponseMetadata ResponseMetadata { get; set; } = new();
}
