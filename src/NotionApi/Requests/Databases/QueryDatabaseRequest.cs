using System;
using System.Collections.Generic;
using NotionApi.Models;

namespace NotionApi.Requests.Databases;

/// <summary>
/// The inputs of the QueryDatabase operation.
/// </summary>
public sealed record QueryDatabaseRequest
{
    /// <summary>
    /// The ID of the database to query.
    /// </summary>
    public required Guid DatabaseId { get; init; }

    /// <summary>
    /// A list of property IDs to include in the response. Only the specified properties will be returned for each page.
    /// </summary>
    public IReadOnlyList<string>? FilterProperties { get; init; }

    /// <summary>
    /// The version of the Notion API to use. The current version is 2022-06-28. This header is required for all API requests.
    /// </summary>
    public string NotionVersion { get; init; } = "2022-06-28";

    public DatabasesQueryRequest? Body { get; init; }
}
