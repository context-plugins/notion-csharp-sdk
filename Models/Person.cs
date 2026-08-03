using System.Text.Json.Serialization;
using Notion.Core.Validation;
using Notion.Core.Validation.Attributes;

namespace Notion.Models;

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
}
