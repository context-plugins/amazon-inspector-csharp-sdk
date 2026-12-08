using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the PreviewAgents operation.
/// </summary>
public sealed record PreviewAgentsOperationRequest
{
    public required XAmzTargetInspector2OperationsApi XAmzTarget { get; init; }
}
