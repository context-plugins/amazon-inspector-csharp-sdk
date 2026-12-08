using AmazonInspector.Models;

namespace AmazonInspector.Requests.Codesecurity;

/// <summary>
/// The inputs of the BatchAssociateCodeSecurityScanConfiguration operation.
/// </summary>
public sealed record BatchAssociateCodeSecurityScanConfigurationRequest
{
    public CodesecurityScanConfigurationBatchAssociateRequest? Body { get; init; }
}
