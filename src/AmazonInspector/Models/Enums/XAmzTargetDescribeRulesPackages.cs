using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeRulesPackages>))]
public sealed class XAmzTargetDescribeRulesPackages : OpenStringEnum<XAmzTargetDescribeRulesPackages>
{
    private XAmzTargetDescribeRulesPackages(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeRulesPackages InspectorServiceDescribeRulesPackages = new(
        "InspectorService.DescribeRulesPackages");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceDescribeRulesPackages,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceDescribeRulesPackages => onInspectorServiceDescribeRulesPackages(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceDescribeRulesPackages, Action<string> otherwise)
    {
        if (this == InspectorServiceDescribeRulesPackages) onInspectorServiceDescribeRulesPackages();
        else otherwise(Value);
    }
}
