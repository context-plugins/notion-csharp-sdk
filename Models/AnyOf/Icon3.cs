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

    private readonly Optional<FileModel> _fileModelValue;

    private Icon3(Optional<Emoji> emojiValue, Optional<FileModel> fileModelValue)
    {
        _emojiValue = emojiValue;
        _fileModelValue = fileModelValue;
    }

    public static Icon3 Emoji(Emoji value) => new(Optional<Emoji>.Some(value), default);

    public static Icon3 FileModel(FileModel value) => new(default, Optional<FileModel>.Some(value));

    public bool TryGetEmoji(out Emoji value) => _emojiValue.TryGetValue(out value);

    public bool TryGetFileModel(out FileModel value) => _fileModelValue.TryGetValue(out value);

    public static implicit operator Icon3(Emoji value) => Emoji(value);

    public static implicit operator Icon3(FileModel value) => FileModel(value);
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
        if (JsonSerializer.TryDeserialize<FileModel>(root, options, out var fileModelValue))
        {
            return Icon3.FileModel(fileModelValue);
        }
        throw new JsonException($"JSON does not match Emoji or FileModel schemas: {root.ToString()}");
    }

    public override void Write(Utf8JsonWriter writer, Icon3 value, JsonSerializerOptions options)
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
            throw new JsonException($"{nameof(Icon3)} contains no valid value to serialize.");
        }
    }
}
