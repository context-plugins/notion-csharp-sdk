using System;
using System.Text.Json.Serialization;
using NotionApi.Core.Enum;

namespace NotionApi.Models.Enums;

/// <summary>
/// The timestamp to sort by.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TimestampNotionApi>))]
public sealed class TimestampNotionApi : OpenStringEnum<TimestampNotionApi>
{
    private TimestampNotionApi(string value) : base(value)
    {
    }

    public static readonly TimestampNotionApi LastEditedTime = new("last_edited_time");

    public TResult Match<TResult>(Func<TResult> onLastEditedTime, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == LastEditedTime => onLastEditedTime(),
            _ => otherwise(Value)
        };

    public void Match(Action onLastEditedTime, Action<string> otherwise)
    {
        if (this == LastEditedTime) onLastEditedTime();
        else otherwise(Value);
    }
}
