using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

/// <summary>
/// The sort direction.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Direction>))]
public sealed record Direction : StringEnum<Direction>
{
    private Direction(string value) : base(value)
    {
    }

    public static readonly Direction Ascending = new("ascending");

    public static readonly Direction Descending = new("descending");

    public static Direction FromValue(string value) => FromValueCore(value);
}
