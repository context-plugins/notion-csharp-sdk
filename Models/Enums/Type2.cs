using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

/// <summary>
/// The type of this rich text object.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type2>))]
public sealed record Type2 : StringEnum<Type2>
{
    private Type2(string value) : base(value)
    {
    }

    public static readonly Type2 Text = new("text");

    public static readonly Type2 Mention = new("mention");

    public static readonly Type2 Equation = new("equation");

    public static Type2 FromValue(string value) => FromValueCore(value);
}
