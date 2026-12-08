using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSetTagsForResource>))]
public sealed class XAmzTargetSetTagsForResource : OpenStringEnum<XAmzTargetSetTagsForResource>
{
    private XAmzTargetSetTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSetTagsForResource InspectorServiceSetTagsForResource = new(
        "InspectorService.SetTagsForResource");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceSetTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceSetTagsForResource => onInspectorServiceSetTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceSetTagsForResource, Action<string> otherwise)
    {
        if (this == InspectorServiceSetTagsForResource) onInspectorServiceSetTagsForResource();
        else otherwise(Value);
    }
}
