using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The current status of the initiated scan.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusStartCodeSecurityScanResponse>))]
public sealed class StatusStartCodeSecurityScanResponse : OpenStringEnum<StatusStartCodeSecurityScanResponse>
{
    private StatusStartCodeSecurityScanResponse(string value) : base(value)
    {
    }

    public static readonly StatusStartCodeSecurityScanResponse InProgress = new("IN_PROGRESS");

    public static readonly StatusStartCodeSecurityScanResponse Successful = new("SUCCESSFUL");

    public static readonly StatusStartCodeSecurityScanResponse Failed = new("FAILED");

    public static readonly StatusStartCodeSecurityScanResponse Skipped = new("SKIPPED");

    public TResult Match<TResult>(Func<TResult> onInProgress,
        Func<TResult> onSuccessful,
        Func<TResult> onFailed,
        Func<TResult> onSkipped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InProgress => onInProgress(),
            _ when this == Successful => onSuccessful(),
            _ when this == Failed => onFailed(),
            _ when this == Skipped => onSkipped(),
            _ => otherwise(Value)
        };

    public void Match(Action onInProgress,
        Action onSuccessful,
        Action onFailed,
        Action onSkipped,
        Action<string> otherwise)
    {
        if (this == InProgress) onInProgress();
        else if (this == Successful) onSuccessful();
        else if (this == Failed) onFailed();
        else if (this == Skipped) onSkipped();
        else otherwise(Value);
    }
}
