using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// Always "emoji".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeNotionApiEmoji>))]
public sealed class TypeNotionApiEmoji : OpenStringEnum<TypeNotionApiEmoji>
{
    private TypeNotionApiEmoji(string value) : base(value)
    {
    }

    public static readonly TypeNotionApiEmoji Emoji = new("emoji");

    public TResult Match<TResult>(Func<TResult> onEmoji, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Emoji => onEmoji(),
            _ => otherwise(Value)
        };

    public void Match(Action onEmoji, Action<string> otherwise)
    {
        if (this == Emoji) onEmoji();
        else otherwise(Value);
    }
}
