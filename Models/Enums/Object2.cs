using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

/// <summary>
/// Always "user"., Always "user" for user objects.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Object2>))]
public sealed record Object2 : StringEnum<Object2>
{
    private Object2(string value) : base(value)
    {
    }

    public static readonly Object2 User = new("user");

    public static Object2 FromValue(string value) => FromValueCore(value);
}
