using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the GetExclusionsPreview operation.
/// </summary>
public sealed record GetExclusionsPreviewOperationRequest
{
    public required XAmzTargetGetExclusionsPreview XAmzTarget { get; init; }
}
