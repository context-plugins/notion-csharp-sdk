using System.Collections.Generic;
using System.Text.Json.Serialization;
using Notion.Models.Enums;

namespace Notion.Models;

/// <summary>
/// A File object represents a file in Notion. Files can be either hosted by Notion (type "file") or externally hosted (type "external").
/// </summary>
public record FileModel
{
    /// <summary>
    /// The type of file hosting.
    /// </summary>
    [JsonPropertyName("type")]
    public required Type21 Type { get; init; }

    /// <summary>
    /// Notion-hosted file details. Present when type is "file". These URLs expire after one hour.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("file")]
    public File1? File { get; init; }

    /// <summary>
    /// External file details. Present when type is "external".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("external")]
    public Link? External { get; init; }

    /// <summary>
    /// The name of the file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Caption for the file as rich text.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("caption")]
    public IReadOnlyList<RichText>? Caption { get; init; }
}
