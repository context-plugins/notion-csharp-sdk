using System;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using System.Text.Json.Serialization;
using NotionApi.Core.Extensions;
using NotionApi.Core.Models;

namespace NotionApi.Models.AnyOf;

/// <summary>
/// Page icon to set.
/// </summary>
[JsonConverter(typeof(IconPagesRequestOneOfConverter))]
public record IconPagesRequestOneOf
{
    private readonly Optional<Emoji> _emojiValue;

    private readonly Optional<ExternalFile> _externalFileValue;

    private readonly Optional<UnknownArm> _unknownValue;

    private IconPagesRequestOneOf(Optional<Emoji> emojiValue,
        Optional<ExternalFile> externalFileValue,
        Optional<UnknownArm> unknownValue)
    {
        _emojiValue = emojiValue;
        _externalFileValue = externalFileValue;
        _unknownValue = unknownValue;
    }

    public static IconPagesRequestOneOf Emoji(Emoji value) => new(Optional<Emoji>.Some(value), default, default);

    public static IconPagesRequestOneOf ExternalFile(ExternalFile value) =>
        new(default, Optional<ExternalFile>.Some(value), default);

    internal static IconPagesRequestOneOf Unknown(JsonElement value) =>
        new(default, default, Optional<UnknownArm>.Some(new UnknownArm(value)));

    public bool TryGetEmoji([NotNullWhen(true)] out Emoji? value) => _emojiValue.TryGetValue(out value);

    public bool TryGetExternalFile([NotNullWhen(true)] out ExternalFile? value) =>
        _externalFileValue.TryGetValue(out value);

    public bool TryGetUnknown(out JsonElement value) => _unknownValue.TryGetValue(out value);

    public static implicit operator IconPagesRequestOneOf(Emoji value) => Emoji(value);

    public static implicit operator IconPagesRequestOneOf(ExternalFile value) => ExternalFile(value);

    public TResult Match<TResult>(Func<Emoji, TResult> onEmoji,
        Func<ExternalFile, TResult> onExternalFile,
        Func<JsonElement, TResult> otherwise) =>
        this switch
        {
            _ when TryGetEmoji(out var emojiValue) => onEmoji(emojiValue),
            _ when TryGetExternalFile(out var externalFileValue) => onExternalFile(externalFileValue),
            _ when TryGetUnknown(out var unknownValue) => otherwise(unknownValue),
            _ => throw new InvalidOperationException($"{nameof(IconPagesRequestOneOf)} holds no value.")
        };

    public void Match(Action<Emoji> onEmoji, Action<ExternalFile> onExternalFile, Action<JsonElement> otherwise)
    {
        if (TryGetEmoji(out var emojiValue)) onEmoji(emojiValue);
        else if (TryGetExternalFile(out var externalFileValue)) onExternalFile(externalFileValue);
        else if (TryGetUnknown(out var unknownValue)) otherwise(unknownValue);
        else throw new InvalidOperationException($"{nameof(IconPagesRequestOneOf)} holds no value.");
    }

    public virtual bool Equals(IconPagesRequestOneOf? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return this switch
        {
            _ when TryGetEmoji(out var value) => other.TryGetEmoji(out var otherValue)
                && value.ValueEquals(otherValue),
            _ when TryGetExternalFile(out var value) => other.TryGetExternalFile(out var otherValue)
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
        else if (TryGetExternalFile(out var externalFileValue))
        {
            hash.Add(1);
            hash.AddValue(externalFileValue);
        }
        else if (TryGetUnknown(out var unknownValue))
        {
            hash.Add(2);
            hash.AddValue(unknownValue);
        }

        return hash.ToHashCode();
    }
}

file sealed class IconPagesRequestOneOfConverter : JsonConverter<IconPagesRequestOneOf>
{
    public override IconPagesRequestOneOf Read(ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        using var doc = JsonDocument.ParseValue(ref reader);
        var root = doc.RootElement;
        if (JsonSerializer.TryDeserialize<Emoji>(root, options, out var emojiValue))
        {
            return IconPagesRequestOneOf.Emoji(emojiValue);
        }
        if (JsonSerializer.TryDeserialize<ExternalFile>(root, options, out var externalFileValue))
        {
            return IconPagesRequestOneOf.ExternalFile(externalFileValue);
        }
        return IconPagesRequestOneOf.Unknown(root);
    }

    public override void Write(Utf8JsonWriter writer, IconPagesRequestOneOf value, JsonSerializerOptions options)
    {
        if (value.TryGetEmoji(out var emojiValue))
        {
            JsonSerializer.Serialize(writer, emojiValue, options);
        }
        else if (value.TryGetExternalFile(out var externalFileValue))
        {
            JsonSerializer.Serialize(writer, externalFileValue, options);
        }
        else if (value.TryGetUnknown(out var unknownValue))
        {
            unknownValue.WriteTo(writer);
        }
        else
        {
            throw new JsonException($"{nameof(IconPagesRequestOneOf)} contains no valid value to serialize.");
        }
    }
}
