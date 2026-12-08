using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetTelemetryMetadata>))]
public sealed class XAmzTargetGetTelemetryMetadata : OpenStringEnum<XAmzTargetGetTelemetryMetadata>
{
    private XAmzTargetGetTelemetryMetadata(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetTelemetryMetadata InspectorServiceGetTelemetryMetadata = new(
        "InspectorService.GetTelemetryMetadata");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceGetTelemetryMetadata,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceGetTelemetryMetadata => onInspectorServiceGetTelemetryMetadata(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceGetTelemetryMetadata, Action<string> otherwise)
    {
        if (this == InspectorServiceGetTelemetryMetadata) onInspectorServiceGetTelemetryMetadata();
        else otherwise(Value);
    }
}
