using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The locale into which you want to translate a finding description, recommendation, and the short description that identifies the finding.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Locale>))]
public sealed class Locale : OpenStringEnum<Locale>
{
    private Locale(string value) : base(value)
    {
    }

    public static readonly Locale EnUs = new("EN_US");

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
