using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// Always "icon".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeBuiltInIcon>))]
public sealed class TypeBuiltInIcon : OpenStringEnum<TypeBuiltInIcon>
{
    private TypeBuiltInIcon(string value) : base(value)
    {
    }

    public static readonly TypeBuiltInIcon Icon = new("icon");

    public TResult Match<TResult>(Func<TResult> onIcon, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Icon => onIcon(),
            _ => otherwise(Value)
        };

    public void Match(Action onIcon, Action<string> otherwise)
    {
        if (this == Icon) onIcon();
        else otherwise(Value);
    }
}
