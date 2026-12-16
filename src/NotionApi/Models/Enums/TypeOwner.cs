using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<TypeOwner>))]
public sealed class TypeOwner : OpenStringEnum<TypeOwner>
{
    private TypeOwner(string value) : base(value)
    {
    }

    public static readonly TypeOwner Workspace = new("workspace");

    public static readonly TypeOwner User = new("user");

    public TResult Match<TResult>(Func<TResult> onWorkspace, Func<TResult> onUser, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Workspace => onWorkspace(),
            _ when this == User => onUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onWorkspace, Action onUser, Action<string> otherwise)
    {
        if (this == Workspace) onWorkspace();
        else if (this == User) onUser();
        else otherwise(Value);
    }
}
