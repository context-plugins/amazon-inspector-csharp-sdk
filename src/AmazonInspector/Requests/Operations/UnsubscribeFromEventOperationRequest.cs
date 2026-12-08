using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the UnsubscribeFromEvent operation.
/// </summary>
public sealed record UnsubscribeFromEventOperationRequest
{
    public required XAmzTargetUnsubscribeFromEvent XAmzTarget { get; init; }
}
