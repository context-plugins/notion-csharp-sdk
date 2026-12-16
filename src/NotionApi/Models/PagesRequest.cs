using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using NotionApi.Core.Extensions;
using NotionApi.Core.Models;
using NotionApi.Models.AnyOf;

namespace NotionApi.Models;

public record PagesRequest
{
    /// <summary>
    /// A Parent object represents the parent of a page, database, or block. The parent can be a workspace, page, database, or block.
    /// </summary>
    [JsonPropertyName("parent")]
    public required ParentNotionApiWithDatabaseId Parent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Property values for the new page. Keys are property names or IDs. If the parent is a database, the values must conform to the database schema.
    /// </summary>
    [JsonPropertyName("properties")]
    public required IReadOnlyDictionary<string, JsonElement> Properties
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Page content as an array of block objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("children")]
    public IReadOnlyList<BlockNotionApi>? Children { get; init; }

    /// <summary>
    /// Page icon, either an emoji or external URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("icon")]
    public IconPagesRequest? Icon { get; init; }

    /// <summary>
    /// Page cover image as an external URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cover")]
    public ExternalFilePagesRequest? Cover { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PagesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Parent.ValueEquals(other.Parent)
            && Properties.ValueEquals(other.Properties)
            && Children.ValueEquals(other.Children)
            && Icon.ValueEquals(other.Icon)
            && Cover.ValueEquals(other.Cover)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Parent);
        hash.AddValue(Properties);
        hash.AddValue(Children);
        hash.AddValue(Icon);
        hash.AddValue(Cover);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
