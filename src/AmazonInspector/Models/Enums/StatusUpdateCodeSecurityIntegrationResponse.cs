using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The current status of the updated code security integration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusUpdateCodeSecurityIntegrationResponse>))]
public sealed class StatusUpdateCodeSecurityIntegrationResponse : OpenStringEnum<StatusUpdateCodeSecurityIntegrationResponse>
{
    private StatusUpdateCodeSecurityIntegrationResponse(string value) : base(value)
    {
    }

    public static readonly StatusUpdateCodeSecurityIntegrationResponse Pending = new("PENDING");

    public static readonly StatusUpdateCodeSecurityIntegrationResponse InProgress = new("IN_PROGRESS");

    public static readonly StatusUpdateCodeSecurityIntegrationResponse Active = new("ACTIVE");

    public static readonly StatusUpdateCodeSecurityIntegrationResponse Inactive = new("INACTIVE");

    public static readonly StatusUpdateCodeSecurityIntegrationResponse Disabling = new("DISABLING");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onInProgress,
        Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<TResult> onDisabling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == InProgress => onInProgress(),
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ when this == Disabling => onDisabling(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onInProgress,
        Action onActive,
        Action onInactive,
        Action onDisabling,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == InProgress) onInProgress();
        else if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else if (this == Disabling) onDisabling();
        else otherwise(Value);
    }
}
