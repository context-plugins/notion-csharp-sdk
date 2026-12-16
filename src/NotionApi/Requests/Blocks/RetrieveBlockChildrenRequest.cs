using System;
using NotionApi.Core.Validation.Attributes;

namespace NotionApi.Requests.Blocks;

/// <summary>
/// The inputs of the RetrieveBlockChildren operation.
/// </summary>
public sealed record RetrieveBlockChildrenRequest
{
    /// <summary>
    /// The ID of the block whose children to retrieve. This can be a page ID to retrieve page content.
    /// </summary>
    public required Guid BlockId { get; init; }

    /// <summary>
    /// Pagination cursor to continue fetching results.
    /// </summary>
    public string? StartCursor { get; init; }

    /// <summary>
    /// Maximum number of blocks to return (max 100).
    /// </summary>
    [Maximum(100)]
    public int? PageSize { get; init; }

    /// <summary>
    /// The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.
    /// </summary>
    public string NotionVersion { get; init; } = "2022-06-28";
}
