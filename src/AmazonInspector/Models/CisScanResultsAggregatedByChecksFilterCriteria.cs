using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CisScanResultsAggregatedByChecksFilterCriteria
{
    /// <summary>
    /// The criteria's account ID filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountIdFilters")]
    public IReadOnlyList<CisStringFilter>? AccountIdFilters { get; init; }

    /// <summary>
    /// The criteria's check ID filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("checkIdFilters")]
    public IReadOnlyList<CisStringFilter>? CheckIdFilters { get; init; }

    /// <summary>
    /// The criteria's title filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("titleFilters")]
    public IReadOnlyList<CisStringFilter>? TitleFilters { get; init; }

    /// <summary>
    /// The criteria's platform filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformFilters")]
    public IReadOnlyList<CisStringFilter>? PlatformFilters { get; init; }

    /// <summary>
    /// The criteria's failed resources filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failedResourcesFilters")]
    public IReadOnlyList<CisNumberFilter>? FailedResourcesFilters { get; init; }

    /// <summary>
    /// The criteria's security level filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityLevelFilters")]
    public IReadOnlyList<CisSecurityLevelFilter>? SecurityLevelFilters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CisScanResultsAggregatedByChecksFilterCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountIdFilters.ValueEquals(other.AccountIdFilters)
            && CheckIdFilters.ValueEquals(other.CheckIdFilters)
            && TitleFilters.ValueEquals(other.TitleFilters)
            && PlatformFilters.ValueEquals(other.PlatformFilters)
            && FailedResourcesFilters.ValueEquals(other.FailedResourcesFilters)
            && SecurityLevelFilters.ValueEquals(other.SecurityLevelFilters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountIdFilters);
        hash.AddValue(CheckIdFilters);
        hash.AddValue(TitleFilters);
        hash.AddValue(PlatformFilters);
        hash.AddValue(FailedResourcesFilters);
        hash.AddValue(SecurityLevelFilters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
