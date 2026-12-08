using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The CIS scan's status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Failed = new("FAILED");

    public static readonly Status Completed = new("COMPLETED");

    public static readonly Status Cancelled = new("CANCELLED");

    public static readonly Status InProgress = new("IN_PROGRESS");

    public TResult Match<TResult>(Func<TResult> onFailed,
        Func<TResult> onCompleted,
        Func<TResult> onCancelled,
        Func<TResult> onInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ when this == Cancelled => onCancelled(),
            _ when this == InProgress => onInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed,
        Action onCompleted,
        Action onCancelled,
        Action onInProgress,
        Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else if (this == Cancelled) onCancelled();
        else if (this == InProgress) onInProgress();
        else otherwise(Value);
    }
}
