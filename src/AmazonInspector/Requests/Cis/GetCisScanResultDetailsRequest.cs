using AmazonInspector.Models;

namespace AmazonInspector.Requests.Cis;

/// <summary>
/// The inputs of the GetCisScanResultDetails operation.
/// </summary>
public sealed record GetCisScanResultDetailsRequest
{
    public CisScanResultDetailsGetRequest? Body { get; init; }
}
