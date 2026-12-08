using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The filter value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValueCisScanStatusFilter>))]
public sealed class ValueCisScanStatusFilter : OpenStringEnum<ValueCisScanStatusFilter>
{
    private ValueCisScanStatusFilter(string value) : base(value)
    {
    }

    public static readonly ValueCisScanStatusFilter Failed = new("FAILED");

    public static readonly ValueCisScanStatusFilter Completed = new("COMPLETED");

    public static readonly ValueCisScanStatusFilter Cancelled = new("CANCELLED");

    public static readonly ValueCisScanStatusFilter InProgress = new("IN_PROGRESS");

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
