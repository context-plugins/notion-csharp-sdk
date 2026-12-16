using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Models;
using NotionApi.Core.Validation;
using NotionApi.Core.Validation.Attributes;

namespace NotionApi.Models;

public record ExternalExternalFile
{
    /// <summary>
    /// The URL of the external file.
    /// </summary>
    [JsonPropertyName("url")]
    [Format(FormatKind.Uri)]
    public required string Url
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
