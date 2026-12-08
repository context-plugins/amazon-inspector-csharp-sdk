using AmazonInspector.Models;

namespace AmazonInspector.Requests.Scanning;

/// <summary>
/// The inputs of the Enable2 operation.
/// </summary>
public sealed record Enable2Request
{
    public EnableRequest? Body { get; init; }
}
