using NotionApi.Models;

namespace NotionApi.Requests.Pages;

/// <summary>
/// The inputs of the CreatePage operation.
/// </summary>
public sealed record CreatePageRequest
{
    /// <summary>
    /// The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.
    /// </summary>
    public string NotionVersion { get; init; } = "2022-06-28";

    public required PagesRequest Body { get; init; }
}
