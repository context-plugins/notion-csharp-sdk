using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// Always "database" for database objects.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ObjectDatabase>))]
public sealed class ObjectDatabase : OpenStringEnum<ObjectDatabase>
{
    private ObjectDatabase(string value) : base(value)
    {
    }

    public static readonly ObjectDatabase Database = new("database");

    public TResult Match<TResult>(Func<TResult> onDatabase, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Database => onDatabase(),
            _ => otherwise(Value)
        };

    public void Match(Action onDatabase, Action<string> otherwise)
    {
        if (this == Database) onDatabase();
        else otherwise(Value);
    }
}
