using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAssessmentRuns>))]
public sealed class XAmzTargetListAssessmentRuns : OpenStringEnum<XAmzTargetListAssessmentRuns>
{
    private XAmzTargetListAssessmentRuns(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAssessmentRuns InspectorServiceListAssessmentRuns = new(
        "InspectorService.ListAssessmentRuns");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceListAssessmentRuns,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceListAssessmentRuns => onInspectorServiceListAssessmentRuns(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceListAssessmentRuns, Action<string> otherwise)
    {
        if (this == InspectorServiceListAssessmentRuns) onInspectorServiceListAssessmentRuns();
        else otherwise(Value);
    }
}
