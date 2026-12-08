using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The value of the CIS result status filter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ValueCisResultStatusFilter>))]
public sealed class ValueCisResultStatusFilter : OpenStringEnum<ValueCisResultStatusFilter>
{
    private ValueCisResultStatusFilter(string value) : base(value)
    {
    }

    public static readonly ValueCisResultStatusFilter Passed = new("PASSED");

    public static readonly ValueCisResultStatusFilter Failed = new("FAILED");

    public static readonly ValueCisResultStatusFilter Skipped = new("SKIPPED");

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
