using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using NotionApi.Core.Extensions;
using NotionApi.Core.Models;
using NotionApi.Core.Validation;
using NotionApi.Core.Validation.Attributes;
using NotionApi.Models.Enums;

namespace NotionApi.Models;

/// <summary>
/// A Rich Text object represents styled text content in Notion. Rich text can include annotations like bold, italic, and color, as well as links and mentions of other Notion objects.
/// </summary>
public record RichTextNotionApi
{
    /// <summary>
    /// The type of this rich text object.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeRichText Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    public IReadOnlyDictionary<string, JsonElement>? Mention
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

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
    public required string PlainText
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The URL of any link in the text, or null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("href")]
    [Format(FormatKind.Uri)]
    public string? Href { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RichTextNotionApi? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && Text.ValueEquals(other.Text)
            && Mention.ValueEquals(other.Mention)
            && Equation.ValueEquals(other.Equation)
            && Annotations.ValueEquals(other.Annotations)
            && PlainText.ValueEquals(other.PlainText)
            && Href.ValueEquals(other.Href)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(Text);
        hash.AddValue(Mention);
        hash.AddValue(Equation);
        hash.AddValue(Annotations);
        hash.AddValue(PlainText);
        hash.AddValue(Href);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
