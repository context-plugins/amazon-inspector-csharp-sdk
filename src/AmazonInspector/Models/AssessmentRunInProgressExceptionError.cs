using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AssessmentRunInProgressExceptionError
{
    /// <summary>
    /// Details of the exception error.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARNs of the assessment runs that are currently in progress.
    /// </summary>
    [JsonPropertyName("assessmentRunArns")]
    public required IReadOnlyList<string> AssessmentRunArns
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Boolean value that indicates whether the ARN list of the assessment runs is truncated.
    /// </summary>
    [JsonPropertyName("assessmentRunArnsTruncated")]
    public required bool AssessmentRunArnsTruncated { get; init; }

    /// <summary>
    /// You can immediately retry your request.
    /// </summary>
    [JsonPropertyName("canRetry")]
    public required bool CanRetry { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssessmentRunInProgressExceptionError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Message.ValueEquals(other.Message)
            && AssessmentRunArns.ValueEquals(other.AssessmentRunArns)
            && AssessmentRunArnsTruncated.ValueEquals(other.AssessmentRunArnsTruncated)
            && CanRetry.ValueEquals(other.CanRetry)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Message);
        hash.AddValue(AssessmentRunArns);
        hash.AddValue(AssessmentRunArnsTruncated);
        hash.AddValue(CanRetry);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
