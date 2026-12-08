using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The status of the message.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusStopCisSessionMessage>))]
public sealed class StatusStopCisSessionMessage : OpenStringEnum<StatusStopCisSessionMessage>
{
    private StatusStopCisSessionMessage(string value) : base(value)
    {
    }

    public static readonly StatusStopCisSessionMessage Success = new("SUCCESS");

    public static readonly StatusStopCisSessionMessage Failed = new("FAILED");

    public static readonly StatusStopCisSessionMessage Interrupted = new("INTERRUPTED");

    public static readonly StatusStopCisSessionMessage UnsupportedOs = new("UNSUPPORTED_OS");

    public TResult Match<TResult>(Func<TResult> onSuccess,
        Func<TResult> onFailed,
        Func<TResult> onInterrupted,
        Func<TResult> onUnsupportedOs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Success => onSuccess(),
            _ when this == Failed => onFailed(),
            _ when this == Interrupted => onInterrupted(),
            _ when this == UnsupportedOs => onUnsupportedOs(),
            _ => otherwise(Value)
        };

    public void Match(Action onSuccess,
        Action onFailed,
        Action onInterrupted,
        Action onUnsupportedOs,
        Action<string> otherwise)
    {
        if (this == Success) onSuccess();
        else if (this == Failed) onFailed();
        else if (this == Interrupted) onInterrupted();
        else if (this == UnsupportedOs) onUnsupportedOs();
        else otherwise(Value);
    }
}
