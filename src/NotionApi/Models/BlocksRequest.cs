using System.Text.Json.Serialization;
using NotionApi.Core.Models;

namespace NotionApi.Models;

/// <summary>
/// Block type-specific content to update. Include the block type key with the fields to modify.
/// </summary>
public record BlocksRequest
{
    /// <summary>
    /// Set to true to archive the block.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("archived")]
    public bool? Archived { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
