using System.Collections.Generic;
using System.Text.Json.Serialization;
using Notion.Models.AnyOf;

namespace Notion.Models;

public record PagesRequest
{
    /// <summary>
    /// A Parent object represents the parent of a page, database, or block. The parent can be a workspace, page, database, or block.
    /// </summary>
    [JsonPropertyName("parent")]
    public required Parent Parent { get; init; }

    /// <summary>
    /// Property values for the new page. Keys are property names or IDs. If the parent is a database, the values must conform to the database schema.
    /// </summary>
    [JsonPropertyName("properties")]
    public required object Properties { get; init; }

    /// <summary>
    /// Page content as an array of block objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("children")]
    public IReadOnlyList<Block>? Children { get; init; }

    /// <summary>
    /// Page icon, either an emoji or external URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("icon")]
    public Icon11? Icon { get; init; }

    /// <summary>
    /// Page cover image as an external URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cover")]
    public ExternalFile? Cover { get; init; }
}
