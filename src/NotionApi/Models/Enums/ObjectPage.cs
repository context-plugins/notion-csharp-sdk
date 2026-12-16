using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// Always "page" for page objects.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ObjectPage>))]
public sealed class ObjectPage : OpenStringEnum<ObjectPage>
{
    private ObjectPage(string value) : base(value)
    {
    }

    public static readonly ObjectPage Page = new("page");

    public TResult Match<TResult>(Func<TResult> onPage, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Page => onPage(),
            _ => otherwise(Value)
        };

    public void Match(Action onPage, Action<string> otherwise)
    {
        if (this == Page) onPage();
        else otherwise(Value);
    }
}
