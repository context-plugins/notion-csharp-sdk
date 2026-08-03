using System.Text.Json.Serialization;
using Notion.Models.Enums;

namespace Notion.Models;

/// <summary>
/// An emoji icon object.
/// </summary>
public record Emoji
{
    /// <summary>
    /// Always "emoji".
    /// </summary>
    [JsonPropertyName("type")]
    public required Type3 Type { get; init; }

    /// <summary>
    /// The emoji character.
    /// </summary>
    [JsonPropertyName("emoji")]
    public required string EmojiValue { get; init; }
}
