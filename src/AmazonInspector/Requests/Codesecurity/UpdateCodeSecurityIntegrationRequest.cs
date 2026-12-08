using AmazonInspector.Models;

namespace AmazonInspector.Requests.Codesecurity;

/// <summary>
/// The inputs of the UpdateCodeSecurityIntegration operation.
/// </summary>
public sealed record UpdateCodeSecurityIntegrationRequest
{
    public CodesecurityIntegrationUpdateRequest? Body { get; init; }
}
