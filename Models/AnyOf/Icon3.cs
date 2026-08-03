using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Notion.Core.Extensions;
using Notion.Core.Models;

namespace Notion.Models.AnyOf;

/// <summary>
/// Page icon, either an emoji or file.
/// </summary>
[JsonConverter(typeof(Icon3Converter))]
public record Icon3
{
    private readonly Optional<Emoji> _emojiValue;

    private readonly Optional<File> _fileValue;

    private Icon3(Optional<Emoji> emojiValue, Optional<File> fileValue)
    {
        _emojiValue = emojiValue;
        _fileValue = fileValue;
    }

    public static Icon3 Emoji(Emoji value) => new(Optional<Emoji>.Some(value), default);

    public static Icon3 File(File value) => new(default, Optional<File>.Some(value));

    public bool TryGetEmoji(out Emoji value) => _emojiValue.TryGetValue(out value);

    public bool TryGetFile(out File value) => _fileValue.TryGetValue(out value);

    public static implicit operator Icon3(Emoji value) => Emoji(value);

    public static implicit operator Icon3(File value) => File(value);
}

file sealed class Icon3Converter : JsonConverter<Icon3>
{
    public override Icon3 Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Emoji>(root, options, out var emojiValue))
        {
            return Icon3.Emoji(emojiValue);
        }
        if (JsonSerializer.TryDeserialize<File>(root, options, out var fileValue))
        {
            return Icon3.File(fileValue);
        }
        throw new JsonException($"JSON does not match Emoji or File schemas: {root.ToString()}");
    }

    public override void Write(Utf8JsonWriter writer, Icon3 value, JsonSerializerOptions options)
    {
        if (value.TryGetEmoji(out var emojiValue))
        {
            JsonSerializer.Serialize(writer, emojiValue, options);
        }
        else if (value.TryGetFile(out var fileValue))
        {
            JsonSerializer.Serialize(writer, fileValue, options);
        }
        else
        {
            throw new JsonException($"{nameof(Icon3)} contains no valid value to serialize.");
        }
    }
}
