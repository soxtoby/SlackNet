using System.Collections.Generic;

namespace SlackNet.WebApi;

record CollaboratorRemoveResponse
{
    public IList<string> Warnings { get; init; } = [];
}
