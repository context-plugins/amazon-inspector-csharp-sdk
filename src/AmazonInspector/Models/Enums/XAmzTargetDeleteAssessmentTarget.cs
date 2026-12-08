using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteAssessmentTarget>))]
public sealed class XAmzTargetDeleteAssessmentTarget : OpenStringEnum<XAmzTargetDeleteAssessmentTarget>
{
    private XAmzTargetDeleteAssessmentTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteAssessmentTarget InspectorServiceDeleteAssessmentTarget = new(
        "InspectorService.DeleteAssessmentTarget");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceDeleteAssessmentTarget,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceDeleteAssessmentTarget => onInspectorServiceDeleteAssessmentTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceDeleteAssessmentTarget, Action<string> otherwise)
    {
        if (this == InspectorServiceDeleteAssessmentTarget) onInspectorServiceDeleteAssessmentTarget();
        else otherwise(Value);
    }
}
