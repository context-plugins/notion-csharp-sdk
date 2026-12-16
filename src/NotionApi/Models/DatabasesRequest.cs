using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using NotionApi.Core.Extensions;
using NotionApi.Core.Models;
using NotionApi.Models.AnyOf;

namespace NotionApi.Models;

public record DatabasesRequest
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
    /// Rich text array for the database title.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("title")]
    public IReadOnlyList<RichTextNotionApi>? Title { get; init; }

    /// <summary>
    /// Rich text array for the database description.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public IReadOnlyList<RichTextNotionApi>? Description { get; init; }

    /// <summary>
    /// Schema of the database properties. Keys are property names, values are property schema objects defining the type and configuration.
    /// </summary>
    [JsonPropertyName("properties")]
    public required IReadOnlyDictionary<string, PropertySchema> Properties
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    /// <summary>
    /// Whether the database appears inline within its parent page rather than as a full page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_inline")]
    public bool? IsInline { get; init; }

    /// <summary>
    /// Database icon.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("icon")]
    public IconDatabasesRequest? Icon { get; init; }

    /// <summary>
    /// Database cover image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cover")]
    public ExternalFileDatabasesRequest? Cover { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DatabasesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Parent.ValueEquals(other.Parent)
            && Title.ValueEquals(other.Title)
            && Description.ValueEquals(other.Description)
            && Properties.ValueEquals(other.Properties)
            && IsInline.ValueEquals(other.IsInline)
            && Icon.ValueEquals(other.Icon)
            && Cover.ValueEquals(other.Cover)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Parent);
        hash.AddValue(Title);
        hash.AddValue(Description);
        hash.AddValue(Properties);
        hash.AddValue(IsInline);
        hash.AddValue(Icon);
        hash.AddValue(Cover);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
