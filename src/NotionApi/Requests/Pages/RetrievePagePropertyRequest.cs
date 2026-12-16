using System;
using NotionApi.Core.Validation.Attributes;

namespace NotionApi.Requests.Pages;

/// <summary>
/// The inputs of the RetrievePageProperty operation.
/// </summary>
public sealed record RetrievePagePropertyRequest
{
    /// <summary>
    /// The ID of the page.
    /// </summary>
    public required Guid PageId { get; init; }

    /// <summary>
    /// The ID of the property to retrieve.
    /// </summary>
    public required string PropertyId { get; init; }

    /// <summary>
    /// Pagination cursor for paginated property types. If supplied, returns results starting after the cursor.
    /// </summary>
    public string? StartCursor { get; init; }

    /// <summary>
    /// Maximum number of property items to return (max 100).
    /// </summary>
    [Maximum(100)]
    public int? PageSize { get; init; }

    /// <summary>
    /// The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.
    /// </summary>
    public string NotionVersion { get; init; } = "2022-06-28";
}
