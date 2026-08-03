using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Notion.Core.Extensions;
using Notion.Core.Models;

namespace Notion.Models.AnyOf;

/// <summary>
/// Database icon.
/// </summary>
[JsonConverter(typeof(Icon1Converter))]
public record Icon1
{
    private readonly Optional<Emoji> _emojiValue;

    private readonly Optional<ExternalFile> _externalFileValue;

    private Icon1(Optional<Emoji> emojiValue, Optional<ExternalFile> externalFileValue)
    {
        _emojiValue = emojiValue;
        _externalFileValue = externalFileValue;
    }

    public static Icon1 Emoji(Emoji value) => new(Optional<Emoji>.Some(value), default);

    public static Icon1 ExternalFile(ExternalFile value) =>
        new(default, Optional<ExternalFile>.Some(value));

    public bool TryGetEmoji(out Emoji value) => _emojiValue.TryGetValue(out value);

    public bool TryGetExternalFile(out ExternalFile value) => _externalFileValue.TryGetValue(out value);

    public static implicit operator Icon1(Emoji value) => Emoji(value);

    public static implicit operator Icon1(ExternalFile value) => ExternalFile(value);
}

file sealed class Icon1Converter : JsonConverter<Icon1>
{
    public override Icon1 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Emoji>(root, options, out var emojiValue))
        {
            return Icon1.Emoji(emojiValue);
        }
        if (JsonSerializer.TryDeserialize<ExternalFile>(root, options, out var externalFileValue))
        {
            return Icon1.ExternalFile(externalFileValue);
        }
        throw new JsonException($"JSON does not match Emoji or ExternalFile schemas: {root.ToString()}");
    }

    public override void Write(Utf8JsonWriter writer, Icon1 value, JsonSerializerOptions options)
    {
        if (value.TryGetEmoji(out var emojiValue))
        {
            JsonSerializer.Serialize(writer, emojiValue, options);
        }
        else if (value.TryGetExternalFile(out var externalFileValue))
        {
            JsonSerializer.Serialize(writer, externalFileValue, options);
        }
        else
        {
            throw new JsonException($"{nameof(Icon1)} contains no valid value to serialize.");
        }
    }
}
