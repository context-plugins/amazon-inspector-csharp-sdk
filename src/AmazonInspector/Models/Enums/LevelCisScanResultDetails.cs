using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The CIS scan result details' level.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<LevelCisScanResultDetails>))]
public sealed class LevelCisScanResultDetails : OpenStringEnum<LevelCisScanResultDetails>
{
    private LevelCisScanResultDetails(string value) : base(value)
    {
    }

    public static readonly LevelCisScanResultDetails Level1 = new("LEVEL_1");

    public static readonly LevelCisScanResultDetails Level2 = new("LEVEL_2");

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
