using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Models;
using NotionApi.Models.Enums;

namespace NotionApi.Models;

/// <summary>
/// A Parent object represents the parent of a page, database, or block. The parent can be a workspace, page, database, or block.
/// </summary>
public record ParentNotionApiWithDatabaseId
{
    /// <summary>
    /// The type of parent.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeParentNotionApi Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the parent database. Present when type is "database_id".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("database_id")]
    public Guid? DatabaseId { get; init; }

    /// <summary>
    /// The ID of the parent page. Present when type is "page_id".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("page_id")]
    public Guid? PageId { get; init; }

    /// <summary>
    /// The ID of the parent block. Present when type is "block_id".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("block_id")]
    public Guid? BlockId { get; init; }

    /// <summary>
    /// Always true when the parent is the workspace. Present when type is "workspace".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspace")]
    public bool? Workspace { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
