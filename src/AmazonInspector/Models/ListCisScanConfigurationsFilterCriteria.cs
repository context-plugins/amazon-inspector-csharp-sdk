using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ListCisScanConfigurationsFilterCriteria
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
    /// The list of scan configuration ARN filters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scanConfigurationArnFilters")]
    public IReadOnlyList<CisStringFilter>? ScanConfigurationArnFilters { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListCisScanConfigurationsFilterCriteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScanNameFilters.ValueEquals(other.ScanNameFilters)
            && TargetResourceTagFilters.ValueEquals(other.TargetResourceTagFilters)
            && ScanConfigurationArnFilters.ValueEquals(other.ScanConfigurationArnFilters)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScanNameFilters);
        hash.AddValue(TargetResourceTagFilters);
        hash.AddValue(ScanConfigurationArnFilters);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
