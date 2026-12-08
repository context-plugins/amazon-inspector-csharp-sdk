using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record ProjectCodeSecurityScanConfiguration
{
    /// <summary>
    /// The periodic scan configurations applied to the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("periodicScanConfigurations")]
    public IReadOnlyList<ProjectPeriodicScanConfiguration>? PeriodicScanConfigurations { get; init; }

    /// <summary>
    /// The continuous integration scan configurations applied to the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("continuousIntegrationScanConfigurations")]
    public IReadOnlyList<ProjectContinuousIntegrationScanConfiguration>? ContinuousIntegrationScanConfigurations { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProjectCodeSecurityScanConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PeriodicScanConfigurations.ValueEquals(other.PeriodicScanConfigurations)
            && ContinuousIntegrationScanConfigurations.ValueEquals(other.ContinuousIntegrationScanConfigurations)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PeriodicScanConfigurations);
        hash.AddValue(ContinuousIntegrationScanConfigurations);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
