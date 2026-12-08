using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the GetTelemetryMetadata operation.
/// </summary>
public sealed record GetTelemetryMetadataOperationRequest
{
    public required XAmzTargetGetTelemetryMetadata XAmzTarget { get; init; }
}
