using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetInspector2OperationsApi>))]
public sealed class XAmzTargetInspector2OperationsApi : OpenStringEnum<XAmzTargetInspector2OperationsApi>
{
    private XAmzTargetInspector2OperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetInspector2OperationsApi InspectorServicePreviewAgents = new(
        "InspectorService.PreviewAgents");

    public TResult Match<TResult>(Func<TResult> onInspectorServicePreviewAgents, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServicePreviewAgents => onInspectorServicePreviewAgents(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServicePreviewAgents, Action<string> otherwise)
    {
        if (this == InspectorServicePreviewAgents) onInspectorServicePreviewAgents();
        else otherwise(Value);
    }
}
