using System.Text.Json.Serialization;
using Notion.Models.Enums;

namespace Notion.Models;

public record Sort
{
    /// <summary>
    /// The name of the property to sort by.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("property")]
    public string? Property { get; init; }

    /// <summary>
    /// The timestamp to sort by. Possible values are created_time or last_edited_time.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamp")]
    public Timestamp? Timestamp { get; init; }

    /// <summary>
    /// The sort direction.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("direction")]
    public Direction? Direction { get; init; }
}
