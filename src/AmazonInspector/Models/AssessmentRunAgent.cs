using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record AssessmentRunAgent
{
    /// <summary>
    /// The AWS account of the EC2 instance where the agent is installed.
    /// </summary>
    [JsonPropertyName("agentId")]
    public required string AgentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ARN of the assessment run that is associated with the agent.
    /// </summary>
    [JsonPropertyName("assessmentRunArn")]
    public required string AssessmentRunArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The current health state of the agent.
    /// </summary>
    [JsonPropertyName("agentHealth")]
    public required AgentHealthAssessmentRunAgent AgentHealth
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The detailed health state of the agent.
    /// </summary>
    [JsonPropertyName("agentHealthCode")]
    public required AgentHealthCodeAssessmentRunAgent AgentHealthCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The description for the agent health code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentHealthDetails")]
    public string? AgentHealthDetails { get; init; }

    /// <summary>
    /// The Auto Scaling group of the EC2 instance that is specified by the agent ID.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingGroup")]
    public string? AutoScalingGroup { get; init; }

    /// <summary>
    /// The Amazon Inspector application data metrics that are collected by the agent.
    /// </summary>
    [JsonPropertyName("telemetryMetadata")]
    public required IReadOnlyList<TelemetryMetadata> TelemetryMetadata
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AssessmentRunAgent? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentId.ValueEquals(other.AgentId)
            && AssessmentRunArn.ValueEquals(other.AssessmentRunArn)
            && AgentHealth.ValueEquals(other.AgentHealth)
            && AgentHealthCode.ValueEquals(other.AgentHealthCode)
            && AgentHealthDetails.ValueEquals(other.AgentHealthDetails)
            && AutoScalingGroup.ValueEquals(other.AutoScalingGroup)
            && TelemetryMetadata.ValueEquals(other.TelemetryMetadata)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AgentId);
        hash.AddValue(AssessmentRunArn);
        hash.AddValue(AgentHealth);
        hash.AddValue(AgentHealthCode);
        hash.AddValue(AgentHealthDetails);
        hash.AddValue(AutoScalingGroup);
        hash.AddValue(TelemetryMetadata);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
