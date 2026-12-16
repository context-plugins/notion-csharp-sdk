using System.Text.Json.Serialization;
using NotionApi.Core.Models;
using NotionApi.Core.Validation;
using NotionApi.Core.Validation.Attributes;

namespace NotionApi.Models;

/// <summary>
/// Person-specific information. Only present when type is "person".
/// </summary>
public record Person
{
    /// <summary>
    /// Email address of the person.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("email")]
    [Format(FormatKind.Email)]
    public string? Email { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
