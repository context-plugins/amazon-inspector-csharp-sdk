using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record CodeSecurityScanConfiguration
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("periodicScanConfiguration")]
    public PeriodicScanConfiguration? PeriodicScanConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("continuousIntegrationScanConfiguration")]
    public ContinuousIntegrationScanConfiguration? ContinuousIntegrationScanConfiguration { get; init; }

    /// <summary>
    /// The categories of security rules to be applied during the scan.
    /// </summary>
    [JsonPropertyName("ruleSetCategories")]
    public required IReadOnlyList<RuleSetCategory> RuleSetCategories
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CodeSecurityScanConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PeriodicScanConfiguration.ValueEquals(other.PeriodicScanConfiguration)
            && ContinuousIntegrationScanConfiguration.ValueEquals(other.ContinuousIntegrationScanConfiguration)
            && RuleSetCategories.ValueEquals(other.RuleSetCategories)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PeriodicScanConfiguration);
        hash.AddValue(ContinuousIntegrationScanConfiguration);
        hash.AddValue(RuleSetCategories);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
