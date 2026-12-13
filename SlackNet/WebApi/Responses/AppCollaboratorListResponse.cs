using System.Collections.Generic;

namespace SlackNet.WebApi;

public class AppCollaboratorListResponse
{
    public IList<AppCollaborator> Collaborators { get; set; } = [];
    public ResponseMetadata ResponseMetadata { get; set; } = new();
}
