using AmazonInspector.Models;

namespace AmazonInspector.Requests.ConnectorApi;

/// <summary>
/// The inputs of the CreateConnector operation.
/// </summary>
public sealed record CreateConnectorRequest
{
    public ConnectorCreateRequest? Body { get; init; }
}
