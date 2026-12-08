using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record StartAssessmentRunResponse
{
    /// <summary>
    /// The ARN of the assessment run that has been started.
    /// </summary>
    [JsonPropertyName("assessmentRunArn")]
    public required string AssessmentRunArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
