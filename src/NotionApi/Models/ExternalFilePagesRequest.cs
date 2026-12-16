using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Models;
using NotionApi.Models.Enums;

namespace NotionApi.Models;

/// <summary>
/// Page cover image as an external URL.
/// </summary>
public record ExternalFilePagesRequest
{
    /// <summary>
    /// Always "external".
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeExternalFile Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("external")]
    public required ExternalExternalFile External
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
