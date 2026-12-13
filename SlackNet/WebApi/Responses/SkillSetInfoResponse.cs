using System.Collections.Generic;

namespace SlackNet.WebApi;

public class SkillSetInfoResponse
{
    public required SkillSet SkillSet { get; set; }

    /// <summary>
    /// The skills in the set, in display order.
    /// </summary>
    public IList<SkillSetItem> Items { get; set; } = [];
}
