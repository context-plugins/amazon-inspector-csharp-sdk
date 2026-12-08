using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record CisScanReportGetRequest
{
    /// <summary>
    /// The scan ARN.
    /// </summary>
    [JsonPropertyName("scanArn")]
    public required string ScanArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The target accounts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetAccounts")]
    public IReadOnlyList<string>? TargetAccounts { get; init; }

    /// <summary>
    /// The format of the report. Valid values are PDF and CSV. If no value is specified, the report format defaults to PDF.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reportFormat")]
    public ReportFormat? ReportFormat { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CisScanReportGetRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScanArn.ValueEquals(other.ScanArn)
            && TargetAccounts.ValueEquals(other.TargetAccounts)
            && ReportFormat.ValueEquals(other.ReportFormat)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScanArn);
        hash.AddValue(TargetAccounts);
        hash.AddValue(ReportFormat);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
