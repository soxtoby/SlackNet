using System.Collections.Generic;

namespace SlackNet.WebApi;

public class SkillListResponse
{
    public IList<Skill> Skills { get; set; } = [];
    public ResponseMetadata ResponseMetadata { get; set; } = new();

    /// <summary>
    /// The encoded app ID the request passed, echoed when <see cref="Skills"/> holds only that agent's skills. Absent when no app ID was passed.
    /// Callers that pass an app ID should treat a response without it as not filtered by agent.
    /// </summary>
    public string? AppId { get; set; }
}
