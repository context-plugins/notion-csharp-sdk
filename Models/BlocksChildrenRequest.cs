using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using NotionApi.Core.Models;

namespace NotionApi.Models;

public record BlocksChildrenRequest
{
    /// <summary>
    /// Array of block objects to append as children. Maximum 100 blocks per request.
    /// </summary>
    [JsonPropertyName("children")]
    [MaxLength(100)]
    public required IReadOnlyList<Block> Children { get; init; }

    /// <summary>
    /// The ID of an existing block to insert the new children after. If omitted, blocks are appended to the end.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("after")]
    public Guid? After { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
