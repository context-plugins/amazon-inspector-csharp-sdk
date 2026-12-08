using AmazonInspector.Models;

namespace AmazonInspector.Requests.Enable;

/// <summary>
/// The inputs of the EnableInvoke operation.
/// </summary>
public sealed record EnableOperationRequest
{
    public EnableRequest? Body { get; init; }
}
