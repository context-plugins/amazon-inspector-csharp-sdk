using AmazonInspector.Models;

namespace AmazonInspector.Requests.Codesecurity;

/// <summary>
/// The inputs of the CreateCodeSecurityScanConfiguration operation.
/// </summary>
public sealed record CreateCodeSecurityScanConfigurationRequest
{
    public CodesecurityScanConfigurationCreateRequest? Body { get; init; }
}
