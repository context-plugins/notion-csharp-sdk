using System.Text.Json.Serialization;
using NotionApi.Core.Models;
using NotionApi.Core.Validation.Attributes;

namespace NotionApi.Models;

public record SearchRequest
{
    /// <summary>
    /// The text to search for in page and database titles. If omitted, returns all pages and databases.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("query")]
    public string? Query { get; init; }

    /// <summary>
    /// Filter conditions. Currently only supports filtering by object type (page or database).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filter")]
    public Filter? Filter { get; init; }

    /// <summary>
    /// Sort conditions for the results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sort")]
    public SortNotionApi? Sort { get; init; }

    /// <summary>
    /// Pagination cursor to continue fetching results.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("start_cursor")]
    public string? StartCursor { get; init; }

    /// <summary>
    /// Maximum number of results to return (max 100).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("page_size")]
    [Maximum(100)]
    public int? PageSize { get; init; } = 100;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
