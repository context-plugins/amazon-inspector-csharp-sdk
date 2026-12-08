using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record DeleteAssessmentTemplateRequest
{
    /// <summary>
    /// The ARN that specifies the assessment template that you want to delete.
    /// </summary>
    [JsonPropertyName("assessmentTemplateArn")]
    public required string AssessmentTemplateArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
