using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

/// <summary>
/// The type of object to filter by.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Value>))]
public sealed record Value : StringEnum<Value>
{
    private Value(string value) : base(value)
    {
    }

    public static readonly Value Page = new("page");

    public static readonly Value Database = new("database");

    public static Value FromValue(string value) => FromValueCore(value);
}
