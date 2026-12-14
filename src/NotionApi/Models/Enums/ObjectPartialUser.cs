using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// Always "user".
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ObjectPartialUser>))]
public sealed class ObjectPartialUser : OpenStringEnum<ObjectPartialUser>
{
    private ObjectPartialUser(string value) : base(value)
    {
    }

    public static readonly ObjectPartialUser User = new("user");

    public TResult Match<TResult>(Func<TResult> onUser, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == User => onUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onUser, Action<string> otherwise)
    {
        if (this == User) onUser();
        else otherwise(Value);
    }
}
