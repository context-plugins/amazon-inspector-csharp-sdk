using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AgentAlreadyRunningAssessment
{
    /// <summary>
    /// ID of the agent that is running on an EC2 instance that is already participating in another started assessment run.
    /// </summary>
    [JsonPropertyName("agentId")]
    public required string AgentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the assessment run that has already been started.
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
