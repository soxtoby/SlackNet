using System.Collections.Generic;

namespace SlackNet.WebApi;

public class SkillSetListResponse
{
    public IList<SkillSet> SkillSets { get; set; } = [];
    public ResponseMetadata ResponseMetadata { get; set; } = new();
}
