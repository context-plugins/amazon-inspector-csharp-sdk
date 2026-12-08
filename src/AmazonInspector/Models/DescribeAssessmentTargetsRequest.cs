using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record DescribeAssessmentTargetsRequest
{
    /// <summary>
    /// The ARNs that specifies the assessment targets that you want to describe.
    /// </summary>
    [JsonPropertyName("assessmentTargetArns")]
    public required IReadOnlyList<string> AssessmentTargetArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DescribeAssessmentTargetsRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssessmentTargetArns.ValueEquals(other.AssessmentTargetArns)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssessmentTargetArns);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
