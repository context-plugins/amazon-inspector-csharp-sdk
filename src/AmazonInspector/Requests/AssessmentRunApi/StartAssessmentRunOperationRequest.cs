using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.AssessmentRunApi;

/// <summary>
/// The inputs of the StartAssessmentRun operation.
/// </summary>
public sealed record StartAssessmentRunOperationRequest
{
    public required XAmzTargetStartAssessmentRun XAmzTarget { get; init; }
}
