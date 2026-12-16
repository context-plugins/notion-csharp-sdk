using System.Text.Json.Serialization;
using NotionApi.Core.Models;

namespace NotionApi.Models;

/// <summary>
/// Styling annotations applied to the text.
/// </summary>
public record Annotations
{
    /// <summary>
    /// Whether the text is bold.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bold")]
    public bool? Bold { get; init; }

    /// <summary>
    /// Whether the text is italic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("italic")]
    public bool? Italic { get; init; }

    /// <summary>
    /// Whether the text has a strikethrough.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("strikethrough")]
    public bool? Strikethrough { get; init; }

    /// <summary>
    /// Whether the text is underlined.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("underline")]
    public bool? Underline { get; init; }

    /// <summary>
    /// Whether the text is formatted as inline code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("code")]
    public bool? Code { get; init; }

    /// <summary>
    /// The color of the text. Possible values include default, gray, brown, orange, yellow, green, blue, purple, pink, red, and their background variants (e.g., gray_background).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("color")]
    public string? Color { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
