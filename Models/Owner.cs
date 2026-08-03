using System.Text.Json.Serialization;
using Notion.Models.Enums;

namespace Notion.Models;

/// <summary>
/// Information about the bot's owner.
/// </summary>
public record Owner
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public Type12? Type { get; init; }

    /// <summary>
    /// Whether the bot is owned by the workspace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workspace")]
    public bool? Workspace { get; init; }
}
