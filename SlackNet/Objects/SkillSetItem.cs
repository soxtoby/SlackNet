namespace SlackNet;

/// <summary>
/// A skill in a <see cref="SkillSet"/>.
/// </summary>
public class SkillSetItem
{
    /// <summary>
    /// ID of the skill stored in the set. Kept even when the skill is unavailable.
    /// </summary>
    public required string SkillId { get; set; }

    /// <summary>
    /// The skill's metadata, with <see cref="SlackNet.Skill.Instructions"/> set to null. Null if the skill is unavailable to the caller or deleted.
    /// </summary>
    public Skill? Skill { get; set; }
}
