using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// Always "user" for user objects.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ObjectUser>))]
public sealed class ObjectUser : OpenStringEnum<ObjectUser>
{
    private ObjectUser(string value) : base(value)
    {
    }

    public static readonly ObjectUser User = new("user");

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
