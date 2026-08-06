using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Notion.Core.Validation;
using Notion.Core.Validation.Attributes;
using Notion.Models.AnyOf;
using Notion.Models.Enums;

namespace Notion.Models;

/// <summary>
/// A Database object represents a database in Notion. Databases are collections of pages that share a common schema of properties. The schema defines the columns and their types that all pages in the database will have.
/// </summary>
public record Database
{
    /// <summary>
    /// Always "database" for database objects.
    /// </summary>
    [JsonPropertyName("object")]
    public required Object12 Object { get; init; }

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
    public required PartialUser CreatedBy { get; init; }

    /// <summary>
    /// A partial User object containing only the object type and ID. Used in created_by and last_edited_by fields.
    /// </summary>
    [JsonPropertyName("last_edited_by")]
    public required PartialUser LastEditedBy { get; init; }

    /// <summary>
    /// Title of the database as rich text.
    /// </summary>
    [JsonPropertyName("title")]
    public required IReadOnlyList<RichText> Title { get; init; }

    /// <summary>
    /// Description of the database as rich text.
    /// </summary>
    [JsonPropertyName("description")]
    public required IReadOnlyList<RichText> Description { get; init; }

    /// <summary>
    /// Database icon, either an emoji or file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("icon")]
    public Icon? Icon { get; init; }

    /// <summary>
    /// Database cover image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cover")]
    public object? Cover { get; init; }

    /// <summary>
    /// Schema of database properties. Keys are property names, values are property schema objects defining the type and configuration of each column.
    /// </summary>
    [JsonPropertyName("properties")]
    public required IReadOnlyDictionary<string, PropertySchema> Properties { get; init; }

    /// <summary>
    /// A Parent object represents the parent of a page, database, or block. The parent can be a workspace, page, database, or block.
    /// </summary>
    [JsonPropertyName("parent")]
    public required Parent Parent { get; init; }

    /// <summary>
    /// The URL of the database in Notion.
    /// </summary>
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url { get; init; }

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
}
