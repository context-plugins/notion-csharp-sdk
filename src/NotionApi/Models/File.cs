using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using NotionApi.Core.Extensions;
using NotionApi.Core.Models;
using NotionApi.Models.Enums;

namespace NotionApi.Models;

/// <summary>
/// A File object represents a file in Notion. Files can be either hosted by Notion (type "file") or externally hosted (type "external").
/// </summary>
public record File
{
    /// <summary>
    /// The type of file hosting.
    /// </summary>
    [JsonPropertyName("type")]
    public required TypeFile Type
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Notion-hosted file details. Present when type is "file". These URLs expire after one hour.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("file")]
    public FileWithUrl? FileValue { get; init; }

    /// <summary>
    /// External file details. Present when type is "external".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("external")]
    public External? External { get; init; }

    /// <summary>
    /// The name of the file.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Caption for the file as rich text.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("caption")]
    public IReadOnlyList<RichTextNotionApi>? Caption { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(File? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Type.ValueEquals(other.Type)
            && FileValue.ValueEquals(other.FileValue)
            && External.ValueEquals(other.External)
            && Name.ValueEquals(other.Name)
            && Caption.ValueEquals(other.Caption)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Type);
        hash.AddValue(FileValue);
        hash.AddValue(External);
        hash.AddValue(Name);
        hash.AddValue(Caption);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
