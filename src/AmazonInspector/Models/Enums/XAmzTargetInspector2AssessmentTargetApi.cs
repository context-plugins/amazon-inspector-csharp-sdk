using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetInspector2AssessmentTargetApi>))]
public sealed class XAmzTargetInspector2AssessmentTargetApi : OpenStringEnum<XAmzTargetInspector2AssessmentTargetApi>
{
    private XAmzTargetInspector2AssessmentTargetApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetInspector2AssessmentTargetApi InspectorServiceCreateAssessmentTarget = new(
        "InspectorService.CreateAssessmentTarget");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceCreateAssessmentTarget,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceCreateAssessmentTarget => onInspectorServiceCreateAssessmentTarget(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceCreateAssessmentTarget, Action<string> otherwise)
    {
        if (this == InspectorServiceCreateAssessmentTarget) onInspectorServiceCreateAssessmentTarget();
        else otherwise(Value);
    }
}
