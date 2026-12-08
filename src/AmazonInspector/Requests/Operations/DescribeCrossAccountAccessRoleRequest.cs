using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the DescribeCrossAccountAccessRole operation.
/// </summary>
public sealed record DescribeCrossAccountAccessRoleRequest
{
    public required XAmzTargetDescribeCrossAccountAccessRole XAmzTarget { get; init; }
}
