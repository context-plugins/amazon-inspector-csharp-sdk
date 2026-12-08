using AmazonInspector.Models;

namespace AmazonInspector.Requests.Codesecurity;

/// <summary>
/// The inputs of the UpdateCodeSecurityScanConfiguration operation.
/// </summary>
public sealed record UpdateCodeSecurityScanConfigurationRequest
{
    public CodesecurityScanConfigurationUpdateRequest? Body { get; init; }
}
