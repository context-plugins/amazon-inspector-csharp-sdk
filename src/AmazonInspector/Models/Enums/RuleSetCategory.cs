using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RuleSetCategory>))]
public sealed class RuleSetCategory : OpenStringEnum<RuleSetCategory>
{
    private RuleSetCategory(string value) : base(value)
    {
    }

    public static readonly RuleSetCategory Sast = new("SAST");

    public static readonly RuleSetCategory Iac = new("IAC");

    public static readonly RuleSetCategory Sca = new("SCA");

    public TResult Match<TResult>(Func<TResult> onSast,
        Func<TResult> onIac,
        Func<TResult> onSca,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Sast => onSast(),
            _ when this == Iac => onIac(),
            _ when this == Sca => onSca(),
            _ => otherwise(Value)
        };

    public void Match(Action onSast, Action onIac, Action onSca, Action<string> otherwise)
    {
        if (this == Sast) onSast();
        else if (this == Iac) onIac();
        else if (this == Sca) onSca();
        else otherwise(Value);
    }
}
