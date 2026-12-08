using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSubscribeToEvent>))]
public sealed class XAmzTargetSubscribeToEvent : OpenStringEnum<XAmzTargetSubscribeToEvent>
{
    private XAmzTargetSubscribeToEvent(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSubscribeToEvent InspectorServiceSubscribeToEvent = new(
        "InspectorService.SubscribeToEvent");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceSubscribeToEvent, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceSubscribeToEvent => onInspectorServiceSubscribeToEvent(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceSubscribeToEvent, Action<string> otherwise)
    {
        if (this == InspectorServiceSubscribeToEvent) onInspectorServiceSubscribeToEvent();
        else otherwise(Value);
    }
}
