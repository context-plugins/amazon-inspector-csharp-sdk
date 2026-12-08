using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListEventSubscriptions>))]
public sealed class XAmzTargetListEventSubscriptions : OpenStringEnum<XAmzTargetListEventSubscriptions>
{
    private XAmzTargetListEventSubscriptions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListEventSubscriptions InspectorServiceListEventSubscriptions = new(
        "InspectorService.ListEventSubscriptions");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceListEventSubscriptions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceListEventSubscriptions => onInspectorServiceListEventSubscriptions(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceListEventSubscriptions, Action<string> otherwise)
    {
        if (this == InspectorServiceListEventSubscriptions) onInspectorServiceListEventSubscriptions();
        else otherwise(Value);
    }
}
