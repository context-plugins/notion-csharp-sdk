using System;
using System.Text.Json.Serialization;

namespace Notion.Models;

/// <summary>
/// The parent page to create the comment on. Required if discussion_id is not provided.
/// </summary>
public record Parent11
{
    /// <summary>
    /// The ID of the parent page.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("page_id")]
    public Guid? PageId { get; init; }
}
