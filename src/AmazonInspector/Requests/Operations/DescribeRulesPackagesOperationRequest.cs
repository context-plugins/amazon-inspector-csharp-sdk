using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the DescribeRulesPackages operation.
/// </summary>
public sealed record DescribeRulesPackagesOperationRequest
{
    public required XAmzTargetDescribeRulesPackages XAmzTarget { get; init; }
}
