using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The sort by order.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SortByCisScanResultResourceListRequest>))]
public sealed class SortByCisScanResultResourceListRequest : OpenStringEnum<SortByCisScanResultResourceListRequest>
{
    private SortByCisScanResultResourceListRequest(string value) : base(value)
    {
    }

    public static readonly SortByCisScanResultResourceListRequest ResourceId = new("RESOURCE_ID");

    public static readonly SortByCisScanResultResourceListRequest FailedCounts = new("FAILED_COUNTS");

    public static readonly SortByCisScanResultResourceListRequest AccountId = new("ACCOUNT_ID");

    public static readonly SortByCisScanResultResourceListRequest Platform = new("PLATFORM");

    public static readonly SortByCisScanResultResourceListRequest TargetStatus = new("TARGET_STATUS");

    public static readonly SortByCisScanResultResourceListRequest TargetStatusReason = new("TARGET_STATUS_REASON");

    public TResult Match<TResult>(Func<TResult> onResourceId,
        Func<TResult> onFailedCounts,
        Func<TResult> onAccountId,
        Func<TResult> onPlatform,
        Func<TResult> onTargetStatus,
        Func<TResult> onTargetStatusReason,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ResourceId => onResourceId(),
            _ when this == FailedCounts => onFailedCounts(),
            _ when this == AccountId => onAccountId(),
            _ when this == Platform => onPlatform(),
            _ when this == TargetStatus => onTargetStatus(),
            _ when this == TargetStatusReason => onTargetStatusReason(),
            _ => otherwise(Value)
        };

    public void Match(Action onResourceId,
        Action onFailedCounts,
        Action onAccountId,
        Action onPlatform,
        Action onTargetStatus,
        Action onTargetStatusReason,
        Action<string> otherwise)
    {
        if (this == ResourceId) onResourceId();
        else if (this == FailedCounts) onFailedCounts();
        else if (this == AccountId) onAccountId();
        else if (this == Platform) onPlatform();
        else if (this == TargetStatus) onTargetStatus();
        else if (this == TargetStatusReason) onTargetStatusReason();
        else otherwise(Value);
    }
}
