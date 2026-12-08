using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record AssessmentRunFilter
{
    /// <summary>
    /// For a record to match a filter, an explicit value or a string containing a wildcard that is specified for this data type property must match the value of the assessmentRunName property of the AssessmentRun data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namePattern")]
    public string? NamePattern { get; init; }

    /// <summary>
    /// For a record to match a filter, one of the values specified for this data type property must be the exact match of the value of the assessmentRunState property of the AssessmentRun data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("states")]
    public IReadOnlyList<StateAssessmentRunFilter>? States { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("durationRange")]
    public DurationRange? DurationRange { get; init; }

    /// <summary>
    /// For a record to match a filter, the value that is specified for this data type property must be contained in the list of values of the rulesPackages property of the AssessmentRun data type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rulesPackageArns")]
    public IReadOnlyList<string>? RulesPackageArns { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTimeRange")]
    public TimestampRange? StartTimeRange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("completionTimeRange")]
    public TimestampRange? CompletionTimeRange { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("stateChangeTimeRange")]
    public TimestampRange? StateChangeTimeRange { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssessmentRunFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return NamePattern.ValueEquals(other.NamePattern)
            && States.ValueEquals(other.States)
            && DurationRange.ValueEquals(other.DurationRange)
            && RulesPackageArns.ValueEquals(other.RulesPackageArns)
            && StartTimeRange.ValueEquals(other.StartTimeRange)
            && CompletionTimeRange.ValueEquals(other.CompletionTimeRange)
            && StateChangeTimeRange.ValueEquals(other.StateChangeTimeRange)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(NamePattern);
        hash.AddValue(States);
        hash.AddValue(DurationRange);
        hash.AddValue(RulesPackageArns);
        hash.AddValue(StartTimeRange);
        hash.AddValue(CompletionTimeRange);
        hash.AddValue(StateChangeTimeRange);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
