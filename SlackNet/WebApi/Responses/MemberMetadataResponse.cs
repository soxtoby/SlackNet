using System.Collections.Generic;

namespace SlackNet.WebApi;

public class MemberMetadataResponse
{
    public IList<MemberMetadata> Members { get; set; } = [];

    /// <summary>
    /// Total number of members that match the request, across all pages.
    /// </summary>
    public int TotalCount { get; set; }

    public ResponseMetadata ResponseMetadata { get; set; } = new();
}
