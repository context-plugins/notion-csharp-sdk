using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using NotionApi.Core.Extensions;
using NotionApi.Core.Models;

namespace NotionApi.Models;

public record BlocksChildrenRequest
{
    /// <summary>
    /// Array of block objects to append as children. Maximum 100 blocks per request.
    /// </summary>
    [JsonPropertyName("children")]
    [MaxLength(100)]
    public required IReadOnlyList<Block> Children
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of an existing block to insert the new children after. If omitted, blocks are appended to the end.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("after")]
    public Guid? After { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(BlocksChildrenRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Children.ValueEquals(other.Children)
            && After.ValueEquals(other.After)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Children);
        hash.AddValue(After);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
