using System;
using System.Collections.Generic;

namespace SlackNet.WebApi;

public class ChannelActivityResponse
{
    /// <summary>
    /// The day the metrics cover, in UTC: the <c>date</c> argument, or the most recent day with data when it was omitted.
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// The days this method has data for. <see cref="DateRange.StartDate"/> is the earliest <c>date</c> it accepts
    /// and <see cref="DateRange.EndDate"/> the most recent, which is also the default.
    /// </summary>
    public required DateRange AvailableDateRange { get; set; }

    public IList<ChannelActivity> Channels { get; set; } = [];

    /// <summary>
    /// Total number of channels that match the request, across all pages.
    /// </summary>
    public int TotalCount { get; set; }

    public ResponseMetadata ResponseMetadata { get; set; } = new();
}
