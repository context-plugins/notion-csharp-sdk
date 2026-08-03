using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

/// <summary>
/// The timestamp to sort by. Possible values are created_time or last_edited_time.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Timestamp>))]
public sealed record Timestamp : StringEnum<Timestamp>
{
    private Timestamp(string value) : base(value)
    {
    }

    public static readonly Timestamp CreatedTime = new("created_time");

    public static readonly Timestamp LastEditedTime = new("last_edited_time");

    public static Timestamp FromValue(string value) => FromValueCore(value);
}
