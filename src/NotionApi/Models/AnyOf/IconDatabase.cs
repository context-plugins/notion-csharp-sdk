using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using NotionApi.Core.Extensions;
using NotionApi.Core.Models;

namespace NotionApi.Models.AnyOf;

/// <summary>
/// Database icon: an emoji, a built-in Notion icon, or a file. Null when no icon is set.
/// </summary>
[JsonConverter(typeof(IconDatabaseConverter))]
public record IconDatabase
{
    private readonly Optional<Emoji> _emojiValue;

    private readonly Optional<BuiltInIcon> _builtInIconValue;

    private readonly Optional<File> _fileValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private IconDatabase(Optional<Emoji> emojiValue,
        Optional<BuiltInIcon> builtInIconValue,
        Optional<File> fileValue,
        Optional<UnknownArm> unknownValue)
    {
        _emojiValue = emojiValue;
        _builtInIconValue = builtInIconValue;
        _fileValue = fileValue;
        _unknownValue = unknownValue;
    }

    public static IconDatabase Emoji(Emoji value) => new(Optional<Emoji>.Some(value), default, default, default);

    public static IconDatabase BuiltInIcon(BuiltInIcon value) =>
        new(default, Optional<BuiltInIcon>.Some(value), default, default);

    public static IconDatabase File(File value) => new(default, default, Optional<File>.Some(value), default);

    internal static IconDatabase Unknown(JsonElement value) =>
        new(default, default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetEmoji([NotNullWhen(true)] out Emoji? value) => _emojiValue.TryGetValue(out value);

    public bool TryGetBuiltInIcon([NotNullWhen(true)] out BuiltInIcon? value) =>
        _builtInIconValue.TryGetValue(out value);

    public bool TryGetFile([NotNullWhen(true)] out File? value) => _fileValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator IconDatabase(Emoji value) => Emoji(value);

    public static implicit operator IconDatabase(BuiltInIcon value) => BuiltInIcon(value);

    public static implicit operator IconDatabase(File value) => File(value);

    public TResult Match<TResult>(Func<Emoji, TResult> onEmoji,
        Func<BuiltInIcon, TResult> onBuiltInIcon,
        Func<File, TResult> onFile,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetEmoji(out var emojiValue) => onEmoji(emojiValue),
            _ when TryGetBuiltInIcon(out var builtInIconValue) => onBuiltInIcon(builtInIconValue),
            _ when TryGetFile(out var fileValue) => onFile(fileValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(IconDatabase)} holds no value.")
        };

    public void Match(Action<Emoji> onEmoji,
        Action<BuiltInIcon> onBuiltInIcon,
        Action<File> onFile,
        Action<JsonElement> otherwise)
    {
        if (TryGetEmoji(out var emojiValue)) onEmoji(emojiValue);
        else if (TryGetBuiltInIcon(out var builtInIconValue)) onBuiltInIcon(builtInIconValue);
        else if (TryGetFile(out var fileValue)) onFile(fileValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(IconDatabase)} holds no value.");
    }

    public virtual bool Equals(IconDatabase? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetEmoji(out var value) => other.TryGetEmoji(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetBuiltInIcon(out var value) => other.TryGetBuiltInIcon(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetFile(out var value) => other.TryGetFile(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetUnknown(out var value) => other.TryGetUnknown(out var otherValue)
                && value.ValueEquals(otherValue),
            _ => false
        };
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);

        if (TryGetEmoji(out var emojiValue))
        {
            hash.Add(0);
            hash.AddValue(emojiValue);
        }
        else if (TryGetBuiltInIcon(out var builtInIconValue))
        {
            hash.Add(1);
            hash.AddValue(builtInIconValue);
        }
        else if (TryGetFile(out var fileValue))
        {
            hash.Add(2);
            hash.AddValue(fileValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(3);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class IconDatabaseConverter : JsonConverter<IconDatabase>
{
    public override IconDatabase Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Emoji>(root, options, out var emojiValue))
        {
            return IconDatabase.Emoji(emojiValue);
        }
        if (JsonSerializer.TryDeserialize<BuiltInIcon>(root, options, out var builtInIconValue))
        {
            return IconDatabase.BuiltInIcon(builtInIconValue);
        }
        if (JsonSerializer.TryDeserialize<File>(root, options, out var fileValue))
        {
            return IconDatabase.File(fileValue);
        }
        return IconDatabase.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, IconDatabase value, JsonSerializerOptions options)
    {
        if (value.TryGetEmoji(out var emojiValue))
        {
            JsonSerializer.Serialize(writer, emojiValue, options);
        }
        else if (value.TryGetBuiltInIcon(out var builtInIconValue))
        {
            JsonSerializer.Serialize(writer, builtInIconValue, options);
        }
        else if (value.TryGetFile(out var fileValue))
        {
            JsonSerializer.Serialize(writer, fileValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(IconDatabase)} contains no valid value to serialize.");
        }
    }
}
