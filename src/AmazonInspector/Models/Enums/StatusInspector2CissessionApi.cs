using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The status of the CIS session message.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusInspector2CissessionApi>))]
public sealed class StatusInspector2CissessionApi : OpenStringEnum<StatusInspector2CissessionApi>
{
    private StatusInspector2CissessionApi(string value) : base(value)
    {
    }

    public static readonly StatusInspector2CissessionApi Failed = new("FAILED");

    public static readonly StatusInspector2CissessionApi Passed = new("PASSED");

    public static readonly StatusInspector2CissessionApi NotEvaluated = new("NOT_EVALUATED");

    public static readonly StatusInspector2CissessionApi Informational = new("INFORMATIONAL");

    public static readonly StatusInspector2CissessionApi Unknown = new("UNKNOWN");

    public static readonly StatusInspector2CissessionApi NotApplicable = new("NOT_APPLICABLE");

    public static readonly StatusInspector2CissessionApi Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onFailed,
        Func<TResult> onPassed,
        Func<TResult> onNotEvaluated,
        Func<TResult> onInformational,
        Func<TResult> onUnknown,
        Func<TResult> onNotApplicable,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Failed => onFailed(),
            _ when this == Passed => onPassed(),
            _ when this == NotEvaluated => onNotEvaluated(),
            _ when this == Informational => onInformational(),
            _ when this == Unknown => onUnknown(),
            _ when this == NotApplicable => onNotApplicable(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailed,
        Action onPassed,
        Action onNotEvaluated,
        Action onInformational,
        Action onUnknown,
        Action onNotApplicable,
        Action onError,
        Action<string> otherwise)
    {
        if (this == Failed) onFailed();
        else if (this == Passed) onPassed();
        else if (this == NotEvaluated) onNotEvaluated();
        else if (this == Informational) onInformational();
        else if (this == Unknown) onUnknown();
        else if (this == NotApplicable) onNotApplicable();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
