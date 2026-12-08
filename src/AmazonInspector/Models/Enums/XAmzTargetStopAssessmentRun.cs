using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopAssessmentRun>))]
public sealed class XAmzTargetStopAssessmentRun : OpenStringEnum<XAmzTargetStopAssessmentRun>
{
    private XAmzTargetStopAssessmentRun(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopAssessmentRun InspectorServiceStopAssessmentRun = new(
        "InspectorService.StopAssessmentRun");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceStopAssessmentRun, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceStopAssessmentRun => onInspectorServiceStopAssessmentRun(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceStopAssessmentRun, Action<string> otherwise)
    {
        if (this == InspectorServiceStopAssessmentRun) onInspectorServiceStopAssessmentRun();
        else otherwise(Value);
    }
}
