using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record ProjectPeriodicScanConfiguration
{
    /// <summary>
    /// The schedule expression for periodic scans, in cron format, applied to the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("frequencyExpression")]
    public string? FrequencyExpression { get; init; }

    /// <summary>
    /// The categories of security rules applied during periodic scans for the project.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleSetCategories")]
    public IReadOnlyList<RuleSetCategory>? RuleSetCategories { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ProjectPeriodicScanConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FrequencyExpression.ValueEquals(other.FrequencyExpression)
            && RuleSetCategories.ValueEquals(other.RuleSetCategories)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FrequencyExpression);
        hash.AddValue(RuleSetCategories);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
