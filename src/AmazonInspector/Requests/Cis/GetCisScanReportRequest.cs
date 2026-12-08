using AmazonInspector.Models;

namespace AmazonInspector.Requests.Cis;

/// <summary>
/// The inputs of the GetCisScanReport operation.
/// </summary>
public sealed record GetCisScanReportRequest
{
    public CisScanReportGetRequest? Body { get; init; }
}
