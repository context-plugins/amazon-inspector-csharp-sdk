using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetExclusionsPreview>))]
public sealed class XAmzTargetGetExclusionsPreview : OpenStringEnum<XAmzTargetGetExclusionsPreview>
{
    private XAmzTargetGetExclusionsPreview(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetExclusionsPreview InspectorServiceGetExclusionsPreview = new(
        "InspectorService.GetExclusionsPreview");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceGetExclusionsPreview,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceGetExclusionsPreview => onInspectorServiceGetExclusionsPreview(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceGetExclusionsPreview, Action<string> otherwise)
    {
        if (this == InspectorServiceGetExclusionsPreview) onInspectorServiceGetExclusionsPreview();
        else otherwise(Value);
    }
}
