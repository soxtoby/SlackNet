using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Args = System.Collections.Generic.Dictionary<string, object?>;

namespace SlackNet.WebApi;

public interface ISlackbotSkillSetsItemsApi
{
    /// <summary>
    /// Adds skills to a Slackbot skill set.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Canvas skills are added to the end of the skill set.
    /// Each skill must be visible to the caller and belong to the skill set's organization.
    /// Built-in skills can't be added, and fail with <c>method_not_supported_for_skill_type</c>.
    /// Skills already in the set succeed without moving, even when the set is full.
    /// </para>
    /// <para>
    /// Adding a skill to a skill set makes it available to everyone who has the set in their library and can view the skill.
    /// If the skill set is shared in channels, Slack also tries to give those channels view access to the new skills.
    /// The order of <paramref name="skillIds"/> sets the display order, not the order Slackbot runs the skills in.
    /// </para>
    /// <para>
    /// Each skill is processed independently.
    /// If any fail, a <see cref="SlackException"/> is thrown with a <c>failed_for_some_skills</c> error,
    /// and the skills that succeeded stay in the set.
    /// Read the skills that failed with <see cref="SlackException.ErrorField{T}"/> using <c>failed_skills</c>, as a list of <see cref="SkillFailure"/>.
    /// Retrying the same request doesn't add duplicates.
    /// </para>
    /// See the <a href="https://docs.slack.dev/reference/methods/slackbot.skillSets.items.add/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="skillSetId">Skill set to add the skills to.</param>
    /// <param name="skillIds">
    /// Canvas skill IDs. Each distinct ID is processed once, in the order it first appears.
    /// Successful items are not rolled back if other items fail.
    /// </param>
    /// <param name="cancellationToken"></param>
    Task Add(string skillSetId, IEnumerable<string> skillIds, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes skills from a Slackbot skill set.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Skills are removed for everyone who has the set in their library.
    /// An editor can remove skills that they can't see or that are no longer available.
    /// Removing a skill that isn't in the set succeeds.
    /// The skills themselves, their sharing, and the library entries people added for them separately are unchanged.
    /// </para>
    /// <para>
    /// If any removals fail, a <see cref="SlackException"/> is thrown with a <c>failed_for_some_skills</c> error.
    /// Read the skills that failed with <see cref="SlackException.ErrorField{T}"/> using <c>failed_skills</c>, as a list of <see cref="SkillFailure"/>.
    /// The skills that were removed stay removed, and retrying the same request is safe.
    /// </para>
    /// See the <a href="https://docs.slack.dev/reference/methods/slackbot.skillSets.items.remove/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="skillSetId">Skill set to remove the skills from.</param>
    /// <param name="skillIds">Skill IDs. Each distinct ID is processed once. Successful items are not rolled back if other items fail.</param>
    /// <param name="cancellationToken"></param>
    Task Remove(string skillSetId, IEnumerable<string> skillIds, CancellationToken cancellationToken = default);
}

public class SlackbotSkillSetsItemsApi(ISlackApiClient client) : ISlackbotSkillSetsItemsApi
{
    public Task Add(string skillSetId, IEnumerable<string> skillIds, CancellationToken cancellationToken = default) =>
        client.Post("slackbot.skillSets.items.add", new Args
            {
                { "skill_set_id", skillSetId },
                { "skill_ids", skillIds }
            }, cancellationToken);

    public Task Remove(string skillSetId, IEnumerable<string> skillIds, CancellationToken cancellationToken = default) =>
        client.Post("slackbot.skillSets.items.remove", new Args
            {
                { "skill_set_id", skillSetId },
                { "skill_ids", skillIds }
            }, cancellationToken);
}
