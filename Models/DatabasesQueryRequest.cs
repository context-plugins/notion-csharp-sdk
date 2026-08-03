using System.Collections.Generic;
using System.Text.Json.Serialization;
using Notion.Core.Validation.Attributes;

namespace Notion.Models;

public record DatabasesQueryRequest
{
    /// <summary>
    /// Filter conditions to apply. Supports compound filters using and/or as well as property-specific filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filter")]
    public object? Filter { get; init; }

    /// <summary>
    /// Sort conditions to order the results. Multiple sorts can be applied; they are processed in the order provided.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sorts")]
    public IReadOnlyList<Sort>? Sorts { get; init; }

    /// <summary>
    /// Pagination cursor from a previous response to continue fetching results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("start_cursor")]
    public string? StartCursor { get; init; }

    /// <summary>
    /// Maximum number of results to return (max 100).
    /// </summary>
    [JsonPropertyName("page_size")]
    [Maximum(100)]
    public int? PageSize { get; init; } = 100;
}
