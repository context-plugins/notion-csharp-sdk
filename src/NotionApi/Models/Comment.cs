using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using NotionApi.Core.Extensions;
using NotionApi.Core.Models;
using NotionApi.Models.Enums;

namespace NotionApi.Models;

/// <summary>
/// A Comment object represents a comment on a Notion page or block. Comments contain rich text content and are associated with discussion threads.
/// </summary>
public record Comment
{
    /// <summary>
    /// Always "comment" for comment objects.
    /// </summary>
    [JsonPropertyName("object")]
    public required ObjectComment Object
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Unique identifier for the comment.
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    /// <summary>
    /// The parent page or block the comment belongs to.
    /// </summary>
    [JsonPropertyName("parent")]
    public required ParentNotionApi Parent
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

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
    public required PartialUser CreatedBy
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Rich text content of the comment.
    /// </summary>
    [JsonPropertyName("rich_text")]
    public required IReadOnlyList<RichText> RichText
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Comment? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Id.ValueEquals(other.Id)
            && Parent.ValueEquals(other.Parent)
            && DiscussionId.ValueEquals(other.DiscussionId)
            && CreatedTime.ValueEquals(other.CreatedTime)
            && LastEditedTime.ValueEquals(other.LastEditedTime)
            && CreatedBy.ValueEquals(other.CreatedBy)
            && RichText.ValueEquals(other.RichText)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Id);
        hash.AddValue(Parent);
        hash.AddValue(DiscussionId);
        hash.AddValue(CreatedTime);
        hash.AddValue(LastEditedTime);
        hash.AddValue(CreatedBy);
        hash.AddValue(RichText);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
