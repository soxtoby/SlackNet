using System.Collections.Generic;

namespace SlackNet.WebApi;

public class UserConnectionBulkUpdateResponse
{
    /// <summary>
    /// Users whose stored status changed. Users already at the requested status are omitted.
    /// </summary>
    public IList<string> ChangedUserIds { get; set; } = [];

    /// <summary>
    /// Users whose update did not fully succeed.
    /// A user can also appear in <see cref="ChangedUserIds"/>, when their status was written but a later step was not.
    /// A user in neither this list nor <see cref="ChangedUserIds"/> was already at the requested status.
    /// </summary>
    public IList<UserConnectionUpdateFailure> Failures { get; set; } = [];
}
