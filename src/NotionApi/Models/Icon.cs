using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Models;

namespace NotionApi.Models;

/// <summary>
/// The selected built-in icon and its colour.
/// </summary>
public record Icon
{
    /// <summary>
    /// Identifier of the built-in icon, for example "user-circle".
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Colour applied to the built-in icon, for example "gray".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("color")]
    public string? Color { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
