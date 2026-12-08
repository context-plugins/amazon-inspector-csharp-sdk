using AmazonInspector.Models;

namespace AmazonInspector.Requests.Cis;

/// <summary>
/// The inputs of the ListCisScanResultsAggregatedByChecks operation.
/// </summary>
public sealed record ListCisScanResultsAggregatedByChecksRequest
{
    public CisScanResultCheckListRequest? Body { get; init; }
}
