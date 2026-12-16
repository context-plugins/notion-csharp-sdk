using System;
using NotionApi.Models;

namespace NotionApi.Requests.Blocks;

/// <summary>
/// The inputs of the AppendBlockChildren operation.
/// </summary>
public sealed record AppendBlockChildrenRequest
{
    /// <summary>
    /// The ID of the block to append children to. This can be a page ID to add content to a page.
    /// </summary>
    public required Guid BlockId { get; init; }

    /// <summary>
    /// The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.
    /// </summary>
    public string NotionVersion { get; init; } = "2022-06-28";

    public required BlocksChildrenRequest Body { get; init; }
}
