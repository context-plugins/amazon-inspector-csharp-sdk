using AmazonInspector.Models;

namespace AmazonInspector.Requests.ConnectorApi;

/// <summary>
/// The inputs of the ListConnectors operation.
/// </summary>
public sealed record ListConnectorsRequest
{
    public ConnectorListRequest? Body { get; init; }
}
