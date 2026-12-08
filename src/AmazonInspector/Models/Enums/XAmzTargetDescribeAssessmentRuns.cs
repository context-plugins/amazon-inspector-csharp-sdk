using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAssessmentRuns>))]
public sealed class XAmzTargetDescribeAssessmentRuns : OpenStringEnum<XAmzTargetDescribeAssessmentRuns>
{
    private XAmzTargetDescribeAssessmentRuns(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAssessmentRuns InspectorServiceDescribeAssessmentRuns = new(
        "InspectorService.DescribeAssessmentRuns");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceDescribeAssessmentRuns,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceDescribeAssessmentRuns => onInspectorServiceDescribeAssessmentRuns(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceDescribeAssessmentRuns, Action<string> otherwise)
    {
        if (this == InspectorServiceDescribeAssessmentRuns) onInspectorServiceDescribeAssessmentRuns();
        else otherwise(Value);
    }
}
