using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ListCisScansFilterCriteria
{
    /// <summary>
    /// The list of scan name filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scanNameFilters")]
    public IReadOnlyList<CisStringFilter>? ScanNameFilters { get; init; }

    /// <summary>
    /// The list of target resource tag filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetResourceTagFilters")]
    public IReadOnlyList<TagFilter>? TargetResourceTagFilters { get; init; }

    /// <summary>
    /// The list of target resource ID filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetResourceIdFilters")]
    public IReadOnlyList<CisStringFilter>? TargetResourceIdFilters { get; init; }

    /// <summary>
    /// The list of scan status filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scanStatusFilters")]
    public IReadOnlyList<CisScanStatusFilter>? ScanStatusFilters { get; init; }

    /// <summary>
    /// The list of scan at filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scanAtFilters")]
    public IReadOnlyList<CisDateFilter>? ScanAtFilters { get; init; }

    /// <summary>
    /// The list of scan configuration ARN filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scanConfigurationArnFilters")]
    public IReadOnlyList<CisStringFilter>? ScanConfigurationArnFilters { get; init; }

    /// <summary>
    /// The list of scan ARN filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scanArnFilters")]
    public IReadOnlyList<CisStringFilter>? ScanArnFilters { get; init; }

    /// <summary>
    /// The list of scheduled by filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scheduledByFilters")]
    public IReadOnlyList<CisStringFilter>? ScheduledByFilters { get; init; }

    /// <summary>
    /// The list of failed checks filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedChecksFilters")]
    public IReadOnlyList<CisNumberFilter>? FailedChecksFilters { get; init; }

    /// <summary>
    /// The list of target account ID filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetAccountIdFilters")]
    public IReadOnlyList<CisStringFilter>? TargetAccountIdFilters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListCisScansFilterCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScanNameFilters.ValueEquals(other.ScanNameFilters)
            && TargetResourceTagFilters.ValueEquals(other.TargetResourceTagFilters)
            && TargetResourceIdFilters.ValueEquals(other.TargetResourceIdFilters)
            && ScanStatusFilters.ValueEquals(other.ScanStatusFilters)
            && ScanAtFilters.ValueEquals(other.ScanAtFilters)
            && ScanConfigurationArnFilters.ValueEquals(other.ScanConfigurationArnFilters)
            && ScanArnFilters.ValueEquals(other.ScanArnFilters)
            && ScheduledByFilters.ValueEquals(other.ScheduledByFilters)
            && FailedChecksFilters.ValueEquals(other.FailedChecksFilters)
            && TargetAccountIdFilters.ValueEquals(other.TargetAccountIdFilters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScanNameFilters);
        hash.AddValue(TargetResourceTagFilters);
        hash.AddValue(TargetResourceIdFilters);
        hash.AddValue(ScanStatusFilters);
        hash.AddValue(ScanAtFilters);
        hash.AddValue(ScanConfigurationArnFilters);
        hash.AddValue(ScanArnFilters);
        hash.AddValue(ScheduledByFilters);
        hash.AddValue(FailedChecksFilters);
        hash.AddValue(TargetAccountIdFilters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
