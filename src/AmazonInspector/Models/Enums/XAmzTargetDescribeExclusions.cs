using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeExclusions>))]
public sealed class XAmzTargetDescribeExclusions : OpenStringEnum<XAmzTargetDescribeExclusions>
{
    private XAmzTargetDescribeExclusions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeExclusions InspectorServiceDescribeExclusions = new(
        "InspectorService.DescribeExclusions");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceDescribeExclusions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceDescribeExclusions => onInspectorServiceDescribeExclusions(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceDescribeExclusions, Action<string> otherwise)
    {
        if (this == InspectorServiceDescribeExclusions) onInspectorServiceDescribeExclusions();
        else otherwise(Value);
    }
}
