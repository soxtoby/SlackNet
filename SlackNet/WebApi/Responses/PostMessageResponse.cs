using System.Collections.Generic;
using SlackNet.Events;

namespace SlackNet.WebApi;

public class PostMessageResponse
{
    public string Ts { get; set; } = null!;
    public string Channel { get; set; } = null!;
    public MessageEvent? Message { get; set; }

    /// <summary>
    /// When a message is split into multiple messages, the timestamp of every posted message in send order, ending with the top-level <see cref="Ts"/>.
    /// Empty when the message is not split.
    /// </summary>
    public IList<string> SplitMessageTimestamps { get; set; } = [];
}
