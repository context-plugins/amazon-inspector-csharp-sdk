using AmazonInspector.Models;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the UpdateConnectorScanConfiguration operation.
/// </summary>
public sealed record UpdateConnectorScanConfigurationRequest
{
    public ConnectorscanconfigurationUpdateRequest? Body { get; init; }
}
