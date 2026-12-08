using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The CIS scan configuration sort by order.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SortByCisScanConfigurationListRequest>))]
public sealed class SortByCisScanConfigurationListRequest : OpenStringEnum<SortByCisScanConfigurationListRequest>
{
    private SortByCisScanConfigurationListRequest(string value) : base(value)
    {
    }

    public static readonly SortByCisScanConfigurationListRequest ScanName = new("SCAN_NAME");

    public static readonly SortByCisScanConfigurationListRequest ScanConfigurationArn = new("SCAN_CONFIGURATION_ARN");

    public TResult Match<TResult>(Func<TResult> onScanName,
        Func<TResult> onScanConfigurationArn,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ScanName => onScanName(),
            _ when this == ScanConfigurationArn => onScanConfigurationArn(),
            _ => otherwise(Value)
        };

    public void Match(Action onScanName, Action onScanConfigurationArn, Action<string> otherwise)
    {
        if (this == ScanName) onScanName();
        else if (this == ScanConfigurationArn) onScanConfigurationArn();
        else otherwise(Value);
    }
}
