using AmazonInspector.Models;

namespace AmazonInspector.Requests.UsageApi;

/// <summary>
/// The inputs of the ListUsageTotals operation.
/// </summary>
public sealed record ListUsageTotalsRequest
{
    public UsageListRequest? Body { get; init; }
}
