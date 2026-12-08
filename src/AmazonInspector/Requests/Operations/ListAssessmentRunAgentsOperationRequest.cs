using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the ListAssessmentRunAgents operation.
/// </summary>
public sealed record ListAssessmentRunAgentsOperationRequest
{
    public required XAmzTargetListAssessmentRunAgents XAmzTarget { get; init; }
}
