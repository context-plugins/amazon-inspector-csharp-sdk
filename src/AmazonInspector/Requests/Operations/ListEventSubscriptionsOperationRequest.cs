using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the ListEventSubscriptions operation.
/// </summary>
public sealed record ListEventSubscriptionsOperationRequest
{
    public required XAmzTargetListEventSubscriptions XAmzTarget { get; init; }
}
