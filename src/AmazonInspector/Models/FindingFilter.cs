using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record FindingFilter
{
    /// <summary>
    /// For a record to match a filter, one of the values that is specified for this data type property must be the exact match of the value of the agentId property of the Finding data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentIds")]
    public IReadOnlyList<string>? AgentIds { get; init; }

    /// <summary>
    /// For a record to match a filter, one of the values that is specified for this data type property must be the exact match of the value of the autoScalingGroup property of the Finding data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingGroups")]
    public IReadOnlyList<string>? AutoScalingGroups { get; init; }

    /// <summary>
    /// For a record to match a filter, one of the values that is specified for this data type property must be the exact match of the value of the ruleName property of the Finding data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleNames")]
    public IReadOnlyList<string>? RuleNames { get; init; }

    /// <summary>
    /// For a record to match a filter, one of the values that is specified for this data type property must be the exact match of the value of the severity property of the Finding data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("severities")]
    public IReadOnlyList<SeverityFindingFilter>? Severities { get; init; }

    /// <summary>
    /// For a record to match a filter, one of the values that is specified for this data type property must be the exact match of the value of the rulesPackageArn property of the Finding data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rulesPackageArns")]
    public IReadOnlyList<string>? RulesPackageArns { get; init; }

    /// <summary>
    /// For a record to match a filter, the list of values that are specified for this data type property must be contained in the list of values of the attributes property of the Finding data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyList<AttributeModel>? Attributes { get; init; }

    /// <summary>
    /// For a record to match a filter, the value that is specified for this data type property must be contained in the list of values of the userAttributes property of the Finding data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userAttributes")]
    public IReadOnlyList<AttributeModel>? UserAttributes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("creationTimeRange")]
    public TimestampRange? CreationTimeRange { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(FindingFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentIds.ValueEquals(other.AgentIds)
            && AutoScalingGroups.ValueEquals(other.AutoScalingGroups)
            && RuleNames.ValueEquals(other.RuleNames)
            && Severities.ValueEquals(other.Severities)
            && RulesPackageArns.ValueEquals(other.RulesPackageArns)
            && Attributes.ValueEquals(other.Attributes)
            && UserAttributes.ValueEquals(other.UserAttributes)
            && CreationTimeRange.ValueEquals(other.CreationTimeRange)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AgentIds);
        hash.AddValue(AutoScalingGroups);
        hash.AddValue(RuleNames);
        hash.AddValue(Severities);
        hash.AddValue(RulesPackageArns);
        hash.AddValue(Attributes);
        hash.AddValue(UserAttributes);
        hash.AddValue(CreationTimeRange);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
