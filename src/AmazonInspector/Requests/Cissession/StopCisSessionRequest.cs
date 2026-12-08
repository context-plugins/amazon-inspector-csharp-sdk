using AmazonInspector.Models;

namespace AmazonInspector.Requests.Cissession;

/// <summary>
/// The inputs of the StopCisSession operation.
/// </summary>
public sealed record StopCisSessionRequest
{
    public CissessionStopRequest? Body { get; init; }
}
