using AmazonInspector.Models;

namespace AmazonInspector.Requests.ConnectorApi;

/// <summary>
/// The inputs of the UpdateConnector operation.
/// </summary>
public sealed record UpdateConnectorRequest
{
    public ConnectorUpdateRequest? Body { get; init; }
}
