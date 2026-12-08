using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAssessmentTargets>))]
public sealed class XAmzTargetListAssessmentTargets : OpenStringEnum<XAmzTargetListAssessmentTargets>
{
    private XAmzTargetListAssessmentTargets(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAssessmentTargets InspectorServiceListAssessmentTargets = new(
        "InspectorService.ListAssessmentTargets");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceListAssessmentTargets,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceListAssessmentTargets => onInspectorServiceListAssessmentTargets(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceListAssessmentTargets, Action<string> otherwise)
    {
        if (this == InspectorServiceListAssessmentTargets) onInspectorServiceListAssessmentTargets();
        else otherwise(Value);
    }
}
