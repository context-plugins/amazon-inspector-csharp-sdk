using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAddAttributesToFindings>))]
public sealed class XAmzTargetAddAttributesToFindings : OpenStringEnum<XAmzTargetAddAttributesToFindings>
{
    private XAmzTargetAddAttributesToFindings(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAddAttributesToFindings InspectorServiceAddAttributesToFindings = new(
        "InspectorService.AddAttributesToFindings");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceAddAttributesToFindings,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceAddAttributesToFindings => onInspectorServiceAddAttributesToFindings(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceAddAttributesToFindings, Action<string> otherwise)
    {
        if (this == InspectorServiceAddAttributesToFindings) onInspectorServiceAddAttributesToFindings();
        else otherwise(Value);
    }
}
