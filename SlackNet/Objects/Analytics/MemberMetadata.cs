using System;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace SlackNet;

/// <summary>
/// Profile metadata for a member, as shown on the member analytics dashboard.
/// Fields a member has no value for are null.
/// </summary>
/// <remarks>See the <a href="https://docs.slack.dev/reference/methods/admin.analytics.members.metadata/">Slack documentation</a> for more information.</remarks>
public class MemberMetadata
{
    public required string UserId { get; set; }
    public required string TeamId { get; set; }
    public string? EnterpriseId { get; set; }

    /// <summary>
    /// When the member was created, in seconds since the epoch (UNIX time).
    /// </summary>
    public int DateCreated { get; set; }

    /// <summary>
    /// When the member was created.
    /// </summary>
    [JsonIgnore]
    public DateTime Created => DateCreated.ToDateTime().GetValueOrDefault();

    /// <summary>
    /// When the member was deactivated, in seconds since the epoch (UNIX time).
    /// </summary>
    public int? DateDeleted { get; set; }

    /// <summary>
    /// When the member was deactivated.
    /// </summary>
    [JsonIgnore]
    public DateTime? Deleted => DateDeleted?.ToDateTime();

    public string? Username { get; set; }
    public string? RealName { get; set; }
    public string? DisplayName { get; set; }
    public string? UserTitle { get; set; }

    /// <summary>
    /// Null when the organization hides email addresses, or hides guest email addresses and the member is a guest.
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// Null when the organization hides email addresses, or hides guest email addresses and the member is a guest.
    /// </summary>
    public string? AlternateEmail { get; set; }

    /// <summary>
    /// The names of the member's workspaces, by workspace ID.
    /// Only returned for organization-level requests.
    /// </summary>
    public IDictionary<string, string> Workspaces { get; set; } = new Dictionary<string, string>();

    public string? Department { get; set; }
    public string? CostCenter { get; set; }
    public string? Division { get; set; }
    public string? PrimaryPhone { get; set; }
    public string? MobilePhone { get; set; }
    public string? Role { get; set; }
    public string? UserType { get; set; }
    public string? EmployeeNumber { get; set; }
    public string? Locale { get; set; }
    public string? HonorificPrefix { get; set; }

    /// <summary>
    /// The user ID of the member's manager.
    /// </summary>
    public string? ManagerId { get; set; }

    public string? Organization { get; set; }
    public string? PreferredLanguage { get; set; }
    public string? StreetAddress { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? ZipCode { get; set; }
}
