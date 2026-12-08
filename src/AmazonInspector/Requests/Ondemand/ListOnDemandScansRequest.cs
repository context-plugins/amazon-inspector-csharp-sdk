using AmazonInspector.Models;

namespace AmazonInspector.Requests.Ondemand;

/// <summary>
/// The inputs of the ListOnDemandScans operation.
/// </summary>
public sealed record ListOnDemandScansRequest
{
    public OndemandScansRequest? Body { get; init; }
}
