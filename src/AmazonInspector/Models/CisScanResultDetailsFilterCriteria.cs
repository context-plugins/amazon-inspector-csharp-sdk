using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CisScanResultDetailsFilterCriteria
{
    /// <summary>
    /// The criteria's finding status filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingStatusFilters")]
    public IReadOnlyList<CisFindingStatusFilter>? FindingStatusFilters { get; init; }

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
    /// The criteria's security level filters. . Security level refers to the Benchmark levels that CIS assigns to a profile.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("securityLevelFilters")]
    public IReadOnlyList<CisSecurityLevelFilter>? SecurityLevelFilters { get; init; }

    /// <summary>
    /// The criteria's finding ARN filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingArnFilters")]
    public IReadOnlyList<CisStringFilter>? FindingArnFilters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CisScanResultDetailsFilterCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FindingStatusFilters.ValueEquals(other.FindingStatusFilters)
            && CheckIdFilters.ValueEquals(other.CheckIdFilters)
            && TitleFilters.ValueEquals(other.TitleFilters)
            && SecurityLevelFilters.ValueEquals(other.SecurityLevelFilters)
            && FindingArnFilters.ValueEquals(other.FindingArnFilters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FindingStatusFilters);
        hash.AddValue(CheckIdFilters);
        hash.AddValue(TitleFilters);
        hash.AddValue(SecurityLevelFilters);
        hash.AddValue(FindingArnFilters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
