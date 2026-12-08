using AmazonInspector.Models;

namespace AmazonInspector.Requests.Codesecurity;

/// <summary>
/// The inputs of the GetCodeSecurityScanConfiguration operation.
/// </summary>
public sealed record GetCodeSecurityScanConfigurationRequest
{
    public CodesecurityScanConfigurationGetRequest? Body { get; init; }
}
