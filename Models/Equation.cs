using System.Text.Json.Serialization;

namespace Notion.Models;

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
}
