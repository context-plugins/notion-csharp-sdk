using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Notion.Models;

public record CommentsRequest
{
    /// <summary>
    /// The parent page to create the comment on. Required if discussion_id is not provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parent")]
    public Parent11? Parent { get; init; }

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
    public required IReadOnlyList<RichText> RichText { get; init; }
}
