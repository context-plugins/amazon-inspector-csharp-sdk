using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The health status of the connector.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ConnectorStatus>))]
public sealed class ConnectorStatus : OpenStringEnum<ConnectorStatus>
{
    private ConnectorStatus(string value) : base(value)
    {
    }

    public static readonly ConnectorStatus Connected = new("CONNECTED");

    public static readonly ConnectorStatus Degraded = new("DEGRADED");

    public static readonly ConnectorStatus FailedToConnect = new("FAILED_TO_CONNECT");

    public static readonly ConnectorStatus PendingAuthorization = new("PENDING_AUTHORIZATION");

    public static readonly ConnectorStatus PendingConfiguration = new("PENDING_CONFIGURATION");

    public static readonly ConnectorStatus Unknown = new("UNKNOWN");

    public TResult Match<TResult>(Func<TResult> onConnected,
        Func<TResult> onDegraded,
        Func<TResult> onFailedToConnect,
        Func<TResult> onPendingAuthorization,
        Func<TResult> onPendingConfiguration,
        Func<TResult> onUnknown,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Connected => onConnected(),
            _ when this == Degraded => onDegraded(),
            _ when this == FailedToConnect => onFailedToConnect(),
            _ when this == PendingAuthorization => onPendingAuthorization(),
            _ when this == PendingConfiguration => onPendingConfiguration(),
            _ when this == Unknown => onUnknown(),
            _ => otherwise(Value)
        };

    public void Match(Action onConnected,
        Action onDegraded,
        Action onFailedToConnect,
        Action onPendingAuthorization,
        Action onPendingConfiguration,
        Action onUnknown,
        Action<string> otherwise)
    {
        if (this == Connected) onConnected();
        else if (this == Degraded) onDegraded();
        else if (this == FailedToConnect) onFailedToConnect();
        else if (this == PendingAuthorization) onPendingAuthorization();
        else if (this == PendingConfiguration) onPendingConfiguration();
        else if (this == Unknown) onUnknown();
        else otherwise(Value);
    }
}
