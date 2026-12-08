using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAssessmentTargets>))]
public sealed class XAmzTargetDescribeAssessmentTargets : OpenStringEnum<XAmzTargetDescribeAssessmentTargets>
{
    private XAmzTargetDescribeAssessmentTargets(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAssessmentTargets InspectorServiceDescribeAssessmentTargets = new(
        "InspectorService.DescribeAssessmentTargets");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceDescribeAssessmentTargets,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceDescribeAssessmentTargets => onInspectorServiceDescribeAssessmentTargets(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceDescribeAssessmentTargets, Action<string> otherwise)
    {
        if (this == InspectorServiceDescribeAssessmentTargets) onInspectorServiceDescribeAssessmentTargets();
        else otherwise(Value);
    }
}
