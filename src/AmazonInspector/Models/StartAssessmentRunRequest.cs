using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record StartAssessmentRunRequest
{
    /// <summary>
    /// The ARN of the assessment template of the assessment run that you want to start.
    /// </summary>
    [JsonPropertyName("assessmentTemplateArn")]
    public required string AssessmentTemplateArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// You can specify the name for the assessment run. The name must be unique for the assessment template whose ARN is used to start the assessment run.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("assessmentRunName")]
    public string? AssessmentRunName { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
