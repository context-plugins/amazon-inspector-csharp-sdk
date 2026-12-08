using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.AssessmentTargetApi;

/// <summary>
/// The inputs of the UpdateAssessmentTarget operation.
/// </summary>
public sealed record UpdateAssessmentTargetOperationRequest
{
    public required XAmzTargetUpdateAssessmentTarget XAmzTarget { get; init; }
}
