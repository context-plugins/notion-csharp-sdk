using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// The type of parent.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed record TypeEnum : StringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum DatabaseId = new("database_id");

    public static readonly TypeEnum PageId = new("page_id");

    public static readonly TypeEnum BlockId = new("block_id");

    public static readonly TypeEnum Workspace = new("workspace");

    public static TypeEnum FromValue(string value) => FromValueCore(value);
}
