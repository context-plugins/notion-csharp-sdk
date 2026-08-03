using System.Text.Json.Serialization;

namespace Notion.Models;

/// <summary>
/// Text content and optional link. Present when type is "text".
/// </summary>
public record Text
{
    /// <summary>
    /// The actual text content.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("content")]
    public string? Content { get; init; }

    /// <summary>
    /// Optional link within the text.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("link")]
    public Link? Link { get; init; }
}
