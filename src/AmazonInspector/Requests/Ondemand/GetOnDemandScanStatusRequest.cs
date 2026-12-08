using AmazonInspector.Models;

namespace AmazonInspector.Requests.Ondemand;

/// <summary>
/// The inputs of the GetOnDemandScanStatus operation.
/// </summary>
public sealed record GetOnDemandScanStatusRequest
{
    public OndemandScanStatusRequest? Body { get; init; }
}
