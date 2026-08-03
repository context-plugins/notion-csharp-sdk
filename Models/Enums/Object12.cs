using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

/// <summary>
/// Always "database" for database objects.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Object12>))]
public sealed record Object12 : StringEnum<Object12>
{
    private Object12(string value) : base(value)
    {
    }

    public static readonly Object12 Database = new("database");

    public static Object12 FromValue(string value) => FromValueCore(value);
}
