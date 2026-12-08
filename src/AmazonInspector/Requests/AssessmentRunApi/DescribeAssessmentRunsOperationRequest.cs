using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.AssessmentRunApi;

/// <summary>
/// The inputs of the DescribeAssessmentRuns operation.
/// </summary>
public sealed record DescribeAssessmentRunsOperationRequest
{
    public required XAmzTargetDescribeAssessmentRuns XAmzTarget { get; init; }
}
