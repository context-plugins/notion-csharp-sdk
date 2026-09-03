using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// The type of block. Determines which type-specific content field is present. Common types include paragraph, heading_1, heading_2, heading_3, bulleted_list_item, numbered_list_item, to_do, toggle, code, image, divider, table, and many more.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type1>))]
public sealed record Type1 : StringEnum<Type1>
{
    private Type1(string value) : base(value)
    {
    }

    public static readonly Type1 Paragraph = new("paragraph");

    public static readonly Type1 Heading1 = new("heading_1");

    public static readonly Type1 Heading2 = new("heading_2");

    public static readonly Type1 Heading3 = new("heading_3");

    public static readonly Type1 BulletedListItem = new("bulleted_list_item");

    public static readonly Type1 NumberedListItem = new("numbered_list_item");

    public static readonly Type1 ToDo = new("to_do");

    public static readonly Type1 Toggle = new("toggle");

    public static readonly Type1 ChildPage = new("child_page");

    public static readonly Type1 ChildDatabase = new("child_database");

    public static readonly Type1 Embed = new("embed");

    public static readonly Type1 Image = new("image");

    public static readonly Type1 Video = new("video");

    public static readonly Type1 File = new("file");

    public static readonly Type1 Pdf = new("pdf");

    public static readonly Type1 Bookmark = new("bookmark");

    public static readonly Type1 Callout = new("callout");

    public static readonly Type1 Quote = new("quote");

    public static readonly Type1 Equation = new("equation");

    public static readonly Type1 Divider = new("divider");

    public static readonly Type1 TableOfContents = new("table_of_contents");

    public static readonly Type1 ColumnList = new("column_list");

    public static readonly Type1 Column = new("column");

    public static readonly Type1 LinkPreview = new("link_preview");

    public static readonly Type1 SyncedBlock = new("synced_block");

    public static readonly Type1 Template = new("template");

    public static readonly Type1 LinkToPage = new("link_to_page");

    public static readonly Type1 Table = new("table");

    public static readonly Type1 TableRow = new("table_row");

    public static readonly Type1 Code = new("code");

    public static readonly Type1 Audio = new("audio");

    public static readonly Type1 Breadcrumb = new("breadcrumb");

    public static Type1 FromValue(string value) => FromValueCore(value);
}
