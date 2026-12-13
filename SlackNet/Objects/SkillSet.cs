using System;
using Newtonsoft.Json;

namespace SlackNet;

/// <summary>
/// A Slackbot skill set: a collection of canvas skills that people can add to their library together.
/// </summary>
/// <remarks>See the <a href="https://docs.slack.dev/reference/methods/slackbot.skillSets.info/">Slack documentation</a> for more information.</remarks>
public class SkillSet
{
    /// <summary>
    /// Skill set ID: the file ID of the folder that holds the set.
    /// </summary>
    public required string Id { get; set; }

    /// <summary>
    /// Human-readable label. Not unique.
    /// </summary>
    public required string DisplayName { get; set; }

    /// <summary>
    /// What the skill set is for.
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// The caller's effective access to the skill set: <c>read</c>, <c>write</c> or <c>owner</c>, as in <see cref="File.Access"/>.
    /// </summary>
    public string? Access { get; set; }

    /// <summary>
    /// Whether the skill set is in the caller's library. Doesn't imply access to every skill in the set.
    /// </summary>
    public bool IsInLibrary { get; set; }

    /// <summary>
    /// Number of skills stored in the set, including skills the caller can't see.
    /// </summary>
    public int SkillCount { get; set; }

    /// <summary>
    /// User ID of the skill set's creator.
    /// </summary>
    public string? CreatorId { get; set; }

    /// <summary>
    /// Unix timestamp when the skill set was created.
    /// </summary>
    public int? DateCreated { get; set; }

    /// <summary>
    /// When the skill set was created.
    /// </summary>
    [JsonIgnore]
    public DateTime? Created => DateCreated?.ToDateTime();

    /// <summary>
    /// Unix timestamp when the skill set was last updated.
    /// </summary>
    public int? DateUpdated { get; set; }

    /// <summary>
    /// When the skill set was last updated.
    /// </summary>
    [JsonIgnore]
    public DateTime? Updated => DateUpdated?.ToDateTime();

    /// <summary>
    /// Link to the skill set.
    /// </summary>
    public required string Permalink { get; set; }
}
