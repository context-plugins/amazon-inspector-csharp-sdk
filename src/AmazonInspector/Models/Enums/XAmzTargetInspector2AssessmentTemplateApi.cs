using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetInspector2AssessmentTemplateApi>))]
public sealed class XAmzTargetInspector2AssessmentTemplateApi : OpenStringEnum<XAmzTargetInspector2AssessmentTemplateApi>
{
    private XAmzTargetInspector2AssessmentTemplateApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetInspector2AssessmentTemplateApi InspectorServiceCreateAssessmentTemplate = new(
        "InspectorService.CreateAssessmentTemplate");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceCreateAssessmentTemplate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceCreateAssessmentTemplate => onInspectorServiceCreateAssessmentTemplate(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceCreateAssessmentTemplate, Action<string> otherwise)
    {
        if (this == InspectorServiceCreateAssessmentTemplate) onInspectorServiceCreateAssessmentTemplate();
        else otherwise(Value);
    }
}
