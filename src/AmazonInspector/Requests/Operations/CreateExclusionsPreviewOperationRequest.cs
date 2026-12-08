using AmazonInspector.Models.Enums;

namespace AmazonInspector.Requests.Operations;

/// <summary>
/// The inputs of the CreateExclusionsPreview operation.
/// </summary>
public sealed record CreateExclusionsPreviewOperationRequest
{
    public required XAmzTargetCreateExclusionsPreview XAmzTarget { get; init; }
}
