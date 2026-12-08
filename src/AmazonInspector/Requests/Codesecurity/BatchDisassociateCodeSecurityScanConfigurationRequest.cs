using AmazonInspector.Models;

namespace AmazonInspector.Requests.Codesecurity;

/// <summary>
/// The inputs of the BatchDisassociateCodeSecurityScanConfiguration operation.
/// </summary>
public sealed record BatchDisassociateCodeSecurityScanConfigurationRequest
{
    public CodesecurityScanConfigurationBatchDisassociateRequest? Body { get; init; }
}
