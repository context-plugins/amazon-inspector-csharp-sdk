using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the DescribeResourceGroups operation.
/// </summary>
public sealed record DescribeResourceGroupsOperationRequest
{
    public required XAmzTargetDescribeResourceGroups XAmzTarget { get; init; }
}
