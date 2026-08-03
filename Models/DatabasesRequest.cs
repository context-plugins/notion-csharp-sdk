using System.Collections.Generic;
using System.Text.Json.Serialization;
using Notion.Models.AnyOf;

namespace Notion.Models;

public record DatabasesRequest
{
    /// <summary>
    /// A Parent object represents the parent of a page, database, or block. The parent can be a workspace, page, database, or block.
    /// </summary>
    [JsonPropertyName("parent")]
    public required Parent Parent { get; init; }

    /// <summary>
    /// Rich text array for the database title.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public IReadOnlyList<RichText>? Title { get; init; }

    /// <summary>
    /// Rich text array for the database description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public IReadOnlyList<RichText>? Description { get; init; }

    /// <summary>
    /// Schema of the database properties. Keys are property names, values are property schema objects defining the type and configuration.
    /// </summary>
    [JsonPropertyName("properties")]
    public required IReadOnlyDictionary<string, PropertySchema> Properties { get; init; }

    /// <summary>
    /// Whether the database appears inline within its parent page rather than as a full page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_inline")]
    public bool? IsInline { get; init; }

    /// <summary>
    /// Database icon.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("icon")]
    public Icon1? Icon { get; init; }

    /// <summary>
    /// Database cover image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cover")]
    public ExternalFile1? Cover { get; init; }
}
