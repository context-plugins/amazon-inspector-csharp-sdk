using AmazonInspector.Models;

namespace AmazonInspector.Requests.Scanning;

/// <summary>
/// The inputs of the Disable2 operation.
/// </summary>
public sealed record Disable2Request
{
    public DisableRequest? Body { get; init; }
}
