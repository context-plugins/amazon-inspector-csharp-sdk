using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUnsubscribeFromEvent>))]
public sealed class XAmzTargetUnsubscribeFromEvent : OpenStringEnum<XAmzTargetUnsubscribeFromEvent>
{
    private XAmzTargetUnsubscribeFromEvent(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUnsubscribeFromEvent InspectorServiceUnsubscribeFromEvent = new(
        "InspectorService.UnsubscribeFromEvent");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceUnsubscribeFromEvent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceUnsubscribeFromEvent => onInspectorServiceUnsubscribeFromEvent(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceUnsubscribeFromEvent, Action<string> otherwise)
    {
        if (this == InspectorServiceUnsubscribeFromEvent) onInspectorServiceUnsubscribeFromEvent();
        else otherwise(Value);
    }
}
