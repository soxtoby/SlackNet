using System.Collections.Generic;

namespace SlackNet.WebApi;

public class SlackbotFeedbackListResponse
{
    /// <summary>
    /// Feedback items, newest first.
    /// </summary>
    public IList<SlackbotFeedback> Feedback { get; set; } = [];

    public ResponseMetadata ResponseMetadata { get; set; } = new();
}
