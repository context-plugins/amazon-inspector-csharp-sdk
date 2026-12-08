using AmazonInspector.Models;

namespace AmazonInspector.Requests.Cis;

/// <summary>
/// The inputs of the DeleteCisScanConfiguration operation.
/// </summary>
public sealed record DeleteCisScanConfigurationRequest
{
    public DeleteCisScanConfigurationResponse? Body { get; init; }
}
