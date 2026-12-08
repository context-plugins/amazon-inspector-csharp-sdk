using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The frequency at which periodic scans are performed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PeriodicScanFrequency>))]
public sealed class PeriodicScanFrequency : OpenStringEnum<PeriodicScanFrequency>
{
    private PeriodicScanFrequency(string value) : base(value)
    {
    }

    public static readonly PeriodicScanFrequency Weekly = new("WEEKLY");

    public static readonly PeriodicScanFrequency Monthly = new("MONTHLY");

    public static readonly PeriodicScanFrequency Never = new("NEVER");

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
