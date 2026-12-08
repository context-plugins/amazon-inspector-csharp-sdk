using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAssessmentRunAgents>))]
public sealed class XAmzTargetListAssessmentRunAgents : OpenStringEnum<XAmzTargetListAssessmentRunAgents>
{
    private XAmzTargetListAssessmentRunAgents(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAssessmentRunAgents InspectorServiceListAssessmentRunAgents = new(
        "InspectorService.ListAssessmentRunAgents");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceListAssessmentRunAgents,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceListAssessmentRunAgents => onInspectorServiceListAssessmentRunAgents(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceListAssessmentRunAgents, Action<string> otherwise)
    {
        if (this == InspectorServiceListAssessmentRunAgents) onInspectorServiceListAssessmentRunAgents();
        else otherwise(Value);
    }
}
