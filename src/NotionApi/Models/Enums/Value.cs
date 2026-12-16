using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// The type of object to filter by.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Value>))]
public sealed class Value : OpenStringEnum<Value>
{
    private Value(string value) : base(value)
    {
    }

    public static readonly Value Page = new("page");

    public static readonly Value Database = new("database");

    public TResult Match<TResult>(Func<TResult> onPage, Func<TResult> onDatabase, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Page => onPage(),
            _ when this == Database => onDatabase(),
            _ => otherwise(Value)
        };

    public void Match(Action onPage, Action onDatabase, Action<string> otherwise)
    {
        if (this == Page) onPage();
        else if (this == Database) onDatabase();
        else otherwise(Value);
    }
}
