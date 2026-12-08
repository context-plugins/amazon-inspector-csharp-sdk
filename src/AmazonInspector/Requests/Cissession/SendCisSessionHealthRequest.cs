using AmazonInspector.Models;

namespace AmazonInspector.Requests.Cissession;

/// <summary>
/// The inputs of the SendCisSessionHealth operation.
/// </summary>
public sealed record SendCisSessionHealthRequest
{
    public CissessionHealthSendRequest? Body { get; init; }
}
