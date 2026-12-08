using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.AssessmentTemplateApi;

/// <summary>
/// The inputs of the CreateAssessmentTemplate operation.
/// </summary>
public sealed record CreateAssessmentTemplateOperationRequest
{
    public required XAmzTargetInspector2AssessmentTemplateApi XAmzTarget { get; init; }
}
