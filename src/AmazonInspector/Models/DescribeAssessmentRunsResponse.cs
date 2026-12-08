using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record DescribeAssessmentRunsResponse
{
    /// <summary>
    /// Information about the assessment run.
    /// </summary>
    [JsonPropertyName("assessmentRuns")]
    public required IReadOnlyList<AssessmentRun> AssessmentRuns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Assessment run details that cannot be described. An error code is provided for each failed item.
    /// </summary>
    [JsonPropertyName("failedItems")]
    public required IReadOnlyDictionary<string, FailedItemDetails> FailedItems
    {
        get;
        init => field = (value ?? throw new ArgumentNullException(nameof(value))).ToOrdinalDictionary();
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAssessmentRunsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssessmentRuns.ValueEquals(other.AssessmentRuns)
            && FailedItems.ValueEquals(other.FailedItems)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssessmentRuns);
        hash.AddValue(FailedItems);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
