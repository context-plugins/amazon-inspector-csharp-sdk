using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeCrossAccountAccessRole>))]
public sealed class XAmzTargetDescribeCrossAccountAccessRole : OpenStringEnum<XAmzTargetDescribeCrossAccountAccessRole>
{
    private XAmzTargetDescribeCrossAccountAccessRole(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeCrossAccountAccessRole InspectorServiceDescribeCrossAccountAccessRole = new(
        "InspectorService.DescribeCrossAccountAccessRole");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceDescribeCrossAccountAccessRole,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                InspectorServiceDescribeCrossAccountAccessRole => onInspectorServiceDescribeCrossAccountAccessRole(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceDescribeCrossAccountAccessRole, Action<string> otherwise)
    {
        if (this == InspectorServiceDescribeCrossAccountAccessRole) onInspectorServiceDescribeCrossAccountAccessRole();
        else otherwise(Value);
    }
}
