using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusGetCisScanReportResponse>))]
public sealed class StatusGetCisScanReportResponse : OpenStringEnum<StatusGetCisScanReportResponse>
{
    private StatusGetCisScanReportResponse(string value) : base(value)
    {
    }

    public static readonly StatusGetCisScanReportResponse Succeeded = new("SUCCEEDED");

    public static readonly StatusGetCisScanReportResponse Failed = new("FAILED");

    public static readonly StatusGetCisScanReportResponse InProgress = new("IN_PROGRESS");

    public TResult Match<TResult>(Func<TResult> onSucceeded,
        Func<TResult> onFailed,
        Func<TResult> onInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Succeeded => onSucceeded(),
            _ when this == Failed => onFailed(),
            _ when this == InProgress => onInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onSucceeded, Action onFailed, Action onInProgress, Action<string> otherwise)
    {
        if (this == Succeeded) onSucceeded();
        else if (this == Failed) onFailed();
        else if (this == InProgress) onInProgress();
        else otherwise(Value);
    }
}
