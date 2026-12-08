using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The frequency at which periodic scans are performed (such as weekly or monthly). If you don't provide the frequencyExpression Amazon Inspector chooses day for the scan to run. If you provide the frequencyExpression, the schedule must match the specified frequency.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Frequency>))]
public sealed class Frequency : OpenStringEnum<Frequency>
{
    private Frequency(string value) : base(value)
    {
    }

    public static readonly Frequency Weekly = new("WEEKLY");

    public static readonly Frequency Monthly = new("MONTHLY");

    public static readonly Frequency Never = new("NEVER");

    public TResult Match<TResult>(Func<TResult> onWeekly,
        Func<TResult> onMonthly,
        Func<TResult> onNever,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Weekly => onWeekly(),
            _ when this == Monthly => onMonthly(),
            _ when this == Never => onNever(),
            _ => otherwise(Value)
        };

    public void Match(Action onWeekly, Action onMonthly, Action onNever, Action<string> otherwise)
    {
        if (this == Weekly) onWeekly();
        else if (this == Monthly) onMonthly();
        else if (this == Never) onNever();
        else otherwise(Value);
    }
}
