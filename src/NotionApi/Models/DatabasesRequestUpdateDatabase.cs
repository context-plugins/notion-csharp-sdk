using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using NotionApi.Core.Extensions;
using NotionApi.Core.Models;
using NotionApi.Models.AnyOf;

namespace NotionApi.Models;

public record DatabasesRequestUpdateDatabase
{
    /// <summary>
    /// Updated database title as rich text.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public IReadOnlyList<RichTextNotionApi>? Title { get; init; }

    /// <summary>
    /// Updated database description as rich text.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public IReadOnlyList<RichTextNotionApi>? Description { get; init; }

    /// <summary>
    /// Updated property schema. Include only properties to add or modify. Set a property value to null to remove it.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("properties")]
    public IReadOnlyDictionary<string, JsonElement>? Properties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Updated database icon.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("icon")]
    public IconDatabasesRequestOneOf? Icon { get; init; }

    /// <summary>
    /// Updated database cover image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cover")]
    public ExternalFile? Cover { get; init; }

    /// <summary>
    /// Whether the database is inline.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_inline")]
    public bool? IsInline { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DatabasesRequestUpdateDatabase? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Title.ValueEquals(other.Title)
            && Description.ValueEquals(other.Description)
            && Properties.ValueEquals(other.Properties)
            && Icon.ValueEquals(other.Icon)
            && Cover.ValueEquals(other.Cover)
            && IsInline.ValueEquals(other.IsInline)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Title);
        hash.AddValue(Description);
        hash.AddValue(Properties);
        hash.AddValue(Icon);
        hash.AddValue(Cover);
        hash.AddValue(IsInline);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
