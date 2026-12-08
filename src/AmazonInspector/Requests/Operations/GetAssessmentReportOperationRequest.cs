using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the GetAssessmentReport operation.
/// </summary>
public sealed record GetAssessmentReportOperationRequest
{
    public required XAmzTargetGetAssessmentReport XAmzTarget { get; init; }
}
