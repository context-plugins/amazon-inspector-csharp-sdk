using AmazonInspector.Models;

namespace AmazonInspector.Requests.Coverage;

/// <summary>
/// The inputs of the ListCoverageStatistics operation.
/// </summary>
public sealed record ListCoverageStatisticsRequest
{
    public CoverageStatisticsListRequest? Body { get; init; }
}
