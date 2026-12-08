using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The comparison value of the CIS string filter.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ComparisonEnum>))]
public sealed class ComparisonEnum : OpenStringEnum<ComparisonEnum>
{
    private ComparisonEnum(string value) : base(value)
    {
    }

    public static readonly ComparisonEnum EqualsMember = new("EQUALS");

    public static readonly ComparisonEnum Prefix = new("PREFIX");

    public static readonly ComparisonEnum NotEquals = new("NOT_EQUALS");

    public TResult Match<TResult>(Func<TResult> onEqualsMember,
        Func<TResult> onPrefix,
        Func<TResult> onNotEquals,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EqualsMember => onEqualsMember(),
            _ when this == Prefix => onPrefix(),
            _ when this == NotEquals => onNotEquals(),
            _ => otherwise(Value)
        };

    public void Match(Action onEqualsMember, Action onPrefix, Action onNotEquals, Action<string> otherwise)
    {
        if (this == EqualsMember) onEqualsMember();
        else if (this == Prefix) onPrefix();
        else if (this == NotEquals) onNotEquals();
        else otherwise(Value);
    }
}
