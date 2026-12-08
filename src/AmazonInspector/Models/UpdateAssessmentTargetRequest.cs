using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record UpdateAssessmentTargetRequest
{
    /// <summary>
    /// The ARN of the assessment target that you want to update.
    /// </summary>
    [JsonPropertyName("assessmentTargetArn")]
    public required string AssessmentTargetArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The name of the assessment target that you want to update.
    /// </summary>
    [JsonPropertyName("assessmentTargetName")]
    public required string AssessmentTargetName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the resource group that is used to specify the new resource group to associate with the assessment target.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceGroupArn")]
    public string? ResourceGroupArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
