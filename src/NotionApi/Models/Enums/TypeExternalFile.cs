using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// Always "external".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeExternalFile>))]
public sealed class TypeExternalFile : OpenStringEnum<TypeExternalFile>
{
    private TypeExternalFile(string value) : base(value)
    {
    }

    public static readonly TypeExternalFile External = new("external");

    public TResult Match<TResult>(Func<TResult> onExternal, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == External => onExternal(),
            _ => otherwise(Value)
        };

    public void Match(Action onExternal, Action<string> otherwise)
    {
        if (this == External) onExternal();
        else otherwise(Value);
    }
}
