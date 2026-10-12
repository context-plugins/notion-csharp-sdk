using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// Always "user".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Object2>))]
public sealed record Object2 : OpenStringEnum<Object2>
{
    private Object2(string value) : base(value)
    {
    }

    public static readonly Object2 User = new("user");

    public TResult Match<TResult>(Func<TResult> onUser, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action<string> otherwise)
    {
        if (this == User) onUser();
        else otherwise(Value);
    }
}
