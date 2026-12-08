using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The detailed health state of the agent.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AgentHealthCodeAssessmentRunAgent>))]
public sealed class AgentHealthCodeAssessmentRunAgent : OpenStringEnum<AgentHealthCodeAssessmentRunAgent>
{
    private AgentHealthCodeAssessmentRunAgent(string value) : base(value)
    {
    }

    public static readonly AgentHealthCodeAssessmentRunAgent Idle = new("IDLE");

    public static readonly AgentHealthCodeAssessmentRunAgent Running = new("RUNNING");

    public static readonly AgentHealthCodeAssessmentRunAgent Shutdown = new("SHUTDOWN");

    public static readonly AgentHealthCodeAssessmentRunAgent Unhealthy = new("UNHEALTHY");

    public static readonly AgentHealthCodeAssessmentRunAgent Throttled = new("THROTTLED");

    public static readonly AgentHealthCodeAssessmentRunAgent Unknown = new("UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onIdle,
        Func<TResult> onRunning,
        Func<TResult> onShutdown,
        Func<TResult> onUnhealthy,
        Func<TResult> onThrottled,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Idle => onIdle(),
            _ when this == Running => onRunning(),
            _ when this == Shutdown => onShutdown(),
            _ when this == Unhealthy => onUnhealthy(),
            _ when this == Throttled => onThrottled(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onIdle,
        Action onRunning,
        Action onShutdown,
        Action onUnhealthy,
        Action onThrottled,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Idle) onIdle();
        else if (this == Running) onRunning();
        else if (this == Shutdown) onShutdown();
        else if (this == Unhealthy) onUnhealthy();
        else if (this == Throttled) onThrottled();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
