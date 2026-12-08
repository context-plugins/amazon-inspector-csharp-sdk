using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The reason for the validation failure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Reason>))]
public sealed class Reason : OpenStringEnum<Reason>
{
    private Reason(string value) : base(value)
    {
    }

    public static readonly Reason FailedToGenerateSbom = new("FAILED_TO_GENERATE_SBOM");

    public static readonly Reason Other = new("OTHER");

    public TResult Match<TResult>(Func<TResult> onFailedToGenerateSbom,
        Func<TResult> onOther,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == FailedToGenerateSbom => onFailedToGenerateSbom(),
            _ when this == Other => onOther(),
            _ => otherwise(Value)
        };

    public void Match(Action onFailedToGenerateSbom, Action onOther, Action<string> otherwise)
    {
        if (this == FailedToGenerateSbom) onFailedToGenerateSbom();
        else if (this == Other) onOther();
        else otherwise(Value);
    }
}
