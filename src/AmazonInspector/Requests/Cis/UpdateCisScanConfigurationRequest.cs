using AmazonInspector.Models;

namespace AmazonInspector.Requests.Cis;

/// <summary>
/// The inputs of the UpdateCisScanConfiguration operation.
/// </summary>
public sealed record UpdateCisScanConfigurationRequest
{
    public CisScanConfigurationUpdateRequest? Body { get; init; }
}
