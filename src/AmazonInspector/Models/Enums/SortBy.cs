using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The sort by order.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SortBy>))]
public sealed class SortBy : OpenStringEnum<SortBy>
{
    private SortBy(string value) : base(value)
    {
    }

    public static readonly SortBy CheckId = new("CHECK_ID");

    public static readonly SortBy Status = new("STATUS");

    public TResult Match<TResult>(Func<TResult> onCheckId, Func<TResult> onStatus, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CheckId => onCheckId(),
            _ when this == Status => onStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onCheckId, Action onStatus, Action<string> otherwise)
    {
        if (this == CheckId) onCheckId();
        else if (this == Status) onStatus();
        else otherwise(Value);
    }
}
