using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListFindings>))]
public sealed class XAmzTargetListFindings : OpenStringEnum<XAmzTargetListFindings>
{
    private XAmzTargetListFindings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListFindings InspectorServiceListFindings = new("InspectorService.ListFindings");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceListFindings, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceListFindings => onInspectorServiceListFindings(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceListFindings, Action<string> otherwise)
    {
        if (this == InspectorServiceListFindings) onInspectorServiceListFindings();
        else otherwise(Value);
    }
}
