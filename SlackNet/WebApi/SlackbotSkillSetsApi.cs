using System.Threading;
using System.Threading.Tasks;
using Args = System.Collections.Generic.Dictionary<string, object?>;

namespace SlackNet.WebApi;

public interface ISlackbotSkillSetsApi
{
    /// <summary>
    /// Creates an empty, private Slackbot skill set and attempts to add it to the caller's library.
    /// </summary>
    /// <remarks>
    /// A skill set is a collection of canvas skills that people can add to their library together.
    /// To add skills to the new set, use <see cref="ISlackbotSkillSetsItemsApi.Add"/>.
    /// If <see cref="SkillSet.IsInLibrary"/> is false in the response, call <see cref="ISlackbotSkillSetsLibraryApi.Add"/>
    /// with the returned <see cref="SkillSet.Id"/> instead of creating another set.
    /// Creating a skill set doesn't share it with anyone else.
    /// This method is not an upsert, and an error can occur after the skill set has been created, so retrying a failed request can create a duplicate.
    /// Save the returned <see cref="SkillSet.Id"/> and pass it to <see cref="Update"/> for later changes.
    /// See the <a href="https://docs.slack.dev/reference/methods/slackbot.skillSets.create/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="displayName">Human-readable label. Not unique.</param>
    /// <param name="description">What the skill set is for.</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The created skill set.</returns>
    Task<SkillSet> Create(string displayName, string? description = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Deletes a Slackbot skill set. The skills in it, and their library entries, are kept.
    /// </summary>
    /// <remarks>
    /// Only the skill set's owner, or an admin with permission to delete it, can delete it; edit access isn't enough.
    /// Deleting a skill set removes it from every library it's in.
    /// The skills in the set aren't deleted, and their sharing and the library entries people added for them separately are kept.
    /// The list of skills in a deleted skill set and its library entries are removed permanently and can't be restored.
    /// If the call fails with <c>skill_set_delete_failed</c>, the skill set may already be deleted, and retrying can fail with <c>skill_set_not_found</c>.
    /// See the <a href="https://docs.slack.dev/reference/methods/slackbot.skillSets.delete/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="skillSetId">Skill set to delete.</param>
    /// <param name="cancellationToken"></param>
    Task Delete(string skillSetId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns one Slackbot skill set and the skills in it, in display order.
    /// </summary>
    /// <remarks>
    /// The caller needs access to the skill set, even if they're an admin.
    /// Display order isn't the order Slackbot runs the skills in.
    /// Each item has the stored <see cref="SkillSetItem.SkillId"/> and, if the caller can see the skill, its metadata in <see cref="SkillSetItem.Skill"/>.
    /// Use <see cref="ISlackbotSkillsApi.Info"/> to fetch instructions.
    /// <see cref="SkillSetItem.Skill"/> is null for skills the caller can't see or that are no longer available,
    /// and those skills still count toward <see cref="SkillSet.SkillCount"/>.
    /// <see cref="ISlackbotSkillsApi.Delete"/> removes a skill from every skill set, so these entries are usually skills the caller can't view.
    /// An editor can clear any that remain with <see cref="ISlackbotSkillSetsItemsApi.Remove"/>.
    /// See the <a href="https://docs.slack.dev/reference/methods/slackbot.skillSets.info/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="skillSetId">Skill set to fetch.</param>
    /// <param name="cancellationToken"></param>
    Task<SkillSetInfoResponse> Info(string skillSetId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists Slackbot skill sets from the caller's point of view.
    /// The skills in each set are not included; use <see cref="Info"/> to fetch them.
    /// </summary>
    /// <remarks>
    /// Admin roles don't bypass the caller's normal file access.
    /// The <see cref="SkillSetListFilter.Owned"/>, <see cref="SkillSetListFilter.Editable"/>, and <see cref="SkillSetListFilter.Accessible"/> filters use search,
    /// so new skill sets and sharing changes can take time to appear. No sort order is guaranteed.
    /// A page can contain fewer results than <paramref name="limit"/>, including zero, and still have a next page.
    /// Always follow <see cref="ResponseMetadata.NextCursor"/> until it is empty, keeping <paramref name="filter"/> unchanged.
    /// Results changing during traversal may move between pages; this is not a snapshot.
    /// While search is degraded, a successful response can leave out skill sets and end pagination early.
    /// See the <a href="https://docs.slack.dev/reference/methods/slackbot.skillSets.list/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="filter">Which skill sets to list. Defaults to <see cref="SkillSetListFilter.Library"/>.</param>
    /// <param name="limit">The maximum number of skill sets to return. Fewer may be returned even when more remain.</param>
    /// <param name="cursor">
    /// Paginate through collections of data by setting the cursor parameter to a <see cref="ResponseMetadata.NextCursor"/> property
    /// returned by a previous request's <see cref="SkillSetListResponse.ResponseMetadata"/>.
    /// Must be used with the same <paramref name="filter"/>.
    /// </param>
    /// <param name="cancellationToken"></param>
    Task<SkillSetListResponse> List(
        SkillSetListFilter? filter = null,
        int limit = 100,
        string? cursor = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Changes a Slackbot skill set's display name or description.
    /// Only the arguments you send are changed.
    /// </summary>
    /// <remarks>
    /// The caller needs edit access to the skill set, but doesn't need to own it.
    /// Updates that change nothing succeed without writing.
    /// To change which skills are in the set, use <see cref="ISlackbotSkillSetsItemsApi.Add"/> and <see cref="ISlackbotSkillSetsItemsApi.Remove"/>.
    /// A conflicting edit to the same field can fail with <c>skill_set_update_failed</c>.
    /// Read the current skill set with <see cref="Info"/> before retrying.
    /// See the <a href="https://docs.slack.dev/reference/methods/slackbot.skillSets.update/">Slack documentation</a> for more information.
    /// </remarks>
    /// <param name="skillSetId">Skill set to change.</param>
    /// <param name="displayName">Human-readable label. Not unique.</param>
    /// <param name="description">What the skill set is for. Send an empty string to clear.</param>
    /// <param name="cancellationToken"></param>
    /// <returns>The updated skill set.</returns>
    Task<SkillSet> Update(
        string skillSetId,
        string? displayName = null,
        string? description = null,
        CancellationToken cancellationToken = default);
}

public class SlackbotSkillSetsApi(ISlackApiClient client) : ISlackbotSkillSetsApi
{
    public async Task<SkillSet> Create(string displayName, string? description = null, CancellationToken cancellationToken = default) =>
        (await client.Post<SkillSetResponse>("slackbot.skillSets.create", new Args
            {
                { "display_name", displayName },
                { "description", description }
            }, cancellationToken).ConfigureAwait(false))
        .SkillSet;

    public Task Delete(string skillSetId, CancellationToken cancellationToken = default) =>
        client.Post("slackbot.skillSets.delete", new Args { { "skill_set_id", skillSetId } }, cancellationToken);

    public Task<SkillSetInfoResponse> Info(string skillSetId, CancellationToken cancellationToken = default) =>
        client.Post<SkillSetInfoResponse>("slackbot.skillSets.info", new Args { { "skill_set_id", skillSetId } }, cancellationToken);

    public Task<SkillSetListResponse> List(
        SkillSetListFilter? filter = null,
        int limit = 100,
        string? cursor = null,
        CancellationToken cancellationToken = default
    ) =>
        client.Post<SkillSetListResponse>("slackbot.skillSets.list", new Args
            {
                { "filter", filter },
                { "limit", limit },
                { "cursor", cursor }
            }, cancellationToken);

    public async Task<SkillSet> Update(
        string skillSetId,
        string? displayName = null,
        string? description = null,
        CancellationToken cancellationToken = default
    ) =>
        (await client.Post<SkillSetResponse>("slackbot.skillSets.update", new Args
            {
                { "skill_set_id", skillSetId },
                { "display_name", displayName },
                { "description", description }
            }, cancellationToken).ConfigureAwait(false))
        .SkillSet;
}
