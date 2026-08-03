using System.Text.Json.Serialization;
using Notion.Models.AnyOf;

namespace Notion.Models;

public record PagesRequest1
{
    /// <summary>
    /// Property values to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("properties")]
    public object? Properties { get; init; }

    /// <summary>
    /// Set to true to archive (trash) the page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("archived")]
    public bool? Archived { get; init; }

    /// <summary>
    /// Page icon to set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("icon")]
    public Icon21? Icon { get; init; }

    /// <summary>
    /// Page cover image to set or remove.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cover")]
    public ExternalFile? Cover { get; init; }
}
