using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

/// <summary>
/// Always "comment" for comment objects.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Object11>))]
public sealed record Object11 : StringEnum<Object11>
{
    private Object11(string value) : base(value)
    {
    }

    public static readonly Object11 Comment = new("comment");

    public static Object11 FromValue(string value) => FromValueCore(value);
}
