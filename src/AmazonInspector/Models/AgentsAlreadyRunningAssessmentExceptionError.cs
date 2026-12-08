using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;

namespace AmazonInspector.Models;

public record AgentsAlreadyRunningAssessmentExceptionError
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

    [JsonPropertyName("agents")]
    public required IReadOnlyList<AgentAlreadyRunningAssessment> Agents
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("agentsTruncated")]
    public required bool AgentsTruncated { get; init; }

    /// <summary>
    /// You can immediately retry your request.
    /// </summary>
    [JsonPropertyName("canRetry")]
    public required bool CanRetry { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgentsAlreadyRunningAssessmentExceptionError? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Message.ValueEquals(other.Message)
            && Agents.ValueEquals(other.Agents)
            && AgentsTruncated.ValueEquals(other.AgentsTruncated)
            && CanRetry.ValueEquals(other.CanRetry)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Message);
        hash.AddValue(Agents);
        hash.AddValue(AgentsTruncated);
        hash.AddValue(CanRetry);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
