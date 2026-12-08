using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CisScanResultsAggregatedByTargetResourceFilterCriteria
{
    /// <summary>
    /// The criteria's account ID filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountIdFilters")]
    public IReadOnlyList<CisStringFilter>? AccountIdFilters { get; init; }

    /// <summary>
    /// The criteria's status filter.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusFilters")]
    public IReadOnlyList<CisResultStatusFilter>? StatusFilters { get; init; }

    /// <summary>
    /// The criteria's check ID filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("checkIdFilters")]
    public IReadOnlyList<CisStringFilter>? CheckIdFilters { get; init; }

    /// <summary>
    /// The criteria's target resource ID filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetResourceIdFilters")]
    public IReadOnlyList<CisStringFilter>? TargetResourceIdFilters { get; init; }

    /// <summary>
    /// The criteria's target resource tag filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetResourceTagFilters")]
    public IReadOnlyList<TagFilter>? TargetResourceTagFilters { get; init; }

    /// <summary>
    /// The criteria's platform filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformFilters")]
    public IReadOnlyList<CisStringFilter>? PlatformFilters { get; init; }

    /// <summary>
    /// The criteria's target status filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetStatusFilters")]
    public IReadOnlyList<CisTargetStatusFilter>? TargetStatusFilters { get; init; }

    /// <summary>
    /// The criteria's target status reason filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetStatusReasonFilters")]
    public IReadOnlyList<CisTargetStatusReasonFilter>? TargetStatusReasonFilters { get; init; }

    /// <summary>
    /// The criteria's failed checks filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedChecksFilters")]
    public IReadOnlyList<CisNumberFilter>? FailedChecksFilters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CisScanResultsAggregatedByTargetResourceFilterCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountIdFilters.ValueEquals(other.AccountIdFilters)
            && StatusFilters.ValueEquals(other.StatusFilters)
            && CheckIdFilters.ValueEquals(other.CheckIdFilters)
            && TargetResourceIdFilters.ValueEquals(other.TargetResourceIdFilters)
            && TargetResourceTagFilters.ValueEquals(other.TargetResourceTagFilters)
            && PlatformFilters.ValueEquals(other.PlatformFilters)
            && TargetStatusFilters.ValueEquals(other.TargetStatusFilters)
            && TargetStatusReasonFilters.ValueEquals(other.TargetStatusReasonFilters)
            && FailedChecksFilters.ValueEquals(other.FailedChecksFilters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountIdFilters);
        hash.AddValue(StatusFilters);
        hash.AddValue(CheckIdFilters);
        hash.AddValue(TargetResourceIdFilters);
        hash.AddValue(TargetResourceTagFilters);
        hash.AddValue(PlatformFilters);
        hash.AddValue(TargetStatusFilters);
        hash.AddValue(TargetStatusReasonFilters);
        hash.AddValue(FailedChecksFilters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
