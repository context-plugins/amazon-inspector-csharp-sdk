using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateResourceGroup>))]
public sealed class XAmzTargetCreateResourceGroup : OpenStringEnum<XAmzTargetCreateResourceGroup>
{
    private XAmzTargetCreateResourceGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateResourceGroup InspectorServiceCreateResourceGroup = new(
        "InspectorService.CreateResourceGroup");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceCreateResourceGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceCreateResourceGroup => onInspectorServiceCreateResourceGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceCreateResourceGroup, Action<string> otherwise)
    {
        if (this == InspectorServiceCreateResourceGroup) onInspectorServiceCreateResourceGroup();
        else otherwise(Value);
    }
}
