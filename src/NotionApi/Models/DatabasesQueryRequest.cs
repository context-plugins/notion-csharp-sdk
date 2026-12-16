using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using NotionApi.Core.Extensions;
using NotionApi.Core.Models;
using NotionApi.Core.Validation.Attributes;

namespace NotionApi.Models;

public record DatabasesQueryRequest
{
    /// <summary>
    /// Filter conditions to apply. Supports compound filters using and/or as well as property-specific filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("filter")]
    public IReadOnlyDictionary<string, JsonElement>? Filter
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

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
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("page_size")]
    [Maximum(100)]
    public int? PageSize { get; init; } = 100;

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DatabasesQueryRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Filter.ValueEquals(other.Filter)
            && Sorts.ValueEquals(other.Sorts)
            && StartCursor.ValueEquals(other.StartCursor)
            && PageSize.ValueEquals(other.PageSize)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Filter);
        hash.AddValue(Sorts);
        hash.AddValue(StartCursor);
        hash.AddValue(PageSize);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
