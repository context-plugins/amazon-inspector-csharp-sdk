using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.AssessmentTemplateApi;

/// <summary>
/// The inputs of the DeleteAssessmentTemplate operation.
/// </summary>
public sealed record DeleteAssessmentTemplateOperationRequest
{
    public required XAmzTargetDeleteAssessmentTemplate XAmzTarget { get; init; }
}
