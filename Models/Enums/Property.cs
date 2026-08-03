using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

/// <summary>
/// Must be "object".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Property>))]
public sealed record Property : StringEnum<Property>
{
    private Property(string value) : base(value)
    {
    }

    public static readonly Property Object = new("object");

    public static Property FromValue(string value) => FromValueCore(value);
}
