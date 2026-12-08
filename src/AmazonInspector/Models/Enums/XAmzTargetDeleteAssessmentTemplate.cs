using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteAssessmentTemplate>))]
public sealed class XAmzTargetDeleteAssessmentTemplate : OpenStringEnum<XAmzTargetDeleteAssessmentTemplate>
{
    private XAmzTargetDeleteAssessmentTemplate(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteAssessmentTemplate InspectorServiceDeleteAssessmentTemplate = new(
        "InspectorService.DeleteAssessmentTemplate");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceDeleteAssessmentTemplate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceDeleteAssessmentTemplate => onInspectorServiceDeleteAssessmentTemplate(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceDeleteAssessmentTemplate, Action<string> otherwise)
    {
        if (this == InspectorServiceDeleteAssessmentTemplate) onInspectorServiceDeleteAssessmentTemplate();
        else otherwise(Value);
    }
}
