using System.Text.Json.Serialization;
using NotionApi.Core.Models;

namespace NotionApi.Models;

/// <summary>
/// Equation content in KaTeX format. Present when type is "equation".
/// </summary>
public record Equation
{
    /// <summary>
    /// The LaTeX equation expression.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expression")]
    public string? Expression { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
