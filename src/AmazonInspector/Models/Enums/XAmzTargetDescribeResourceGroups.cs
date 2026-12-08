using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeResourceGroups>))]
public sealed class XAmzTargetDescribeResourceGroups : OpenStringEnum<XAmzTargetDescribeResourceGroups>
{
    private XAmzTargetDescribeResourceGroups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeResourceGroups InspectorServiceDescribeResourceGroups = new(
        "InspectorService.DescribeResourceGroups");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceDescribeResourceGroups,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceDescribeResourceGroups => onInspectorServiceDescribeResourceGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceDescribeResourceGroups, Action<string> otherwise)
    {
        if (this == InspectorServiceDescribeResourceGroups) onInspectorServiceDescribeResourceGroups();
        else otherwise(Value);
    }
}
