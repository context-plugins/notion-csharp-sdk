using NotionApi.Models;

namespace NotionApi.Requests.Databases;

/// <summary>
/// The inputs of the CreateDatabase operation.
/// </summary>
public sealed record CreateDatabaseRequest
{
    /// <summary>
    /// The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.
    /// </summary>
    public string NotionVersion { get; init; } = "2022-06-28";

    public required DatabasesRequest Body { get; init; }
}
