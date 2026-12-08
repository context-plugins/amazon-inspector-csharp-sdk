using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The security level for the CIS scan configuration. Security level refers to the Benchmark levels that CIS assigns to a profile.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SecurityLevelVariantLenxao>))]
public sealed class SecurityLevelVariantLenxao : OpenStringEnum<SecurityLevelVariantLenxao>
{
    private SecurityLevelVariantLenxao(string value) : base(value)
    {
    }

    public static readonly SecurityLevelVariantLenxao Level1 = new("LEVEL_1");

    public static readonly SecurityLevelVariantLenxao Level2 = new("LEVEL_2");

    public TResult Match<TResult>(Func<TResult> onLevel1, Func<TResult> onLevel2, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Level1 => onLevel1(),
            _ when this == Level2 => onLevel2(),
            _ => otherwise(Value)
        };

    public void Match(Action onLevel1, Action onLevel2, Action<string> otherwise)
    {
        if (this == Level1) onLevel1();
        else if (this == Level2) onLevel2();
        else otherwise(Value);
    }
}
