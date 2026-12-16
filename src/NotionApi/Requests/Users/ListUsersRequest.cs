using NotionApi.Core.Validation.Attributes;

namespace NotionApi.Requests.Users;

/// <summary>
/// The inputs of the ListUsers operation.
/// </summary>
public sealed record ListUsersRequest
{
    /// <summary>
    /// Pagination cursor to continue fetching results.
    /// </summary>
    public string? StartCursor { get; init; }

    /// <summary>
    /// Maximum number of users to return (max 100).
    /// </summary>
    [Maximum(100)]
    public int? PageSize { get; init; }

    /// <summary>
    /// The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.
    /// </summary>
    public string NotionVersion { get; init; } = "2022-06-28";
}
