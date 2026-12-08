using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.AssessmentRunApi;

/// <summary>
/// The inputs of the StopAssessmentRun operation.
/// </summary>
public sealed record StopAssessmentRunOperationRequest
{
    public required XAmzTargetStopAssessmentRun XAmzTarget { get; init; }
}
