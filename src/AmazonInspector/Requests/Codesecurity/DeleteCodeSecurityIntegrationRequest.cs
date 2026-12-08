using AmazonInspector.Models;

namespace AmazonInspector.Requests.Codesecurity;

/// <summary>
/// The inputs of the DeleteCodeSecurityIntegration operation.
/// </summary>
public sealed record DeleteCodeSecurityIntegrationRequest
{
    public CodesecurityIntegrationDeleteRequest? Body { get; init; }
}
