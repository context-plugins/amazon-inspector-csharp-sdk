using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the CreateResourceGroup operation.
/// </summary>
public sealed record CreateResourceGroupOperationRequest
{
    public required XAmzTargetCreateResourceGroup XAmzTarget { get; init; }
}
