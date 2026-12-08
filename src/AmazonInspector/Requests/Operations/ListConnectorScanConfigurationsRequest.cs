using AmazonInspector.Models;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the ListConnectorScanConfigurations operation.
/// </summary>
public sealed record ListConnectorScanConfigurationsRequest
{
    public ConnectorscanconfigurationsListRequest? Body { get; init; }
}
