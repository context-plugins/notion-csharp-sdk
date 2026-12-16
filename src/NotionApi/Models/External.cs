using System.Text.Json.Serialization;
using NotionApi.Core.Models;
using NotionApi.Core.Validation;
using NotionApi.Core.Validation.Attributes;

namespace NotionApi.Models;

/// <summary>
/// External file details. Present when type is "external".
/// </summary>
public record External
{
    /// <summary>
    /// The URL of the externally hosted file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public string? Url { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
