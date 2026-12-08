using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.AssessmentTargetApi;

/// <summary>
/// The inputs of the ListAssessmentTargets operation.
/// </summary>
public sealed record ListAssessmentTargetsOperationRequest
{
    public required XAmzTargetListAssessmentTargets XAmzTarget { get; init; }
}
