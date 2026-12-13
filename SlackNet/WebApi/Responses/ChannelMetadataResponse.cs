using System;
using System.Collections.Generic;

namespace SlackNet.WebApi;

public class ChannelMetadataResponse
{
    /// <summary>
    /// The day the member counts and <see cref="ChannelMetadata.DateLastMessagePosted"/> are as of, in UTC: the most recent day with analytics data.
    /// </summary>
    public DateTime Date { get; set; }

    public IList<ChannelMetadata> Channels { get; set; } = [];

    /// <summary>
    /// Total number of channels that match the request, across all pages.
    /// </summary>
    public int TotalCount { get; set; }

    public ResponseMetadata ResponseMetadata { get; set; } = new();
}
