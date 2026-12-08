using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.AssessmentRunApi;

/// <summary>
/// The inputs of the ListAssessmentRuns operation.
/// </summary>
public sealed record ListAssessmentRunsOperationRequest
{
    public required XAmzTargetListAssessmentRuns XAmzTarget { get; init; }
}
