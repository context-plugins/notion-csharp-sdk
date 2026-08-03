using System.Collections.Generic;
using System.Text.Json.Serialization;
using Notion.Models.AnyOf;

namespace Notion.Models;

public record DatabasesRequest1
{
    /// <summary>
    /// Updated database title as rich text.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public IReadOnlyList<RichText>? Title { get; init; }

    /// <summary>
    /// Updated database description as rich text.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public IReadOnlyList<RichText>? Description { get; init; }

    /// <summary>
    /// Updated property schema. Include only properties to add or modify. Set a property value to null to remove it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("properties")]
    public object? Properties { get; init; }

    /// <summary>
    /// Updated database icon.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("icon")]
    public Icon2? Icon { get; init; }

    /// <summary>
    /// Updated database cover image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cover")]
    public ExternalFile? Cover { get; init; }

    /// <summary>
    /// Whether the database is inline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_inline")]
    public bool? IsInline { get; init; }
}
