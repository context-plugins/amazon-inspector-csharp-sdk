using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The current status of the on-demand scan.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScanStatusInspector2OndemandApi>))]
public sealed class ScanStatusInspector2OndemandApi : OpenStringEnum<ScanStatusInspector2OndemandApi>
{
    private ScanStatusInspector2OndemandApi(string value) : base(value)
    {
    }

    public static readonly ScanStatusInspector2OndemandApi InProgress = new("IN_PROGRESS");

    public static readonly ScanStatusInspector2OndemandApi Successful = new("SUCCESSFUL");

    public static readonly ScanStatusInspector2OndemandApi Failed = new("FAILED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onSuccessful,
        Func<TResult> onFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Successful => onSuccessful(),
            _ when this == Failed => onFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress, Action onSuccessful, Action onFailed, Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Successful) onSuccessful();
        else if (this == Failed) onFailed();
        else otherwise(Value);
    }
}
