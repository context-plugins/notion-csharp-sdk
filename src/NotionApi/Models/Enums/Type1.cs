using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// The type of block. Determines which type-specific content field is present. Common types include paragraph, heading_1, heading_2, heading_3, bulleted_list_item, numbered_list_item, to_do, toggle, code, image, divider, table, and many more.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Type1>))]
public sealed record Type1 : OpenStringEnum<Type1>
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

    public TResult Match<TResult>(Func<TResult> onParagraph,
        Func<TResult> onHeading1,
        Func<TResult> onHeading2,
        Func<TResult> onHeading3,
        Func<TResult> onBulletedListItem,
        Func<TResult> onNumberedListItem,
        Func<TResult> onToDo,
        Func<TResult> onToggle,
        Func<TResult> onChildPage,
        Func<TResult> onChildDatabase,
        Func<TResult> onEmbed,
        Func<TResult> onImage,
        Func<TResult> onVideo,
        Func<TResult> onFile,
        Func<TResult> onPdf,
        Func<TResult> onBookmark,
        Func<TResult> onCallout,
        Func<TResult> onQuote,
        Func<TResult> onEquation,
        Func<TResult> onDivider,
        Func<TResult> onTableOfContents,
        Func<TResult> onColumnList,
        Func<TResult> onColumn,
        Func<TResult> onLinkPreview,
        Func<TResult> onSyncedBlock,
        Func<TResult> onTemplate,
        Func<TResult> onLinkToPage,
        Func<TResult> onTable,
        Func<TResult> onTableRow,
        Func<TResult> onCode,
        Func<TResult> onAudio,
        Func<TResult> onBreadcrumb,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Paragraph => onParagraph(),
            _ when this == Heading1 => onHeading1(),
            _ when this == Heading2 => onHeading2(),
            _ when this == Heading3 => onHeading3(),
            _ when this == BulletedListItem => onBulletedListItem(),
            _ when this == NumberedListItem => onNumberedListItem(),
            _ when this == ToDo => onToDo(),
            _ when this == Toggle => onToggle(),
            _ when this == ChildPage => onChildPage(),
            _ when this == ChildDatabase => onChildDatabase(),
            _ when this == Embed => onEmbed(),
            _ when this == Image => onImage(),
            _ when this == Video => onVideo(),
            _ when this == File => onFile(),
            _ when this == Pdf => onPdf(),
            _ when this == Bookmark => onBookmark(),
            _ when this == Callout => onCallout(),
            _ when this == Quote => onQuote(),
            _ when this == Equation => onEquation(),
            _ when this == Divider => onDivider(),
            _ when this == TableOfContents => onTableOfContents(),
            _ when this == ColumnList => onColumnList(),
            _ when this == Column => onColumn(),
            _ when this == LinkPreview => onLinkPreview(),
            _ when this == SyncedBlock => onSyncedBlock(),
            _ when this == Template => onTemplate(),
            _ when this == LinkToPage => onLinkToPage(),
            _ when this == Table => onTable(),
            _ when this == TableRow => onTableRow(),
            _ when this == Code => onCode(),
            _ when this == Audio => onAudio(),
            _ when this == Breadcrumb => onBreadcrumb(),
            _ => otherwise(Value)
        };

    public void Match(Action onParagraph,
        Action onHeading1,
        Action onHeading2,
        Action onHeading3,
        Action onBulletedListItem,
        Action onNumberedListItem,
        Action onToDo,
        Action onToggle,
        Action onChildPage,
        Action onChildDatabase,
        Action onEmbed,
        Action onImage,
        Action onVideo,
        Action onFile,
        Action onPdf,
        Action onBookmark,
        Action onCallout,
        Action onQuote,
        Action onEquation,
        Action onDivider,
        Action onTableOfContents,
        Action onColumnList,
        Action onColumn,
        Action onLinkPreview,
        Action onSyncedBlock,
        Action onTemplate,
        Action onLinkToPage,
        Action onTable,
        Action onTableRow,
        Action onCode,
        Action onAudio,
        Action onBreadcrumb,
        Action<string> otherwise)
    {
        if (this == Paragraph) onParagraph();
        else if (this == Heading1) onHeading1();
        else if (this == Heading2) onHeading2();
        else if (this == Heading3) onHeading3();
        else if (this == BulletedListItem) onBulletedListItem();
        else if (this == NumberedListItem) onNumberedListItem();
        else if (this == ToDo) onToDo();
        else if (this == Toggle) onToggle();
        else if (this == ChildPage) onChildPage();
        else if (this == ChildDatabase) onChildDatabase();
        else if (this == Embed) onEmbed();
        else if (this == Image) onImage();
        else if (this == Video) onVideo();
        else if (this == File) onFile();
        else if (this == Pdf) onPdf();
        else if (this == Bookmark) onBookmark();
        else if (this == Callout) onCallout();
        else if (this == Quote) onQuote();
        else if (this == Equation) onEquation();
        else if (this == Divider) onDivider();
        else if (this == TableOfContents) onTableOfContents();
        else if (this == ColumnList) onColumnList();
        else if (this == Column) onColumn();
        else if (this == LinkPreview) onLinkPreview();
        else if (this == SyncedBlock) onSyncedBlock();
        else if (this == Template) onTemplate();
        else if (this == LinkToPage) onLinkToPage();
        else if (this == Table) onTable();
        else if (this == TableRow) onTableRow();
        else if (this == Code) onCode();
        else if (this == Audio) onAudio();
        else if (this == Breadcrumb) onBreadcrumb();
        else otherwise(Value);
    }
}
