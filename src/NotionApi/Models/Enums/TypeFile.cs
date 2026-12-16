using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// The type of file hosting.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeFile>))]
public sealed class TypeFile : OpenStringEnum<TypeFile>
{
    private TypeFile(string value) : base(value)
    {
    }

    public static readonly TypeFile File = new("file");

    public static readonly TypeFile External = new("external");

    public TResult Match<TResult>(Func<TResult> onFile, Func<TResult> onExternal, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == File => onFile(),
            _ when this == External => onExternal(),
            _ => otherwise(Value)
        };

    public void Match(Action onFile, Action onExternal, Action<string> otherwise)
    {
        if (this == File) onFile();
        else if (this == External) onExternal();
        else otherwise(Value);
    }
}
