using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<Day>))]
public sealed class Day : OpenStringEnum<Day>
{
    private Day(string value) : base(value)
    {
    }

    public static readonly Day Sun = new("SUN");

    public static readonly Day Mon = new("MON");

    public static readonly Day Tue = new("TUE");

    public static readonly Day Wed = new("WED");

    public static readonly Day Thu = new("THU");

    public static readonly Day Fri = new("FRI");

    public static readonly Day Sat = new("SAT");

    public TResult Match<TResult>(Func<TResult> onSun,
        Func<TResult> onMon,
        Func<TResult> onTue,
        Func<TResult> onWed,
        Func<TResult> onThu,
        Func<TResult> onFri,
        Func<TResult> onSat,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sun => onSun(),
            _ when this == Mon => onMon(),
            _ when this == Tue => onTue(),
            _ when this == Wed => onWed(),
            _ when this == Thu => onThu(),
            _ when this == Fri => onFri(),
            _ when this == Sat => onSat(),
            _ => otherwise(Value)
        };

    public void Match(Action onSun,
        Action onMon,
        Action onTue,
        Action onWed,
        Action onThu,
        Action onFri,
        Action onSat,
        Action<string> otherwise)
    {
        if (this == Sun) onSun();
        else if (this == Mon) onMon();
        else if (this == Tue) onTue();
        else if (this == Wed) onWed();
        else if (this == Thu) onThu();
        else if (this == Fri) onFri();
        else if (this == Sat) onSat();
        else otherwise(Value);
    }
}
