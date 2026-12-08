using AmazonInspector.Models;

namespace AmazonInspector.Requests.Coverage;

/// <summary>
/// The inputs of the ListCoverage operation.
/// </summary>
public sealed record ListCoverageRequest
{
    public CoverageListRequest? Body { get; init; }
}
