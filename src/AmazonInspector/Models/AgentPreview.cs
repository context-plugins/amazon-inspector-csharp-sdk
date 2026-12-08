using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record AgentPreview
{
    /// <summary>
    /// The hostname of the EC2 instance on which the Amazon Inspector Agent is installed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostname")]
    public string? Hostname { get; init; }

    /// <summary>
    /// The ID of the EC2 instance where the agent is installed.
    /// </summary>
    [JsonPropertyName("agentId")]
    public required string AgentId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The Auto Scaling group for the EC2 instance where the agent is installed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingGroup")]
    public string? AutoScalingGroup { get; init; }

    /// <summary>
    /// The health status of the Amazon Inspector Agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentHealth")]
    public AgentHealthAgentPreview? AgentHealth { get; init; }

    /// <summary>
    /// The version of the Amazon Inspector Agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("agentVersion")]
    public string? AgentVersion { get; init; }

    /// <summary>
    /// The operating system running on the EC2 instance on which the Amazon Inspector Agent is installed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("operatingSystem")]
    public string? OperatingSystem { get; init; }

    /// <summary>
    /// The kernel version of the operating system running on the EC2 instance on which the Amazon Inspector Agent is installed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kernelVersion")]
    public string? KernelVersion { get; init; }

    /// <summary>
    /// The IP address of the EC2 instance on which the Amazon Inspector Agent is installed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipv4Address")]
    public string? Ipv4Address { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
