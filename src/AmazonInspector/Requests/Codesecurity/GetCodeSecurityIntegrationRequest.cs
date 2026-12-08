using AmazonInspector.Models;

namespace AmazonInspector.Requests.Codesecurity;

/// <summary>
/// The inputs of the GetCodeSecurityIntegration operation.
/// </summary>
public sealed record GetCodeSecurityIntegrationRequest
{
    public CodesecurityIntegrationGetRequest? Body { get; init; }
}
