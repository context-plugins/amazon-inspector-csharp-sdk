using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record ProjectContinuousIntegrationScanConfiguration
{
    /// <summary>
    /// The repository event that triggers continuous integration scans for the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("supportedEvent")]
    public SupportedEventInspector2CoverageApi? SupportedEvent { get; init; }

    /// <summary>
    /// The categories of security rules applied during continuous integration scans for the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleSetCategories")]
    public IReadOnlyList<RuleSetCategory>? RuleSetCategories { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProjectContinuousIntegrationScanConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SupportedEvent.ValueEquals(other.SupportedEvent)
            && RuleSetCategories.ValueEquals(other.RuleSetCategories)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SupportedEvent);
        hash.AddValue(RuleSetCategories);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
