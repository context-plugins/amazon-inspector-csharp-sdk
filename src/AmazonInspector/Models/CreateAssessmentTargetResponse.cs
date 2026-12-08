using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record CreateAssessmentTargetResponse
{
    /// <summary>
    /// The ARN that specifies the assessment target that is created.
    /// </summary>
    [JsonPropertyName("assessmentTargetArn")]
    public required string AssessmentTargetArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
