using AmazonInspector.Models;

namespace AmazonInspector.Requests.Cis;

/// <summary>
/// The inputs of the ListCisScanResultsAggregatedByTargetResource operation.
/// </summary>
public sealed record ListCisScanResultsAggregatedByTargetResourceRequest
{
    public CisScanResultResourceListRequest? Body { get; init; }
}
