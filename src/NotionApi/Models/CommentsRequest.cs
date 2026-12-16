using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using NotionApi.Core.Extensions;
using NotionApi.Core.Models;

namespace NotionApi.Models;

public record CommentsRequest
{
    /// <summary>
    /// The parent page to create the comment on. Required if discussion_id is not provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parent")]
    public ParentCommentsRequest? Parent { get; init; }

    /// <summary>
    /// The ID of an existing discussion thread to add the comment to. Required if parent is not provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("discussion_id")]
    public Guid? DiscussionId { get; init; }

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

    public virtual bool Equals(CommentsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Parent.ValueEquals(other.Parent)
            && DiscussionId.ValueEquals(other.DiscussionId)
            && RichText.ValueEquals(other.RichText)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Parent);
        hash.AddValue(DiscussionId);
        hash.AddValue(RichText);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
