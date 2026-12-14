using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using NotionApi.Core.Extensions;
using NotionApi.Core.Models;
using NotionApi.Models.Enums;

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
    public required ObjectEnum Object
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The array of result objects for the current page.
    /// </summary>
    [JsonPropertyName("results")]
    public required IReadOnlyList<IReadOnlyDictionary<string, JsonElement>> Results
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionaries();
    }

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

    public virtual bool Equals(PaginatedList? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Object.ValueEquals(other.Object)
            && Results.ValueEquals(other.Results)
            && NextCursor.ValueEquals(other.NextCursor)
            && HasMore.ValueEquals(other.HasMore)
            && Type.ValueEquals(other.Type)
            && RequestId.ValueEquals(other.RequestId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Object);
        hash.AddValue(Results);
        hash.AddValue(NextCursor);
        hash.AddValue(HasMore);
        hash.AddValue(Type);
        hash.AddValue(RequestId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
