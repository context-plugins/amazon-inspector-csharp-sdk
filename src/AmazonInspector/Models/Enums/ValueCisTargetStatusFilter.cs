using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The value of the CIS target status filter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValueCisTargetStatusFilter>))]
public sealed class ValueCisTargetStatusFilter : OpenStringEnum<ValueCisTargetStatusFilter>
{
    private ValueCisTargetStatusFilter(string value) : base(value)
    {
    }

    public static readonly ValueCisTargetStatusFilter TimedOut = new("TIMED_OUT");

    public static readonly ValueCisTargetStatusFilter Cancelled = new("CANCELLED");

    public static readonly ValueCisTargetStatusFilter Completed = new("COMPLETED");

    public TResult Match<TResult>(Func<TResult> onTimedOut,
        Func<TResult> onCancelled,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TimedOut => onTimedOut(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onTimedOut, Action onCancelled, Action onCompleted, Action<string> otherwise)
    {
        if (this == TimedOut) onTimedOut();
        else if (this == Cancelled) onCancelled();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
