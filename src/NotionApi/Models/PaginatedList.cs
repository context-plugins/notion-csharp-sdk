using System.Collections.Generic;
using System.Text.Json.Serialization;
using NotionApi.Core.Models;

namespace NotionApi.Models;

/// <summary>
/// A paginated list of results returned by list and query endpoints. All paginated responses follow the same structure with a results array, pagination info, and object type.
/// </summary>
public record PaginatedList
{
    /// <summary>
    /// Always "list" for paginated responses.
    /// </summary>
    [JsonPropertyName("object")]
    public required object Object { get; init; }

    /// <summary>
    /// The array of result objects for the current page.
    /// </summary>
    [JsonPropertyName("results")]
    public required IReadOnlyList<object> Results { get; init; }

    /// <summary>
    /// The cursor to use for the next page of results, or null if there are no more results.
    /// </summary>
    [JsonPropertyName("next_cursor")]
    public required string? NextCursor { get; init; }

    /// <summary>
    /// Whether there are more results available beyond this page.
    /// </summary>
    [JsonPropertyName("has_more")]
    public required bool HasMore { get; init; }

    /// <summary>
    /// The type of objects in the results array.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// A unique identifier for this API request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("request_id")]
    public string? RequestId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
