using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

/// <summary>
/// The type of user. "person" for human workspace members, "bot" for API integrations.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type4>))]
public sealed record Type4 : StringEnum<Type4>
{
    private Type4(string value) : base(value)
    {
    }

    public static readonly Type4 Person = new("person");

    public static readonly Type4 Bot = new("bot");

    public static Type4 FromValue(string value) => FromValueCore(value);
}
