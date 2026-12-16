using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Models;
using NotionApi.Models.Enums;

namespace NotionApi.Models;

/// <summary>
/// A built-in Notion icon object. Returned when a page or database uses one of Notion's bundled icons rather than an emoji or an uploaded/external file.
/// </summary>
public record BuiltInIcon
{
    /// <summary>
    /// Always "icon".
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeBuiltInIcon Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The selected built-in icon and its colour.
    /// </summary>
    [JsonPropertyName("icon")]
    public required Icon Icon
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
