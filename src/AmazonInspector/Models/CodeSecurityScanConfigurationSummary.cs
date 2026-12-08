using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record CodeSecurityScanConfigurationSummary
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the scan configuration.
    /// </summary>
    [JsonPropertyName("scanConfigurationArn")]
    public required string ScanConfigurationArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the scan configuration.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Amazon Web Services account ID that owns the scan configuration.
    /// </summary>
    [JsonPropertyName("ownerAccountId")]
    public required string OwnerAccountId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The frequency at which periodic scans are performed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("periodicScanFrequency")]
    public PeriodicScanFrequency? PeriodicScanFrequency { get; init; }

    /// <summary>
    /// The schedule expression for periodic scans, in cron format.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("frequencyExpression")]
    public string? FrequencyExpression { get; init; }

    /// <summary>
    /// The repository events that trigger continuous integration scans.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("continuousIntegrationScanSupportedEvents")]
    public IReadOnlyList<ContinuousIntegrationScanSupportedEvent>? ContinuousIntegrationScanSupportedEvents { get; init; }

    /// <summary>
    /// The categories of security rules applied during the scan.
    /// </summary>
    [JsonPropertyName("ruleSetCategories")]
    public required IReadOnlyList<RuleSetCategory> RuleSetCategories
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scopeSettings")]
    public ScopeSettings? ScopeSettings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CodeSecurityScanConfigurationSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ScanConfigurationArn.ValueEquals(other.ScanConfigurationArn)
            && Name.ValueEquals(other.Name)
            && OwnerAccountId.ValueEquals(other.OwnerAccountId)
            && PeriodicScanFrequency.ValueEquals(other.PeriodicScanFrequency)
            && FrequencyExpression.ValueEquals(other.FrequencyExpression)
            && ContinuousIntegrationScanSupportedEvents.ValueEquals(other.ContinuousIntegrationScanSupportedEvents)
            && RuleSetCategories.ValueEquals(other.RuleSetCategories)
            && ScopeSettings.ValueEquals(other.ScopeSettings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ScanConfigurationArn);
        hash.AddValue(Name);
        hash.AddValue(OwnerAccountId);
        hash.AddValue(PeriodicScanFrequency);
        hash.AddValue(FrequencyExpression);
        hash.AddValue(ContinuousIntegrationScanSupportedEvents);
        hash.AddValue(RuleSetCategories);
        hash.AddValue(ScopeSettings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
