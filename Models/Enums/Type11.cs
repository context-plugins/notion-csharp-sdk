using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Type11>))]
public sealed record Type11 : StringEnum<Type11>
{
    private Type11(string value) : base(value)
    {
    }

    public static readonly Type11 PageId = new("page_id");

    public static readonly Type11 BlockId = new("block_id");

    public static Type11 FromValue(string value) => FromValueCore(value);
}
