using System;

namespace NotionApi.Requests.Blocks;

/// <summary>
/// The inputs of the DeleteBlock operation.
/// </summary>
public sealed record DeleteBlockRequest
{
    /// <summary>
    /// The ID of the block to delete (archive).
    /// </summary>
    public required Guid BlockId { get; init; }

    /// <summary>
    /// The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.
    /// </summary>
    public string NotionVersion { get; init; } = "2022-06-28";
}
