using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

/// <summary>
/// The type of parent.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeModel>))]
public sealed record TypeModel : StringEnum<TypeModel>
{
    private TypeModel(string value) : base(value)
    {
    }

    public static readonly TypeModel DatabaseId = new("database_id");

    public static readonly TypeModel PageId = new("page_id");

    public static readonly TypeModel BlockId = new("block_id");

    public static readonly TypeModel Workspace = new("workspace");

    public static TypeModel FromValue(string value) => FromValueCore(value);
}
