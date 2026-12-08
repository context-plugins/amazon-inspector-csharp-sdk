using AmazonInspector.Models;

namespace AmazonInspector.Requests.ConnectorApi;

/// <summary>
/// The inputs of the DeleteConnector operation.
/// </summary>
public sealed record DeleteConnectorRequest
{
    public ConnectorDeleteRequest? Body { get; init; }
}
