using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The locale that you want to translate a rules package description into.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LocaleDescribeRulesPackagesRequest>))]
public sealed class LocaleDescribeRulesPackagesRequest : OpenStringEnum<LocaleDescribeRulesPackagesRequest>
{
    private LocaleDescribeRulesPackagesRequest(string value) : base(value)
    {
    }

    public static readonly LocaleDescribeRulesPackagesRequest EnUs = new("EN_US");

    public TResult Match<TResult>(Func<TResult> onEnUs, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == EnUs => onEnUs(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnUs, Action<string> otherwise)
    {
        if (this == EnUs) onEnUs();
        else otherwise(Value);
    }
}
