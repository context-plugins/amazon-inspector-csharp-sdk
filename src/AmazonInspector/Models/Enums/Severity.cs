using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The finding severity. Values can be set to High, Medium, Low, and Informational.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Severity>))]
public sealed class Severity : OpenStringEnum<Severity>
{
    private Severity(string value) : base(value)
    {
    }

    public static readonly Severity Low = new("Low");

    public static readonly Severity Medium = new("Medium");

    public static readonly Severity High = new("High");

    public static readonly Severity Informational = new("Informational");

    public static readonly Severity Undefined = new("Undefined");

    public TResult Match<TResult>(Func<TResult> onLow,
        Func<TResult> onMedium,
        Func<TResult> onHigh,
        Func<TResult> onInformational,
        Func<TResult> onUndefined,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Low => onLow(),
            _ when this == Medium => onMedium(),
            _ when this == High => onHigh(),
            _ when this == Informational => onInformational(),
            _ when this == Undefined => onUndefined(),
            _ => otherwise(Value)
        };

    public void Match(Action onLow,
        Action onMedium,
        Action onHigh,
        Action onInformational,
        Action onUndefined,
        Action<string> otherwise)
    {
        if (this == Low) onLow();
        else if (this == Medium) onMedium();
        else if (this == High) onHigh();
        else if (this == Informational) onInformational();
        else if (this == Undefined) onUndefined();
        else otherwise(Value);
    }
}
