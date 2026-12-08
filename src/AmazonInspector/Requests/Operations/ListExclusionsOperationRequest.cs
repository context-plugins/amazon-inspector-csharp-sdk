using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the ListExclusions operation.
/// </summary>
public sealed record ListExclusionsOperationRequest
{
    public required XAmzTargetListExclusions XAmzTarget { get; init; }
}
