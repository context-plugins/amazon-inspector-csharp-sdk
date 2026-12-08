using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The reason for the target resource.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TargetStatusReason>))]
public sealed class TargetStatusReason : OpenStringEnum<TargetStatusReason>
{
    private TargetStatusReason(string value) : base(value)
    {
    }

    public static readonly TargetStatusReason ScanInProgress = new("SCAN_IN_PROGRESS");

    public static readonly TargetStatusReason UnsupportedOs = new("UNSUPPORTED_OS");

    public static readonly TargetStatusReason SsmUnmanaged = new("SSM_UNMANAGED");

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
