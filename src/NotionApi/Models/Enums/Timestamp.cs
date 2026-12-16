using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// The timestamp to sort by. Possible values are created_time or last_edited_time.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Timestamp>))]
public sealed class Timestamp : OpenStringEnum<Timestamp>
{
    private Timestamp(string value) : base(value)
    {
    }

    public static readonly Timestamp CreatedTime = new("created_time");

    public static readonly Timestamp LastEditedTime = new("last_edited_time");

    public TResult Match<TResult>(Func<TResult> onCreatedTime,
        Func<TResult> onLastEditedTime,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CreatedTime => onCreatedTime(),
            _ when this == LastEditedTime => onLastEditedTime(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreatedTime, Action onLastEditedTime, Action<string> otherwise)
    {
        if (this == CreatedTime) onCreatedTime();
        else if (this == LastEditedTime) onLastEditedTime();
        else otherwise(Value);
    }
}
