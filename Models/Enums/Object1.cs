using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

/// <summary>
/// Always "block" for block objects.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Object1>))]
public sealed record Object1 : StringEnum<Object1>
{
    private Object1(string value) : base(value)
    {
    }

    public static readonly Object1 Block = new("block");

    public static Object1 FromValue(string value) => FromValueCore(value);
}
