using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The type of the host from which the finding is generated.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AssetType>))]
public sealed class AssetType : OpenStringEnum<AssetType>
{
    private AssetType(string value) : base(value)
    {
    }

    public static readonly AssetType Ec2Instance = new("ec2-instance");

    public TResult Match<TResult>(Func<TResult> onEc2Instance, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2Instance => onEc2Instance(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2Instance, Action<string> otherwise)
    {
        if (this == Ec2Instance) onEc2Instance();
        else otherwise(Value);
    }
}
