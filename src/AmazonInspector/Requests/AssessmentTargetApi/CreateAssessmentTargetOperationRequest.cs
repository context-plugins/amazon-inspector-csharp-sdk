using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.AssessmentTargetApi;

/// <summary>
/// The inputs of the CreateAssessmentTarget operation.
/// </summary>
public sealed record CreateAssessmentTargetOperationRequest
{
    public required XAmzTargetInspector2AssessmentTargetApi XAmzTarget { get; init; }
}
