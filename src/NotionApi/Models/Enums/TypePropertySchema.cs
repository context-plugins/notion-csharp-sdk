using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// The type of property.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypePropertySchema>))]
public sealed class TypePropertySchema : OpenStringEnum<TypePropertySchema>
{
    private TypePropertySchema(string value) : base(value)
    {
    }

    public static readonly TypePropertySchema Title = new("title");

    public static readonly TypePropertySchema RichText = new("rich_text");

    public static readonly TypePropertySchema Number = new("number");

    public static readonly TypePropertySchema Select = new("select");

    public static readonly TypePropertySchema MultiSelect = new("multi_select");

    public static readonly TypePropertySchema Date = new("date");

    public static readonly TypePropertySchema People = new("people");

    public static readonly TypePropertySchema Files = new("files");

    public static readonly TypePropertySchema Checkbox = new("checkbox");

    public static readonly TypePropertySchema Url = new("url");

    public static readonly TypePropertySchema Email = new("email");

    public static readonly TypePropertySchema PhoneNumber = new("phone_number");

    public static readonly TypePropertySchema Formula = new("formula");

    public static readonly TypePropertySchema Relation = new("relation");

    public static readonly TypePropertySchema Rollup = new("rollup");

    public static readonly TypePropertySchema CreatedTime = new("created_time");

    public static readonly TypePropertySchema CreatedBy = new("created_by");

    public static readonly TypePropertySchema LastEditedTime = new("last_edited_time");

    public static readonly TypePropertySchema LastEditedBy = new("last_edited_by");

    public static readonly TypePropertySchema Status = new("status");

    public static readonly TypePropertySchema UniqueId = new("unique_id");

    public static readonly TypePropertySchema Verification = new("verification");

    public TResult Match<TResult>(Func<TResult> onTitle,
        Func<TResult> onRichText,
        Func<TResult> onNumber,
        Func<TResult> onSelect,
        Func<TResult> onMultiSelect,
        Func<TResult> onDate,
        Func<TResult> onPeople,
        Func<TResult> onFiles,
        Func<TResult> onCheckbox,
        Func<TResult> onUrl,
        Func<TResult> onEmail,
        Func<TResult> onPhoneNumber,
        Func<TResult> onFormula,
        Func<TResult> onRelation,
        Func<TResult> onRollup,
        Func<TResult> onCreatedTime,
        Func<TResult> onCreatedBy,
        Func<TResult> onLastEditedTime,
        Func<TResult> onLastEditedBy,
        Func<TResult> onStatus,
        Func<TResult> onUniqueId,
        Func<TResult> onVerification,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Title => onTitle(),
            _ when this == RichText => onRichText(),
            _ when this == Number => onNumber(),
            _ when this == Select => onSelect(),
            _ when this == MultiSelect => onMultiSelect(),
            _ when this == Date => onDate(),
            _ when this == People => onPeople(),
            _ when this == Files => onFiles(),
            _ when this == Checkbox => onCheckbox(),
            _ when this == Url => onUrl(),
            _ when this == Email => onEmail(),
            _ when this == PhoneNumber => onPhoneNumber(),
            _ when this == Formula => onFormula(),
            _ when this == Relation => onRelation(),
            _ when this == Rollup => onRollup(),
            _ when this == CreatedTime => onCreatedTime(),
            _ when this == CreatedBy => onCreatedBy(),
            _ when this == LastEditedTime => onLastEditedTime(),
            _ when this == LastEditedBy => onLastEditedBy(),
            _ when this == Status => onStatus(),
            _ when this == UniqueId => onUniqueId(),
            _ when this == Verification => onVerification(),
            _ => otherwise(Value)
        };

    public void Match(Action onTitle,
        Action onRichText,
        Action onNumber,
        Action onSelect,
        Action onMultiSelect,
        Action onDate,
        Action onPeople,
        Action onFiles,
        Action onCheckbox,
        Action onUrl,
        Action onEmail,
        Action onPhoneNumber,
        Action onFormula,
        Action onRelation,
        Action onRollup,
        Action onCreatedTime,
        Action onCreatedBy,
        Action onLastEditedTime,
        Action onLastEditedBy,
        Action onStatus,
        Action onUniqueId,
        Action onVerification,
        Action<string> otherwise)
    {
        if (this == Title) onTitle();
        else if (this == RichText) onRichText();
        else if (this == Number) onNumber();
        else if (this == Select) onSelect();
        else if (this == MultiSelect) onMultiSelect();
        else if (this == Date) onDate();
        else if (this == People) onPeople();
        else if (this == Files) onFiles();
        else if (this == Checkbox) onCheckbox();
        else if (this == Url) onUrl();
        else if (this == Email) onEmail();
        else if (this == PhoneNumber) onPhoneNumber();
        else if (this == Formula) onFormula();
        else if (this == Relation) onRelation();
        else if (this == Rollup) onRollup();
        else if (this == CreatedTime) onCreatedTime();
        else if (this == CreatedBy) onCreatedBy();
        else if (this == LastEditedTime) onLastEditedTime();
        else if (this == LastEditedBy) onLastEditedBy();
        else if (this == Status) onStatus();
        else if (this == UniqueId) onUniqueId();
        else if (this == Verification) onVerification();
        else otherwise(Value);
    }
}
