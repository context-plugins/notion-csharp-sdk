using System.Text.Json.Serialization;
using Notion.Models.Enums;

namespace Notion.Models;

/// <summary>
/// An external file reference., Page cover image as an external URL.
/// </summary>
public record ExternalFile
{
    /// <summary>
    /// Always "external".
    /// </summary>
    [JsonPropertyName("type")]
    public required Type5 Type { get; init; }

    [JsonPropertyName("external")]
    public required External1 External { get; init; }
}
