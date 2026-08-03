using System.Text.Json.Serialization;
using Notion.Models.Enums;

namespace Notion.Models;

/// <summary>
/// Database cover image.
/// </summary>
public record ExternalFile1
{
    /// <summary>
    /// Always "external".
    /// </summary>
    [JsonPropertyName("type")]
    public required Type5 Type { get; init; }

    [JsonPropertyName("external")]
    public required External1 External { get; init; }
}
