using System.Text.Json.Serialization;
using Notion.Core.Enum;

namespace Notion.Models.Enums;

/// <summary>
/// The type of property.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type31>))]
public sealed record Type31 : StringEnum<Type31>
{
    private Type31(string value) : base(value)
    {
    }

    public static readonly Type31 Title = new("title");

    public static readonly Type31 RichText = new("rich_text");

    public static readonly Type31 Number = new("number");

    public static readonly Type31 Select = new("select");

    public static readonly Type31 MultiSelect = new("multi_select");

    public static readonly Type31 Date = new("date");

    public static readonly Type31 People = new("people");

    public static readonly Type31 Files = new("files");

    public static readonly Type31 Checkbox = new("checkbox");

    public static readonly Type31 Url = new("url");

    public static readonly Type31 Email = new("email");

    public static readonly Type31 PhoneNumber = new("phone_number");

    public static readonly Type31 Formula = new("formula");

    public static readonly Type31 Relation = new("relation");

    public static readonly Type31 Rollup = new("rollup");

    public static readonly Type31 CreatedTime = new("created_time");

    public static readonly Type31 CreatedBy = new("created_by");

    public static readonly Type31 LastEditedTime = new("last_edited_time");

    public static readonly Type31 LastEditedBy = new("last_edited_by");

    public static readonly Type31 Status = new("status");

    public static readonly Type31 UniqueId = new("unique_id");

    public static readonly Type31 Verification = new("verification");

    public static Type31 FromValue(string value) => FromValueCore(value);
}
