using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

/// <summary>
/// The type of the scope.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Key>))]
public sealed class Key : OpenStringEnum<Key>
{
    private Key(string value) : base(value)
    {
    }

    public static readonly Key InstanceId = new("INSTANCE_ID");

    public static readonly Key RulesPackageArn = new("RULES_PACKAGE_ARN");

    public TResult Match<TResult>(Func<TResult> onInstanceId,
        Func<TResult> onRulesPackageArn,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InstanceId => onInstanceId(),
            _ when this == RulesPackageArn => onRulesPackageArn(),
            _ => otherwise(Value)
        };

    public void Match(Action onInstanceId, Action onRulesPackageArn, Action<string> otherwise)
    {
        if (this == InstanceId) onInstanceId();
        else if (this == RulesPackageArn) onRulesPackageArn();
        else otherwise(Value);
    }
}
