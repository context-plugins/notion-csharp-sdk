using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// The type of this rich text object.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeRichText>))]
public sealed class TypeRichText : OpenStringEnum<TypeRichText>
{
    private TypeRichText(string value) : base(value)
    {
    }

    public static readonly TypeRichText Text = new("text");

    public static readonly TypeRichText Mention = new("mention");

    public static readonly TypeRichText Equation = new("equation");

    public TResult Match<TResult>(Func<TResult> onText,
        Func<TResult> onMention,
        Func<TResult> onEquation,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Text => onText(),
            _ when this == Mention => onMention(),
            _ when this == Equation => onEquation(),
            _ => otherwise(Value)
        };

    public void Match(Action onText, Action onMention, Action onEquation, Action<string> otherwise)
    {
        if (this == Text) onText();
        else if (this == Mention) onMention();
        else if (this == Equation) onEquation();
        else otherwise(Value);
    }
}
