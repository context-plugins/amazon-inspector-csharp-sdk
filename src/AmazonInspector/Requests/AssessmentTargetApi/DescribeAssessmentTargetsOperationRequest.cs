using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.AssessmentTargetApi;

/// <summary>
/// The inputs of the DescribeAssessmentTargets operation.
/// </summary>
public sealed record DescribeAssessmentTargetsOperationRequest
{
    public required XAmzTargetDescribeAssessmentTargets XAmzTarget { get; init; }
}
