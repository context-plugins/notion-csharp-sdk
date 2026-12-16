using System;

namespace NotionApi.Requests.Users;

/// <summary>
/// The inputs of the RetrieveUser operation.
/// </summary>
public sealed record RetrieveUserRequest
{
    /// <summary>
    /// The ID of the user to retrieve.
    /// </summary>
    public required Guid UserId { get; init; }

    /// <summary>
    /// The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.
    /// </summary>
    public string NotionVersion { get; init; } = "2022-06-28";
}
