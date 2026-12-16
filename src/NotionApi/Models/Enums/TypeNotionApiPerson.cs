using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// The type of user. "person" for human workspace members, "bot" for API integrations.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeNotionApiPerson>))]
public sealed class TypeNotionApiPerson : OpenStringEnum<TypeNotionApiPerson>
{
    private TypeNotionApiPerson(string value) : base(value)
    {
    }

    public static readonly TypeNotionApiPerson Person = new("person");

    public static readonly TypeNotionApiPerson Bot = new("bot");

    public TResult Match<TResult>(Func<TResult> onPerson, Func<TResult> onBot, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Person => onPerson(),
            _ when this == Bot => onBot(),
            _ => otherwise(Value)
        };

    public void Match(Action onPerson, Action onBot, Action<string> otherwise)
    {
        if (this == Person) onPerson();
        else if (this == Bot) onBot();
        else otherwise(Value);
    }
}
