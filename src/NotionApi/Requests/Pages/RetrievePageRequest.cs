using System;
using System.Collections.Generic;

namespace NotionApi.Requests.Pages;

/// <summary>
/// The inputs of the RetrievePage operation.
/// </summary>
public sealed record RetrievePageRequest
{
    /// <summary>
    /// The ID of the page to retrieve.
    /// </summary>
    public required Guid PageId { get; init; }

    /// <summary>
    /// A list of page property value IDs to include in the response. If provided, only the specified properties will be returned.
    /// </summary>
    public IReadOnlyList<string>? FilterProperties { get; init; }

    /// <summary>
    /// The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.
    /// </summary>
    public string NotionVersion { get; init; } = "2022-06-28";
}
