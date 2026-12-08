using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the RemoveAttributesFromFindings operation.
/// </summary>
public sealed record RemoveAttributesFromFindingsOperationRequest
{
    public required XAmzTargetRemoveAttributesFromFindings XAmzTarget { get; init; }
}
