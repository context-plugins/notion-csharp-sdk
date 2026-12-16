using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// The type of parent.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeParentNotionApi>))]
public sealed class TypeParentNotionApi : OpenStringEnum<TypeParentNotionApi>
{
    private TypeParentNotionApi(string value) : base(value)
    {
    }

    public static readonly TypeParentNotionApi DatabaseId = new("database_id");

    public static readonly TypeParentNotionApi PageId = new("page_id");

    public static readonly TypeParentNotionApi BlockId = new("block_id");

    public static readonly TypeParentNotionApi Workspace = new("workspace");

    public TResult Match<TResult>(Func<TResult> onDatabaseId,
        Func<TResult> onPageId,
        Func<TResult> onBlockId,
        Func<TResult> onWorkspace,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == DatabaseId => onDatabaseId(),
            _ when this == PageId => onPageId(),
            _ when this == BlockId => onBlockId(),
            _ when this == Workspace => onWorkspace(),
            _ => otherwise(Value)
        };

    public void Match(Action onDatabaseId,
        Action onPageId,
        Action onBlockId,
        Action onWorkspace,
        Action<string> otherwise)
    {
        if (this == DatabaseId) onDatabaseId();
        else if (this == PageId) onPageId();
        else if (this == BlockId) onBlockId();
        else if (this == Workspace) onWorkspace();
        else otherwise(Value);
    }
}
