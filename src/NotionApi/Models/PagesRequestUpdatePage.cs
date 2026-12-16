using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using NotionApi.Core.Extensions;
using NotionApi.Core.Models;
using NotionApi.Models.AnyOf;

namespace NotionApi.Models;

public record PagesRequestUpdatePage
{
    /// <summary>
    /// Property values to update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("properties")]
    public IReadOnlyDictionary<string, JsonElement>? Properties
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// Set to true to archive (trash) the page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("archived")]
    public bool? Archived { get; init; }

    /// <summary>
    /// Page icon to set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("icon")]
    public IconPagesRequestOneOf? Icon { get; init; }

    /// <summary>
    /// Page cover image to set or remove.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cover")]
    public ExternalFile? Cover { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PagesRequestUpdatePage? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Properties.ValueEquals(other.Properties)
            && Archived.ValueEquals(other.Archived)
            && Icon.ValueEquals(other.Icon)
            && Cover.ValueEquals(other.Cover)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Properties);
        hash.AddValue(Archived);
        hash.AddValue(Icon);
        hash.AddValue(Cover);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
