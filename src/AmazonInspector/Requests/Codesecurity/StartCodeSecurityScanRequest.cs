using AmazonInspector.Models;

namespace AmazonInspector.Requests.Codesecurity;

/// <summary>
/// The inputs of the StartCodeSecurityScan operation.
/// </summary>
public sealed record StartCodeSecurityScanRequest
{
    public CodesecurityScanStartRequest? Body { get; init; }
}
