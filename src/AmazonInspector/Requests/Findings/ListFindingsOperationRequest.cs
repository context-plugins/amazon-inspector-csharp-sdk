using AmazonInspector.Models;

namespace AmazonInspector.Requests.Findings;

/// <summary>
/// The inputs of the ListFindings operation.
/// </summary>
public sealed record ListFindingsOperationRequest
{
    public FindingsListRequest? Body { get; init; }
}
