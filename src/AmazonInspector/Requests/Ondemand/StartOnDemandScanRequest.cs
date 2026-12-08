using AmazonInspector.Models;

namespace AmazonInspector.Requests.Ondemand;

/// <summary>
/// The inputs of the StartOnDemandScan operation.
/// </summary>
public sealed record StartOnDemandScanRequest
{
    public OndemandScanRequest? Body { get; init; }
}
