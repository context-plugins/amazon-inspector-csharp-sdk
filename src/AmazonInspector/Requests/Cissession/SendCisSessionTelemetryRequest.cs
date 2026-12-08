using AmazonInspector.Models;

namespace AmazonInspector.Requests.Cissession;

/// <summary>
/// The inputs of the SendCisSessionTelemetry operation.
/// </summary>
public sealed record SendCisSessionTelemetryRequest
{
    public CissessionTelemetrySendRequest? Body { get; init; }
}
