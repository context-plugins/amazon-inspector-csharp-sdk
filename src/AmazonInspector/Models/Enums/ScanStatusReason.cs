using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The reason associated with the current on-demand scan status.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ScanStatusReason>))]
public sealed class ScanStatusReason : OpenStringEnum<ScanStatusReason>
{
    private ScanStatusReason(string value) : base(value)
    {
    }

    public static readonly ScanStatusReason AccessDenied = new("ACCESS_DENIED");

    public static readonly ScanStatusReason InternalError = new("INTERNAL_ERROR");

    public static readonly ScanStatusReason StorageLimitExceeded = new("STORAGE_LIMIT_EXCEEDED");

    public static readonly ScanStatusReason ExtractionCollectionTimeLimitExceeded = new(
        "EXTRACTION_COLLECTION_TIME_LIMIT_EXCEEDED");

    public static readonly ScanStatusReason UnsupportedOs = new("UNSUPPORTED_OS");

    public static readonly ScanStatusReason ResourceTerminated = new("RESOURCE_TERMINATED");

    public TResult Match<TResult>(Func<TResult> onAccessDenied,
        Func<TResult> onInternalError,
        Func<TResult> onStorageLimitExceeded,
        Func<TResult> onExtractionCollectionTimeLimitExceeded,
        Func<TResult> onUnsupportedOs,
        Func<TResult> onResourceTerminated,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AccessDenied => onAccessDenied(),
            _ when this == InternalError => onInternalError(),
            _ when this == StorageLimitExceeded => onStorageLimitExceeded(),
            _ when this == ExtractionCollectionTimeLimitExceeded => onExtractionCollectionTimeLimitExceeded(),
            _ when this == UnsupportedOs => onUnsupportedOs(),
            _ when this == ResourceTerminated => onResourceTerminated(),
            _ => otherwise(Value)
        };

    public void Match(Action onAccessDenied,
        Action onInternalError,
        Action onStorageLimitExceeded,
        Action onExtractionCollectionTimeLimitExceeded,
        Action onUnsupportedOs,
        Action onResourceTerminated,
        Action<string> otherwise)
    {
        if (this == AccessDenied) onAccessDenied();
        else if (this == InternalError) onInternalError();
        else if (this == StorageLimitExceeded) onStorageLimitExceeded();
        else if (this == ExtractionCollectionTimeLimitExceeded) onExtractionCollectionTimeLimitExceeded();
        else if (this == UnsupportedOs) onUnsupportedOs();
        else if (this == ResourceTerminated) onResourceTerminated();
        else otherwise(Value);
    }
}
