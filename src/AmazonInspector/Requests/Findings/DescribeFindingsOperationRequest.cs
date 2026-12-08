using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Findings;

/// <summary>
/// The inputs of the DescribeFindings operation.
/// </summary>
public sealed record DescribeFindingsOperationRequest
{
    public required XAmzTargetInspector2FindingsApi XAmzTarget { get; init; }
}
