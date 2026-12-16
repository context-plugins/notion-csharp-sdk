using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Models;
using NotionApi.Models.Enums;

namespace NotionApi.Models;

/// <summary>
/// An emoji icon object.
/// </summary>
public record Emoji
{
    /// <summary>
    /// Always "emoji".
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeNotionApiEmoji Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The emoji character.
    /// </summary>
    [JsonPropertyName("emoji")]
    public required string EmojiValue
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
