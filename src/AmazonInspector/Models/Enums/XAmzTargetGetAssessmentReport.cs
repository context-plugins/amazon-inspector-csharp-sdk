using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetAssessmentReport>))]
public sealed class XAmzTargetGetAssessmentReport : OpenStringEnum<XAmzTargetGetAssessmentReport>
{
    private XAmzTargetGetAssessmentReport(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetAssessmentReport InspectorServiceGetAssessmentReport = new(
        "InspectorService.GetAssessmentReport");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceGetAssessmentReport,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceGetAssessmentReport => onInspectorServiceGetAssessmentReport(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceGetAssessmentReport, Action<string> otherwise)
    {
        if (this == InspectorServiceGetAssessmentReport) onInspectorServiceGetAssessmentReport();
        else otherwise(Value);
    }
}
