using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The status code indicating why the association or disassociation failed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusCode>))]
public sealed class StatusCode : OpenStringEnum<StatusCode>
{
    private StatusCode(string value) : base(value)
    {
    }

    public static readonly StatusCode InternalError = new("INTERNAL_ERROR");

    public static readonly StatusCode AccessDenied = new("ACCESS_DENIED");

    public static readonly StatusCode ScanConfigurationNotFound = new("SCAN_CONFIGURATION_NOT_FOUND");

    public static readonly StatusCode InvalidInput = new("INVALID_INPUT");

    public static readonly StatusCode ResourceNotFound = new("RESOURCE_NOT_FOUND");

    public static readonly StatusCode QuotaExceeded = new("QUOTA_EXCEEDED");

    public TResult Match<TResult>(Func<TResult> onInternalError,
        Func<TResult> onAccessDenied,
        Func<TResult> onScanConfigurationNotFound,
        Func<TResult> onInvalidInput,
        Func<TResult> onResourceNotFound,
        Func<TResult> onQuotaExceeded,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InternalError => onInternalError(),
            _ when this == AccessDenied => onAccessDenied(),
            _ when this == ScanConfigurationNotFound => onScanConfigurationNotFound(),
            _ when this == InvalidInput => onInvalidInput(),
            _ when this == ResourceNotFound => onResourceNotFound(),
            _ when this == QuotaExceeded => onQuotaExceeded(),
            _ => otherwise(Value)
        };

    public void Match(Action onInternalError,
        Action onAccessDenied,
        Action onScanConfigurationNotFound,
        Action onInvalidInput,
        Action onResourceNotFound,
        Action onQuotaExceeded,
        Action<string> otherwise)
    {
        if (this == InternalError) onInternalError();
        else if (this == AccessDenied) onAccessDenied();
        else if (this == ScanConfigurationNotFound) onScanConfigurationNotFound();
        else if (this == InvalidInput) onInvalidInput();
        else if (this == ResourceNotFound) onResourceNotFound();
        else if (this == QuotaExceeded) onQuotaExceeded();
        else otherwise(Value);
    }
}
