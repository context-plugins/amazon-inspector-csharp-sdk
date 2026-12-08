using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The health status of the Amazon Inspector Agent.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AgentHealthAgentPreview>))]
public sealed class AgentHealthAgentPreview : OpenStringEnum<AgentHealthAgentPreview>
{
    private AgentHealthAgentPreview(string value) : base(value)
    {
    }

    public static readonly AgentHealthAgentPreview Healthy = new("HEALTHY");

    public static readonly AgentHealthAgentPreview Unhealthy = new("UNHEALTHY");

    public static readonly AgentHealthAgentPreview Unknown = new("UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onHealthy,
        Func<TResult> onUnhealthy,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Healthy => onHealthy(),
            _ when this == Unhealthy => onUnhealthy(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onHealthy, Action onUnhealthy, Action onUnknown, Action<string> otherwise)
    {
        if (this == Healthy) onHealthy();
        else if (this == Unhealthy) onUnhealthy();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
