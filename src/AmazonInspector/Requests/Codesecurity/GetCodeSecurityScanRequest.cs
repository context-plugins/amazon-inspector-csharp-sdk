using AmazonInspector.Models;

namespace AmazonInspector.Requests.Codesecurity;

/// <summary>
/// The inputs of the GetCodeSecurityScan operation.
/// </summary>
public sealed record GetCodeSecurityScanRequest
{
    public CodesecurityScanGetRequest? Body { get; init; }
}
