using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.AssessmentTemplateApi;

/// <summary>
/// The inputs of the ListAssessmentTemplates operation.
/// </summary>
public sealed record ListAssessmentTemplatesOperationRequest
{
    public required XAmzTargetListAssessmentTemplates XAmzTarget { get; init; }
}
