using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// Always "comment" for comment objects.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ObjectComment>))]
public sealed class ObjectComment : OpenStringEnum<ObjectComment>
{
    private ObjectComment(string value) : base(value)
    {
    }

    public static readonly ObjectComment Comment = new("comment");

    public TResult Match<TResult>(Func<TResult> onComment, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Comment => onComment(),
            _ => otherwise(Value)
        };

    public void Match(Action onComment, Action<string> otherwise)
    {
        if (this == Comment) onComment();
        else otherwise(Value);
    }
}
