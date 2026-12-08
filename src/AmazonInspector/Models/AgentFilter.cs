using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Extensions;
using AmazonInspector.Core.Models;
using AmazonInspector.Models.Enums;

namespace AmazonInspector.Models;

public record AgentFilter
{
    /// <summary>
    /// The current health state of the agent. Values can be set to HEALTHY or UNHEALTHY.
    /// </summary>
    [JsonPropertyName("agentHealths")]
    public required IReadOnlyList<AgentHealth> AgentHealths
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The detailed health state of the agent. Values can be set to IDLE, RUNNING, SHUTDOWN, UNHEALTHY, THROTTLED, and UNKNOWN.
    /// </summary>
    [JsonPropertyName("agentHealthCodes")]
    public required IReadOnlyList<AgentHealthCode> AgentHealthCodes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AgentFilter? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AgentHealths.ValueEquals(other.AgentHealths)
            && AgentHealthCodes.ValueEquals(other.AgentHealthCodes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AgentHealths);
        hash.AddValue(AgentHealthCodes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
