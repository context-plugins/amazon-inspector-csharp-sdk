using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAssessmentTemplates>))]
public sealed class XAmzTargetListAssessmentTemplates : OpenStringEnum<XAmzTargetListAssessmentTemplates>
{
    private XAmzTargetListAssessmentTemplates(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAssessmentTemplates InspectorServiceListAssessmentTemplates = new(
        "InspectorService.ListAssessmentTemplates");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceListAssessmentTemplates,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceListAssessmentTemplates => onInspectorServiceListAssessmentTemplates(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceListAssessmentTemplates, Action<string> otherwise)
    {
        if (this == InspectorServiceListAssessmentTemplates) onInspectorServiceListAssessmentTemplates();
        else otherwise(Value);
    }
}
