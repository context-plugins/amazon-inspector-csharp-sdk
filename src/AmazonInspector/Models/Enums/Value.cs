using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The value of the CIS finding status filter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Value>))]
public sealed class Value : OpenStringEnum<Value>
{
    private Value(string value) : base(value)
    {
    }

    public static readonly Value Passed = new("PASSED");

    public static readonly Value Failed = new("FAILED");

    public static readonly Value Skipped = new("SKIPPED");

    public TResult Match<TResult>(Func<TResult> onPassed,
        Func<TResult> onFailed,
        Func<TResult> onSkipped,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Passed => onPassed(),
            _ when this == Failed => onFailed(),
            _ when this == Skipped => onSkipped(),
            _ => otherwise(Value)
        };

    public void Match(Action onPassed, Action onFailed, Action onSkipped, Action<string> otherwise)
    {
        if (this == Passed) onPassed();
        else if (this == Failed) onFailed();
        else if (this == Skipped) onSkipped();
        else otherwise(Value);
    }
}
