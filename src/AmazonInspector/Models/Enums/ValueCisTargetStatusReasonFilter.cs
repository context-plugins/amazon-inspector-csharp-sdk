using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The value of the CIS target status reason filter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValueCisTargetStatusReasonFilter>))]
public sealed class ValueCisTargetStatusReasonFilter : OpenStringEnum<ValueCisTargetStatusReasonFilter>
{
    private ValueCisTargetStatusReasonFilter(string value) : base(value)
    {
    }

    public static readonly ValueCisTargetStatusReasonFilter ScanInProgress = new("SCAN_IN_PROGRESS");

    public static readonly ValueCisTargetStatusReasonFilter UnsupportedOs = new("UNSUPPORTED_OS");

    public static readonly ValueCisTargetStatusReasonFilter SsmUnmanaged = new("SSM_UNMANAGED");

    public TResult Match<TResult>(Func<TResult> onScanInProgress,
        Func<TResult> onUnsupportedOs,
        Func<TResult> onSsmUnmanaged,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ScanInProgress => onScanInProgress(),
            _ when this == UnsupportedOs => onUnsupportedOs(),
            _ when this == SsmUnmanaged => onSsmUnmanaged(),
            _ => otherwise(Value)
        };

    public void Match(Action onScanInProgress, Action onUnsupportedOs, Action onSsmUnmanaged, Action<string> otherwise)
    {
        if (this == ScanInProgress) onScanInProgress();
        else if (this == UnsupportedOs) onUnsupportedOs();
        else if (this == SsmUnmanaged) onSsmUnmanaged();
        else otherwise(Value);
    }
}
