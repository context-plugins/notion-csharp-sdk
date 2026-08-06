using System;
using System.Text.Json.Serialization;
using Notion.Core.Validation;
using Notion.Core.Validation.Attributes;
using Notion.Models.AnyOf;
using Notion.Models.Enums;

namespace Notion.Models;

/// <summary>
/// A Page object represents a page in a Notion workspace. Pages can exist as standalone pages in a workspace or as items within a database. Each page has properties, which are metadata fields defined by its parent database schema or by the page itself.
/// </summary>
public record Page
{
    /// <summary>
    /// Always "page" for page objects.
    /// </summary>
    [JsonPropertyName("object")]
    public required Object21 Object { get; init; }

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
    public required PartialUser CreatedBy { get; init; }

    /// <summary>
    /// A partial User object containing only the object type and ID. Used in created_by and last_edited_by fields.
    /// </summary>
    [JsonPropertyName("last_edited_by")]
    public required PartialUser LastEditedBy { get; init; }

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
    /// Page icon, either an emoji or file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("icon")]
    public Icon3? Icon { get; init; }

    /// <summary>
    /// Page cover image.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cover")]
    public FileModel? Cover { get; init; }

    /// <summary>
    /// Property values of the page. Keys are property names or IDs.
    /// </summary>
    [JsonPropertyName("properties")]
    public required object Properties { get; init; }

    /// <summary>
    /// A Parent object represents the parent of a page, database, or block. The parent can be a workspace, page, database, or block.
    /// </summary>
    [JsonPropertyName("parent")]
    public required Parent Parent { get; init; }

    /// <summary>
    /// The URL of the page in Notion.
    /// </summary>
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url { get; init; }

    /// <summary>
    /// The public URL of the page, if the page has been published to the web. Otherwise null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("public_url")]
    [Format(FormatKind.Uri)]
    public string? PublicUrl { get; init; }
}
