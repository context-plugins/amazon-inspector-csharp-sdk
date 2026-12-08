using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetInspector2FindingsApi>))]
public sealed class XAmzTargetInspector2FindingsApi : OpenStringEnum<XAmzTargetInspector2FindingsApi>
{
    private XAmzTargetInspector2FindingsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetInspector2FindingsApi InspectorServiceDescribeFindings = new(
        "InspectorService.DescribeFindings");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceDescribeFindings, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceDescribeFindings => onInspectorServiceDescribeFindings(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceDescribeFindings, Action<string> otherwise)
    {
        if (this == InspectorServiceDescribeFindings) onInspectorServiceDescribeFindings();
        else otherwise(Value);
    }
}
