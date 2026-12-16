using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using NotionApi.Core.Extensions;
using NotionApi.Core.Models;
using NotionApi.Core.Validation;
using NotionApi.Core.Validation.Attributes;
using NotionApi.Models.AnyOf;
using NotionApi.Models.Enums;

namespace NotionApi.Models;

/// <summary>
/// A Database object represents a database in Notion. Databases are collections of pages that share a common schema of properties. The schema defines the columns and their types that all pages in the database will have.
/// </summary>
public record Database
{
    /// <summary>
    /// Always "database" for database objects.
    /// </summary>
    [JsonPropertyName("object")]
    public required ObjectDatabase Object
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Unique identifier for the database.
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// Date and time when the database was created (ISO 8601).
    /// </summary>
    [JsonPropertyName("created_time")]
    public required DateTimeOffset CreatedTime { get; init; }

    /// <summary>
    /// Date and time when the database was last edited (ISO 8601).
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
    /// Title of the database as rich text.
    /// </summary>
    [JsonPropertyName("title")]
    public required IReadOnlyList<RichTextNotionApi> Title
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Description of the database as rich text.
    /// </summary>
    [JsonPropertyName("description")]
    public required IReadOnlyList<RichTextNotionApi> Description
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Database icon: an emoji, a built-in Notion icon, or a file. Null when no icon is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("icon")]
    public IconDatabase? Icon { get; init; }

    /// <summary>
    /// Database cover image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cover")]
    public File? Cover { get; init; }

    /// <summary>
    /// Schema of database properties. Keys are property names, values are property schema objects defining the type and configuration of each column.
    /// </summary>
    [JsonPropertyName("properties")]
    public required IReadOnlyDictionary<string, PropertySchema> Properties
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
    /// The URL of the database in Notion.
    /// </summary>
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The public URL of the database, if published to the web. Otherwise null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("public_url")]
    [Format(FormatKind.Uri)]
    public string? PublicUrl { get; init; }

    /// <summary>
    /// Whether the database has been archived.
    /// </summary>
    [JsonPropertyName("archived")]
    public required bool Archived { get; init; }

    /// <summary>
    /// Whether the database is in the trash.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("in_trash")]
    public bool? InTrash { get; init; }

    /// <summary>
    /// Whether the database is inline (appears within its parent page rather than as a full page).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("is_inline")]
    public bool? IsInline { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Database? other)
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
            && Title.ValueEquals(other.Title)
            && Description.ValueEquals(other.Description)
            && Icon.ValueEquals(other.Icon)
            && Cover.ValueEquals(other.Cover)
            && Properties.ValueEquals(other.Properties)
            && Parent.ValueEquals(other.Parent)
            && Url.ValueEquals(other.Url)
            && PublicUrl.ValueEquals(other.PublicUrl)
            && Archived.ValueEquals(other.Archived)
            && InTrash.ValueEquals(other.InTrash)
            && IsInline.ValueEquals(other.IsInline)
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
        hash.AddValue(Title);
        hash.AddValue(Description);
        hash.AddValue(Icon);
        hash.AddValue(Cover);
        hash.AddValue(Properties);
        hash.AddValue(Parent);
        hash.AddValue(Url);
        hash.AddValue(PublicUrl);
        hash.AddValue(Archived);
        hash.AddValue(InTrash);
        hash.AddValue(IsInline);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
