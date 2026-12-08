using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListExclusions>))]
public sealed class XAmzTargetListExclusions : OpenStringEnum<XAmzTargetListExclusions>
{
    private XAmzTargetListExclusions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListExclusions InspectorServiceListExclusions = new(
        "InspectorService.ListExclusions");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceListExclusions, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceListExclusions => onInspectorServiceListExclusions(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceListExclusions, Action<string> otherwise)
    {
        if (this == InspectorServiceListExclusions) onInspectorServiceListExclusions();
        else otherwise(Value);
    }
}
