using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.AssessmentRunApi;

/// <summary>
/// The inputs of the DeleteAssessmentRun operation.
/// </summary>
public sealed record DeleteAssessmentRunOperationRequest
{
    public required XAmzTarget XAmzTarget { get; init; }
}
