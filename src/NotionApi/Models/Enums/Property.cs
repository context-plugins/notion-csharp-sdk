using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// Must be "object".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Property>))]
public sealed class Property : OpenStringEnum<Property>
{
    private Property(string value) : base(value)
    {
    }

    public static readonly Property Object = new("object");

    public TResult Match<TResult>(Func<TResult> onObject, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Object => onObject(),
            _ => otherwise(Value)
        };

    public void Match(Action onObject, Action<string> otherwise)
    {
        if (this == Object) onObject();
        else otherwise(Value);
    }
}
