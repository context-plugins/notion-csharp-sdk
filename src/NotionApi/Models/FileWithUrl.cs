using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Models;
using NotionApi.Core.Validation;
using NotionApi.Core.Validation.Attributes;

namespace NotionApi.Models;

/// <summary>
/// Notion-hosted file details. Present when type is "file". These URLs expire after one hour.
/// </summary>
public record FileWithUrl
{
    /// <summary>
    /// The authenticated S3 URL for the file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public string? Url { get; init; }

    /// <summary>
    /// The expiration time of the URL.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expiry_time")]
    public DateTimeOffset? ExpiryTime { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
