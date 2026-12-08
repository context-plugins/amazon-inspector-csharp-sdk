using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.AssessmentTemplateApi;

/// <summary>
/// The inputs of the DescribeAssessmentTemplates operation.
/// </summary>
public sealed record DescribeAssessmentTemplatesOperationRequest
{
    public required XAmzTargetDescribeAssessmentTemplates XAmzTarget { get; init; }
}
