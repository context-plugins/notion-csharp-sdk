using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

/// <summary>
/// Always "list" for paginated responses.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ObjectEnum>))]
public sealed record ObjectEnum : StringEnum<ObjectEnum>
{
    private ObjectEnum(string value) : base(value)
    {
    }

    public static readonly ObjectEnum List = new("list");

    public static ObjectEnum FromValue(string value) => FromValueCore(value);
}
