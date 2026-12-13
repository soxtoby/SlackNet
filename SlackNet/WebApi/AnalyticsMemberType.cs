namespace SlackNet.WebApi;

/// <summary>
/// A type of member to include in <see cref="IAdminAnalyticsMembersApi"/> results.
/// </summary>
public enum AnalyticsMemberType
{
    RegularMembers,
    SingleChannelGuests,
    MultiChannelGuests,
    FrontlineMembers,
    OrgOwners,
    OrgAdmins,
    WorkspaceOwners,
    WorkspaceAdmins,
    Invited
}
