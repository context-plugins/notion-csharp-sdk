using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

/// <summary>
/// Always "page" for page objects.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Object21>))]
public sealed record Object21 : StringEnum<Object21>
{
    private Object21(string value) : base(value)
    {
    }

    public static readonly Object21 Page = new("page");

    public static Object21 FromValue(string value) => FromValueCore(value);
}
