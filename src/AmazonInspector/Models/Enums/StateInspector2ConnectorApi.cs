using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The current state of the scope configuration.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StateInspector2ConnectorApi>))]
public sealed class StateInspector2ConnectorApi : OpenStringEnum<StateInspector2ConnectorApi>
{
    private StateInspector2ConnectorApi(string value) : base(value)
    {
    }

    public static readonly StateInspector2ConnectorApi Active = new("ACTIVE");

    public static readonly StateInspector2ConnectorApi Pending = new("PENDING");

    public static readonly StateInspector2ConnectorApi Error = new("ERROR");

    public static readonly StateInspector2ConnectorApi Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onPending,
        Func<TResult> onError,
        Func<TResult> onDisabled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Pending => onPending(),
            _ when this == Error => onError(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive, Action onPending, Action onError, Action onDisabled, Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Pending) onPending();
        else if (this == Error) onError();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
