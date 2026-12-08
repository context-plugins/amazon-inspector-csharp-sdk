using AmazonInspector.Models;

namespace AmazonInspector.Requests.StatusApi;

/// <summary>
/// The inputs of the BatchGetAccountStatus operation.
/// </summary>
public sealed record BatchGetAccountStatusRequest
{
    public StatusBatchGetRequest? Body { get; init; }
}
