using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// Specifies the status of the request to generate an assessment report.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusInspector2OperationsApi>))]
public sealed class StatusInspector2OperationsApi : OpenStringEnum<StatusInspector2OperationsApi>
{
    private StatusInspector2OperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusInspector2OperationsApi WorkInProgress = new("WORK_IN_PROGRESS");

    public static readonly StatusInspector2OperationsApi Failed = new("FAILED");

    public static readonly StatusInspector2OperationsApi Completed = new("COMPLETED");

    public TResult Match<TResult>(Func<TResult> onWorkInProgress,
        Func<TResult> onFailed,
        Func<TResult> onCompleted,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == WorkInProgress => onWorkInProgress(),
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ => otherwise(Value)
        };

    public void Match(Action onWorkInProgress, Action onFailed, Action onCompleted, Action<string> otherwise)
    {
        if (this == WorkInProgress) onWorkInProgress();
        else if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else otherwise(Value);
    }
}
