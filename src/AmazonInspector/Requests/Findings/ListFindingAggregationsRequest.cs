using AmazonInspector.Models;

namespace AmazonInspector.Requests.Findings;

/// <summary>
/// The inputs of the ListFindingAggregations operation.
/// </summary>
public sealed record ListFindingAggregationsRequest
{
    public FindingsAggregationListRequest? Body { get; init; }
}
