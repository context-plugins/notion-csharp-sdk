using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// Always "block" for block objects.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Object1>))]
public sealed record Object1 : OpenStringEnum<Object1>
{
    private Object1(string value) : base(value)
    {
    }

    public static readonly Object1 Block = new("block");

    public TResult Match<TResult>(Func<TResult> onBlock, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Block => onBlock(),
            _ => otherwise(Value)
        };

    public void Match(Action onBlock, Action<string> otherwise)
    {
        if (this == Block) onBlock();
        else otherwise(Value);
    }
}
