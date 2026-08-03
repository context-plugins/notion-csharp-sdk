using System;
using System.Text.Json.Serialization;
using Notion.Models.Enums;

namespace Notion.Models;

/// <summary>
/// The parent page or block the comment belongs to.
/// </summary>
public record Parent1
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public Type11? Type { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("page_id")]
    public Guid? PageId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("block_id")]
    public Guid? BlockId { get; init; }
}
