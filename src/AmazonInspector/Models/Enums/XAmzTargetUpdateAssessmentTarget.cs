using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateAssessmentTarget>))]
public sealed class XAmzTargetUpdateAssessmentTarget : OpenStringEnum<XAmzTargetUpdateAssessmentTarget>
{
    private XAmzTargetUpdateAssessmentTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateAssessmentTarget InspectorServiceUpdateAssessmentTarget = new(
        "InspectorService.UpdateAssessmentTarget");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceUpdateAssessmentTarget,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceUpdateAssessmentTarget => onInspectorServiceUpdateAssessmentTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceUpdateAssessmentTarget, Action<string> otherwise)
    {
        if (this == InspectorServiceUpdateAssessmentTarget) onInspectorServiceUpdateAssessmentTarget();
        else otherwise(Value);
    }
}
