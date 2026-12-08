using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.AssessmentTargetApi;

/// <summary>
/// The inputs of the DeleteAssessmentTarget operation.
/// </summary>
public sealed record DeleteAssessmentTargetOperationRequest
{
    public required XAmzTargetDeleteAssessmentTarget XAmzTarget { get; init; }
}
