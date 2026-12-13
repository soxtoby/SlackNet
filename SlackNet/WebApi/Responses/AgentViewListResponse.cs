using System.Collections.Generic;

namespace SlackNet.WebApi;

record AgentViewListResponse
{
    public IList<AgentView> SessionViews { get; init; } = [];
}
