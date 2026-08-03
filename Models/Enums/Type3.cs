using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

/// <summary>
/// Always "emoji".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type3>))]
public sealed record Type3 : StringEnum<Type3>
{
    private Type3(string value) : base(value)
    {
    }

    public static readonly Type3 Emoji = new("emoji");

    public static Type3 FromValue(string value) => FromValueCore(value);
}
