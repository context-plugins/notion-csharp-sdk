using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

/// <summary>
/// Always "error" for error responses.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Object3>))]
public sealed record Object3 : StringEnum<Object3>
{
    private Object3(string value) : base(value)
    {
    }

    public static readonly Object3 Error = new("error");

    public static Object3 FromValue(string value) => FromValueCore(value);
}
