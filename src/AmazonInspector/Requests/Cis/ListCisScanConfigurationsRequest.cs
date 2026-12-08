using AmazonInspector.Models;

namespace AmazonInspector.Requests.Cis;

/// <summary>
/// The inputs of the ListCisScanConfigurations operation.
/// </summary>
public sealed record ListCisScanConfigurationsRequest
{
    public CisScanConfigurationListRequest? Body { get; init; }
}
