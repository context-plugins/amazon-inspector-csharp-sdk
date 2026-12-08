using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTarget>))]
public sealed class XAmzTarget : OpenStringEnum<XAmzTarget>
{
    private XAmzTarget(string value) : base(value)
    {
    }

    public static readonly XAmzTarget InspectorServiceDeleteAssessmentRun = new("InspectorService.DeleteAssessmentRun");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceDeleteAssessmentRun,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == InspectorServiceDeleteAssessmentRun => onInspectorServiceDeleteAssessmentRun(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceDeleteAssessmentRun, Action<string> otherwise)
    {
        if (this == InspectorServiceDeleteAssessmentRun) onInspectorServiceDeleteAssessmentRun();
        else otherwise(Value);
    }
}
