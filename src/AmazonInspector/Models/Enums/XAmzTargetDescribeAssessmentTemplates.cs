using System;
using System.Text.Json.Serialization;
using AmazonInspector.Core.Enum;

namespace AmazonInspector.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeAssessmentTemplates>))]
public sealed class XAmzTargetDescribeAssessmentTemplates : OpenStringEnum<XAmzTargetDescribeAssessmentTemplates>
{
    private XAmzTargetDescribeAssessmentTemplates(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeAssessmentTemplates InspectorServiceDescribeAssessmentTemplates = new(
        "InspectorService.DescribeAssessmentTemplates");

    public TResult Match<TResult>(Func<TResult> onInspectorServiceDescribeAssessmentTemplates,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                InspectorServiceDescribeAssessmentTemplates => onInspectorServiceDescribeAssessmentTemplates(),
            _ => otherwise(Value)
        };

    public void Match(Action onInspectorServiceDescribeAssessmentTemplates, Action<string> otherwise)
    {
        if (this == InspectorServiceDescribeAssessmentTemplates) onInspectorServiceDescribeAssessmentTemplates();
        else otherwise(Value);
    }
}
