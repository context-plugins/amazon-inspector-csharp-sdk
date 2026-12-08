using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the DescribeExclusions operation.
/// </summary>
public sealed record DescribeExclusionsOperationRequest
{
    public required XAmzTargetDescribeExclusions XAmzTarget { get; init; }
}
