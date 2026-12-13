using System.Threading;
using System.Threading.Tasks;
using Args = System.Collections.Generic.Dictionary<string, object?>;

namespace SlackNet.WebApi;

public interface ISlackbotSkillSetsLibraryApi
{
    /// <summary>
    /// Adds a Slackbot skill set to the caller's library.
    /// </summary>
    /// <remarks>
    /// The caller gets the skills in it now and any added later.
    /// The skill set must be visible to the caller and belong to the caller's organization.
    /// Adding a skill set doesn't copy its skills or grant access to them; the caller only gets the skills they can already view.
    /// Skills the caller turned off with <see cref="ISlackbotSkillsLibraryApi.Remove"/> stay off.
    /// Adding a skill set that is already in the library succeeds.
    /// See the <a href="https://docs.slack.dev/reference/methods/slackbot.skillSets.library.add/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="skillSetId">Skill set to add to the caller's library.</param>
    /// <param name="cancellationToken"></param>
    Task Add(string skillSetId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes a Slackbot skill set from the caller's library.
    /// </summary>
    /// <remarks>
    /// The caller must still be able to see the skill set.
    /// A skill set they've lost access to fails with <c>skill_set_not_found</c> and stays in their library until access is restored.
    /// Removing a skill set that isn't in the library succeeds.
    /// Skills the caller added to their library separately, other skill sets, and skills turned on by their organization are kept.
    /// This method doesn't delete or unshare the skill set or its skills.
    /// To delete a skill set, use <see cref="ISlackbotSkillSetsApi.Delete"/>.
    /// See the <a href="https://docs.slack.dev/reference/methods/slackbot.skillSets.library.remove/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="skillSetId">Skill set to remove from the caller's library.</param>
    /// <param name="cancellationToken"></param>
    Task Remove(string skillSetId, CancellationToken cancellationToken = default);
}

public class SlackbotSkillSetsLibraryApi(ISlackApiClient client) : ISlackbotSkillSetsLibraryApi
{
    public Task Add(string skillSetId, CancellationToken cancellationToken = default) =>
        client.Post("slackbot.skillSets.library.add", new Args { { "skill_set_id", skillSetId } }, cancellationToken);

    public Task Remove(string skillSetId, CancellationToken cancellationToken = default) =>
        client.Post("slackbot.skillSets.library.remove", new Args { { "skill_set_id", skillSetId } }, cancellationToken);
}
