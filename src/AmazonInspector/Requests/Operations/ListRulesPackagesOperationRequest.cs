using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the ListRulesPackages operation.
/// </summary>
public sealed record ListRulesPackagesOperationRequest
{
    public required XAmzTargetListRulesPackages XAmzTarget { get; init; }
}
