using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeParent>))]
public sealed class TypeParent : OpenStringEnum<TypeParent>
{
    private TypeParent(string value) : base(value)
    {
    }

    public static readonly TypeParent PageId = new("page_id");

    public static readonly TypeParent BlockId = new("block_id");

    public TResult Match<TResult>(Func<TResult> onPageId, Func<TResult> onBlockId, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PageId => onPageId(),
            _ when this == BlockId => onBlockId(),
            _ => otherwise(Value)
        };

    public void Match(Action onPageId, Action onBlockId, Action<string> otherwise)
    {
        if (this == PageId) onPageId();
        else if (this == BlockId) onBlockId();
        else otherwise(Value);
    }
}
