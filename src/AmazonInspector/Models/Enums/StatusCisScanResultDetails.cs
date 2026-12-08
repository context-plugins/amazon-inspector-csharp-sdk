using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The CIS scan result details' status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCisScanResultDetails>))]
public sealed class StatusCisScanResultDetails : OpenStringEnum<StatusCisScanResultDetails>
{
    private StatusCisScanResultDetails(string value) : base(value)
    {
    }

    public static readonly StatusCisScanResultDetails Passed = new("PASSED");

    public static readonly StatusCisScanResultDetails Failed = new("FAILED");

    public static readonly StatusCisScanResultDetails Skipped = new("SKIPPED");

    public TResult Match<TResult>(Func<TResult> onPassed,
        Func<TResult> onFailed,
        Func<TResult> onSkipped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Passed => onPassed(),
            _ when this == Failed => onFailed(),
            _ when this == Skipped => onSkipped(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassed, Action onFailed, Action onSkipped, Action<string> otherwise)
    {
        if (this == Passed) onPassed();
        else if (this == Failed) onFailed();
        else if (this == Skipped) onSkipped();
        else otherwise(Value);
    }
}
