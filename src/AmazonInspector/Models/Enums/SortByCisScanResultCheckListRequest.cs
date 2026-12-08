using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The sort by order.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SortByCisScanResultCheckListRequest>))]
public sealed class SortByCisScanResultCheckListRequest : OpenStringEnum<SortByCisScanResultCheckListRequest>
{
    private SortByCisScanResultCheckListRequest(string value) : base(value)
    {
    }

    public static readonly SortByCisScanResultCheckListRequest CheckId = new("CHECK_ID");

    public static readonly SortByCisScanResultCheckListRequest Title = new("TITLE");

    public static readonly SortByCisScanResultCheckListRequest Platform = new("PLATFORM");

    public static readonly SortByCisScanResultCheckListRequest FailedCounts = new("FAILED_COUNTS");

    public static readonly SortByCisScanResultCheckListRequest SecurityLevel = new("SECURITY_LEVEL");

    public TResult Match<TResult>(Func<TResult> onCheckId,
        Func<TResult> onTitle,
        Func<TResult> onPlatform,
        Func<TResult> onFailedCounts,
        Func<TResult> onSecurityLevel,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CheckId => onCheckId(),
            _ when this == Title => onTitle(),
            _ when this == Platform => onPlatform(),
            _ when this == FailedCounts => onFailedCounts(),
            _ when this == SecurityLevel => onSecurityLevel(),
            _ => otherwise(Value)
        };

    public void Match(Action onCheckId,
        Action onTitle,
        Action onPlatform,
        Action onFailedCounts,
        Action onSecurityLevel,
        Action<string> otherwise)
    {
        if (this == CheckId) onCheckId();
        else if (this == Title) onTitle();
        else if (this == Platform) onPlatform();
        else if (this == FailedCounts) onFailedCounts();
        else if (this == SecurityLevel) onSecurityLevel();
        else otherwise(Value);
    }
}
