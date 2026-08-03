using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

/// <summary>
/// Always "list" for paginated responses.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ObjectModel>))]
public sealed record ObjectModel : StringEnum<ObjectModel>
{
    private ObjectModel(string value) : base(value)
    {
    }

    public static readonly ObjectModel List = new("list");

    public static ObjectModel FromValue(string value) => FromValueCore(value);
}
