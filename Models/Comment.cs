using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using Notion.Models.Enums;

namespace Notion.Models;

/// <summary>
/// A Comment object represents a comment on a Notion page or block. Comments contain rich text content and are associated with discussion threads.
/// </summary>
public record Comment
{
    /// <summary>
    /// Always "comment" for comment objects.
    /// </summary>
    [JsonPropertyName("object")]
    public required Object11 Object { get; init; }

    /// <summary>
    /// Unique identifier for the comment.
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// The parent page or block the comment belongs to.
    /// </summary>
    [JsonPropertyName("parent")]
    public required Parent1 Parent { get; init; }

    /// <summary>
    /// The ID of the discussion thread the comment belongs to.
    /// </summary>
    [JsonPropertyName("discussion_id")]
    public required Guid DiscussionId { get; init; }

    /// <summary>
    /// Date and time when the comment was created (ISO 8601).
    /// </summary>
    [JsonPropertyName("created_time")]
    public required DateTimeOffset CreatedTime { get; init; }

    /// <summary>
    /// Date and time when the comment was last edited (ISO 8601).
    /// </summary>
    [JsonPropertyName("last_edited_time")]
    public required DateTimeOffset LastEditedTime { get; init; }

    /// <summary>
    /// A partial User object containing only the object type and ID. Used in created_by and last_edited_by fields.
    /// </summary>
    [JsonPropertyName("created_by")]
    public required PartialUser CreatedBy { get; init; }

    /// <summary>
    /// Rich text content of the comment.
    /// </summary>
    [JsonPropertyName("rich_text")]
    public required IReadOnlyList<RichText> RichText { get; init; }
}
