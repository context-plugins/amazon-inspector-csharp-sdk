using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the AddAttributesToFindings operation.
/// </summary>
public sealed record AddAttributesToFindingsOperationRequest
{
    public required XAmzTargetAddAttributesToFindings XAmzTarget { get; init; }
}
