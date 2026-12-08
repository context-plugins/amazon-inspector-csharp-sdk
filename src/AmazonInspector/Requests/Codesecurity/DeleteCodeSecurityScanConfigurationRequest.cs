using AmazonInspector.Models;

namespace AmazonInspector.Requests.Codesecurity;

/// <summary>
/// The inputs of the DeleteCodeSecurityScanConfiguration operation.
/// </summary>
public sealed record DeleteCodeSecurityScanConfigurationRequest
{
    public CodesecurityScanConfigurationDeleteRequest? Body { get; init; }
}
