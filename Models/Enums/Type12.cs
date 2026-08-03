using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type12>))]
public sealed record Type12 : StringEnum<Type12>
{
    private Type12(string value) : base(value)
    {
    }

    public static readonly Type12 Workspace = new("workspace");

    public static readonly Type12 User = new("user");

    public static Type12 FromValue(string value) => FromValueCore(value);
}
