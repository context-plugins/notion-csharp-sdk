using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// Always "error" for error responses.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Object3>))]
public sealed record Object3 : OpenStringEnum<Object3>
{
    private Object3(string value) : base(value)
    {
    }

    public static readonly Object3 Error = new("error");

    public TResult Match<TResult>(Func<TResult> onError, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onError, Action<string> otherwise)
    {
        if (this == Error) onError();
        else otherwise(Value);
    }
}
