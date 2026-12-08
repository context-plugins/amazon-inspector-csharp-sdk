using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRemoveAttributesFromFindings>))]
public sealed class XAmzTargetRemoveAttributesFromFindings : OpenStringEnum<XAmzTargetRemoveAttributesFromFindings>
{
    private XAmzTargetRemoveAttributesFromFindings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRemoveAttributesFromFindings InspectorServiceRemoveAttributesFromFindings = new(
        "InspectorService.RemoveAttributesFromFindings");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceRemoveAttributesFromFindings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                InspectorServiceRemoveAttributesFromFindings => onInspectorServiceRemoveAttributesFromFindings(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceRemoveAttributesFromFindings, Action<string> otherwise)
    {
        if (this == InspectorServiceRemoveAttributesFromFindings) onInspectorServiceRemoveAttributesFromFindings();
        else otherwise(Value);
    }
}
