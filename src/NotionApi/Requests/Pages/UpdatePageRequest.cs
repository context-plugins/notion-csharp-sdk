using System;
using NotionApi.Models;

namespace NotionApi.Requests.Pages;

/// <summary>
/// The inputs of the UpdatePage operation.
/// </summary>
public sealed record UpdatePageRequest
{
    /// <summary>
    /// The ID of the page to update.
    /// </summary>
    public required Guid PageId { get; init; }

    /// <summary>
    /// The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.
    /// </summary>
    public string NotionVersion { get; init; } = "2022-06-28";

    public required PagesRequestUpdatePage Body { get; init; }
}
