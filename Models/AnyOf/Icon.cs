using System;
using System.Text.Json;
using System.Text.Json.Serialization;
using Notion.Core.Extensions;
using Notion.Core.Models;

namespace Notion.Models.AnyOf;

/// <summary>
/// Database icon, either an emoji or file.
/// </summary>
[JsonConverter(typeof(IconConverter))]
public record Icon
{
    private readonly Optional<Emoji> _emojiValue;

    private readonly Optional<File> _fileValue;

    private Icon(Optional<Emoji> emojiValue, Optional<File> fileValue)
    {
        _emojiValue = emojiValue;
        _fileValue = fileValue;
    }

    public static Icon Emoji(Emoji value) => new(Optional<Emoji>.Some(value), default);

    public static Icon File(File value) => new(default, Optional<File>.Some(value));

    public bool TryGetEmoji(out Emoji value) => _emojiValue.TryGetValue(out value);

    public bool TryGetFile(out File value) => _fileValue.TryGetValue(out value);

    public static implicit operator Icon(Emoji value) => Emoji(value);

    public static implicit operator Icon(File value) => File(value);
}

file sealed class IconConverter : JsonConverter<Icon>
{
    public override Icon Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Emoji>(root, options, out var emojiValue))
        {
            return Icon.Emoji(emojiValue);
        }
        if (JsonSerializer.TryDeserialize<File>(root, options, out var fileValue))
        {
            return Icon.File(fileValue);
        }
        throw new JsonException($"JSON does not match Emoji or File schemas: {root.ToString()}");
    }

    public override void Write(Utf8JsonWriter writer, Icon value, JsonSerializerOptions options)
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
            throw new JsonException($"{nameof(Icon)} contains no valid value to serialize.");
        }
    }
}
