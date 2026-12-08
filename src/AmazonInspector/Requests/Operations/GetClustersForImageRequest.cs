using AmazonInspector.Models;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the GetClustersForImage operation.
/// </summary>
public sealed record GetClustersForImageRequest
{
    public ClusterGetRequest? Body { get; init; }
}
