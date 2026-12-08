using AmazonInspector.Models;

namespace AmazonInspector.Requests.Disable;

/// <summary>
/// The inputs of the DisableInvoke operation.
/// </summary>
public sealed record DisableOperationRequest
{
    public DisableRequest? Body { get; init; }
}
