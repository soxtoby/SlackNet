namespace SlackNet;

public enum UserConnectionUpdateError
{
    /// <summary>
    /// The user wasn't found. Also covers undecodable IDs and users outside the token's organization.
    /// </summary>
    UserNotFound,

    /// <summary>
    /// The user appeared in both the connected and disconnected users, so no status was written for them.
    /// </summary>
    DuplicateUserId,

    /// <summary>
    /// The status was written but the user's clients could not be told, so they may still show the previous status.
    /// </summary>
    ClientsNotNotified
}
