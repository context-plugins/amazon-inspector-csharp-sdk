using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateExclusionsPreview>))]
public sealed class XAmzTargetCreateExclusionsPreview : OpenStringEnum<XAmzTargetCreateExclusionsPreview>
{
    private XAmzTargetCreateExclusionsPreview(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateExclusionsPreview InspectorServiceCreateExclusionsPreview = new(
        "InspectorService.CreateExclusionsPreview");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceCreateExclusionsPreview,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceCreateExclusionsPreview => onInspectorServiceCreateExclusionsPreview(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceCreateExclusionsPreview, Action<string> otherwise)
    {
        if (this == InspectorServiceCreateExclusionsPreview) onInspectorServiceCreateExclusionsPreview();
        else otherwise(Value);
    }
}
