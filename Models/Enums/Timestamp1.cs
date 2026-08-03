using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

/// <summary>
/// The timestamp to sort by.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Timestamp1>))]
public sealed record Timestamp1 : StringEnum<Timestamp1>
{
    private Timestamp1(string value) : base(value)
    {
    }

    public static readonly Timestamp1 LastEditedTime = new("last_edited_time");

    public static Timestamp1 FromValue(string value) => FromValueCore(value);
}
