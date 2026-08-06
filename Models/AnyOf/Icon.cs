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

    private readonly Optional<FileModel> _fileModelValue;

    private Icon(Optional<Emoji> emojiValue, Optional<FileModel> fileModelValue)
    {
        _emojiValue = emojiValue;
        _fileModelValue = fileModelValue;
    }

    public static Icon Emoji(Emoji value) => new(Optional<Emoji>.Some(value), default);

    public static Icon FileModel(FileModel value) => new(default, Optional<FileModel>.Some(value));

    public bool TryGetEmoji(out Emoji value) => _emojiValue.TryGetValue(out value);

    public bool TryGetFileModel(out FileModel value) => _fileModelValue.TryGetValue(out value);

    public static implicit operator Icon(Emoji value) => Emoji(value);

    public static implicit operator Icon(FileModel value) => FileModel(value);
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
        if (JsonSerializer.TryDeserialize<FileModel>(root, options, out var fileModelValue))
        {
            return Icon.FileModel(fileModelValue);
        }
        throw new JsonException($"JSON does not match Emoji or FileModel schemas: {root.ToString()}");
    }

    public override void Write(Utf8JsonWriter writer, Icon value, JsonSerializerOptions options)
    {
        if (value.TryGetEmoji(out var emojiValue))
        {
            JsonSerializer.Serialize(writer, emojiValue, options);
        }
        else if (value.TryGetFileModel(out var fileModelValue))
        {
            JsonSerializer.Serialize(writer, fileModelValue, options);
        }
        else
        {
            throw new JsonException($"{nameof(Icon)} contains no valid value to serialize.");
        }
    }
}
