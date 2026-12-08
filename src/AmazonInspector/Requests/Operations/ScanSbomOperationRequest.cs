using AmazonInspector.Models;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the ScanSbom operation.
/// </summary>
public sealed record ScanSbomOperationRequest
{
    public ScanSbomRequest? Body { get; init; }
}
