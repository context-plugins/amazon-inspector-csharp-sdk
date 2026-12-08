using AmazonInspector.Models;

namespace AmazonInspector.Requests.Cis;

/// <summary>
/// The inputs of the CreateCisScanConfiguration operation.
/// </summary>
public sealed record CreateCisScanConfigurationRequest
{
    public CisScanConfigurationCreateRequest? Body { get; init; }
}
