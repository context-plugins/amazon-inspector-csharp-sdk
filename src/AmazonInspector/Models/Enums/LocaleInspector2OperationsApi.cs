using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The locale into which you want to translate the exclusion's title, description, and recommendation.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LocaleInspector2OperationsApi>))]
public sealed class LocaleInspector2OperationsApi : OpenStringEnum<LocaleInspector2OperationsApi>
{
    private LocaleInspector2OperationsApi(string value) : base(value)
    {
    }

    public static readonly LocaleInspector2OperationsApi EnUs = new("EN_US");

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
