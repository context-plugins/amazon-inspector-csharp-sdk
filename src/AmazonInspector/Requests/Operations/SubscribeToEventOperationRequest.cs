using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the SubscribeToEvent operation.
/// </summary>
public sealed record SubscribeToEventOperationRequest
{
    public required XAmzTargetSubscribeToEvent XAmzTarget { get; init; }
}
