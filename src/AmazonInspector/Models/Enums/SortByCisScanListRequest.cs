using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The CIS scans sort by order.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SortByCisScanListRequest>))]
public sealed class SortByCisScanListRequest : OpenStringEnum<SortByCisScanListRequest>
{
    private SortByCisScanListRequest(string value) : base(value)
    {
    }

    public static readonly SortByCisScanListRequest Status = new("STATUS");

    public static readonly SortByCisScanListRequest ScheduledBy = new("SCHEDULED_BY");

    public static readonly SortByCisScanListRequest ScanStartDate = new("SCAN_START_DATE");

    public static readonly SortByCisScanListRequest FailedChecks = new("FAILED_CHECKS");

    public TResult Match<TResult>(Func<TResult> onStatus,
        Func<TResult> onScheduledBy,
        Func<TResult> onScanStartDate,
        Func<TResult> onFailedChecks,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Status => onStatus(),
            _ when this == ScheduledBy => onScheduledBy(),
            _ when this == ScanStartDate => onScanStartDate(),
            _ when this == FailedChecks => onFailedChecks(),
            _ => otherwise(Value)
        };

    public void Match(Action onStatus,
        Action onScheduledBy,
        Action onScanStartDate,
        Action onFailedChecks,
        Action<string> otherwise)
    {
        if (this == Status) onStatus();
        else if (this == ScheduledBy) onScheduledBy();
        else if (this == ScanStartDate) onScanStartDate();
        else if (this == FailedChecks) onFailedChecks();
        else otherwise(Value);
    }
}
