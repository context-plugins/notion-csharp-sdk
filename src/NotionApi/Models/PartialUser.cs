using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Models;
using NotionApi.Models.Enums;

namespace NotionApi.Models;

/// <summary>
/// A partial User object containing only the object type and ID. Used in created_by and last_edited_by fields.
/// </summary>
public record PartialUser
{
    /// <summary>
    /// Always "user".
    /// </summary>
    [JsonPropertyName("object")]
    public required ObjectPartialUser Object
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Unique identifier for the user.
    /// </summary>
    [JsonPropertyName("id")]
    public required Guid Id { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
