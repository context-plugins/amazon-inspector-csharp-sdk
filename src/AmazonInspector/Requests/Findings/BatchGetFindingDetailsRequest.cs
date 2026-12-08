using AmazonInspector.Models;

namespace AmazonInspector.Requests.Findings;

/// <summary>
/// The inputs of the BatchGetFindingDetails operation.
/// </summary>
public sealed record BatchGetFindingDetailsRequest
{
    public FindingsDetailsBatchGetRequest? Body { get; init; }
}
