using System.Text.Json.Serialization;
using Notion.Core.Validation;
using Notion.Core.Validation.Attributes;
using Notion.Models.Enums;

namespace Notion.Models;

/// <summary>
/// A Rich Text object represents styled text content in Notion. Rich text can include annotations like bold, italic, and color, as well as links and mentions of other Notion objects.
/// </summary>
public record RichText
{
    /// <summary>
    /// The type of this rich text object.
    /// </summary>
    [JsonPropertyName("type")]
    public required Type2 Type { get; init; }

    /// <summary>
    /// Text content and optional link. Present when type is "text".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("text")]
    public Text? Text { get; init; }

    /// <summary>
    /// Mention content. Present when type is "mention". Can reference users, pages, databases, dates, or link previews.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mention")]
    public object? Mention { get; init; }

    /// <summary>
    /// Equation content in KaTeX format. Present when type is "equation".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("equation")]
    public Equation? Equation { get; init; }

    /// <summary>
    /// Styling annotations applied to the text.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("annotations")]
    public Annotations? Annotations { get; init; }

    /// <summary>
    /// The plain text content without annotations.
    /// </summary>
    [JsonPropertyName("plain_text")]
    public required string PlainText { get; init; }

    /// <summary>
    /// The URL of any link in the text, or null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("href")]
    [Format(FormatKind.Uri)]
    public string? Href { get; init; }
}
