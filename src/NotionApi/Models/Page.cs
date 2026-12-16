using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using NotionApi.Core.Extensions;
using NotionApi.Core.Models;
using NotionApi.Core.Validation;
using NotionApi.Core.Validation.Attributes;
using NotionApi.Models.AnyOf;
using NotionApi.Models.Enums;

namespace NotionApi.Models;

/// <summary>
/// A Page object represents a page in a Notion workspace. Pages can exist as standalone pages in a workspace or as items within a database. Each page has properties, which are metadata fields defined by its parent database schema or by the page itself.
/// </summary>
public record Page
{
    /// <summary>
    /// Always "page" for page objects.
    /// </summary>
    [JsonPropertyName("object")]
    public required ObjectPage Object
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Unique identifier for the page.
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// Date and time when the page was created (ISO 8601).
    /// </summary>
    [JsonPropertyName("created_time")]
    public required DateTimeOffset CreatedTime { get; init; }

    /// <summary>
    /// Date and time when the page was last edited (ISO 8601).
    /// </summary>
    [JsonPropertyName("last_edited_time")]
    public required DateTimeOffset LastEditedTime { get; init; }

    /// <summary>
    /// A partial User object containing only the object type and ID. Used in created_by and last_edited_by fields.
    /// </summary>
    [JsonPropertyName("created_by")]
    public required PartialUser CreatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A partial User object containing only the object type and ID. Used in created_by and last_edited_by fields.
    /// </summary>
    [JsonPropertyName("last_edited_by")]
    public required PartialUser LastEditedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Whether the page has been archived (trashed).
    /// </summary>
    [JsonPropertyName("archived")]
    public required bool Archived { get; init; }

    /// <summary>
    /// Whether the page is in the trash.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("in_trash")]
    public bool? InTrash { get; init; }

    /// <summary>
    /// Page icon: an emoji, a built-in Notion icon, or a file. Null when no icon is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("icon")]
    public IconPage? Icon { get; init; }

    /// <summary>
    /// Page cover image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cover")]
    public File? Cover { get; init; }

    /// <summary>
    /// Property values of the page. Keys are property names or IDs.
    /// </summary>
    [JsonPropertyName("properties")]
    public required IReadOnlyDictionary<string, JsonElement> Properties
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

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
    /// The URL of the page in Notion.
    /// </summary>
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The public URL of the page, if the page has been published to the web. Otherwise null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("public_url")]
    [Format(FormatKind.Uri)]
    public string? PublicUrl { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Page? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Id.ValueEquals(other.Id)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && LastEditedTime.ValueEquals(other.LastEditedTime)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && LastEditedBy.ValueEquals(other.LastEditedBy)
            && Archived.ValueEquals(other.Archived)
            && InTrash.ValueEquals(other.InTrash)
            && Icon.ValueEquals(other.Icon)
            && Cover.ValueEquals(other.Cover)
            && Properties.ValueEquals(other.Properties)
            && Parent.ValueEquals(other.Parent)
            && Url.ValueEquals(other.Url)
            && PublicUrl.ValueEquals(other.PublicUrl)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Id);
        hash.AddValue(CreatedTime);
        hash.AddValue(LastEditedTime);
        hash.AddValue(CreatedBy);
        hash.AddValue(LastEditedBy);
        hash.AddValue(Archived);
        hash.AddValue(InTrash);
        hash.AddValue(Icon);
        hash.AddValue(Cover);
        hash.AddValue(Properties);
        hash.AddValue(Parent);
        hash.AddValue(Url);
        hash.AddValue(PublicUrl);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
