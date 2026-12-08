using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetInspector2TagsApi>))]
public sealed class XAmzTargetInspector2TagsApi : OpenStringEnum<XAmzTargetInspector2TagsApi>
{
    private XAmzTargetInspector2TagsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetInspector2TagsApi InspectorServiceListTagsForResource = new(
        "InspectorService.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceListTagsForResource => onInspectorServiceListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceListTagsForResource, Action<string> otherwise)
    {
        if (this == InspectorServiceListTagsForResource) onInspectorServiceListTagsForResource();
        else otherwise(Value);
    }
}
