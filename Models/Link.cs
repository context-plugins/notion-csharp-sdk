using System.Text.Json.Serialization;
using Notion.Core.Validation;
using Notion.Core.Validation.Attributes;

namespace Notion.Models;

/// <summary>
/// Optional link within the text., External file details. Present when type is "external"., Optional link within the text., External file details. Present when type is "external"., Optional link within the text.
/// </summary>
public record Link
{
    /// <summary>
    /// The URL the text links to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public string? Url { get; init; }
}
