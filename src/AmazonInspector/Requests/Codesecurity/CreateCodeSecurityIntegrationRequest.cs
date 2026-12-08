using AmazonInspector.Models;

namespace AmazonInspector.Requests.Codesecurity;

/// <summary>
/// The inputs of the CreateCodeSecurityIntegration operation.
/// </summary>
public sealed record CreateCodeSecurityIntegrationRequest
{
    public CodesecurityIntegrationCreateRequest? Body { get; init; }
}
