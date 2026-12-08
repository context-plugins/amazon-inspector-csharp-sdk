using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The status of the target resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetStatus>))]
public sealed class TargetStatus : OpenStringEnum<TargetStatus>
{
    private TargetStatus(string value) : base(value)
    {
    }

    public static readonly TargetStatus TimedOut = new("TIMED_OUT");

    public static readonly TargetStatus Cancelled = new("CANCELLED");

    public static readonly TargetStatus Completed = new("COMPLETED");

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
