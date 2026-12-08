using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartAssessmentRun>))]
public sealed class XAmzTargetStartAssessmentRun : OpenStringEnum<XAmzTargetStartAssessmentRun>
{
    private XAmzTargetStartAssessmentRun(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartAssessmentRun InspectorServiceStartAssessmentRun = new(
        "InspectorService.StartAssessmentRun");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceStartAssessmentRun,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceStartAssessmentRun => onInspectorServiceStartAssessmentRun(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceStartAssessmentRun, Action<string> otherwise)
    {
        if (this == InspectorServiceStartAssessmentRun) onInspectorServiceStartAssessmentRun();
        else otherwise(Value);
    }
}
