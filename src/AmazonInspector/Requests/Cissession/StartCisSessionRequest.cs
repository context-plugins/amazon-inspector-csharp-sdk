using AmazonInspector.Models;

namespace AmazonInspector.Requests.Cissession;

/// <summary>
/// The inputs of the StartCisSession operation.
/// </summary>
public sealed record StartCisSessionRequest
{
    public CissessionStartRequest? Body { get; init; }
}
