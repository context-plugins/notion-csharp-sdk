using System.Text.Json.Serialization;
using NotionApi.Core.Models;
using NotionApi.Models.Enums;

namespace NotionApi.Models;

/// <summary>
/// Information about the bot's owner.
/// </summary>
public record Owner
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeOwner? Type { get; init; }

    /// <summary>
    /// Whether the bot is owned by the workspace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspace")]
    public bool? Workspace { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
