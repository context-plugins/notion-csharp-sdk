using NotionApi.Models;

namespace NotionApi.Requests.Search;

/// <summary>
/// The inputs of the SearchInvoke operation.
/// </summary>
public sealed record SearchOperationRequest
{
    /// <summary>
    /// The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.
    /// </summary>
    public string NotionVersion { get; init; } = "2022-06-28";

    public SearchRequest? Body { get; init; }
}
